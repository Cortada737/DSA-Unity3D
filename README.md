# DSA · Tutorial Unity 3D

Joc en primera persona amb una sola escena, un fusell i tres robots. L’objectiu és obrir la porta i desactivar les tres patrulles. El projecte segueix les mecàniques de la [llista de Natty GameDev](https://www.youtube.com/playlist?list=PLGUw8UNswJEOv8c5ZcoHarbON6mIEUFBC) de la [Unitat 6 de DSA](https://atenea.upc.edu/mod/page/view.php?id=5622358). Els models són formes bàsiques d’Unity i la pista és original.

## Com jugar

Obre aquesta carpeta amb Unity 6000.6.4f1. Espera que s’importin els paquets. Obre **Assets → Scenes → Circuit** o tria **DSA → Obre el circuit**. Prem Play i fes clic a la vista Game.

| Acció | Teclat i ratolí | Comandament |
|---|---|---|
| Caminar i mirar | WASD i ratolí | Palanques esquerra i dreta |
| Saltar | Espai | A |
| Interactuar | E | X |
| Apuntar | Mantén el clic dret | LT |
| Disparar | Mantén el clic esquerre | RT |
| Pausa | Esc | Menú |
| Reiniciar | R | Y |

1. Mira el fusell groc i prem E. Acosta’t al teclat que hi ha a la dreta de la porta i prem E.
2. Entra a la pista. El visor d’un robot és blau mentre patrulla, vermell quan ataca i groc quan busca l’última posició on t’ha vist. Amaga’t darrere una cobertura per observar el canvi.
3. Apunta i dispara. Cada robot resisteix cinc impactes. Les dues farmacioles recuperen fins a 45 punts cadascuna i desapareixen en fer-les servir.
4. Si et quedes sense vida o desactives tots els robots, prem R per tornar-hi.

## Correspondència amb els vídeos

| Capítols | On es poden veure |
|---|---|
| 1 · Moviment | PlayerControls.inputactions, InputManager, PlayerMotor i PlayerLook. CharacterController, gravetat, salt i vista en primera persona. |
| 2 i 2.5 · Interacció | PlayerInteract llança un raig des de la càmera. Keypad mou les dues fulles. Les farmacioles activen dos UnityEvents configurats a l’inspector. |
| Barra de vida i 3 · Dany | PlayerHealth i PlayerUI. Dues barres superposades mostren la pèrdua o recuperació progressiva. La pantalla s’envermelleix quan reps un impacte. |
| 4, 5 i 6 · IA | Arena genera la NavMesh a l’inici. Enemy gestiona la patrulla, el camp visual, l’atac i la cerca. Bullet fa servir un Rigidbody. |
| 7 i 8 · Combat | WeaponPickup, Weapon, PlayerCombat i Effects. Recollida, zoom, sensibilitat, tret automàtic o individual, traça i impactes. |

Per provar el tret individual, desmarca **Automatic** al component Weapon del fusell abans d’iniciar la partida. Per canviar el recorregut d’un robot, mou els punts de la seva ruta a l’escena.
