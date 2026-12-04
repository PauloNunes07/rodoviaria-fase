using System.Collections.Generic;
using UnityEngine;

namespace Ermo
{
    public sealed partial class ShoppingGeometry
    {
        private void BuildAtrium()
        {
            var floorRing = Neon("atrium-ring", new Color(1f, .34f, .70f), 2.0f);
            Cylinder("Base da fonte seca", root, new Vector3(0f, .14f, 4f), new Vector3(6.6f, .28f, 6.6f), planter, true);
            Cylinder("Aro de neon", root, new Vector3(0f, .30f, 4f), new Vector3(6.8f, .05f, 6.8f), floorRing, false);

            var sculpture = Group("Escultura cinética", new Vector3(0f, 0f, 4f));
            Pole("Mastro da escultura", sculpture, Vector3.zero, Vector3.up * 4.6f, .10f, chrome);
            var spin = new GameObject("Anéis giratórios").transform;
            spin.SetParent(sculpture, false);
            spin.gameObject.AddComponent<SlowRotor>();
            Torus("Anel magenta", spin, new Vector3(0f, 1.5f, 0f), 2.5f, .075f, Neon("ring-pink",
                new Color(1f, .20f, .62f), 2.2f), Quaternion.Euler(18f, 0f, 12f));
            Torus("Anel ciano", spin, new Vector3(0f, 2.7f, 0f), 1.9f, .07f, Neon("ring-cyan",
                new Color(.12f, .80f, 1f), 2.2f), Quaternion.Euler(-24f, 30f, 0f));
            Torus("Anel amarelo", spin, new Vector3(0f, 3.7f, 0f), 1.25f, .065f, Neon("ring-yellow",
                new Color(1f, .74f, .12f), 2.2f), Quaternion.Euler(40f, 0f, -20f));
            Sphere("Coração da escultura", sculpture, new Vector3(0f, 2.7f, 0f), Vector3.one * .55f,
                Neon("sculpture-core", new Color(1f, .58f, .86f), 2.6f));
            Point("Luz da escultura", new Vector3(0f, 2.2f, 4f), new Color(1f, .34f, .68f), 2.1f, 12f);

            BuildKiosk(new Vector3(0f, 0f, -12f));

            for (int i = 0; i < 4; i++)
            {
                float angle = i * Mathf.PI * 2f / 4f + .35f;
                Vector3 p = new Vector3(Mathf.Sin(angle) * 8.6f, 0f, Mathf.Cos(angle) * 8.6f + 2f);
                Planter(p, 1f + (i % 2) * .15f);
                Bench(new Vector3(Mathf.Sin(angle) * 6.2f, 0f, Mathf.Cos(angle) * 6.2f + 2f),
                    -angle * Mathf.Rad2Deg + 90f);
            }
            TrashBin(new Vector3(2.6f, 0f, -18.2f));
            TrashBin(new Vector3(-2.6f, 0f, 18.4f));

            Bench(new Vector3(-7.4f, 0f, -30f), 90f);
            Bench(new Vector3(7.4f, 0f, -30f), -90f);
            Planter(new Vector3(8.2f, 0f, -26.4f), 1f);
            Planter(new Vector3(-8.2f, 0f, 14.5f), 1f);
            Planter(new Vector3(8.2f, 0f, 14.5f), 1f);

            Payphone(new Vector3(12.7f, 0f, -33f), -90f);
            VendingMachine(new Vector3(12.7f, 0f, 23f), -90f, new Color(.14f, .38f, .90f));
            VendingMachine(new Vector3(12.7f, 0f, 24.6f), -90f, new Color(.82f, .12f, .16f));

            Banner(new Vector3(-6.4f, 8.85f, -9f), "1985", new Color(1f, .22f, .62f));
            Banner(new Vector3(6.4f, 8.85f, 4f), "SALDÃO", new Color(.16f, .76f, 1f));
            Banner(new Vector3(-6.4f, 8.85f, 14f), "SHOPPING", new Color(1f, .76f, .16f));

            BuildClock();
        }

