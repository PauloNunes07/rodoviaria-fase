using System.Collections.Generic;
using UnityEngine;

namespace Ermo
{
    public sealed partial class ShoppingGeometry
    {
        private readonly HashSet<string> piers = new HashSet<string>();

        private void BuildStore(ShoppingLayout.Store store)
        {
            float side = store.side;
            float front = store.FrontX;
            float back = store.BackX;
            float zc = store.centerZ;
            float halfW = store.width * .5f;
            float floorY = store.FloorY;
            float ceilingY = store.CeilingY;
            float facadeX = front + side * .14f;
            float signBottom = store.floor == 0 ? 3.02f : 7.28f;
            float signTop = ceilingY - .07f;
            float glassTop = signBottom - .10f;
            bool enter = store.open || store.anomaly;

            Box("Piso da loja", new Vector3((front + back) * .5f, floorY + .025f, zc),
                new Vector3(store.Depth - .35f, .05f, store.width - .5f), store.floor == 0 ? cream : upperFloor, false);
            Box("Fundos da loja", new Vector3(back - side * .14f, (floorY + ceilingY) * .5f, zc),
                new Vector3(.28f, ceilingY - floorY, store.width - .5f), wall);
            foreach (float edge in new[] { -1f, 1f })
                Box("Parede lateral", new Vector3((front + back) * .5f, (floorY + ceilingY) * .5f,
                    zc + edge * (halfW - .13f)), new Vector3(store.Depth - .45f, ceilingY - floorY, .24f), wall);
            Box("Teto da loja", new Vector3((front + back) * .5f, ceilingY, zc),
                new Vector3(store.Depth, .18f, store.width - .3f), shopCeiling);

            Box("Bandeira da fachada", new Vector3(facadeX, (glassTop + ceilingY) * .5f, zc),
                new Vector3(.28f, ceilingY - glassTop, store.width - .7f), store.anomaly ? grime : wall);
            Box("Placa da loja", new Vector3(facadeX - side * .04f, (signBottom + signTop) * .5f, zc),
                new Vector3(.24f, signTop - signBottom, store.width - 1.5f),
                store.anomaly ? grime : signBoard);
            BuildStoreSign(store, facadeX, zc, signBottom, signTop);

            if (store.open)
            {
                float opening = 2.2f;
                float segment = halfW - opening - .25f;
                foreach (float edge in new[] { -1f, 1f })
                {
                    Box("Peitoril da vitrine", new Vector3(facadeX, floorY + .31f,
                        zc + edge * (opening + segment * .5f)), new Vector3(.28f, .62f, segment), wall);
                    Box("Batente da entrada", new Vector3(facadeX, floorY + .02f,
                        zc + edge * opening), new Vector3(.34f, .06f, .16f), brass, false);
                }
                var trim = Neon("door" + store.accent, store.accent, 1.5f);
                foreach (float edge in new[] { -1f, 1f })
                    NeonBar("Neon do batente", root, new Vector3(facadeX + side * .17f, floorY + .05f,
                        zc + edge * opening), new Vector3(facadeX + side * .17f, glassTop, zc + edge * opening), .022f, trim);
                if (store.floor == 0) Awning(store, facadeX, zc, glassTop);
            }
            else
            {
                Box("Peitoril da vitrine", new Vector3(facadeX, floorY + .31f, zc),
                    new Vector3(.28f, .62f, store.width - .7f), wall);
                Box("Vitrine escura", new Vector3(facadeX, (floorY + .62f + glassTop) * .5f, zc),
                    new Vector3(.07f, glassTop - floorY - .62f, store.width - 1.0f),
                    store.lit ? glassWarm : glassDark);
                int panes = Mathf.Max(2, Mathf.RoundToInt((store.width - 1f) / 2.1f));
                for (int i = 1; i < panes; i++)
                {
                    float z = Mathf.Lerp(zc - halfW + .5f, zc + halfW - .5f, i / (float)panes);
                    Box("Montante da vitrine", new Vector3(facadeX + side * .02f, (floorY + .62f + glassTop) * .5f, z),
                        new Vector3(.12f, glassTop - floorY - .62f, .07f), darkMetal, false);
                }
                var handle = Neon("handle" + store.accent, store.accent, 1.3f);
                NeonBar("Puxador iluminado", root, new Vector3(facadeX + side * .10f, floorY + 1.10f, zc + .55f),
                    new Vector3(facadeX + side * .10f, floorY + 1.74f, zc + .55f), .022f, handle);
                Box("Luz de rodapé", new Vector3(facadeX + side * .10f, floorY + .08f, zc),
                    new Vector3(.05f, .04f, store.width - 1.1f), handle, false);
            }

            if (enter) StoreInterior(store, front, back, zc, floorY, ceilingY, halfW);
            else if (store.floor == 0 && (store.centerZ == -15f || store.centerZ == 3f))
                Box("Mancha de umidade", new Vector3(facadeX + side * .02f, floorY + .05f, zc - 1f),
                    new Vector3(.02f, .03f, 1.6f), grime, false);

            BuildPier(store, front, side, zc + 9f);
            BuildPier(store, front, side, zc - 9f);
        }

