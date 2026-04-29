# Práctica 3 - First Person Shooter (FPS)


## Controles

- **W, A, S, D** → mover al personaje
- **Espacio** → saltar
- **Ratón** → mover la cámara
- **Click izquierdo** → disparar
- **Click derecho** → apuntar

---

## Estructura del código

### PlayerControllerFPS / PlayerControllerClase
Este script se encarga del movimiento del jugador.

Lee el teclado para mover al personaje y aplica el movimiento usando el `Rigidbody`.  
También gestiona el salto y el control de cámara con el ratón.  
La rotación horizontal mueve al jugador y la vertical mueve la cámara.

---

### GunAim

Cuando se mantiene pulsado el botón derecho del ratón, el arma pasa de la posición normal a una posición de apuntado más centrada.  

---

### ShootRaycast
Este script es para el disparo.

Cuando el jugador dispara, se lanza un raycast en la dirección de la cámara.  
Si ese rayo impacta sobre un enemigo, se busca su componente de vida y se le aplica daño.

---

### Enemy
Es la clase base de los enemigos.

Contiene el comportamiento general: buscar al jugador, medir la distancia y perseguirlo si entra en el rango de detección.  
También usa `NavMeshAgent` para que el enemigo se mueva por el escenario de forma automática.

---

### EnemyFast
Es una versión más rápida del enemigo normal.

Hereda de la clase base `Enemy`, pero cambia algunos valores como la velocidad y el rango de detección.  

---

### EnemyPatrol
Es otro tipo de enemigo que no siempre persigue al jugador.

Cuando el jugador está lejos, este enemigo se mueve entre varios puntos de patrulla.  
Si el jugador se acerca lo suficiente, deja de patrullar y empieza a perseguirlo.

---

### Health
Este script gestiona la vida de personajes y enemigos.

Tiene una cantidad de vida, recibe daño mediante el método `TakeDamage()` y comprueba cuándo la vida llega a cero.

- Si el objeto es un enemigo, se destruye.
- Si el objeto es el jugador, se reinicia la escena.

este script sirve para varios elementos del juego.

---

### UIUpdater
Este script actualiza la información que aparece en pantalla.

Muestra:
- la vida actual del jugador
- el número de enemigos que siguen vivos

Para ello, toma la referencia del `Health` del jugador y busca los enemigos activos en la escena.

---

### GameManager
Este es para comprobar la condición de victoria.
Cuando ya no quedan enemigos con vida, carga la escena de victoria.

---




- Se ha usado raycast para el disparo en lugar de proyectiles físicos.
- Los enemigos usan NavMeshAgent para moverse por el mapa.
- Se ha aplicado herencia para crear distintos tipos de enemigos sin duplicar código.
- La vida del jugador y de los enemigos se controla con un mismo script.
- La interfaz muestra información básica para que el jugador sepa su estado durante la partida.