        private void BuildKiosk(Vector3 position)
        {
            var kiosk = Group("Quiosque de informações", position);
            Cylinder("Balcão circular", kiosk, new Vector3(0f, .55f, 0f), new Vector3(5.2f, 1.1f, 5.2f), counterTop, true);
            Cylinder("Saia do balcão", kiosk, new Vector3(0f, .55f, 0f), new Vector3(5.35f, 1.08f, 5.35f), fabricRed, false);
            Cylinder("Tampo do balcão", kiosk, new Vector3(0f, 1.14f, 0f), new Vector3(5.6f, .08f, 5.6f), cream, false);
            for (int i = 0; i < 4; i++)
            {
                float a = i * Mathf.PI * .5f + Mathf.PI * .25f;
                Pole("Coluna do quiosque", kiosk, new Vector3(Mathf.Sin(a) * 2.35f, 1.16f, Mathf.Cos(a) * 2.35f),
                    new Vector3(Mathf.Sin(a) * 2.35f, 3.05f, Mathf.Cos(a) * 2.35f), .06f, chrome);
            }
            Cylinder("Toldo do quiosque", kiosk, new Vector3(0f, 3.12f, 0f), new Vector3(6.3f, .14f, 6.3f), fabricRed, false);
            Torus("Neon do toldo", kiosk, new Vector3(0f, 3.08f, 0f), 3.12f, .045f,
                Neon("kiosk-neon", new Color(1f, .74f, .12f), 2.1f), Quaternion.identity);
            Cylinder("Luminária do quiosque", kiosk, new Vector3(0f, 3.0f, 0f), new Vector3(1.2f, .06f, 1.2f), lamp, false);
            Point("Luz do quiosque", position + new Vector3(0f, 2.8f, 0f), new Color(1f, .82f, .56f), 1.6f, 11f);

            var board = Group("Diretório", position + new Vector3(0f, 0f, -3.3f));
            foreach (float x in new[] { -1.65f, 1.65f })
                Pole("Poste do diretório", board, new Vector3(x, 0f, 0f), new Vector3(x, 2.65f, 0f), .045f, chrome);
            Box("Painel do diretório", board, new Vector3(0f, 1.65f, 0f), new Vector3(3.6f, 2.0f, .12f), black);
            Box("Mapa", board, new Vector3(0f, 1.55f, -.075f), new Vector3(3.2f, 1.35f, .02f),
                Paint("directory", new Color(.74f, .70f, .61f)), false);
            // Muted blocks read as shop footprints on paper. A saturated palette
            // looked like a television test card instead of a mall plan.
            for (int i = 0; i < 8; i++)
                Box("Loja no mapa", board, new Vector3(-1.25f + (i % 4) * .82f, 1.75f - (i / 4) * .48f, -.09f),
                    new Vector3(.52f, .30f, .015f), Paint("map" + i, Color.HSVToRGB(i * .09f, .28f, .46f)), false);
            Box("Você está aqui", board, new Vector3(.95f, 1.30f, -.10f), new Vector3(.12f, .12f, .02f),
                Neon("you-are-here", new Color(1f, .14f, .12f), 2.4f), false);
            var top = Neon("directory-top", new Color(1f, .62f, .18f), 2.2f);
            Box("Moldura do diretório", board, new Vector3(0f, 2.67f, 0f), new Vector3(3.7f, .08f, .16f), top, false);
            SignCount++;
        }

        private void BuildClock()
        {
            var clock = Group("Relógio do átrio", new Vector3(0f, 6.3f, -12.6f), 180f);
            Pole("Cabo do relógio", root, new Vector3(0f, 8.9f, -12.6f), new Vector3(0f, 7.55f, -12.6f), .02f, metal);
            Box("Caixa do relógio", clock, Vector3.zero, new Vector3(2.9f, 2.4f, .22f), black);
            Cylinder("Mostrador", clock, new Vector3(0f, 0f, -.02f), new Vector3(2.1f, .06f, 2.1f), white, false,
                Quaternion.Euler(90f, 0f, 0f));
            Torus("Aro do relógio", clock, new Vector3(0f, 0f, -.08f), 1.05f, .05f,
                Neon("clock-neon", new Color(.85f, .94f, 1f), 2.0f), Quaternion.Euler(90f, 0f, 0f));
            for (int i = 0; i < 12; i++)
            {
                float a = i * Mathf.PI * 2f / 12f;
                Box("Marca da hora", clock, new Vector3(Mathf.Sin(a) * .88f, Mathf.Cos(a) * .88f, -.10f),
                    new Vector3(.035f, i % 3 == 0 ? .16f : .09f, .02f), black, false);
            }
            Box("Ponteiro das horas", clock, new Vector3(-.16f, .18f, -.12f), new Vector3(.055f, .48f, .022f), black, false);
            Box("Ponteiro dos minutos", clock, new Vector3(.13f, .32f, -.13f), new Vector3(.04f, .78f, .022f), black, false);
            Cylinder("Eixo dos ponteiros", clock, new Vector3(0f, 0f, -.14f), new Vector3(.10f, .03f, .10f), chrome, false,
                Quaternion.Euler(90f, 0f, 0f));
        }