        private void BuildStoreSign(ShoppingLayout.Store store, float facadeX, float zc, float bottom, float top)
        {
            float width = store.width - 1.8f;
            float centerY = (bottom + top) * .5f;
            var neon = store.anomaly
                ? FlickerNeon("anomaly-" + store.centerZ, store.accent, 2.6f, (store.centerZ + 60f) * .17f, 1)
                : Neon("store" + store.accent, store.accent, 2.2f);
            float bx = facadeX - store.side * .19f;
            Box("Moldura superior", new Vector3(bx, top, zc), new Vector3(.07f, .07f, width), neon, false);
            Box("Moldura inferior", new Vector3(bx, bottom, zc), new Vector3(.07f, .07f, width), neon, false);
            foreach (float edge in new[] { -1f, 1f })
                Box("Moldura lateral", new Vector3(bx, centerY, zc + edge * width * .5f),
                    new Vector3(.07f, top - bottom, .07f), neon, false);
            Box("Fita de neon sob a placa", new Vector3(bx, bottom - .05f, zc), new Vector3(.05f, .05f, width), neon, false);

            if (store.anomaly)
                Box("Aviso de loja fechada", new Vector3(facadeX - store.side * .28f, bottom - .32f, zc),
                    new Vector3(.04f, .22f, 3.2f), grime, false);
            SignCount++;
        }

        private void BuildPier(ShoppingLayout.Store store, float front, float side, float z)
        {
            if (Mathf.Abs(z) > 44f) return;
            string key = side + ":" + store.floor + ":" + Mathf.RoundToInt(z * 10f);
            if (!piers.Add(key)) return;
            float floorY = store.FloorY, ceilingY = store.CeilingY;
            Box("Pilar de vitrine", new Vector3(front + side * .78f, (floorY + ceilingY) * .5f, z),
                new Vector3(1.6f, ceilingY - floorY, .9f), wall);
            Box("Base do pilar", new Vector3(front + side * .78f, floorY + .28f, z),
                new Vector3(1.7f, .56f, .98f), darkMetal, false);
            var accent = (Mathf.RoundToInt(z) + store.floor * 3) % 2 == 0
                ? Neon("pink", new Color(1f, .20f, .62f), 1.7f)
                : Neon("yellow", new Color(1f, .74f, .12f), 1.7f);
            NeonBar("Neon do pilar", root, new Vector3(front + side * 1.6f, floorY + .42f, z),
                new Vector3(front + side * 1.6f, ceilingY - .25f, z), .024f, accent);
        }

        private void Awning(ShoppingLayout.Store store, float facadeX, float zc, float glassTop)
        {
            float width = store.width - 1.6f;
            float depth = .95f;
            float y = glassTop - .02f;
            int panels = 6;
            var accent = Paint("awning" + store.accent, store.accent);
            for (int i = 0; i < panels; i++)
            {
                float z = zc - width * .5f + width * (i + .5f) / panels;
                Box("Toldo listrado", new Vector3(facadeX + store.side * depth * .5f, y, z),
                    new Vector3(depth, .06f, width / panels - .03f), i % 2 == 0 ? accent : cream, false);
            }
            NeonBar("Borda do toldo", root, new Vector3(facadeX + store.side * depth, y - .04f, zc - width * .5f),
                new Vector3(facadeX + store.side * depth, y - .04f, zc + width * .5f), .022f,
                Neon("awning-edge", new Color(1f, .86f, .58f), 1.2f));
        }

