Shader "Ermo/Mall Surface"
{
    Properties
    {
        _BaseColor ("Color", Color) = (1,1,1,1)
        _MainTex ("Surface texture", 2D) = "white" {}
        _TextureScale ("Texture scale", Float) = 1
        _UVMode ("UV mode (0 mesh, 1 XZ, 2 XY, 3 ZY, 4 triplanar)", Float) = 1
        _Wobble ("Subpixel vertex snap", Range(0,1)) = 0
        _Cull ("Cull", Float) = 2
        _EmissionColor ("Emission", Color) = (0,0,0,0)
        _EmissionStrength ("Emission strength", Float) = 0
        _AmbientColor ("Indoor ambient tint", Color) = (0.13,0.115,0.14,1)
        _Gloss ("Polished specular", Range(0,1)) = 0.06
        _ReflectionColor ("Fake neon reflection", Color) = (0.30,0.18,0.36,1)
        _ReflectionStrength ("Fake reflection strength", Range(0,1)) = 0
        _Scroll ("Texture scroll", Vector) = (0,0,0,0)
        _Rim ("Neon rim light", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Cull [_Cull]
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _LIGHT_LAYERS
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _MainTex_ST;
                float _TextureScale;
                float _UVMode;
                float _Wobble;
                float _Cull;
                float4 _EmissionColor;
                float _EmissionStrength;
                float4 _AmbientColor;
                float _Gloss;
                float4 _ReflectionColor;
                float _ReflectionStrength;
                float4 _Scroll;
                float _Rim;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 world : TEXCOORD0;
                float3 normal : TEXCOORD1;
                float2 uv : TEXCOORD2;
                half4 color : COLOR;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.world = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.world);
                // Snap the projection to a low-resolution grid. This has to stay
                // off for vertices on or behind the camera plane: dividing by a
                // clamped w and multiplying by the real (possibly negative) w
                // throws those corners to infinity and shreds every triangle of
                // a large box whose corners straddle the camera - which is how
                // the concourse slab and the ceiling soffits used to vanish.
                if (_Wobble > .0001 && output.positionCS.w > .0001)
                {
                    float2 ndc = output.positionCS.xy / output.positionCS.w;
                    float2 grid = float2(320, 180);
                    float2 snapped = floor(ndc * grid + .5) / grid;
                    output.positionCS.xy = lerp(ndc, snapped, _Wobble) * output.positionCS.w;
                }
                output.normal = normalize(TransformObjectToWorldNormal(input.normalOS));
                output.uv = input.uv;
                output.color = input.color;
                return output;
            }

            half3 SampleMallSurface(float3 world, float3 normal, float2 meshUV)
            {
                float2 uv;
                if (_UVMode > 3.5)
                {
                    float3 weights = pow(abs(normal), 4);
                    weights /= max(weights.x + weights.y + weights.z, .0001);
                    half3 x = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, (world.zy + _Scroll.xy) * _TextureScale).rgb;
                    half3 y = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, (world.xz + _Scroll.xy) * _TextureScale).rgb;
                    half3 z = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, (world.xy + _Scroll.xy) * _TextureScale).rgb;
                    return x * weights.x + y * weights.y + z * weights.z;
                }
                if (_UVMode > 2.5) uv = world.zy;
                else if (_UVMode > 1.5) uv = world.xy;
                else if (_UVMode > .5) uv = world.xz;
                else uv = meshUV;
                uv = uv * _TextureScale + _Scroll.xy;
                return SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv).rgb;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float3 normal = normalize(input.normal);
                float3 viewDir = GetWorldSpaceNormalizeViewDir(input.world);
                half3 detail = SampleMallSurface(input.world, normal, input.uv);
                half3 albedo = _BaseColor.rgb * detail * input.color.rgb;

                InputData inputData = (InputData)0;
                inputData.positionWS = input.world;
                inputData.positionCS = input.positionCS;
                inputData.normalWS = normal;
                inputData.viewDirectionWS = viewDir;
                inputData.shadowCoord = TransformWorldToShadowCoord(input.world);
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);
                inputData.shadowMask = half4(1,1,1,1);

                Light mainLight = GetMainLight(inputData.shadowCoord);
                half mainDiffuse = saturate(dot(normal, mainLight.direction));
                half3 lighting = _AmbientColor.rgb * (.62 + .38 * saturate(normal.y));
                lighting += mainLight.color * mainDiffuse * mainLight.shadowAttenuation;
                half3 color = albedo * lighting;

                half3 halfVector = normalize(mainLight.direction + viewDir);
                half highlight = pow(saturate(dot(normal, halfVector)), 28) * _Gloss;
                color += mainLight.color * highlight * mainLight.shadowAttenuation;

                uint lightsCount = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(lightsCount)
                    Light light = GetAdditionalLight(lightIndex, inputData.positionWS);
                    half attenuation = light.distanceAttenuation * light.shadowAttenuation;
                    half diffuse = saturate(dot(normal, light.direction));
                    color += albedo * light.color * diffuse * attenuation;
                    half3 lightHalf = normalize(light.direction + viewDir);
                    color += light.color * pow(saturate(dot(normal, lightHalf)), 28) * _Gloss * attenuation;
                LIGHT_LOOP_END

                // Polished mall floors pick up the coloured neon grid; no real-time probes.
                // The term is gated by gloss so matte plaster and ceilings do not
                // take on a flat purple wash at grazing angles.
                half fresnel = pow(1 - saturate(dot(normal, viewDir)), 5);
                color += _ReflectionColor.rgb * fresnel * _ReflectionStrength * saturate(_Gloss * 1.6);
                color += albedo * _Rim * fresnel;
                color += _EmissionColor.rgb * _EmissionStrength;
                return half4(color, 1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/MotionVectors"
    }
}
