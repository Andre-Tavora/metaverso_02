PROJETO: Quarto VR Interativo

Aluno: Carlos André Távora Soares

DESCRIÇÃO DO PROJETO

Este projeto consiste em um ambiente virtual em Realidade Virtual desenvolvido na Unity, representando um quarto interativo inserido no contexto do Metaverso. O usuário pode explorar livremente o ambiente utilizando os recursos de XR e interagir com objetos presentes na cena.

CONTEXTO E OBJETIVOS

O objetivo do projeto é demonstrar os fundamentos do desenvolvimento XR por meio da criação de um ambiente virtual navegável e interativo. O quarto foi projetado para simular um espaço doméstico contendo móveis, objetos decorativos e elementos interativos, proporcionando uma experiência simples de exploração em Realidade Virtual.

FUNCIONALIDADES IMPLEMENTADAS

- Ambiente virtual navegável.
- Configuração para Meta Quest.
- Skybox configurado.
- Objetos 3D organizados em um contexto reconhecível.
- Bola de basquete interativa.
- Sistema de iluminação com arandelas controladas por botão.
- Compatibilidade para testes no Unity Editor.

INTERAÇÕES IMPLEMENTADAS

1. Bola Interativa
Ao ser capturada utilizando o XR Grab Interactable, a bola muda de cor automaticamente. Ao ser solta, retorna à cor original.

2. Controle de Iluminação
Um botão presente no ambiente permite ligar e desligar as arandelas do quarto, alterando a iluminação da cena.

PROCESSO DE CRIAÇÃO

Inicialmente foi criada a estrutura básica do quarto utilizando objetos 3D e materiais simples. Em seguida foram adicionados elementos decorativos e objetos importados para enriquecer o ambiente. Posteriormente foram configurados os componentes XR necessários para navegação e interação.

DIFICULDADES ENCONTRADAS

Durante o desenvolvimento ocorreram desafios relacionados à configuração de colisões físicas, posicionamento correto dos objetos na cena e implementação das interações. Esses problemas foram solucionados por meio de ajustes nos componentes Rigidbody, Collider e scripts C#.

TECNOLOGIAS UTILIZADAS

- Unity
- Meta XR SDK
- XR Interaction Toolkit
- C#
- GitHub

ESTRUTURA DO REPOSITÓRIO

Assets
Packages
ProjectSettings
Scenes

LINK DO REPOSITÓRIO

https://github.com/Andre-Tavora/metaverso_02