        private void StoreInterior(ShoppingLayout.Store store, float front, float back, float zc, float floorY,
            float ceilingY, float halfW)
        {
            float side = store.side;
            float into = side;
            float centerX = (front + back) * .5f;
            float width = store.width - 1.4f;
            float y = floorY;
            bool anomaly = store.anomaly;

            if (!anomaly)
            {
                Box("Balcão", new Vector3(front + into * 2.2f, y + .5f, zc - halfW + 2.2f),
                    new Vector3(1.1f, 1.0f, 3.1f), wood);
                Box("Tampo do balcão", new Vector3(front + into * 2.2f, y + 1.03f, zc - halfW + 2.2f),
                    new Vector3(1.25f, .08f, 3.3f), counterTop, false);
                NeonBar("Neon do balcão", root, new Vector3(front + into * 2.2f + into * .6f, y + .62f, zc - halfW + 1f),
                    new Vector3(front + into * 2.2f + into * .6f, y + .62f, zc - halfW + 3.4f), .02f,
                    Neon("store" + store.accent, store.accent, 2.2f));

                for (int level = 0; level < 3; level++)
                {
                    float sy = y + .55f + level * .72f;
                    Box("Prateleira", new Vector3(back - into * .62f, sy, zc),
                        new Vector3(.62f, .07f, width - .6f), wood, false);
                    for (int i = 0; i < 7; i++)
                    {
                        float z = zc - width * .5f + .55f + i * (width - 1.1f) / 6f;
                        var product = Paint("product" + i + level, Color.HSVToRGB(
                            Mathf.Repeat(Hash01(i + level * 7, store.side + store.floor * 3 + 11), 1f), .55f, .8f));
                        Box("Produto", new Vector3(back - into * .62f, sy + .25f, z),
                            new Vector3(.4f, .34f + .10f * (i % 3), .34f), product, false);
                    }
                }
                Box("Mesa central", new Vector3(centerX + into * .4f, y + .48f, zc + 1.8f),
                    new Vector3(1.9f, .1f, 1.4f), wood);
                foreach (float legX in new[] { -.75f, .75f })
                    foreach (float legZ in new[] { -.55f, .55f })
                        Pole("Pé da mesa", root, new Vector3(centerX + into * .4f + legX, y, zc + 1.8f + legZ),
                            new Vector3(centerX + into * .4f + legX, y + .46f, zc + 1.8f + legZ), .04f, metal, false);
                var cloth = Paint("cloth" + store.accent, store.accent);
                Box("Toalha da mesa", new Vector3(centerX + into * .4f, y + .54f, zc + 1.8f),
                    new Vector3(2.0f, .03f, 1.5f), cloth, false);
                for (int i = 0; i < 4; i++)
                    Box("Peça exposta", new Vector3(centerX + into * .4f - .6f + i * .4f, y + .68f, zc + 1.8f),
                        new Vector3(.22f, .24f, .22f), Paint("display" + i, Color.HSVToRGB(i * .23f, .7f, .85f)), false);

                Box("Luminária interna", new Vector3(centerX, ceilingY - .16f, zc), new Vector3(3.2f, .05f, .8f), lamp, false);
            }

            switch (store.name)
            {
                case "DISCOS & FITAS":
                    for (int i = 0; i < 3; i++)
                    {
                        Box("Caixote de discos", new Vector3(centerX - 2.2f + i * 1.5f, y + .28f, zc - 2.2f),
                            new Vector3(1.3f, .55f, 1.0f), wood);
                        for (int d = 0; d < 6; d++)
                            Box("Capa de disco", new Vector3(centerX - 2.55f + i * 1.5f + d * .12f, y + .62f, zc - 2.2f),
                                new Vector3(.08f, .62f, .62f), Paint("record" + d, Color.HSVToRGB(d * .16f, .8f, .8f)), false);
                    }
                    Poster(new Vector3(back - into * .3f, y + 1.9f, zc + 2.4f), -into, store.accent);
                    break;
                case "MODA AURORA":
                    for (int rack = 0; rack < 2; rack++)
                    {
                        float z = zc - 2.6f + rack * 5.2f;
                        Rack(new Vector3(centerX + 1.4f, y, z), .9f, store.accent);
                    }
                    Mannequin(new Vector3(centerX - 1.6f, y, zc + 2.6f), fabricRed);
                    Mannequin(new Vector3(centerX - 1.6f, y, zc + 3.8f), fabricBlue);
                    break;
                case "LOJA 13":
                    Box("Cadeira tombada", new Vector3(centerX, y + .35f, zc + .4f), new Vector3(.55f, .12f, 1.5f), wood);
                    Box("Caixa esquecida", new Vector3(centerX + 1.4f, y + .3f, zc - 1.8f),
                        new Vector3(.9f, .6f, .9f), wood);
                    var bulb = FlickerNeon("loja13-bulb", new Color(1f, .78f, .36f), 2.8f, 2.1f, 1);
                    Pole("Fio da lâmpada", root, new Vector3(centerX, ceilingY, zc),
                        new Vector3(centerX, ceilingY - .8f, zc), .01f, black);
                    Cylinder("Lâmpada nua", root, new Vector3(centerX, ceilingY - .9f, zc),
                        new Vector3(.22f, .16f, .22f), bulb);
                    FlickerLight("Luz da Loja 13", new Vector3(centerX, ceilingY - .9f, zc),
                        new Color(1f, .74f, .34f), 1.5f, 9f, 1.7f);
                    break;
                case "DOCES DO SUL":
                    for (int i = 0; i < 6; i++)
                    {
                        var jar = Paint("candy" + i, Color.HSVToRGB(i * .12f + .02f, .55f, .92f));
                        Cylinder("Pote de doce", root, new Vector3(front + into * 2.2f + into * .2f, y + 1.18f,
                            zc - 3.4f + i * .55f), new Vector3(.42f, .22f, .42f), jar);
                    }
                    break;
                case "FOTO REVELA":
                    for (int i = 0; i < 12; i++)
                        Box("Foto revelada", new Vector3(back - into * .35f, y + 1.0f + (i / 6) * .55f,
                            zc - 2.6f + (i % 6) * 1.02f), new Vector3(.03f, .42f, .58f),
                            Paint("photo" + i, i % 3 == 0 ? new Color(.85f, .86f, .8f) : new Color(.55f, .62f, .68f)), false);
                    break;
                case "CALÇADOS PÉ":
                    for (int level = 0; level < 3; level++)
                        for (int i = 0; i < 6; i++)
                            Box("Caixa de sapato", new Vector3(back - into * 1.2f, y + .5f + level * .55f,
                                zc - 3.1f + i * 1.15f), new Vector3(.5f, .26f, .72f),
                                Paint("shoe" + (i + level * 6), Color.HSVToRGB(i * .08f, .35f, .8f)), false);
                    break;
                case "ELETRO SOM":
                case "SOM & IMAGEM":
                    for (int i = 0; i < 5; i++)
                    {
                        float z = zc - 3.4f + i * 1.7f;
                        Box("Televisor", new Vector3(back - into * .7f, y + 1.35f, z),
                            new Vector3(.7f, .85f, 1.2f), black);
                        Box("Tela acesa", new Vector3(back - into * 1.07f, y + 1.35f, z),
                            new Vector3(.04f, .62f, .92f), Neon("tv" + i, new Color(.18f, .72f, 1f), 1.35f, 1), false);
                    }
                    for (int i = 0; i < 2; i++)
                        Box("Caixa acústica", new Vector3(back - into * 1.2f, y + .85f, zc + 2.8f + i * 1.1f),
                            new Vector3(.7f, 1.6f, .7f), wood);
                    break;
                case "LANCHES ÓRBITA":
                    for (int i = 0; i < 4; i++)
                    {
                        Cylinder("Banco do balcão", root, new Vector3(front + into * 3.5f, y + .55f,
                            zc - 1.5f + i * 1.1f), new Vector3(.42f, .1f, .42f), fabricRed);
                        Pole("Haste do banco", root, new Vector3(front + into * 3.5f, y, zc - 1.5f + i * 1.1f),
                            new Vector3(front + into * 3.5f, y + .52f, zc - 1.5f + i * 1.1f), .045f, chrome);
                    }
                    Box("Cardápio iluminado", new Vector3(back - into * .3f, y + 2.1f, zc),
                        new Vector3(.06f, .75f, 4.4f), Neon("menu", new Color(1f, .86f, .34f), 1.5f), false);
                    break;
                case "LIVRARIA PÁGINA":
                    for (int i = 0; i < 18; i++)
                        Box("Livro", new Vector3(back - into * 1.05f, y + .58f + (i / 9) * .7f,
                            zc - 3.9f + (i % 9) * .95f), new Vector3(.34f, .55f, .16f),
                            Paint("book" + i, Color.HSVToRGB(i * .07f, .62f, .72f)), false);
                    break;
                case "BRINQUEDOS KID":
                    for (int i = 0; i < 5; i++)
                        Box("Caixa de brinquedo", new Vector3(centerX - 2f + i * 1.05f, y + .3f, zc + 2.4f),
                            new Vector3(.8f, .58f, .8f), Paint("toy" + i, Color.HSVToRGB(i * .18f, .78f, .95f)), false);
                    Sphere("Bola gigante", root, new Vector3(centerX - 1.2f, y + .55f, zc - 2f), Vector3.one * 1.1f,
                        Paint("ball", new Color(1f, .36f, .26f)));
                    break;
                case "PERFUMARIA LUZ":
                    for (int i = 0; i < 7; i++)
                        Cylinder("Frasco de perfume", root, new Vector3(front + into * 2.2f, y + 1.24f,
                            zc - 3.2f + i * .55f), new Vector3(.16f, .15f, .16f),
                            Paint("perfume" + i, Color.HSVToRGB(i * .13f, .28f, .92f)));
                    Box("Espelho", new Vector3(back - into * .3f, y + 1.6f, zc), new Vector3(.04f, 2.2f, 7f),
                        chrome, false);
                    break;
                case "TECIDOS 85":
                    for (int i = 0; i < 8; i++)
                    {
                        var fabric = Paint("fabric" + i, Color.HSVToRGB(i * .1f, .55f, .8f));
                        Cylinder("Rolo de tecido", root, new Vector3(back - into * 1.2f, y + 1.55f,
                            zc - 3.2f + i * .95f), new Vector3(.34f, 1.5f, .34f), fabric, false,
                            Quaternion.Euler(90f, 0f, 0f));
                    }
                    break;
                case "CÂMERAS 35":
                    for (int i = 0; i < 6; i++)
                    {
                        Box("Câmera", new Vector3(front + into * 2.2f, y + 1.22f, zc - 2.8f + i * 1.05f),
                            new Vector3(.3f, .22f, .42f), black, false);
                        Cylinder("Lente", root, new Vector3(front + into * 2.2f, y + 1.22f, zc - 2.6f + i * 1.05f),
                            new Vector3(.14f, .12f, .14f), chrome, false, Quaternion.Euler(90f, 0f, 0f));
                    }
                    break;
                case "MÓVEIS CASA":
                    Box("Sofá", new Vector3(centerX + 1f, y + .26f, zc + 2.5f), new Vector3(2.4f, .5f, 1.1f), fabricBlue);
                    Box("Encosto do sofá", new Vector3(centerX + 1f, y + .72f, zc + 3.0f),
                        new Vector3(2.4f, .8f, .22f), fabricBlue);
                    foreach (float x in new[] { -.2f, 2.2f })
                        Box("Braço do sofá", new Vector3(centerX + x, y + .56f, zc + 2.5f),
                            new Vector3(.16f, .62f, 1.1f), fabricBlue);
                    Box("Mesa de centro", new Vector3(centerX + 1f, y + .38f, zc + .9f),
                        new Vector3(1.6f, .1f, .8f), wood);
                    Box("Tapete", new Vector3(centerX + 1f, y + .04f, zc + 1.6f),
                        new Vector3(3.6f, .02f, 2.6f), Paint("rug", new Color(.42f, .14f, .20f)), false);
                    break;
                case "VITRINE VAZIA":
                    Box("Cadeira solitária", new Vector3(centerX, y + .45f, zc), new Vector3(.6f, .1f, .6f), wood);
                    Box("Encosto", new Vector3(centerX, y + .85f, zc + .3f), new Vector3(.6f, .8f, .08f), wood);
                    Mannequin(new Vector3(centerX + 2.2f, y, zc - 1.4f),
                        Paint("empty-fabric", new Color(.55f, .55f, .52f)));
                    var dead = FlickerNeon("empty-bulb", new Color(.82f, .86f, .88f), 2.2f, 4.3f, 1);
                    Box("Lâmpada morta", new Vector3(centerX, ceilingY - .2f, zc), new Vector3(1.6f, .05f, .16f), dead, false);
                    FlickerLight("Luz da vitrine vazia", new Vector3(centerX, ceilingY - .5f, zc),
                        new Color(.74f, .80f, .86f), 1.1f, 8f, 3.4f);
                    break;
            }
        }