        private void Banner(Vector3 top, string label, Color color)
        {
            var group = Group("Faixa " + label, top);
            Pole("Cabo da faixa", group, Vector3.zero, new Vector3(0f, -.12f, 0f), .018f, metal);
            var fabric = Paint("banner" + label, color);
            Box("Faixa", group, new Vector3(0f, -1.45f, 0f), new Vector3(2.25f, 2.6f, .05f), fabric, false);
            Box("Barra superior", group, new Vector3(0f, -.18f, 0f), new Vector3(2.4f, .08f, .08f), brass, false);
            Box("Barra inferior", group, new Vector3(0f, -2.78f, 0f), new Vector3(2.4f, .08f, .08f), brass, false);
            // A plain fabric field with brass bars; the banners carry no lettering.
            Box("Emblema da faixa", group, new Vector3(0f, -1.45f, .035f), new Vector3(.9f, .9f, .01f),
                Neon("banner-emblem" + label, color, 1.4f), false);
            SignCount++;
        }

        private void Bench(Vector3 position, float yaw)
        {
            var bench = Group("Banco", position, yaw);
            for (int i = 0; i < 3; i++)
                Box("Ripa do assento", bench, new Vector3(0f, .47f, -.18f + i * .18f),
                    new Vector3(2.15f, .06f, .16f), wood);
            for (int i = 0; i < 2; i++)
                Box("Ripa do encosto", bench, new Vector3(0f, .74f + i * .18f, -.36f),
                    new Vector3(2.15f, .16f, .055f), wood);
            foreach (float x in new[] { -.92f, .92f })
                foreach (float z in new[] { -.34f, .28f })
                    Pole("Perna do banco", bench, new Vector3(x, 0f, z), new Vector3(x, .46f, z), .035f, metal);
        }

        private void TrashBin(Vector3 position)
        {
            var bin = Group("Lixeira", position);
            var green = Surface("Bin green", new Color(.06f, .22f, .16f), "metal", 0, 1.4f, .3f);
            Cylinder("Corpo da lixeira", bin, new Vector3(0f, .44f, 0f), new Vector3(.62f, .84f, .62f), green, true);
            Cylinder("Tampa da lixeira", bin, new Vector3(0f, .88f, 0f), new Vector3(.68f, .06f, .68f), black, false);
            Cylinder("Aro da lixeira", bin, new Vector3(0f, .94f, 0f), new Vector3(.44f, .03f, .44f), darkMetal, false);
        }

        private void Planter(Vector3 position, float scale)
        {
            var planterGroup = Group("Jardineira", position);
            Box("Caixa da jardineira", planterGroup, new Vector3(0f, .38f * scale, 0f),
                new Vector3(2.3f, .76f, 2.3f) * scale, planter);
            Box("Terra", planterGroup, new Vector3(0f, .77f * scale, 0f),
                new Vector3(2.0f, .04f, 2.0f) * scale, Paint("soil", new Color(.18f, .12f, .08f)), false);
            Palm(planterGroup, new Vector3(0f, .76f * scale, 0f), scale);
            Point("Luz da jardineira", position + Vector3.up * .6f, new Color(1f, .78f, .46f), .55f, 4.5f);
        }

