# DESCRIPCIÓN DEL PROYECTO 🌱

**The Legend of Fox** es un videojuego de plataformas en 2D tanto para Android como para PC, desarrollado en **Unity** y programado en **C#**. El proyecto fue creado originalmente como un
ejercicio académico para poner en práctica mecánicas fundamentales de diseño de niveles, físicas y sistemas de Inteligencia Artificial (IA) sencillos.

# 🎮 Mecánicas del Juego

El juego consta de un nivel único en el cual controlas a un zorro que debe superar obstaculos, enemigos y llegar a la meta

- **Sistema de vidas:** El jugador inicia con 3 vidas. El contacto de forma horizontal con un enemigo restara una vida.
- **Eliminar enemigos:** Nuestro personaje podrá eliminar a los enemigos distribuidos por el nivel saltando y cayendoles encima.
- **Coleccionables:** Hay objetos (Cerezas) distribuidos por el mapa para que el jugador pueda recolectar.
- **Secretos:** Hay paredes falsas que ocultan caminos secretos en donde hay mas enemigos y objetos coleccionables.

# 🤖 Sistema de Enemigos

programé dos tipos de comportamientos para los enemigos

- **Patrullaje por Waypoints:** Los enemigos con este comportamiento se mueven constantemente entre dos puntos invisibles en el mapa
- **Activación por proximidad:** Los enemigos con este comportamiento estan en reposo hasta que el personaje principal se acerca a cierta distancia, una vez "despiertan" empieza el patrullaje por waypoints

# Tecnologías y Herramientas Utilizadas

- **Motor gráfico:** Unity versión 6000.4.3f1
- **Lenguaje:** C#
- **Físicas:** Rigidbody2D, BoxCollider2D y CapsuleCollider2D
- **Escenario:** Tilemap

# 🧩 Como ejecutar el proyecto

- Descarga o clona el repositorio
- En Unity HUB clic en "Add > From Disk
- Selecciona la carpeta del proyecto y abrelo
- Dentro de Unity busca la escena "nivel_1" y y dale play, también puedes hacer un Build para sacar un APK para android o un .exe para la versión de PC

# 🕹️ Controles

## 💻Versión PC
- **A y D:** Mover al personaje hacia la izquierda o derecha
- **W:** Saltar / Subir escaleras
- **S:** Agacharse / Bajar escaleras
- **Mouse:** utilizar el mouse para para pulsar los botones del menú principal

## 📱 Versión Android
- Stick digital para mover al personaje de izquierda a derecha, agacharse o subir y bajar escaleras
- Botón digital para hacer que el personaje salte
- Para seleccionar las opciones del menú principal pulsar en los botones con el dedo

<img width="192" height="188" alt="gif fox1" src="https://github.com/user-attachments/assets/2c0a5011-21a3-49ab-8a97-e1a9ce839b71" /> <img width="192" height="188" alt="gif fox 2" src="https://github.com/user-attachments/assets/646fe626-259d-4ecd-bd06-e3d54aa9cd73" /> <img width="192" height="188" alt="gif fox 3" src="https://github.com/user-attachments/assets/6e5034c4-f987-443b-b155-38aa53a44fd5" />




# 🦊 Capturas de pantalla del Juego

<img width="1534" height="728" alt="fox 1" src="https://github.com/user-attachments/assets/23691429-bfec-42bb-b4e1-aee3688347b2" />

<img width="1534" height="728" alt="fox 2" src="https://github.com/user-attachments/assets/59a33fd8-7da2-41f9-afed-9e0eae4601e7" />

<img width="1534" height="728" alt="fox 4" src="https://github.com/user-attachments/assets/aaeafc7a-9916-4f2c-8d2d-cf7b4227ef8c" />