        private void Rack(Vector3 position, float width, Color accent)
        {
            foreach (float edge in new[] { -1f, 1f })
                Pole("Arara / haste", root, position + new Vector3(0f, 0f, edge * width),
                    position + new Vector3(0f, 1.45f, edge * width), .03f, chrome);
            Pole("Arara / barra", root, position + new Vector3(0f, 1.42f, -width),
                position + new Vector3(0f, 1.42f, width), .03f, chrome);
            for (int i = 0; i < 7; i++)
            {
                float z = Mathf.Lerp(-width + .18f, width - .18f, i / 6f);
                Box("Peça pendurada", root, position + new Vector3(0f, .82f, z),
                    new Vector3(.34f, .95f, .30f), Paint("hanger" + i, Color.HSVToRGB(i * .12f, .55f, .8f)), false);
                Box("Cabide", root, position + new Vector3(0f, 1.34f, z), new Vector3(.42f, .05f, .03f), chrome, false);
            }
        }

        private void Mannequin(Vector3 position, Material fabric)
        {
            Cylinder("Manequim / base", root, position + Vector3.up * .02f, new Vector3(.7f, .04f, .7f), metal);
            Pole("Manequim / haste", root, position + Vector3.up * .06f, position + Vector3.up * .72f, .035f, chrome);
            Cylinder("Manequim / corpo", root, position + Vector3.up * 1.22f, new Vector3(.42f, .95f, .30f), fabric);
            Sphere("Manequim / cabeça", root, position + Vector3.up * 1.86f, Vector3.one * .28f, white);
        }

