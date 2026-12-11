Shader "Ermo/Mall Neon"
{
    Properties
    {
        _BaseColor ("Neon colour", Color) = (1,0.4,0.7,1)
        _Intensity ("HDR intensity", Float) = 2.4
        _Pattern ("Pattern (0 solid, 1 scanline, 2 pulse, 3 chevron)", Float) = 0
        _Speed ("Pattern speed", Float) = 1
        _Phase ("Pattern phase", Float) = 0
        _Cull ("Cull", Float) = 2
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Cull [_Cull]
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float _Intensity;
                float _Pattern;
                float _Speed;
                float _Phase;
                float _Cull;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                half4 color : COLOR;
            };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 world : TEXCOORD0;
                float2 uv : TEXCOORD1;
                half4 color : COLOR;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.world = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.world);
                output.uv = input.uv;
                output.color = input.color;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half3 color = _BaseColor.rgb * input.color.rgb * _Intensity;
                if (_Pattern > .5 && _Pattern < 1.5)
                {
                    // Faint 60 Hz tube texture, not a visible scanline effect.
                    float stripe = .82 + .18 * sin((input.world.y + input.world.x * .15) * 140 + _Time.y * _Speed * 6);
                    color *= stripe;
                }
                else if (_Pattern > 1.5 && _Pattern < 2.5)
                {
                    color *= .72 + .28 * sin(_Time.y * _Speed * 2.4 + _Phase);
                }
                else if (_Pattern > 2.5)
                {
                    float chevron = .75 + .25 * sin((input.uv.x + input.uv.y) * 18 - _Time.y * _Speed * 5);
                    color *= chevron;
                }
                return half4(color, 1);
            }
            ENDHLSL
        }
    }
}
