# Pushwise

**Una terminal amigable para aprender, recordar y usar Git con seguridad.**

Pushwise es una interfaz textual diseñada para personas que se sienten intimidadas por Git o simplemente olvidan el siguiente paso. No busca reemplazar tu conocimiento: busca guiarte, explicarte las operaciones y evitar errores comunes antes de que ocurran.

![GitHub Release](https://img.shields.io/badge/version-early%20prototype-blue)
![Platform](https://img.shields.io/badge/platform-Linux%20%7C%20Windows%20%7C%20macOS-lightgrey)
![.NET](https://img.shields.io/badge/.NET-10-purple)

---

## ¿Por qué Pushwise?

La mayoría de las interfaces terminales para Git están diseñadas bajo una premisa:

> “Ya sabes lo que estás haciendo.”

Eso funciona muy bien para usuarios experimentados, pero puede resultar confuso para quienes están aprendiendo. Es fácil olvidar hacer `git pull` antes de `git push`, crear un repositorio sin intención o compartir accidentalmente archivos sensibles.

Pushwise se propone un objetivo distinto:

- Guiar en vez de asumir.
- Explicar en vez de exigir.
- Recordar en vez de sorprender.
- Enseñar mientras realizas operaciones reales.

No tienes que abandonar Git ni volver a aprenderlo desde cero. Pushwise coloca una capa útil de contexto y seguridad sobre las operaciones habituales.

---

## Capturas de pantalla

### Pantalla principal

![Interfaz principal de Pushwise mostrando el estado del repositorio, los archivos preparados y la barra de acciones](docs/screenshots/main-window.png)

### Visor de cambios: vista unificada

![Visor de cambios en vista unificada, con líneas agregadas en verde, eliminadas en rojo y números de línea](docs/screenshots/visor1.jpeg)

### Visor de cambios: vista de dos columnas

![Visor de cambios en dos columnas, con la versión anterior a la izquierda y la nueva a la derecha](docs/screenshots/visor2.jpeg)

---

## Qué puede hacer hoy

### Mostrar el estado del repositorio

- La rama actual y la rama remota que sigue.
- Cuántos commits llevas por delante (↑) y por detrás (↓) del remoto.
- Los archivos preparados (*staged*) y sin preparar, con su estado en español: modificado, agregado, eliminado, nuevo, en conflicto...

### Hacer el flujo básico de Git sin recordar comandos

| Tecla | Acción | Comando de Git equivalente |
| ----- | ------ | -------------------------- |
| `espacio` | Preparar o quitar de la preparación el archivo seleccionado | `git add` / `git restore --staged` (sin commits: `git rm --cached`) |
| `c` | Crear un commit con los archivos preparados | `git commit -m` |
| `d` | Ver los cambios línea por línea del archivo seleccionado | `git diff` / `git diff --cached` |
| `f` | Consultar el remoto sin modificar tu trabajo | `git fetch` |
| `l` | Traer los cambios del remoto | `git pull --ff-only` |
| `p` | Publicar tus commits (con comprobaciones y confirmación) | `git push` |
| `i` | Arreglar un archivo `.env` inseguro | ver más abajo |
| `h` | Abrir o cerrar el panel de ayuda | |
| `r` | Refrescar la pantalla | `git status` |
| `q` | Salir | |

Cuando Pushwise te hace una pregunta de confirmación, respondes con `s` (sí) o `n` (no). Mientras la pregunta está activa, el resto de teclas se ignoran a propósito.

> `Esc` también cierra la aplicación (es el comportamiento por defecto de Terminal.Gui).

### Revisar tus cambios antes de guardarlos

Selecciona un archivo y pulsa `d` para ver exactamente qué cambió:

```text
@@ -1,6 +1,6 @@
  1
  2
  3 -
  3 +  tres cambiado
  4
```

- **Colores.** Las líneas agregadas llevan fondo verde y las eliminadas, rojo. Las cabeceras `@@`, que indican **dónde** en el archivo están los cambios, aparecen en una barra gris.
- **Números de línea** junto a cada marcador `+` (línea agregada) o `-` (línea eliminada). Una línea modificada aparece como un `-` (la vieja) seguido de un `+` (la nueva).
- **Dos vistas.** La vista *unificada* muestra todo en una columna. Con `v` cambias a la vista de *dos columnas*: lo anterior a la izquierda y lo nuevo a la derecha, con cada línea eliminada frente a su reemplazo. Esta vista necesita una terminal de al menos 90 columnas; si no cabe, Pushwise te avisa.
- **Búsqueda.** Pulsa `/`, escribe lo que buscas y Enter. Las coincidencias se resaltan en amarillo, el mensaje te dice cuántas hay (por ejemplo, "Coincidencia 1 de 2") y saltas entre ellas con `n` (siguiente) y `p` (anterior). Si dejas la búsqueda vacía y pulsas Enter, se borra. La búsqueda se conserva al cambiar de vista.
- **Contexto.** El título muestra cuántas líneas se agregaron y cuántas se quitaron, y si estás viendo lo que **entrará en el commit** (archivos preparados) o cambios **aún sin preparar**.
- **Archivos nuevos.** Git todavía no los conoce, así que Pushwise muestra su contenido completo como líneas agregadas. Si el archivo está vacío, es binario o es una carpeta, te lo avisa en vez de mostrar basura.

Mientras estás en esta vista, solo responden sus propias teclas, para evitar acciones por error:

| Tecla | Acción |
| ----- | ------ |
| `d` | Volver a la lista de archivos |
| `v` | Alternar entre vista unificada y de dos columnas |
| `/` | Buscar (también funciona `s`) |
| `n` / `p` | Ir a la coincidencia siguiente o anterior |
| flechas | Desplazarte |
| `q` | Salir |

### Aprender mientras lo usas

- **El comando real, siempre a la vista.** Después de cada acción, Pushwise muestra el comando de Git que ejecutó (por ejemplo, `Comando ejecutado: git add -- a.txt`). Con el tiempo, aprendes Git sin darte cuenta.
- **Panel de ayuda (`h`).** Explica cada acción: el comando, qué hace, cuándo conviene y qué riesgo tiene. Incluye un glosario de lo que ves en pantalla (`[x]`, "sin seguimiento", `↑`/`↓`, `+`/`-`, conflictos...). Te desplazas con las flechas y vuelves con `h`.
- **El comando antes de confirmar.** En las acciones que piden confirmación, ves qué se va a ejecutar antes de decidir.

### Recomendar el siguiente paso

Un panel de consejos lee el estado del repositorio y te dice qué conviene hacer, por ejemplo:

```text
⚠ Tu rama va 2 commits atrás del remoto. Haz pull [l] antes de hacer push.
• Tienes 1 archivo(s) preparados. Revísalos con [d] y haz commit [c] para guardarlos en el historial.
• Esta rama aún no está en el remoto. Tu primer push la publicará.
```

### Protegerte de errores comunes

- **Push con comprobación previa.** Antes de publicar, Pushwise consulta el remoto (`git fetch`) para que la información de "atrás/adelante" no esté desactualizada. Si vas atrás, **bloquea el push** y te indica hacer pull primero.
- **Pull sin sorpresas.** Usa `--ff-only`: solo avanza si no hay que mezclar historias. Si tu rama y el remoto divergieron, falla en lugar de crear un *merge* que no pediste.
- **Primer push automático.** Si la rama todavía no existe en el remoto, la publica con `--set-upstream origin <rama>`.
- **Vigilancia de archivos `.env`.** Detecta dos situaciones y **bloquea el push** mientras sigan sin resolverse:
  - El `.env` **no está en `.gitignore`**, así que podría subirse por error.
  - El `.env` **ya está en el seguimiento de Git**. Es el caso más peligroso: agregarlo a `.gitignore` después no lo quita, y Git seguiría subiéndolo.

  Con la tecla `i`, Pushwise lo agrega a `.gitignore` y, si ya estaba en seguimiento, lo saca del índice con `git rm --cached` (el archivo **no se borra** de tu disco). Si el archivo ya llegó a un remoto, considera esas claves comprometidas y cámbialas.

  Se vigilan los archivos `.env` y `.env.*` de la raíz del repositorio. Los de ejemplo (`.env.example`, `.env.sample`, `.env.template`) se ignoran a propósito, porque esos sí se suben.

### Confirmaciones, pocas y con criterio

Demasiados "¿Estás seguro?" hacen que la gente los acepte sin leer. Por eso Pushwise solo pide confirmación cuando una acción es **difícil de deshacer** o involucra **datos sensibles**:

- **Antes de un push.** Muestra cuántos commits envías, a dónde, y el comando exacto que se ejecutará.
- **Al preparar un archivo `.env`.** Te recuerda que suele contener claves y te sugiere ignorarlo con `i` en lugar de prepararlo.

El commit, el pull, preparar archivos normales y arreglar un `.env` no piden confirmación: son acciones locales o reversibles.

---

## Lo que viene

### Explicaciones contextuales

Hoy el panel de ayuda (`h`) explica cada acción de forma general. La meta es que Pushwise explique la acción **que estás a punto de hacer**, con los riesgos específicos del estado actual de tu repositorio:

```text
git push

Envía tus commits locales al repositorio remoto.

Puede fallar si el remoto tiene cambios que todavía no tienes
localmente. Primero conviene sincronizar el repositorio.
```

### “What should I do?” más completo

El panel de consejos ya cubre los casos más habituales. La meta es ampliarlo para que explique también situaciones confusas, como ramas divergidas o conflictos:

```text
Tu rama está detrás del remoto.
Haz git pull antes de publicar nuevos cambios.
```

---

## Estado del proyecto

> 🚧 Pushwise se encuentra en una fase temprana de desarrollo.

Ya existe una base funcional: estado del repositorio, preparación de archivos, commit, visor de cambios con colores, dos columnas y búsqueda, fetch, pull y push con comprobaciones de seguridad, panel de ayuda y confirmaciones. Varias funciones importantes siguen en construcción. Este repositorio sirve también como espacio para probar la experiencia de una TUI más educativa y segura.

### Limitaciones conocidas

- **Solo probado en Linux.** Debería funcionar en Windows y macOS, pero todavía no se ha verificado.
- **Autenticación.** Pushwise no puede pedirte contraseñas dentro de la interfaz. Para hacer push o pull contra un remoto como GitHub, necesitas tener configuradas claves SSH o un *credential helper* de Git.
- **Las operaciones de red bloquean la pantalla.** Mientras corren `fetch`, `pull` o `push`, la interfaz no responde ni muestra un indicador de carga.
- **Ramas divergidas.** Si tu rama y el remoto tienen commits distintos, Pushwise te avisa, pero todavía no te ayuda a resolverlo: por ahora toca hacerlo desde la terminal.
- **Vigilancia de `.env` limitada a la raíz** del repositorio, y solo por nombre de archivo (no analiza el contenido de otros archivos).
- **Colores.** El visor de cambios usa color de 24 bits, así que depende de que tu terminal lo soporte. En la fila seleccionada se usa el color de selección, y por eso no se resaltan las coincidencias de la búsqueda en esa fila.
- **Líneas largas.** En el visor de cambios y en las preguntas de confirmación, el texto más largo que la pantalla se corta: todavía no hay desplazamiento horizontal.
- **Cambios muy grandes.** El visor muestra como máximo 3000 filas por archivo y avisa de cuántas quedan fuera. Los archivos nuevos de más de 1 MB no se muestran.

---

## Tecnologías

- [.NET 10](https://dotnet.microsoft.com/)
- C#
- [Terminal.Gui](https://github.com/gui-cs/Terminal.Gui) 2.x
- Git mediante procesos locales

---

## Requisitos

Antes de usar Pushwise necesitas:

- .NET SDK 10
- Git instalado y disponible en el `PATH`
- Una terminal con color de 24 bits (casi todas las modernas) para ver bien el visor de cambios

Puedes comprobar que Git está disponible con:

```bash
git --version
```

---

## Instalación

Clona el repositorio:

```bash
git clone https://github.com/koharusakuragi666XD/pushwise.git
cd pushwise
```

Restaurar dependencias y ejecutar:

```bash
dotnet restore
dotnet run --project src/Pushwise
```

> Pushwise debe ejecutarse desde dentro de un repositorio Git.

---

## Uso

Desde una carpeta que sea un repositorio Git:

```bash
dotnet run --project /ruta/a/pushwise/src/Pushwise
```

Pushwise abrirá una interfaz terminal con la información del repositorio y las acciones disponibles. Pulsa `h` en cualquier momento para ver la ayuda.

### Probarlo sin riesgo

Puedes practicar con un repositorio de prueba y un "remoto" local, sin tocar GitHub ni tus proyectos:

```bash
git init --bare -b main /tmp/remoto.git
git init -b main /tmp/prueba
cd /tmp/prueba
git config user.name "Prueba"            # identidad solo para este repositorio de prueba
git config user.email "prueba@example.com"
git remote add origin /tmp/remoto.git
echo hola > a.txt
dotnet run --project /ruta/a/pushwise/src/Pushwise
```

Primero crea la rama remota y configura su seguimiento para poder reproducir el bloqueo más adelante. En Pushwise, selecciona `a.txt` y pulsa `espacio`, luego `c` y escribe un mensaje de commit. Después pulsa `p`, confirma con `s` y, cuando veas `Push completado`, sal con `q`.

Para ver el bloqueo de push por ir atrás del remoto, simula a otra persona que sube un commit:

```bash
git clone /tmp/remoto.git /tmp/otro
cd /tmp/otro
git config user.name "Otra persona"
git config user.email "otra@example.com"
echo "cambio" > b.txt
git add b.txt
git commit -m "Commit desde el otro clon"
git push
```

Después vuelve a `/tmp/prueba`, abre Pushwise y pulsa `p`.

Para ver la protección del `.env`, crea uno en `/tmp/prueba` (`echo CLAVE=1 > .env`), refresca con `r` y prueba a prepararlo con `espacio` o a publicar con `p`.

Para probar el visor de cambios, crea un archivo con dos zonas de cambios separadas:

```bash
cd /tmp/prueba
seq 1 40 > numeros.txt
git add numeros.txt
git commit -m "Agrega numeros"
sed -i '3s/.*/tres cambiado/;35s/.*/treinta y cinco cambiado/' numeros.txt
printf 'extra 1\nextra 2\n' >> numeros.txt
dotnet run --project /ruta/a/pushwise/src/Pushwise
```

Selecciona `numeros.txt` y pulsa `d`. Prueba `v` para alternar a dos columnas, `/` con la palabra `cambiado`, y `n` y `p` para saltar entre coincidencias.

---

## Estructura del proyecto

```text
src/Pushwise/
├── Program.cs              Punto de entrada
├── Git/                    Ejecuta git y traduce acciones a comandos
│   ├── GitRunner.cs
│   ├── GitService.cs
│   ├── RepoStatus.cs
│   └── FileDiff.cs
├── Diff/                   Interpreta la salida de git diff, sin depender de la interfaz
│   ├── DiffModels.cs
│   └── DiffParser.cs
├── Rules/                  Reglas que leen el estado y generan consejos
│   └── Advisor.cs
├── Learning/               Textos educativos (ayuda y glosario), separados de la interfaz
│   └── Explanation.cs
└── UI/                     Pantalla (Terminal.Gui)
    ├── MainWindow.cs
    └── DiffListSource.cs   Dibuja el visor de cambios con colores y búsqueda
```

La lógica de Git, la interpretación del diff, las reglas y los textos educativos no dependen de la interfaz, para poder probarlos y evolucionarlos por separado.

---

## Acciones previstas

Las siguientes funciones forman parte de la experiencia que se quiere construir:

- [x] Estado del repositorio (rama, adelanto/atraso y archivos).
- [x] Explicación de los comandos (panel de ayuda y comando visible).
- [ ] Explicación contextual antes de cada acción.
- [x] Recomendaciones según el estado actual.
- [x] Advertencia de archivos sensibles (`.env` en la raíz).
- [x] Comprobación de `.gitignore` (para `.env`).
- [x] Prevención de `git push` inseguro.
- [x] Confirmación antes de publicar y antes de preparar un `.env`.
- [x] Visor de cambios con colores, números de línea, dos columnas y búsqueda.
- [ ] Asistente para `git init`.
- [x] Recordatorios antes de hacer `git push`.
- [ ] Explicación de ramas y cambios pendientes.
- [ ] Ayuda para conflictos de merge.
- [ ] Confirmaciones especiales para acciones destructivas.
- [ ] Historial de commits e información visual.
- [ ] Configuración de preferencias.
- [ ] Comandos frecuentes simplificados.
- [ ] Soporte multilenguaje.

---

## Cosas que se quieren añadir en el futuro

### Experiencia de aprendizaje

- Modo principiante con explicaciones ampliadas.
- Modo avanzado con menos avisos.
- Tutorial guiado dentro de la aplicación.
- Simulador donde practicar acciones sin modificar el repositorio.

### Visor de cambios

- Ocultar los cambios que solo afectan a espacios en blanco.
- Saltar entre bloques de cambios con una tecla.
- Resaltar qué parte de una línea cambió, y no solo la línea completa.
- Desplazamiento horizontal para las líneas largas.

### Seguridad

- Detectar claves privadas y tokens dentro de los archivos.
- Vigilar `.env` y otros archivos sensibles en subcarpetas.
- Comprobaciones personalizables para cada repositorio.
- Confirmaciones específicas antes de operaciones destructivas.
- Avisos antes de publicar archivos ignorados accidentalmente.

### Automatización

- Flujo guiado para crear ramas.
- Combinación segura de sincronización y publicación.
- Resolución básica de conflictos.
- Plantillas para commits.

### Distribución

- Instalación como herramienta de .NET, para ejecutar solo `pushwise` desde cualquier carpeta.

### Personalización

- Tema claro y oscuro.
- Selección del idioma.
- Preferencias para niveles de seguridad.
- Atajos de teclado configurables.

---

## Filosofía

Pushwise no pretende decidir por el usuario.

Su objetivo es proporcionar suficiente contexto para que puedas:

1. Entender qué estás haciendo.
2. Saber por qué lo estás haciendo.
3. Recordar qué debes revisar.
4. Elegir el siguiente paso con confianza.

Git no tiene que sentirse como una máquina capaz de borrar accidentalmente horas de trabajo. Pushwise intenta reducir esa incertidumbre sin esconder su comportamiento real.

---

## Contribuciones

Las contribuciones serán bienvenidas una vez que el proyecto tenga una estructura más definida.

Ideas, sugerencias y problemas pueden compartirse mediante:

- Issues.
- Pull Requests.
- Propuestas de nuevas comprobaciones de seguridad.
- Mejora de las explicaciones educativas.

---

## Licencia

Distribuido bajo la licencia MIT. Consulta el archivo [LICENSE](LICENSE) para más detalles.

---

## Autor

Creado por: Koharu (https://github.com/koharusakuragi666XD).