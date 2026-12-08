# Ficha de trabalho: Aula 11

## Save Systems: estado entre cenas

Também podes consultar a [versão PDF da ficha](README.pdf).

### Contexto

Vais usar duas cenas previamente construídas. Vida, moedas e posição devem
continuar disponíveis ao mudar da cena A para a cena B e ao voltar à cena A.

O objetivo é praticar este fluxo:

```text
capturar → mudar de cena → restaurar → alterar → regressar
```

Não é necessário criar uma interface visual elaborada.

## Objetivos

- distinguir estado da sessão de dados persistentes;
- capturar dados antes de descarregar uma cena;
- restaurar dados depois de a nova cena estar carregada;
- serializar um modelo simples em JSON;
- testar o mesmo fluxo em ambas as direções.

## Projeto fornecido

O repositório contém:

- as cenas `Aula11_A` e `Aula11_B`;
- um jogador e movimento básico em cada cena;
- duas moedas e um perigo por cena, com vida e moedas visíveis no ecrã;
- uma câmara e a geometria necessária;
- scripts iniciais que compilam e contêm métodos marcados com `TODO`.

Antes de começar:

1. abre a pasta do repositório como projeto no Unity 6000.3.10f1;
2. confirma que não existem erros de compilação;
3. abre `Assets/Scenes/Aula11_A.unity`;
4. entra em Play Mode e testa a navegação.

Usa WASD ou as setas. Cada moeda recolhida acrescenta uma moeda; o objeto
vermelho reduz a vida em 20 pontos. Os valores aparecem no canto superior
esquerdo. As moedas e os perigos voltam a aparecer quando a respetiva cena é
carregada novamente; guardar o estado dos objetos da cena não faz parte deste
exercício.

As cenas e a geometria são o ponto de partida. Os componentes do save system,
as referências, os portais e as cenas na Build Profile serão preparados por
ti durante a aula. Os portais ainda não mudam de cena.

## Parte A: compreender o problema

Depois da introdução teórica, preenche a tabela sem alterar código:

| Momento | Dados a capturar | Dados a restaurar | Referências a evitar |
| --- | --- | --- | --- |
| Entrar na cena A | | | |
| Sair da cena A | | | |
| Entrar na cena B | | | |
| Voltar à cena A | | | |

Responde:

1. Por que motivo não se deve guardar diretamente uma referência ao jogador?
2. Qual é a diferença entre mudar de cena e fechar o jogo?
3. Quando deve o dado ser restaurado em relação ao evento `sceneLoaded`?

## Parte B: implementar o fluxo de referência

Antes de completar os métodos:

1. adiciona `PlayerSaveLink` ao jogador de cada cena;
2. cria um objeto persistente com `GameSession` na cena inicial;
3. cria ou identifica os portais;
4. adiciona `ScenePortal` e configura o nome da cena de destino;
5. configura os Colliders, `Is Trigger` e o `Rigidbody` necessário;
6. adiciona as duas cenas à Build Profile.

Os objetos `PortalToB` e `PortalToA` já existem. Liga `ScenePortal` a cada um,
ativa `Is Trigger` no respetivo Collider e indica `Aula11_B` ou `Aula11_A`
como destino. O `PlayerStats` já está no jogador e guarda a vida e as moedas;
`PlayerSaveLink` dá acesso a esses valores.

O projeto usa um único fluxo:

```text
cena atual → captura → GameSession → carga da cena → restauro
```

O projeto fornece `SaveData`, `SaveFileService`, `PlayerSaveLink`,
`ScenePortal` e `GameSession`. A teoria apresentou várias formas de gravar;
neste projeto usa-se JSON, com dados em memória durante a transição.

Implementa:

1. completa `GameSession.Capture`;
2. completa `GameSession.ApplyToPlayer`;
3. completa `GameSession.OnSceneLoaded`;
4. completa `PlayerSaveLink.CaptureInto`;
5. completa `PlayerSaveLink.Apply`;
6. completa `ScenePortal.Travel`.

Não alteres diretamente o estado de outra cena.

## Parte C: transição bidirecional

Na cena A:

1. altera vida ou moedas;
2. atravessa o portal para a cena B;
3. confirma que os valores são restaurados;
4. altera um dos valores na cena B;
5. regressa à cena A;
6. confirma que os novos valores são restaurados.

## Parte D: persistência JSON

Sem alterar o fluxo das partes anteriores:

1. confirma a versão em `SaveData`;
2. completa `GameSession.SaveToDisk`;
3. completa `GameSession.LoadFromDisk`;
4. cria controlos de guardar e carregar. Se usares botões Unity, cria métodos
   públicos `void` que chamem `SaveToDisk` e `LoadFromDisk` e mostrem o
   resultado, pois os métodos fornecidos devolvem `bool`.

Guarda em:

```csharp
Application.persistentDataPath
```

No JSON não guardes `MonoBehaviour`, `GameObject` ou referências da cena.

## Testes obrigatórios

| Teste | Resultado esperado |
| --- | --- |
| A → B | Vida, moedas e posição chegam à cena B |
| B altera dados → A | Dados alterados em B chegam à cena A |
| B sem alterações → A | Dados permanecem exatamente iguais |
| Reabrir o jogo | Save JSON restaurado |
| Sem ficheiro de save | Valores iniciais seguros |
| JSON inválido | Regista um aviso e mantém valores iniciais seguros |
| Gestor carregado duas vezes | Existe apenas uma instância |
| Cena restaurada duas vezes | Valores não são duplicados ou alterados |

Para testar valores sem alterações, evita atravessar novamente moedas ou
perigos que reapareceram após a carga da cena.

## Níveis

### Nível 1: essencial

- transição bidirecional;
- vida, moedas e posição;
- sem ficheiro JSON.

### Nível 2: consolidação

- JSON em disco;
- ficheiro inexistente;
- versão do formato;
- mensagem de diagnóstico.

### Nível 3: desafio

- dois slots;
- restauração segura;
- migração de versão;
- escrita temporária antes da substituição do save.

## Entrega

Entregar:

- projeto Unity;
- scripts modificados;
- as duas cenas;
- matriz de testes preenchida;
- resposta curta sobre JSON, binário e `PlayerPrefs`;
- explicação sobre por que motivo o save sobreviveu à mudança de cena.