        private void Palm(Transform parent, Vector3 basePosition, float scale)
        {
            float height = 3.2f * scale;
            Cylinder("Tronco de palmeira", parent, basePosition + Vector3.up * height * .5f,
                new Vector3(.20f * scale, height, .20f * scale), wood, true);
            for (int i = 0; i < 7; i++)
            {
                float angle = i * Mathf.PI * 2f / 7f;
                Vector3 direction = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle));
                var leaf = Box("Folha de palmeira", parent,
                    basePosition + Vector3.up * height + direction * 1.0f * scale + Vector3.up * .12f * scale,
                    new Vector3(2.1f, .05f, .42f) * scale, plant, false);
                leaf.transform.localRotation = Quaternion.Euler(0f, angle * Mathf.Rad2Deg, -18f);
                var inner = Box("Folha de palmeira", parent,
                    basePosition + Vector3.up * (height * .82f) + direction * .65f * scale,
                    new Vector3(1.6f, .045f, .34f) * scale, plant, false);
                inner.transform.localRotation = Quaternion.Euler(0f, angle * Mathf.Rad2Deg + 22f, 8f);
            }
        }

        private void Payphone(Vector3 position, float yaw)
        {
            var phone = Group("Orelhão", position, yaw);
            Box("Cabine", phone, new Vector3(0f, 1.1f, 0f), new Vector3(1.15f, 2.2f, .7f),
                Surface("Payphone blue", new Color(.08f, .20f, .42f), "metal", 0, 1.3f, .35f));
            Box("Abrigo", phone, new Vector3(0f, 2.32f, -.06f), new Vector3(1.3f, .16f, .9f), darkMetal, false);
            Box("Aparelho", phone, new Vector3(0f, 1.28f, .38f), new Vector3(.38f, .55f, .15f), black, false);
            Cylinder("Gancho", phone, new Vector3(.28f, 1.28f, .42f), new Vector3(.09f, .28f, .09f), black, false);
            var glow = Neon("phone-glow", new Color(.30f, .78f, 1f), 1.9f);
            Box("Luz da cabine", phone, new Vector3(0f, 2.15f, .38f), new Vector3(.85f, .12f, .04f), glow, false);
            Point("Luz do orelhão", position + Vector3.up * 2.1f, new Color(.34f, .72f, 1f), .6f, 5f);
        }

        private void VendingMachine(Vector3 position, float yaw, Color bodyColor)
        {
            var machine = Group("Máquina de refrigerante", position, yaw);
            var body = Surface("Vending body", bodyColor, "metal", 0, 1.2f, .30f);
            Box("Corpo da máquina", machine, new Vector3(0f, .95f, 0f), new Vector3(1.15f, 1.9f, .8f), body);
            Box("Vitrine iluminada", machine, new Vector3(0f, 1.25f, .41f), new Vector3(.92f, 1.05f, .04f),
                Paint("vending-window", new Color(.86f, .90f, .84f)), false);
            for (int row = 0; row < 3; row++)
                for (int col = 0; col < 4; col++)
                    Box("Lata", machine, new Vector3(-.32f + col * .21f, .95f + row * .28f, .44f),
                        new Vector3(.13f, .22f, .06f), Paint("can" + (row * 4 + col),
                            Color.HSVToRGB((row * 4 + col) * .09f, .72f, .86f)), false);
            Box("Painel de botões", machine, new Vector3(.36f, .82f, .45f), new Vector3(.18f, .55f, .04f), black, false);
            var glow = Neon("vending-glow", new Color(.30f, .86f, 1f), 1.4f);
            Box("Faixa de neon", machine, new Vector3(0f, 1.86f, .41f), new Vector3(1.05f, .05f, .03f), glow, false);
        }

        private void BuildCinema()
        {
            float lobbyZ = -45.4f;
            Box("Fachada do cinema", new Vector3(0f, 2.6f, lobbyZ), new Vector3(24f, 5.2f, .5f),
                Surface("Cinema lacquer", new Color(.24f, .035f, .05f), "wall", 2, .5f));
            Box("Lobby escuro", new Vector3(0f, 1.6f, lobbyZ + .35f), new Vector3(22f, 3.2f, .05f),
                Surface("Cinema lobby night", new Color(.035f, .025f, .04f), "flat", 0, 1f));
            foreach (float x in new[] { -4f, 0f, 4f })
            {
                Box("Porta do cinema", new Vector3(x, 1.45f, lobbyZ + .30f), new Vector3(2.0f, 2.9f, .10f),
                    glassDark);
                foreach (float edge in new[] { -1f, 1f })
                    Box("Batente dourado", new Vector3(x + edge * 1.06f, 1.45f, lobbyZ + .30f),
                        new Vector3(.12f, 3.0f, .16f), brass, false);
                Box("Batente dourado", new Vector3(x, 2.94f, lobbyZ + .30f), new Vector3(2.24f, .12f, .16f), brass, false);
                NeonBar("Puxador do cinema", root, new Vector3(x - .7f, 1.15f, lobbyZ + .40f),
                    new Vector3(x - .7f, 1.75f, lobbyZ + .40f), .022f, chrome);
            }

            Box("Tapete vermelho", new Vector3(0f, .018f, -42.5f), new Vector3(6.4f, .03f, 6.2f), runway, false);
            foreach (float z in new[] { -41f, -39.5f })
                NeonBar("Borda do tapete", root, new Vector3(-3.2f, .035f, z), new Vector3(3.2f, .035f, z), .018f,
                    Neon("carpet-gold", new Color(1f, .78f, .30f), 1.4f));

            var marquee = Group("Marquise do cinema", new Vector3(0f, 0f, -41.2f));
            Box("Caixa da marquise", marquee, new Vector3(0f, 4.05f, 0f), new Vector3(14f, 1.7f, .8f),
                Surface("Cinema marquee red", new Color(.48f, .045f, .06f), "wall", 2, .6f));
            var bulb = Neon("marquee-bulb", new Color(1f, .86f, .50f), 2.0f, 2);
            for (int i = 0; i < 20; i++)
            {
                float x = -6.6f + i * (13.2f / 19f);
                Sphere("Lâmpada da marquise", marquee, new Vector3(x, 4.86f, .44f), Vector3.one * .14f, bulb);
                Sphere("Lâmpada da marquise", marquee, new Vector3(x, 3.24f, .44f), Vector3.one * .14f, bulb);
            }
            NeonBar("Moldura da marquise", marquee, new Vector3(-7f, 4.88f, .42f), new Vector3(7f, 4.88f, .42f), .035f,
                Neon("marquee-neon", new Color(1f, .30f, .46f), 2.3f));
            SignCount++;
            foreach (float x in new[] { -6.4f, 6.4f })
            {
                Pole("Coluna da marquise", root, new Vector3(x, 0f, -41.2f), new Vector3(x, 3.2f, -41.2f), .10f, brass);
                Point("Luz da marquise", new Vector3(x, 3.0f, -40.7f), new Color(1f, .78f, .52f), 1.1f, 9f);
            }
            Point("Luz do cinema", new Vector3(0f, 3.2f, -40.2f), new Color(1f, .48f, .38f), 1.2f, 10f);

            PosterZ(new Vector3(-8.6f, 2.1f, lobbyZ + .32f), 1f, new Color(1f, .38f, .58f));
            PosterZ(new Vector3(8.6f, 2.1f, lobbyZ + .32f), 1f, new Color(.24f, .70f, 1f));
            var cinemaSign = Neon("cinema-sign", new Color(1f, .18f, .26f), 2.4f, 1);
            Box("Letreiro do cinema", root, new Vector3(0f, 5.55f, lobbyZ + .26f), new Vector3(6.6f, .75f, .08f),
                cinemaSign, false);
            SignCount++;
        }

        private void Torus(string name, Transform parent, Vector3 center, float major, float minor,
            Material material, Quaternion rotation)
        {
            const int segments = 40, sides = 8;
            var vertices = new List<Vector3>();
            var triangles = new List<int>();
            for (int i = 0; i < segments; i++)
            {
                float u = i * Mathf.PI * 2f / segments;
                for (int j = 0; j < sides; j++)
                {
                    float v = j * Mathf.PI * 2f / sides;
                    float radius = major + minor * Mathf.Cos(v);
                    vertices.Add(new Vector3(Mathf.Cos(u) * radius, Mathf.Sin(v) * minor, Mathf.Sin(u) * radius));
                }
            }
            for (int i = 0; i < segments; i++)
                for (int j = 0; j < sides; j++)
                {
                    int a = i * sides + j;
                    int b = ((i + 1) % segments) * sides + j;
                    int c = ((i + 1) % segments) * sides + (j + 1) % sides;
                    int d = i * sides + (j + 1) % sides;
                    triangles.AddRange(new[] { a, b, c, a, c, d });
                }
            var group = new GameObject(name).transform;
            group.SetParent(parent, false);
            group.localPosition = center;
            group.localRotation = rotation;
            MeshObject(name, group, vertices, triangles, material);
        }
    }
}