        private GameObject Sphere(string name, Transform parent, Vector3 center, Vector3 size, Material material,
            bool solid = false)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = center;
            go.transform.localScale = size;
            go.GetComponent<Renderer>().sharedMaterial = material;
            if (!solid) Discard(go.GetComponent<Collider>());
            return go;
        }

        private void Poster(Vector3 position, float facing, Color accent)
        {
            Box("Pôster", root, position, new Vector3(.08f, 1.6f, 1.1f),
                Paint("poster" + accent, new Color(.16f, .12f, .18f)));
            var frame = Neon("poster-frame", accent, 1.4f);
            Box("Moldura do pôster", root, position + new Vector3(facing * .05f, 0f, 0f),
                new Vector3(.03f, 1.7f, .09f), frame, false);
            Box("Moldura do pôster", root, position + new Vector3(facing * .05f, .82f, 0f),
                new Vector3(.03f, .09f, 1.2f), frame, false);
            Box("Moldura do pôster", root, position + new Vector3(facing * .05f, -.82f, 0f),
                new Vector3(.03f, .09f, 1.2f), frame, false);
            SignCount++;
        }

        // South-facing poster: the cinema facade runs along X, so the frame is
        // thin in Z instead of X.
        private void PosterZ(Vector3 position, float facing, Color accent)
        {
            Box("Pôster", root, position, new Vector3(1.1f, 1.6f, .08f),
                Paint("posterz" + accent, new Color(.16f, .12f, .18f)));
            var frame = Neon("posterz-frame", accent, 1.4f);
            Box("Moldura do pôster", root, position + new Vector3(0f, .82f, facing * .05f),
                new Vector3(1.2f, .09f, .03f), frame, false);
            Box("Moldura do pôster", root, position + new Vector3(0f, -.82f, facing * .05f),
                new Vector3(1.2f, .09f, .03f), frame, false);
            Box("Moldura do pôster", root, position + new Vector3(-.56f, 0f, facing * .05f),
                new Vector3(.09f, 1.7f, .03f), frame, false);
            Box("Moldura do pôster", root, position + new Vector3(.56f, 0f, facing * .05f),
                new Vector3(.09f, 1.7f, .03f), frame, false);
            SignCount++;
        }

        private Material Paint(string key, Color color)
        {
            return Surface("paint/" + key, color, "flat", 0, 1f, .12f);
        }
    }
}
