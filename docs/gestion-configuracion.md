\# Gestión de configuración de StarleInternet



\## 1. Objetivo



Establecer un proceso organizado para controlar los cambios realizados en StarleInternet, mantener un historial de versiones y facilitar la integración segura de nuevas funcionalidades.



\## 2. Estrategia de ramas



Para organizar el desarrollo se utiliza la siguiente estructura:



\- \*\*main:\*\* contiene las versiones integradas y revisadas del proyecto.

\- \*\*develop:\*\* reúne los cambios que han sido revisados y están preparados para integrarse en la versión principal.

\- \*\*feature/semana-vii-configuracion:\*\* se utiliza para desarrollar y documentar las actividades de gestión de configuración de la Semana VII.



\## 3. Control de versiones



Se utiliza Git para registrar los cambios realizados en los archivos del proyecto y GitHub para alojar el repositorio remoto.



Los commits se crean con mensajes descriptivos que permiten identificar el propósito de cada modificación.



Ejemplo: `Documentar gestion de configuracion de StarleInternet`.



\## 4. Integración de cambios



Los cambios se integran mediante Pull Requests. Este procedimiento permite comparar ramas, revisar los archivos modificados y comprobar que los cambios pueden combinarse antes de incorporarlos.



En esta actividad se integró la rama de funcionalidad en develop y posteriormente se preparó su integración en main.



\## 5. Archivo .gitignore



Se utiliza el archivo `.gitignore` para evitar que archivos temporales, configuraciones locales y carpetas generadas durante la compilación sean incorporados al repositorio.



Entre los elementos excluidos se encuentran `.vs/`, `.vscode/`, `bin/`, `obj/`, archivos `.user` y `.suo`.



\## 6. Identificación de versiones



Se utiliza el sistema de etiquetas de Git para identificar versiones importantes del proyecto. La etiqueta permite reconocer un estado específico del código y consultar su historial.



\## 7. Importancia de la gestión de configuración



La gestión de configuración permite mantener la trazabilidad de los cambios, organizar el trabajo, reducir errores durante la integración y conservar versiones identificables del sistema.



Aunque StarleInternet se desarrolla individualmente, el uso de ramas y Pull Requests permite aplicar prácticas profesionales de control y revisión del código.

