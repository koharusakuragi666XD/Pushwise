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

> Próximamente: explicación detallada de comandos y recomendaciones.

---

## Características

### Guía contextual

Antes de ejecutar una operación, Pushwise intentará explicar:

- Qué hace el comando.
- Por qué puede ser necesario.
- Qué riesgos tiene.
- Qué debería revisar antes de continuar.

### “What does this do?”

Una explicación clara y breve para entender qué hace cada acción:

```text
git push
```

```text
Envía tus commits locales al repositorio remoto.

Puede fallar si el remoto tiene cambios que todavía no tienes
localmente. Primero conviene sincronizar el repositorio.
```

### “What should I do?”

Cuando el estado del repositorio sea problemático o confuso, Pushwise podrá recomendar el siguiente paso:

```text
Tu rama está detrás del remoto.
Haz git pull antes de publicar nuevos cambios.
```

### Comprobaciones de seguridad

Pushwise está pensado para detectar situaciones riesgosas antes de ejecutarlas, por ejemplo:

- Advertir si `.env` no está incluido en `.gitignore`.
- Impedir o advertir antes de hacer `git push` si existen archivos sensibles.
- Explicar los riesgos de subir archivos o commits por error.
- Detectar estados inesperados del repositorio.

### Interfaz diseñada para aprender

- Navegación desde la terminal.
- Mensajes en español.
- Acciones más difíciles de ejecutar por accidente.
- Explicaciones cercanas a cada operación.
- Funciones pensadas para principiantes y usuarios ocasionales.

---

## Estado del proyecto

> 🚧 Pushwise se encuentra en una fase temprana de desarrollo.

La idea ya está definida y existe una base funcional, pero varias funciones importantes siguen en construcción. Este repositorio sirve también como espacio para probar la experiencia de una TUI más educativa y segura.

---

## Tecnologías

- [.NET 10](https://dotnet.microsoft.com/)
- C#
- [Terminal.Gui](https://github.com/gui-cs/Terminal.Gui)
- Git mediante procesos locales

---

## Requisitos

Antes de usar Pushwise necesitas:

- .NET SDK 10
- Git instalado y disponible en el `PATH`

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

Pushwise abrirá una interfaz terminal con la información del repositorio y las acciones disponibles.

---

## Acciones previstas

Las siguientes funciones forman parte de la experiencia que se quiere construir:

- [ ] Estado completo del repositorio.
- [ ] Explicación antes de ejecutar comandos.
- [ ] Recomendaciones según el estado actual.
- [ ] Advertencia antes de añadir archivos sensibles.
- [ ] Comprobación de `.gitignore`.
- [ ] Prevención de `git push` inseguro.
- [ ] Asistente para `git init`.
- [ ] Recordatorios antes de hacer `git push`.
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
- Glosario integrado de términos Git.
- Simulador donde practicar acciones sin modificar el repositorio.

### Seguridad

- Detectar claves privadas y tokens.
- Comprobaciones personalizables para cada repositorio.
- Confirmaciones específicas antes de operaciones destructivas.
- Avisos antes de publicar archivos ignorados accidentalmente.
- Análisis del estado del remoto antes de enviar commits.

### Automatización

- Recordatorio automático de `git pull`.
- Flujo guiado para crear ramas.
- Combinación segura de sincronización y publicación.
- Resolución básica de conflictos.
- Plantillas para commits.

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

## Autor

Creado por: Koharu (https://github.com/koharusakuragi666XD).
