# Herbert the Habbit

> Jogo de plataforma 2.5D feito em **2014** como trabalho final de ano do ensino médio na **ETEC Costa Manso** (São Paulo/SP), por **Victor Andeloci** e **Victor Bonadio**.

No projeto e na logo o jogo também aparece como **"Herbert, the rabbit"**. A ideia é simples: controlar Herbert, um coelho faminto, por uma floresta cheia de plataformas, coletar cenouras, lidar com plantas carnívoras (e abóboras!) e chegar ao fim da fase sem cair nos espinhos.

O projeto foi feito no **Unity 4.5.4f1**, com modelos criados no **Blender 2.71**, e está preservado aqui exatamente como foi encontrado — sem atualização de engine. Este README é uma documentação histórica e técnica do que existe no repositório.

---

## Índice

- [Galeria](#galeria)
- [Sobre o jogo](#sobre-o-jogo)
- [História](#história)
- [Como jogar](#como-jogar)
- [Fluxo de telas](#fluxo-de-telas)
- [Cenas](#cenas)
- [A fase (`GamePlay1`) por dentro](#a-fase-gameplay1-por-dentro)
- [Mecânicas e sistemas](#mecânicas-e-sistemas)
- [Scripts](#scripts)
- [Assets e arquivos](#assets-e-arquivos)
- [Bugs, excentricidades e curiosidades](#bugs-excentricidades-e-curiosidades)
- [Preservação e compatibilidade](#preservação-e-compatibilidade)
- [Créditos](#créditos)

---

## Galeria

Renders de Herbert feitos a partir do modelo 3D do personagem (`img/`, 960×540):

<table>
  <tr>
    <td align="center" width="50%">
      <img src="img/herbert.png" alt="Herbert — render 1" width="420"><br>
      <sub><b>1.</b> Pose de saudação, vista frontal</sub>
    </td>
    <td align="center" width="50%">
      <img src="img/herbert2.png" alt="Herbert — render 2" width="420"><br>
      <sub><b>2.</b> Perfil, olhando para o lado</sub>
    </td>
  </tr>
  <tr>
    <td align="center" width="50%">
      <img src="img/herbert3.png" alt="Herbert — render 3" width="420"><br>
      <sub><b>3.</b> Pose inclinada com os braços erguidos</sub>
    </td>
    <td align="center" width="50%">
      <img src="img/herbert4.png" alt="Herbert — render 4" width="420"><br>
      <sub><b>4.</b> Pose parada, em três quartos</sub>
    </td>
  </tr>
</table>

<details>
<summary><b>Mais imagens do projeto (artes originais em <code>Assets/Textures/</code>)</b></summary>
<br>

<table>
  <tr>
    <td align="center" width="50%">
      <img src="Assets/Textures/logo.png" alt="Logo Herbert, the rabbit" width="420"><br>
      <sub>Logo do jogo — <code>logo.png</code></sub>
    </td>
    <td align="center" width="50%">
      <img src="Assets/Textures/Para%20menus.png" alt="Fundo dos menus" width="420"><br>
      <sub>Fundo do menu principal — <code>Para menus.png</code></sub>
    </td>
  </tr>
  <tr>
    <td align="center" width="50%">
      <img src="Assets/Textures/Historia%20surgindo%2009.jpg" alt="Tela de história" width="420"><br>
      <sub>Tela de história — <code>Historia surgindo 09.jpg</code></sub>
    </td>
    <td align="center" width="50%">
      <img src="Assets/Textures/regras.png" alt="Tela de regras" width="420"><br>
      <sub>Tela de regras — <code>regras.png</code></sub>
    </td>
  </tr>
  <tr>
    <td align="center" width="50%">
      <img src="Assets/Textures/Final-Venceu.png" alt="Tela de vitória" width="420"><br>
      <sub>Tela de vitória — <code>Final-Venceu.png</code></sub>
    </td>
    <td align="center" width="50%">
      <img src="Assets/Textures/Final_Perdeu.png" alt="Tela de derrota" width="420"><br>
      <sub>Tela de derrota — <code>Final_Perdeu.png</code></sub>
    </td>
  </tr>
</table>

</details>

---

## Sobre o jogo

| | |
|---|---|
| **Nome** | Herbert the Habbit (na logo: *Herbert, the rabbit*) |
| **Ano** | 2014 (arquivos de outubro e novembro de 2014) |
| **Contexto** | Trabalho final de ano do ensino médio — ETEC Costa Manso, São Paulo/SP |
| **Autores** | Victor Andeloci e Victor Bonadio |
| **Engine** | Unity 4.5.4f1 |
| **Modelagem** | Blender 2.71 (todos os `.fbx` do projeto foram exportados do Blender 2.71) |
| **Gênero** | Plataforma 2.5D — movimentação lateral em X com cenário e personagens 3D e câmera ortográfica |
| **Objetivo** | Atravessar a fase coletando cenouras (a vitória dispara com **100 cenouras**), evitando os espinhos no chão e lidando com plantas carnívoras, abóboras e dois bosses |
| **Telas** | 7 cenas: Intro, menu, regras, história, fase, Game Over e vitória |

### Identidade visual

- Herbert é um coelho marrom-claro com barriga rosa, orelhas rosas e olhos quadrados brancos com pupilas pretas — tudo em modelagem low-poly simples, colorida por materiais (`Brow`, `Pink`, `White`, `Black`) em vez de textura.
- O cenário mistura modelos 3D (plataformas, cenouras, plantas, abóboras, árvores) com planos de fundo que usam ilustrações 2D pintadas (floresta, céu, árvores).
- As telas de menu, história, regras e fim usam ilustrações em 1920×1080 com textos em fonte decorativa e botões em forma de cenoura.

### Ficha técnica resumida

- **13 scripts** em C# (`Assets/Scripts/`)
- **7 cenas** (`Assets/Scenes/`)
- **14 prefabs** (`Assets/Prefabs/`)
- **9 modelos FBX** (`Assets/FBX/`), sendo 2 versões antigas não usadas
- **5 Animator Controllers** + 1 AnimationClip (`carrot.anim`) em `Assets/Animations/`
- **10 arquivos de áudio** (3 WAV + 7 MP3) em `Assets/Audio/`
- **31 texturas** em `Assets/Textures/`
- **47 materiais** em `Assets/Materials/` + 5 em `Assets/FBX/Materials/`
- **98 frames JPG** (1920×1080) da abertura em `Assets/Videos/Logo (11-25-2014 6-00-02 PM)/`
- Pacote de vegetação/rochas em `Assets/Terrain Assets/` (122 arquivos, 44 MB), majoritariamente não usado diretamente na cena
- Cerca de **1.221 GameObjects** na fase `GamePlay1`, incluindo **1.064 instâncias de prefab** (sendo **772 bananeiras** de cenário)

---

## História

A história aparece na cena `History` (texto integral da imagem `Historia surgindo 09.jpg`):

> Herbert acorda em sua toca e ao sair, para fazer coisas que coelhos costumam fazer, comer e dormir. Ao sair, se depara com um mundo diferente, que nunca tinha visto. Vê plantas e frutas, que ele costuma comer, com vida como, por exemplo, abóboras e folhas. Herbert tenta uma aproximação amistosa, porém é atacado e não entende o porquê. O que aconteceu com esse mundo? Onde Herbert está? Talvez os novos seres vivos estivessem apenas se vingando de seu principal inimigo, um coelho faminto.

**Telas de fim:**

- **Vitória (`Final-Venceu.png`):**

  > **Você Venceu!!**
  > Parabéns, você escapou do sonho maluco de Herbert e descobriu que ele precisa de alguns remédios para não sonhar com isso novamente.

- **Derrota (`Final_Perdeu.png`):**

  > **Você Perdeu!!**
  > É... Parece que Herbert continuará nesse mundo e ele demorará para saciar sua fome. Talvez Herbert deva escolher outros alimentos para comer.

---

## Como jogar

### Controles que o código realmente lê

| Ação | Tecla / entrada | Onde está no código |
|---|---|---|
| Andar para os lados | **← / →** ou **A / D** (eixo `Horizontal`) | `PlayerBehaviour.Update` → `Input.GetAxis("Horizontal")` |
| Pular | **Espaço** (eixo `Jump`) — só quando está no chão | `PlayerBehaviour.Update` → `Input.GetButton("Jump")` |
| Ataque 1 (`ATACK1`) | **Z** — com recarga de **2,83 s** (`attackRate` na cena) | `PlayerBehaviour.Update` → `Input.GetKeyDown(KeyCode.Z)` |
| Ataque 2 (`ATACK2`) | **X** — sem recarga; toca `_atack.wav` | `PlayerBehaviour.Update` → `Input.GetKeyDown(KeyCode.X)` |
| Menus | **Clique do mouse** sobre botões (tag `button`) | `InputController.Update` (raycast) |

> **Atenção — divergência com a tela de regras:** a arte `regras.png` diz para usar **"A"** (ataque fraco e rápido) e **"S"** (forte e devagar), mas o código usa **Z** e **X**. Como `A` e `D` também movem o personagem pelo InputManager padrão, apertar `A` na fase faz Herbert andar para a esquerda em vez de atacar.

### Regras exibidas no jogo (`regras.png`)

> Para movimentar seu personagem, utilize as setas do teclado (frente e trás).
> Para pular, utilize a barra de espaço.
> Para atacar utilize a tecla "A" para ataque fraco e rápido e "S" para forte e devagar.

### Condições de vitória e derrota

- **Vitória:** `totalCarrots >= 100` → `Application.LoadLevel("GameWin")`.
- **Derrota:** encostar no cubo gigante com tag `spine` (a faixa de espinhos no chão) → `Application.LoadLevel("GameOver")`.
- Não há sistema de vidas funcionando: o campo `lifes = 3` existe no `PlayerBehaviour`, mas nunca é alterado nem lido. Encostar em inimigos não causa dano nem Game Over.

---

## Fluxo de telas

Ordem de build registrada em `ProjectSettings/EditorBuildSettings.asset`:

```text
0. Intro
1. StartGame
2. Rules
3. History
4. GamePlay1
5. GameOver
6. GameWin
```

```text
Intro ───────────────► StartGame (menu principal)
(98 frames, sem áudio)     │
                           ├─ Iniciar ─► History ─ Iniciar ─► GamePlay1
                           │                                   ├─ 100 cenouras ─► GameWin ─ Menu ─► StartGame
                           │                                   └─ espinhos (spine) ─► GameOver ─ Menu ─► StartGame
                           ├─ Regras ──► Rules ─ Menu ─► StartGame
                           └─ Sair ────► MenuController.Exit()  (bug: recursão infinita)
```

O botão **Menu** de `GameOver`/`GameWin` volta para `StartGame` (não passa pela `Intro`, que só toca na abertura inicial).

---

## Cenas

| # | Cena | Papel | Visual / áudio | Objetos e scripts |
|---|---|---|---|---|
| 0 | `Intro.unity` | Abertura "PRESS APRESENTA" | 98 JPGs 1920×1080 exibidos em sequência; sem áudio | `Plane` + `VideoController`; `Main Camera` ortográfica (size 5) |
| 1 | `StartGame.unity` | Menu principal | Planos com `Para menus.png` e `logo.png`; câmera com `Tela_Inicial_e_Creditos_Finais.mp3` (21,5 s, sem loop) | `MenuController`, `InputController`; botões **Iniciar** (`StartButton`), **Regras** (`Rules`) e **Sair** (`Cube`), cada um com `ButtonBehaviour` + `ButtonMessageBehaviour`; objeto `GameStart` com componente de script ausente |
| 2 | `Rules.unity` | Tela de regras | Plano com `regras.png`; sem áudio | `MenuButton` (→ `Menu`), `MenuController`, `InputController` |
| 3 | `History.unity` | Tela de história | Plano com `Historia surgindo 09.jpg`; câmera com `Tela_Historia_Inicial.mp3` (10 s) | `MenuButton` (→ `StartPlay`), `MenuController`, `InputController` |
| 4 | `GamePlay1.unity` | Fase principal | Cenário 3D + planos de fundo; `JOGO.mp3` em loop na `Main Camera`; `_atack.wav` no Player | 1.221 GameObjects, 1.064 prefabs instanciados; Player, 10 inimigos, 6 triggers, 2 bosses, 138 cenouras, 116 plataformas, 772 bananeiras; 6 scripts em uso |
| 5 | `GameOver.unity` | Tela de derrota | Plano com `Final_Perdeu.png`; câmera com `Final_Triste.mp3` (11 s) | `MenuButton` (→ `Menu`), `MenuController`, `InputController` |
| 6 | `GameWin.unity` | Tela de vitória | Plano com `Final-Venceu.png`; câmera com `Final_Feliz.mp3` (6,1 s) | `MenuButton` (→ `Menu`), `MenuController`, `InputController` |

Detalhes das cenas de menu:

- Todas usam câmera ortográfica (`orthographic size = 5`) e botões feitos com cubos 3D + `BoxCollider` + tag `button`, com textura de cenoura e suporte a três materiais (normal, hover e pressionado — em vários botões o material de pressionado é igual ao normal).
- `InputController` faz `Physics.Raycast` a partir do mouse todo frame; ao passar sobre tag `button`, envia `onMouseOver` via `SendMessage`; ao clicar, envia `onClick`.
- `ButtonBehaviour` troca o material do botão para `overButton` no hover e `pressButton` no clique, voltando ao `normalButton` depois de 0,3 s.
- `ButtonMessageBehaviour` chama um método do `MenuController` (`History`, `Rules`, `Exit`, `Menu`, `StartPlay`) via `SendMessage`.

---

## A fase (`GamePlay1`) por dentro

A cena é um corredor lateral extenso: o jogador começa em `x ≈ -51` e o conteúdo se estende até `x ≈ 349`. O chão da fase é uma faixa de espinhos que vai de `x ≈ -35` a `x ≈ 413`, então é preciso avançar pelas plataformas.

### Inventário da cena

| Elemento | Quantidade | Detalhes |
|---|---|---|
| Bananeiras (`BananaPlant.prefab`) | **772** | Cenário de fundo em `z ≈ -10,8`; `BananaPlant.fbx` + material `bananaplanttexture` (Terrain Assets), escala 20 |
| Plataformas | **116** | 114 instâncias de `platformFBX.fbx` (escala 50) + 2 de `platformFBX.prefab` (espelhadas em X, escalas 26 e 52, no início); `Material.mat` com `platformTexture.png`; `BoxCollider` |
| Cenouras | **138** | 68 instâncias de `carrot 1.prefab` + 70 instâncias de um prefab ausente (guid `6fb6fe58…`) que continuam completas na cena; 137 com tag `carrot` e 1 com tag `carrot2`; `carrot 1.fbx`, `carrotMaterial` (`skinCarrot.png`), `Animator` `carrot 1.controller`, `SphereCollider` trigger, escala 8 |
| Plantas carnívoras (`Enemy1 1.prefab`) | **10** | Tag `enemy`; 3 vidas (`EnemyBehaviour`); `plant.fbx`, `EnemyAnimation.controller` (estado `Ever`), `Rigidbody` (massa 71,1), `BoxCollider`; espalhadas entre `x ≈ -36` e `x ≈ 297` |
| Triggers de abóbora (`Trigger.prefab`) | **6** | Tag `trigger`; `SphereCollider` trigger raio 0,5; `TriggerController` instancia `pump.prefab` na posição do trigger; entre `x ≈ 152` e `x ≈ 215` |
| Abóboras (`pump.prefab`) | geradas em runtime | Tag `enemy`; 3 vidas; `pump.fbx` + material `No Name` (`abóbora.jpg`); sem script de movimento — ficam paradas |
| Bosses | **2** | GameObjects `boss` em `x ≈ 232` e `x ≈ 335`; `BossController` com 50 vidas; filho `bossMesh` (`boss.fbx`, escala 200, `bossAnimation.controller` estado `Ever`, material `bossMaterial` com `skinCarrot.png`); `BoxCollider` ~9,9 × 21,3 × 9,1 |
| Espinhos (`Cube`, tag `spine`) | 1 | Faixa gigante no chão: centro `(189,2; -4,7; -7,9)`, escala `(448,4; 1; 2,75)`, material `espinho` (`Espinho.png`); também tem o script `GameOver.cs` anexado (com callback inválido) |
| Colisores invisíveis | 2 cubos | Parede esquerda em `x ≈ -53,5` (escala 1 × 26,5 × 7,9) e piso/colisor gigante em `y ≈ -5,5` com 761 de largura (renderizadores desabilitados) |
| Cenário extra | 13 `grass`, 4 `Plane`, 1 `Mimosa`, 1 `rock2` | Planos de fundo com `wallpaper_5` (2×, textura `wallpaper_2.png`), `wallpaper_4` e `cen_3`; `Mimosa.fbx`; `rock2.fbx` sob `FrontierLimit`; 1 luz `Area Light` |
| Jogador (`Player`) | 1 | Tag `Player`; `CharacterController`; `PlayerBehaviour`, `AnimationController`, `AudioSource` (`_atack.wav`); filhos `herbert 1` (`herbert 1.fbx`, escala 50, `playerAnimation.controller`) e `Main Camera`; posição inicial `(-51,2; -2,6; -8,0)`, escala 0,65 |
| Câmera principal | 1 | Ortográfica, size 4,64, depth -1, filha do `Player` — acompanha o jogador; `AudioSource` com `JOGO.mp3` em loop; `AudioListener` |
| HUD | 1 | Container `HUD` com câmera ortográfica própria (size 15,82, depth 1, clear depth); `New Text` (`TextMesh` com "00", tamanho 23, preto) exibe o contador de cenouras; `Heart1` usa o material `B_Regras - Cópia` (textura de cenoura sem texto) |

### Organização da cena

- **Containers vazios:** `Platforms`, `Carrots`, `Plants`, `FrontierLimit`, `HUD` e `GameObject` servem para agrupar os objetos; `Carrots`, `Plants` e `Platforms` têm posições próprias e deslocam os filhos.
- **Prefabs "soltos":** os 10 inimigos, 6 triggers, 4 planos, os 2 bosses e o modelo do jogador estão fora dos containers; 6 dos inimigos foram parenteados dentro de `Carrots` por engano na montagem da cena (mas continuam funcionando).
- **Hierarquia do jogador:** `Player` → `Main Camera` + `herbert 1` (modelo/Animator). Como a câmera é filha do Player, ela acompanha Herbert automaticamente.
- **Áudio:** `Main Camera` toca `JOGO.mp3` em loop (`playOnAwake = true`); o `Player` tem um `AudioSource` separado para `_atack.wav`, disparado apenas no ataque com X. Há **dois `AudioListener`s** na cena (`Main Camera` e a câmera do HUD).

---

## Mecânicas e sistemas

### Movimento e pulo (`PlayerBehaviour`)

- Usa `CharacterController` com `speed = 6`, `jumpSpeed = 11,5` na cena (padrão do script: 8) e `gravity = 20`.
- O eixo horizontal é lido com `Input.GetAxis("Horizontal")`, cuja configuração padrão do projeto aceita setas ←/→ e A/D.
- O pulo usa `Input.GetButton("Jump")` (espaço) enquanto `controller.isGrounded`; como é `GetButton` e não `GetButtonDown`, segurar espaço faz Herbert pular de novo a cada vez que encosta no chão.
- O personagem vira espelhando `mesh.localScale.x` (positivo para direita, negativo para esquerda).
- `currentCarrots.text = totalCarrots.ToString()` é atualizado todo frame no `TextMesh` do HUD.

### Ataques e projéteis (`PlayerBehaviour` + `AttackBehaviour` + `DestroyAfterTimeBehaviour`)

O prefab `Attack.prefab` é uma **esfera invisível** (o `MeshRenderer` está desabilitado), com `SphereCollider` trigger (raio 0,5), `Rigidbody` cinemático sem gravidade, tag `attack`, script `AttackBehaviour` (`speed = 1`, `right = true`) e `DestroyAfterTimeBehaviour` (`timeToDestroy = 2 s`). Ou seja, o projétil viaja só 2 unidades horizontais antes de se autodestruir.

- **Z (ATACK1):** só dispara quando `currentRateToAttack >= attackRate` (`attackRate = 2,83 s` na cena; o valor inicial serializado é 24,53, então já começa pronto). Zera o contador e toca a animação `ATACK1`.
- **X (ATACK2):** não verifica o cooldown; zera `currentRateToAttack`, toca a animação `ATACK2` e o som `_atack.wav`.
- **Bug da duplicação:** os dois ramos chamam `Instantiate` **duas vezes**:
  - o primeiro `Instantiate(attack, ...)` é descartado e não recebe a direção — o `right` padrão do prefab é `true`, então esse primeiro projétil **sempre vai para a direita**, mesmo que Herbert esteja virado para a esquerda;
  - o segundo é guardado em `projectil` e tem `right = directionPlayerRight` ajustado.
  - Resultado: cada ataque gera **dois projéteis**, um deles sempre para a direita. O X também reinicia o cooldown do Z.
- O `AttackBehaviour` move o projétil com `transform.Translate(Vector3.right/left * speed * Time.deltaTime)`.

### Cenouras e vitória

- Cenoura tem tag `carrot` e `SphereCollider` trigger. Em `PlayerBehaviour.OnTriggerEnter`, ao colidir com tag `carrot`: `totalCarrots++` e `Destroy(hit.gameObject)`.
- A vitória acontece em `Update` quando `totalCarrots >= 100` → carrega `GameWin`.
- Existem **138 cenouras** na cena; uma delas tem tag `carrot2` e **não é coletável** (o `OnTriggerEnter` só testa `carrot`), então o máximo coletável é 137.
- O método `GameWin(ControllerColliderHit hit)` do `PlayerBehaviour` testa tag `carrot2`, mas **não é um callback do Unity** (falta o prefixo `On`), então nunca é chamado. A ideia original provavelmente era ter uma "cenoura final" que levava à vitória.

### Inimigos, abóboras e bosses

- **`EnemyBehaviour`**: `totalLifes = 3`; em `OnTriggerEnter`, se `hit.transform.tag == "attack"`, decrementa e chama `Destroy(gameObject)` ao chegar a zero. É o script das plantas carnívoras (`Enemy1 1.prefab`) e das abóboras (`pump.prefab`).
- **`BossController`**: mesma lógica, com `totalLifes = 50`. Há dois bosses na fase; destruí-los não carrega `GameWin` nem dá recompensa — são obstáculos opcionais no caminho.
- **`TriggerController`**: script nos 6 triggers (tag `trigger`); quando algo com tag `Player` entra no `SphereCollider` trigger, executa `Instantiate(pump, transform.position, transform.rotation)`. Não há trava de "uma vez só": se o jogador sair e voltar ao trigger, outra abóbora é criada.
- As abóboras geradas não têm IA nem movimento; só ficam paradas com 3 vidas.
- Os inimigos não causam dano por contato: `PlayerBehaviour.OnControllerColliderHit` só testa `spine`.

### Animações

- **Jogador (`playerAnimation.controller`):** parâmetros booleanos `inIdle`, `inRun`, `inJump`, `inDamage`, `inAtack1`, `inAtack2`; estados `Idle`, `Run` (speed 6), `Jump` (speed 8), `Atack1` (speed 4), `Atack2` (speed 5) e `Damage` (speed 1). Clipes em `herbert 1.fbx`: `Armature|Atack1` (102 frames), `Atack2` (103), `Damage` (102), `Idle.001` (101), `Jump` (103, sem loop), `Run.001` (98).
- **`AnimationController.cs`:** define o enum `AnimationStates` (`IDLE`, `RUN`, `JUMP`, `ATACK1`, `ATACK2`, `DAMAGE`) e, a cada chamada, zera todos os booleans antes de ligar o estado pedido. O `PlayerBehaviour` chama `IDLE` todo frame e sobrescreve com `RUN`/`JUMP`; `DAMAGE` nunca é usado.
- **Planta carnívora (`EnemyAnimation.controller`):** sem parâmetros; estado `Ever` tocando o primeiro clipe de `plant.fbx` (`Armature|Atack`, 77 frames, loop). Clipes disponíveis no FBX: `Atack`, `Atack2`, `Idle.001`.
- **Boss (`bossAnimation.controller`):** estado `Ever` tocando `Armature|attackBoss` (62 frames, loop).
- **Cenoura (`carrot 1.controller`):** estado `carrot` tocando o clip `Assets/Animations/carrot.anim`. Existe também `carrot.controller` antigo, não usado.

### Menu e interface

- Não usa uGUI/Canvas: a interface é feita com objetos 3D (cubos e planos), câmera ortográfica e raycast de física.
- `InputController` mantém `inClick` quando o botão do mouse é pressionado; se o clique não acertar nenhum objeto com tag `button`, o próximo botão que o mouse tocar será acionado (clique "preso").
- Os métodos `onClick` e `onMouseOver` começam com minúscula de propósito, porque são chamados por `SendMessage`, não pelos eventos do Unity.
- `MenuController` concentra as trocas de cena:
  - `StartPlay()` → `GamePlay1`
  - `Rules()` → `Rules`
  - `History()` → `History`
  - `Menu()` → `StartGame`
  - `Exit()` → `this.Exit()` (recursão infinita — ver bugs)

### Abertura (`VideoController`)

- `Intro.unity` tem um plano com `VideoController`, cujo array `texture` contém 98 texturas (`Logo 001.jpg` a `Logo 098.jpg`, 1920×1080) com a animação "PRESS APRESENTA".
- A cada `Update`, `contador++`, aplica `texture[contador]` como textura principal do material e, quando `contador >= 97`, carrega `StartGame`.
- Como incrementa antes de usar, o primeiro frame (`Logo 001`) nunca aparece; começa em `Logo 002`. A velocidade depende do FPS (um frame por frame renderizado), não do tempo. A cena não tem áudio.

---

## Scripts

Todos ficam em `Assets/Scripts/`:

| Script | Função | Onde é usado |
|---|---|---|
| `PlayerBehaviour.cs` | Movimento, pulo, gravidade, virada do modelo, ataques Z/X, coleta de cenouras, HUD, vitória e Game Over | `Player` na fase |
| `AnimationController.cs` | Enum `AnimationStates` e troca de booleans no `Animator` | `Player` |
| `AttackBehaviour.cs` | Move o projétil horizontalmente (`speed`, `right`) | `Attack.prefab` |
| `DestroyAfterTimeBehaviour.cs` | Autodestrói o objeto após `timeToDestroy` | `Attack.prefab` (2 s) |
| `EnemyBehaviour.cs` | 3 vidas; toma dano de tag `attack`; destrói ao zerar | `Enemy1 1.prefab` e `pump.prefab` |
| `BossController.cs` | 50 vidas; toma dano de tag `attack`; destrói ao zerar | 2 objetos `boss` |
| `TriggerController.cs` | Instancia `pump` quando o Player entra no trigger | `Trigger.prefab` (6×) |
| `GameOver.cs` | Legado/quebrado: `OnControllerColliderHit2` nunca é chamado pelo Unity | Cubo de espinhos (`spine`) |
| `MenuController.cs` | Carrega cenas (`GamePlay1`, `Rules`, `History`, `StartGame`) | Todas as cenas de menu e fim |
| `ButtonBehaviour.cs` | Troca materiais normal/press/hover do botão por 0,3 s | Botões dos menus |
| `ButtonMessageBehaviour.cs` | `SendMessage(nameMessageMeth, ...)` no `MenuController` | Botões dos menus |
| `InputController.cs` | Raycast do mouse; envia `onMouseOver`/`onClick` para tag `button` | Cenas de menu e fase |
| `VideoController.cs` | Reproduz a abertura trocando texturas do plano | `Intro` |

---

## Assets e arquivos

### Modelos 3D (`Assets/FBX/`)

Todos os FBX são binários exportados do **Blender 2.71**:

| Arquivo | Uso | Animações embutidas |
|---|---|---|
| `herbert 1.fbx` | Personagem jogador | `Atack1`, `Atack2`, `Damage`, `Idle.001`, `Jump`, `Run.001` |
| `plant.fbx` | Planta carnívora | `Atack`, `Atack2`, `Idle.001` |
| `boss.fbx` | Boss | `attackBoss` |
| `carrot 1.fbx` | Cenoura usada na fase | — |
| `pump.fbx` | Abóbora gerada pelos triggers | — |
| `platformFBX.fbx` | Plataformas | — |
| `rock2.fbx` | Rocha no `FrontierLimit` | — |
| `carrot.fbx` | Versão antiga da cenoura, não usada | — |
| `rock.fbx` | Versão antiga de rocha, não usada | — |

`Assets/FBX/Materials/` tem 5 materiais: `Green1` (usado na planta), `No Name` (abóbora), `Purple` e `Red` (planta), `Green2` (não usado).

### Animações (`Assets/Animations/`)

- `playerAnimation.controller` — máquina de estados do jogador (6 estados, 6 parâmetros booleanos).
- `EnemyAnimation.controller` — estado único `Ever` para `plant.fbx`.
- `bossAnimation.controller` — estado único `Ever` para `boss.fbx`.
- `carrot 1.controller` — estado `carrot` para `carrot.anim`.
- `carrot.controller` — cópia antiga não usada.
- `carrot.anim` — clip de rotação da cenoura (AnimationClip clássico).

### Áudio (`Assets/Audio/`)

| Arquivo | Duração | Onde toca |
|---|---|---|
| `_atack.wav` | 0,24 s (WAV 44,1 kHz, mono, 16-bit) | Ataque X do jogador (`AudioSource` no `Player`) |
| `_Jump2.wav` | 0,32 s | **Não usado** |
| `_Jump3.wav` | 0,32 s | **Não usado** |
| `JOGO.mp3` | 47,8 s | Música da fase (`Main Camera`, em loop) |
| `Tela_Inicial_e_Creditos_Finais.mp3` | 21,5 s | Menu principal (`StartGame`) |
| `Tela_Historia_Inicial.mp3` | 10,0 s | Tela de história (`History`) |
| `Final_Triste.mp3` | 11,0 s | Game Over |
| `Final_Feliz.mp3` | 6,1 s | Vitória |
| `BOSS.mp3` | 82,1 s | **Não usado** |
| `Tela_Boss.mp3` | 222,4 s | **Não usado** |

> Curiosidade: todos os MP3 carregam metadados ID3 de "Pickin' On — Stairway to Heaven" (álbum *Pickin' on Zeppelin: A Tribute*), provavelmente herdados do arquivo-fonte de onde os trechos foram cortados. Os arquivos `BOSS.mp3` e `Tela_Boss.mp3` sugerem uma tela/fase de boss que não chegou a existir nas cenas.

### Texturas (`Assets/Textures/`)

- **Botões (cenouras com texto):** `B_Iniciar.png`, `B_IniciarOver.png`, `B_Regras.png`, `B_RegrasOver.png`, `B_Sair.png`, `B_SairOver.png`, `B_Menu.png`, `B_MenuOver.png`, `B_Regras - Cópia.png` (cenoura sem texto, usada no `Heart1` do HUD).
- **Telas e fundos:** `logo.png`, `Para menus.png`, `regras.png`, `Historia surgindo 09.jpg`, `Final-Venceu.png`, `Final_Perdeu.png`, `cen_3.png`, `wallpaper_2.png`, `wallpaper_4.png`.
- **Personagens e objetos:** `skinCarrot.png` (cenoura e boss), `skinPlant.png` (plantas), `skinHerbert.png` (não usada — Herbert é colorido por materiais), `platformTexture.png`, `Espinho.png`, `Grama_Botao_Espinho.png`, `abóbora.jpg`, `formas e texturas pedra Alkhornet svalbard 03092012.jpg` (rocha).
- **Não usadas diretamente:** `Check4.3.png` (coração vermelho), `regras 1.png` (cópia de `regras.png`), `cen_2.png`, `wallpaper_1.png`, `wallpaper_3.png`, `skinHerbert.png`.

### Prefabs (`Assets/Prefabs/`)

`Attack`, `BananaPlant`, `carrot 1`, `Enemy1 1`, `grass`, `Mimosa`, `Plane`, `platformFBX`, `pump`, `Trigger` (usados) e `Audio`, `Palm`, `Palm (group)`, `Sycamore` (não usados nas cenas).

- `Audio.prefab`: `AudioSource` com `JOGO.mp3`, não instanciado.
- `Palm`, `Palm (group)` e `Sycamore`: árvores do pacote Terrain Assets, não usadas.
- `Attack.prefab`: esfera invisível com `SphereCollider` trigger, `Rigidbody` cinemático, `AttackBehaviour` e `DestroyAfterTimeBehaviour`.

### Vídeo de abertura (`Assets/Videos/`)

`Logo (11-25-2014 6-00-02 PM)/` contém **98 frames JPG** (`Logo 001.jpg` … `Logo 098.jpg`), todos 1920×1080, mostrando a animação "PRESS APRESENTA" surgindo do preto. O nome da pasta indica exportação feita em 25/11/2014 às 18:00.

### Terrain Assets e terreno

- `Assets/Terrain Assets/` (44 MB, 122 arquivos): pacote de vegetação e rochas com 26 FBX, 39 materiais, 22 JPG, 34 PSD e 1 prefab. Na fase são usados principalmente `BananaPlant.fbx` (772 instâncias) e `Mimosa.fbx`; há várias árvores, arbustos, gramas e rochas não utilizadas.
- `Assets/New Terrain.asset` (2,4 MB): asset `TerrainData` chamado "New Terrain", não referenciado por nenhuma cena.

### Arquivos de projeto na raiz

- `Assembly-CSharp.csproj`, `Assembly-CSharp-vs.csproj`, `GAME.sln`, `GAME-csharp.sln`, `GAME.userprefs`, `GAME.v12.suo`: arquivos de solução/IDE gerados na época (MonoDevelop/Visual Studio).
- Cópias com `[Conflito]` no nome (`Assembly-CSharp-vs[Conflito].csproj`, `GAME[Conflito].sln`, `GAME-csharp[Conflito].sln`): sobras de conflitos de sincronização/cópia durante o desenvolvimento em 2014.
- `Assets/_TerrainAutoUpgrade/`, `Library/`, `Logs/`, `Packages/`, `ProjectSettings/ProjectVersion.txt` e `UserSettings/`: gerados/alterados por uma tentativa posterior de abrir o projeto no Unity 6 (ver [Preservação](#preservação-e-compatibilidade)).

---

## Bugs, excentricidades e curiosidades

### Bugs e código inacabado

1. **Botão "Sair" causa recursão infinita.** `MenuController.Exit()` chama `this.Exit()` em vez de `Application.Quit()`; clicar em Sair empilha chamadas até estourar a pilha (StackOverflow).
2. **Teclas de ataque diferentes das regras.** A arte `regras.png` fala em A e S, mas o código usa Z e X. Além disso, A e D já são usados para andar pelo eixo `Horizontal`.
3. **Cada ataque cria dois projéteis.** Os blocos de Z e X chamam `Instantiate` duas vezes; o primeiro projétil ignora a direção do personagem e sempre vai para a direita. O X também ignora o cooldown e reinicia o contador do Z.
4. **Projéteis invisíveis e lentos.** O `MeshRenderer` do `Attack.prefab` está desabilitado, e o projétil anda apenas 2 unidades em 2 segundos antes de se autodestruir.
5. **`carrot2` nunca funciona como fim de fase.** O método `GameWin(ControllerColliderHit hit)` não segue a assinatura de callback do Unity (`OnControllerColliderHit`), então nunca é chamado; a única cenoura com tag `carrot2` também não é coletada. A vitória real é por contagem (`>= 100` cenouras).
6. **`GameOver.cs` também tem callback inválido.** O método se chama `OnControllerColliderHit2`; quem realmente detecta os espinhos é `PlayerBehaviour.OnControllerColliderHit`, testando a tag `spine`.
7. **Vidas não implementadas.** `Player.lifes = 3` e o estado de animação `DAMAGE` existem, mas nunca são usados; inimigos não ferem o jogador por contato.
8. **Bosses não concluem o jogo.** Destruir os dois bosses de 50 vidas não chama `GameWin`; eles são opcionais.
9. **Triggers reutilizáveis.** `TriggerController` não se desativa após gerar a abóbora; entrar de novo no trigger gera outra. As abóboras ficam paradas, sem ataque ou movimento.
10. **Dois `AudioListener`s na fase.** A `Main Camera` e a câmera do `HUD` têm `AudioListener`, o que gera aviso no Unity.
11. **Abertura dependente de FPS e com frame pulado.** `VideoController` incrementa o contador antes de acessar o array (pula `Logo 001`) e troca um frame por `Update`, sem controle de tempo.
12. **Clique "preso" no menu.** Se o jogador clicar fora de um botão, `InputController.inClick` continua `true` até o mouse passar por um botão, que então é acionado sem novo clique.
13. **Referências ausentes que sobrevivem na cena:**
    - 70 das 138 cenouras referenciam um prefab cujo GUID (`6fb6fe58…`) não existe mais no projeto; as instâncias continuam completas na cena e funcionam normalmente.
    - O objeto `GameStart`, em `StartGame.unity`, tem um `MonoBehaviour` com script ausente (GUID `2f64213c…`).
    - O prefab atual `carrot 1.prefab` usa `MeshCollider`, enquanto as instâncias na cena usam `SphereCollider` trigger (raio 0,05).
14. **Materiais com nomes trocados ou heranças antigas:**
    - `B_Iniciar.mat` aponta para a textura `B_Sair.png` ("Sair") — o botão Sair é um objeto chamado `Cube` que começa com esse material e depois o `Start()` do `ButtonBehaviour` troca para `sairn.mat`.
    - `Heart1` (HUD) usa `B_Regras - Cópia.mat` (uma cenoura sem texto), enquanto `heart.mat` e `Check4.3.png` (coração vermelho) existem mas não são usados na cena.
    - Alguns materiais órfãos (`Logo.mat`, `cen_1.mat`, `cen_2.mat`, `floresta1.mat`, `floresta2.mat`, `heart.mat`, `skinPlant.mat`, `wallpaper_2.mat`, `wallpaper_3.mat`, `wallpaper_fundo.mat`) apontam para texturas cujos GUIDs não estão mais no projeto.
15. **Animação do jogador é redefinida todo frame.** `PlayAnimations(IDLE)` é chamado sempre no início do `Update`, e `RUN`/`JUMP` sobrescrevem em seguida; o estado `JUMP` só é setado no frame do impulso enquanto está no chão.

### Curiosidades

- **"Habbit" vs. "rabbit":** o título usado no projeto/repositório é *Herbert the Habbit*, mas a logo desenhada à mão diz **"Herbert, the rabbit"**.
- **772 bananeiras** instanciadas na mesma cena — o cenário de fundo é formado por centenas de cópias do mesmo prefab `BananaPlant.prefab`, cada uma com `Animator`/`Animation`, o que deixava a cena bem pesada para 2014.
- **Menu e HUD 100% "3D":** sem Canvas/uGUI, com botões feitos de cubos, `BoxCollider` e raycast.
- **Textos em TextMesh:** o contador de cenouras é um `TextMesh` "00" (fonte padrão embutida do Unity, tamanho 23, preto) filho da câmera do HUD.
- **Sons de pulo esquecidos:** `_Jump2.wav` e `_Jump3.wav` estão no projeto, mas nenhum código os reproduz.
- **Faixas de boss esquecidas:** `BOSS.mp3` e `Tela_Boss.mp3` (3min42s) não são usadas em nenhuma cena, e o `Audio.prefab` também ficou sem uso.
- **Dois bosses iguais:** o mesmo `boss.fbx` aparece duas vezes na fase, um em `x ≈ 232` e outro em `x ≈ 335`, ambos com 50 vidas.
- **Espinhos como chão:** a faixa de espinhos é um único cubo esticado por quase 450 unidades, de `x ≈ -35` a `x ≈ 413`, com a textura `Espinho.png` repetida.
- **Câmera filha do jogador:** a `Main Camera` é filha do `Player`, então o acompanhamento lateral é simplesmente herança de transform.
- **Todos os modelos no Blender 2.71:** inclusive plataformas, cenoura, abóbora, rochas, planta, boss e Herbert.
- **Transição de cenas por nome:** o código usa a API antiga `Application.LoadLevel("NomeDaCena")`, típica do Unity 4.
- **Pacote de Terrain Assets:** o projeto carrega um pacote grande de árvores/arbustos/rochas (com materiais antigos em big-endian), mas só uma fração é usada na fase.

---

## Preservação e compatibilidade

Este repositório é um **arquivo histórico** do projeto de 2014. A intenção é manter os arquivos como estão, **sem atualizar o Unity**.

- **Versão original:** Unity **4.5.4f1** (cabeçalhos das cenas, prefabs, materiais, controllers e animações; `ProjectSettings/*.asset` originais são 4.5.4f1/4.5.2f1). Os scripts usam APIs antigas (`Application.LoadLevel`, `Renderer.material`, `SendMessage`, `TextMesh` etc.).
- **Estado atual do diretório:** há resquícios de uma tentativa de abertura no **Unity 6000.3.11f1** em março de 2026:
  - `ProjectSettings/ProjectVersion.txt` está com `6000.3.11f1`;
  - foram gerados `Library/`, `Logs/`, `Packages/`, `UserSettings/` e `Assets/_TerrainAutoUpgrade/`;
  - os logs (`Logs/AssetImportWorker*.log`) mostram falhas ao importar materiais antigos do pacote Terrain Assets com a mensagem *"We no longer support big-endian serialized files in Unity 2023.2 and newer"*.
  - Ou seja: **os assets originais não foram convertidos** e continuam no formato binário do Unity 4.5.x.
- **Para abrir como em 2014:** usar o Unity 4.5.4f1 (ou versão 4.x compatível), abrir o projeto e carregar a cena `Assets/Scenes/Intro.unity` (primeira da lista de build). As cenas estão na ordem: `Intro`, `StartGame`, `Rules`, `History`, `GamePlay1`, `GameOver`, `GameWin`.
- **Não há executável/build:** o repositório contém apenas o projeto Unity (assets, cenas, scripts e arquivos auxiliares). Não há outros backups ou arquivos originais além destes.
- **Aviso:** abrir este projeto em versões modernas do Unity pode modificar/regravar arquivos e quebrar materiais ou cenas antigas; se o objetivo é preservar o original, evite reabrir com a versão nova ou faça backup antes.

---

## Créditos

- **Victor Andeloci** e **Victor Bonadio** — criação, arte, modelagem, programação e montagem do jogo.
- Trabalho final de ano do ensino médio — **ETEC Costa Manso**, São Paulo/SP, **2014**.
- Engine: **Unity 4.5.4f1**.
- Modelagem 3D: **Blender 2.71**.
- Pacote de vegetação/rochas: **Terrain Assets** incluído em `Assets/Terrain Assets/`.
