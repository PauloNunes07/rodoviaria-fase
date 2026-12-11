# Shopping 1985

## O cenário

`Assets/Ermo/Scenes/Shopping.unity` é uma fase independente: abra a cena e aperte **Play**. Ela parte do conceito de um shopping americano de 1985 — corredor central, praça de alimentação, fliperama, escadas rolantes cruzadas e vitrines apagadas — e não depende de cena anterior, cena posterior ou conteúdo salvo.

O shopping ocupa **52 × 92 m**: piso térreo em `y = 0`, galeria superior em `y = 4,7` e cobertura em `y = 8,9`. O eixo principal vai de `z = −46` (cinema) a `z = +46` (praça de alimentação), com 26 m para cada lado do corredor.

Tudo é gerado em tempo de execução: formas, texturas, placas luminosas, luzes e áudio. Não há modelos, imagens ou sons importados. O plano é determinístico (`ShoppingLayout`, seed `shopping-1985`), então a mesma cena é construída sempre com as mesmas 16 lojas, nas mesmas posições.

**Não existe texto em lugar nenhum do cenário.** As placas, letreiros e avisos são caixas e painéis iluminados, sem letras: fachadas com moldura de neon, placas suspensas de dupla face, marquises e o painel da praça de alimentação continuam acesos, mas vazios.

## Como jogar

| Tecla | Ação |
| --- | --- |
| **W A S D** | Andar |
| **Shift esquerdo** | Correr |
| **Espaço** | Pular |
| **Mouse** | Olhar ao redor |
| **Esc** ou **F1** | Abrir opções |
| **H** | Mostrar ou ocultar as dicas |

As escadas rolantes levam ao piso superior sozinhas: entre na faixa e espere. O menu pausa o movimento, ajusta o volume e liga/desliga o enquadramento 4:3 da captura digital.

## O que existe no lugar

- **Átrio central** — escultura luminosa, quiosque de informações, relógio, bancos, jardineiras, palmeiras e telefone público.
- **Cinema** — marquise ao sul, com painel de neon e bilheteria.
- **Duas escadas rolantes cruzadas** — uma sobe do lado leste para a galeria oeste e outra do lado oeste para a galeria leste, ambas no miolo do átrio.
- **Galerias superiores** — passarelas com guarda-corpo, neon contínuo e vitrines de dois pavimentos.
- **16 lojas** — oito no térreo e oito na galeria: discos, moda, doces, sapatos, eletrônicos, livraria, brinquedos, perfumaria, tecidos, móveis. Duas delas estão fora do padrão: **LOJA 13** e **VITRINE VAZIA**, com interior desligado e placa apagada.
- **Fliperama** — carpete gráfico, gabinetes com telas emissivas, pinballs, grades de neon no piso e no teto.
- **Praça de alimentação** — no piso superior ao norte, com os balcões **PIZZA 85**, **SORVETE** e **CAFÉ**, mesas de tampo xadrez, luminárias pendentes e um grande painel iluminado.
- **Corredor de serviço** — porta no fundo oeste, levando a um anexo com lâmpadas oscilantes, caixas e saída de emergência.

## Construção e estilo

`ShoppingWorld` roda com `[DefaultExecutionOrder(-200)]` e monta a geometria antes de qualquer outro script. O trabalho é dividido entre `ShoppingGeometry` e seus parciais:

| Arquivo | Conteúdo |
| --- | --- |
| `ShoppingGeometry.cs` | materiais, texturas procedurais, primitivas, placas, luzes e ordem de montagem |
| `ShoppingGeometry.Shell.cs` | lajes, paredes, forros, cobertura, guarda-corpos, colunas e escadas |
| `ShoppingGeometry.Stores.cs` | as 16 fachadas, toldos, interiores, manequins e vitrines |
| `ShoppingGeometry.Atrium.cs` | escultura, quiosque, relógio, cinema, bancos, jardineiras |
| `ShoppingGeometry.Amenities.cs` | fliperama, praça de alimentação, corredor de serviço, anexo e luminárias |

Dois shaders próprios ficam em `Assets/Ermo/Resources/Ermo/`:

- **`MallSurface`** — superfície iluminada com luz adicional da URP, emissão, modos de UV e reflexo de neon falso.
- **`MallNeon`** — tubo e painel HDR sem iluminação, com padrões animados.

O âmbar e o magenta dominam o térreo; azul e rosa marcam o piso superior. As vitrines fechadas ficam escuras de propósito, e o contraste com o neon é o que dá o ar de shopping fora de hora.

## Áudio

`ShoppingAudio` sintetiza tudo na inicialização: música ambiente abafada (`Muzak`), ruído de ar-condicionado, zumbido 3D junto às escadas rolantes, bipes do fliperama, murmúrio da praça e passos com variação de altura. O volume do menu controla a mixagem inteira, e os passos param quando o jogo pausa ou o jogador está no ar.

## Câmera e interface

A cena reutiliza a captura digital do projeto: `FirstPersonWalker` para o corpo, `PixelDisplay` + `CyberShotProfile` para o enquadramento 480 linhas com vinheta leve, grão discreto e bloom. Um `Volume` de bloom próprio (`Assets/Ermo/Settings/ShoppingBloom.asset`, camada 31, prioridade 200) deixa o neon brilhar sem estourar o resto da imagem. A abertura tem fade de 2,4 s e as dicas aparecem nos primeiros 16 s.

## Testes

**Ermo → Validate Shopping Layout** confere o plano determinístico, as 16 lojas, as duas escadas, as posições de spawn/átrio/praça, os dois shaders e a lista de cenas do build.

**Ermo → Build Shopping Scene** regrava `Shopping.unity`, o perfil de bloom e `EditorBuildSettings.asset` com o Shopping em primeiro lugar.

Em uma cópia isolada do projeto (o editor aberto segura o projeto original):

```
Unity -batchmode -projectPath <copia> -executeMethod Ermo.Editor.ShoppingValidation.RunBatch -logFile <log>
```

O teste em Play Mode verifica spawn livre, subida real pelas escadas rolantes, piso da galeria, câmera de captura, música abafada, ambiência, volume de bloom e ausência de qualquer texto no cenário. Sem `-nographics`, também grava capturas de inspeção em `Logs/ErmoShopping*.png` — entrada, átrio, fliperama, praça de alimentação e corredor de serviço. As capturas usam `RenderPipeline.SubmitRenderRequest`, que é o caminho suportado pela URP; `Camera.Render()` devolve quadros fora de sincronia com a cena. Elas mostram o render cru, sem a exposição automática da câmera digital, e por isso aparecem mais escuras do que o jogo.
