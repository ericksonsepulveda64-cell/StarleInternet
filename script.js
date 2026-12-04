
// StarleInternet - Interactividad de la Fase 2

// Normaliza textos para buscar con o sin tildes.
function normalizarTexto(texto) {
  return texto
    .trim()
    .toLocaleLowerCase("es")
    .normalize("NFD")
    .replace(/[\u0300-\u036f]/g, "");
}

// Valida que un campo obligatorio tenga contenido.
function validarCampo(campo, mensaje) {
  const valor = campo.value.trim();
  const valido = valor.length > 0;

  mostrarMensaje(
    campo,
    valido ? "" : mensaje,
    valido ? "correcto" : "error"
  );

  return valido;
}

// Comprueba que el correo tenga una estructura válida.
function validarCorreo(campo) {
  const correo = campo.value.trim();
  const patron = /^[^\s@]+@[^\s@]+\.[^\s@]{2,}$/;
  const valido = patron.test(correo);

  mostrarMensaje(
    campo,
    valido ? "" : "Escribe un correo válido, por ejemplo: cliente@correo.com.",
    valido ? "correcto" : "error"
  );

  return valido;
}

// Muestra el resultado de la validación.
function mostrarMensaje(campo, mensaje, tipo) {
  const contenedor = campo.parentElement.querySelector(".mensaje-error");

  if (contenedor) {
    contenedor.textContent = mensaje;
    contenedor.classList.toggle(
      "visible",
      tipo === "error" && mensaje !== ""
    );
  }

  campo.classList.toggle(
    "campo-invalido",
    tipo === "error" && mensaje !== ""
  );

  campo.setAttribute(
    "aria-invalid",
    tipo === "error" && mensaje !== "" ? "true" : "false"
  );
}

// Filtra clientes por nombre, teléfono o estado.
function filtrarClientes(termino, elementos, aviso) {
  const busqueda = normalizarTexto(termino);
  let encontrados = 0;

  elementos.forEach((elemento) => {
    const contenido = normalizarTexto(elemento.textContent);
    const coincide = contenido.includes(busqueda);

    elemento.hidden = !coincide;

    if (coincide) {
      encontrados++;
    }
  });

  if (aviso) {
    aviso.textContent = encontrados === 0
      ? "No se encontraron clientes con ese criterio."
      : encontrados + (
          encontrados === 1
            ? " cliente encontrado."
            : " clientes encontrados."
        );
  }

  return encontrados;
}

// Configura la validación del formulario.
const formulario = document.querySelector("#formularioCliente");

if (formulario) {
  const nombre = formulario.querySelector("#nombre");
  const apellido = formulario.querySelector("#apellido");
  const telefono = formulario.querySelector("#telefono");
  const correo = formulario.querySelector("#correo");
  const resultado = formulario.querySelector("#resultadoFormulario");

  formulario.addEventListener("submit", (evento) => {
    evento.preventDefault();

    const nombreValido = validarCampo(
      nombre,
      "El nombre es obligatorio."
    );

    const apellidoValido = validarCampo(
      apellido,
      "El apellido es obligatorio."
    );

    const telefonoValido = validarCampo(
      telefono,
      "El teléfono es obligatorio."
    );

    const correoValido =
      validarCampo(correo, "El correo electrónico es obligatorio.") &&
      validarCorreo(correo);

    if (
      nombreValido &&
      apellidoValido &&
      telefonoValido &&
      correoValido
    ) {
      resultado.textContent =
        "¡Validación completada! Los datos del formulario son correctos. Esta práctica todavía no guarda información en una base de datos.";

      resultado.className = "resultado-formulario exito";

      formulario.reset();

      formulario.querySelectorAll(".mensaje-error").forEach((mensaje) => {
        mensaje.textContent = "";
        mensaje.classList.remove("visible");
      });

      formulario.querySelectorAll("input").forEach((campo) => {
        campo.classList.remove("campo-invalido");
        campo.setAttribute("aria-invalid", "false");
      });
    } else {
      resultado.textContent =
        "Revisa los campos señalados antes de continuar.";

      resultado.className = "resultado-formulario error-general";
    }
  });

  [nombre, apellido, telefono, correo].forEach((campo) => {
    campo.addEventListener("input", () => {
      if (campo === correo) {
        if (campo.value.trim() !== "") {
          validarCorreo(campo);
        } else {
          validarCampo(
            campo,
            "El correo electrónico es obligatorio."
          );
        }
      } else {
        const etiquetas = {
          nombre: "El nombre es obligatorio.",
          apellido: "El apellido es obligatorio.",
          telefono: "El teléfono es obligatorio."
        };

        validarCampo(campo, etiquetas[campo.id]);
      }
    });
  });
}

// Configura el filtro de clientes.
const buscadorClientes = document.querySelector("#buscadorClientes");

if (buscadorClientes) {
  const filasClientes = Array.from(
    document.querySelectorAll("#listaClientes .cliente-item")
  );

  const avisoFiltro = document.querySelector("#avisoFiltro");

  buscadorClientes.addEventListener("input", () => {
    filtrarClientes(
      buscadorClientes.value,
      filasClientes,
      avisoFiltro
    );
  });
}
