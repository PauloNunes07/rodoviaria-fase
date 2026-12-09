using UnityEngine;

namespace Ermo
{
    public sealed partial class RodoviariaWorld
    {
        // The terminal never explains itself outright. Four notes are left in
        // the places a night shift actually leaves paper: a restroom, the bus
        // that never left, the service corridor and the loading dock. Each one
        // carries one of the four seal keys and points to the next place, so
        // the player walks the trail instead of being told the answer.
        private void BuildClues()
        {
            // 1 - South restroom, on the wall beside the left doorway. Points
            // to the abandoned bus 23 on the apron.
            AddClue("Lacre 1/4 - Escala da limpeza",
                "Troca de turno, bloco 7.\nO pintor não voltou, e o bilhete dele ficou preso no ônibus 23, parado no ponto.\nA chave deste lacre está presa no bilhete.\nPróximo destino: ônibus 23.",
                "LACRE 1/4\nBUS 23",
                new Vector3(-48.45f, 1.9f, -106.18f), Vector3.forward, .62f, .46f);

            // 2 - Bus 23 windscreen. The route sheet names service gate 7 and
            // the dock, and mentions the sealed volume that travelled with him.
            AddClue("Lacre 2/4 - Bilhete no para-brisa",
                "LINHA 23 - SERVIÇO NOTURNO.\nDesça na doca pelo portão de serviço 7.\nO passageiro desembarcou com um volume lacrado.\nA chave deste lacre está presa no bilhete.\nPróximo destino: portão 7.",
                "LACRE 2/4\nPORTAO 7",
                new Vector3(-41.0f, 2.35f, 36.34f), Vector3.back, .60f, .44f);

            // 3 - Service spine wall, after the gate. The receiving notice
            // sends the player north past the dock and explains the four seals.
            AddClue("Lacre 3/4 - Aviso do corredor",
                "RECEBIMENTO - DOCA NORTE.\nO volume do pintor é um quadro emoldurado.\nGuardar na sala do fundo, depois da doca e dos caixotes.\nSão quatro lacres e quatro bilhetes: cada bilhete tem uma chave.\nA chave deste lacre está presa no bilhete.\nPróximo destino: doca, ao norte.",
                "LACRE 3/4\nDOCA",
                new Vector3(167.13f, MezzanineY + 1.55f, 96f), Vector3.left, .62f, .46f);

            // 4 - Pinned to the screening crates just before the sealed door.
            // The inventory names the last room and the painting's place in
            // front of the closed canteen; the fourth key is on this sheet.
            AddClue("Lacre 4/4 - Inventário da doca",
                "INVENTÁRIO - DOCA.\nVolume 1/1: quadro emoldurado.\nDestino: sala do fundo, na frente da cantina fechada, sob a placa CANTINA.\nA chave deste lacre está presa no bilhete.\nCom os quatro lacres abertos, a porta da sala técnica se abre.",
                "LACRE 4/4\nSALA TECNICA",
                new Vector3(185f, MezzanineY + 1.2f, 136.17f), Vector3.back, .64f, .44f);
        }
    }
}
