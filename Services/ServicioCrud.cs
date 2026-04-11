using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using YuApiGenericaCsharp.Services.Abstracciones;
using YuApiGenericaCsharp.Repositorios.Abstracciones;

namespace YuApiGenericaCsharp.Services
{
    public class ServicioCrud : IServicioCrud
    {
        private readonly IRepositorioLecturaTabla _repositorioLectura;
        private readonly IPoliticaTablasProhibidas _politicaTablasProhibidas;

        public ServicioCrud(
            IRepositorioLecturaTabla repositorioLectura,
            IPoliticaTablasProhibidas politicaTablasProhibidas)
        {
            _repositorioLectura = repositorioLectura ?? throw new ArgumentNullException(nameof(repositorioLectura));
            _politicaTablasProhibidas = politicaTablasProhibidas ?? throw new ArgumentNullException(nameof(politicaTablasProhibidas));
        }

        public async Task<IReadOnlyList<Dictionary<string, object?>>> ListarAsync(
            string nombreTabla,
            string? esquema,
            int? limite
        )
        {
            if (string.IsNullOrWhiteSpace(nombreTabla))
                throw new ArgumentException("El nombre de la tabla no puede estar vacío.", nameof(nombreTabla));

            if (!_politicaTablasProhibidas.EsTablaPermitida(nombreTabla))
                throw new UnauthorizedAccessException(
                    $"Acceso denegado: La tabla '{nombreTabla}' está restringida."
                );

            string? esquemaNormalizado = string.IsNullOrWhiteSpace(esquema) ? null : esquema.Trim();
            int? limiteNormalizado = (limite is null || limite <= 0) ? null : limite;

            var filas = await _repositorioLectura.ObtenerFilasAsync(
                nombreTabla,
                esquemaNormalizado,
                limiteNormalizado
            );

            return filas;
        }

        public async Task<IReadOnlyList<Dictionary<string, object?>>> ObtenerPorClaveAsync(
            string nombreTabla,
            string? esquema,
            string nombreClave,
            string valor
        )
        {
            if (string.IsNullOrWhiteSpace(nombreTabla))
                throw new ArgumentException("El nombre de la tabla no puede estar vacío.", nameof(nombreTabla));

            if (string.IsNullOrWhiteSpace(nombreClave))
                throw new ArgumentException("El nombre de la clave no puede estar vacío.", nameof(nombreClave));

            if (string.IsNullOrWhiteSpace(valor))
                throw new ArgumentException("El valor no puede estar vacío.", nameof(valor));

            if (!_politicaTablasProhibidas.EsTablaPermitida(nombreTabla))
                throw new UnauthorizedAccessException(
                    $"Acceso denegado: La tabla '{nombreTabla}' está restringida."
                );

            string? esquemaNormalizado = string.IsNullOrWhiteSpace(esquema) ? null : esquema.Trim();

            var filas = await _repositorioLectura.ObtenerPorClaveAsync(
                nombreTabla,
                esquemaNormalizado,
                nombreClave.Trim(),
                valor.Trim()
            );

            return filas;
        }

        public async Task<bool> CrearAsync(
            string nombreTabla,
            string? esquema,
            Dictionary<string, object?> datos,
            string? camposEncriptar = null
        )
        {
            if (string.IsNullOrWhiteSpace(nombreTabla))
                throw new ArgumentException("El nombre de la tabla no puede estar vacío.", nameof(nombreTabla));

            if (datos == null || !datos.Any())
                throw new ArgumentException("Los datos no pueden estar vacíos.", nameof(datos));

            if (!_politicaTablasProhibidas.EsTablaPermitida(nombreTabla))
                throw new UnauthorizedAccessException(
                    $"Acceso denegado: La tabla '{nombreTabla}' está restringida."
                );

            string? esquemaNormalizado = string.IsNullOrWhiteSpace(esquema) ? null : esquema.Trim();
            string? camposEncriptarNormalizados = string.IsNullOrWhiteSpace(camposEncriptar) ? null : camposEncriptar.Trim();

            return await _repositorioLectura.CrearAsync(
                nombreTabla,
                esquemaNormalizado,
                datos,
                camposEncriptarNormalizados
            );
        }

        public async Task<int> ActualizarAsync(
            string nombreTabla,
            string? esquema,
            string nombreClave,
            string valorClave,
            Dictionary<string, object?> datos,
            string? camposEncriptar = null
        )
        {
            if (string.IsNullOrWhiteSpace(nombreTabla))
                throw new ArgumentException("El nombre de la tabla no puede estar vacío.", nameof(nombreTabla));

            if (string.IsNullOrWhiteSpace(nombreClave))
                throw new ArgumentException("El nombre de la clave no puede estar vacío.", nameof(nombreClave));

            if (string.IsNullOrWhiteSpace(valorClave))
                throw new ArgumentException("El valor de la clave no puede estar vacío.", nameof(valorClave));

            if (datos == null || !datos.Any())
                throw new ArgumentException("Los datos no pueden estar vacíos.", nameof(datos));

            if (!_politicaTablasProhibidas.EsTablaPermitida(nombreTabla))
                throw new UnauthorizedAccessException(
                    $"Acceso denegado: La tabla '{nombreTabla}' está restringida."
                );

            string? esquemaNormalizado = string.IsNullOrWhiteSpace(esquema) ? null : esquema.Trim();

            return await _repositorioLectura.ActualizarAsync(
                nombreTabla,
                esquemaNormalizado,
                nombreClave.Trim(),
                valorClave.Trim(),
                datos,
                camposEncriptar
            );
        }

        public async Task<int> EliminarAsync(
            string nombreTabla,
            string? esquema,
            string nombreClave,
            string valorClave
        )
        {
            if (string.IsNullOrWhiteSpace(nombreTabla))
                throw new ArgumentException("El nombre de la tabla no puede estar vacío.", nameof(nombreTabla));

            if (string.IsNullOrWhiteSpace(nombreClave))
                throw new ArgumentException("El nombre de la clave no puede estar vacío.", nameof(nombreClave));

            if (string.IsNullOrWhiteSpace(valorClave))
                throw new ArgumentException("El valor de la clave no puede estar vacío.", nameof(valorClave));

            if (!_politicaTablasProhibidas.EsTablaPermitida(nombreTabla))
                throw new UnauthorizedAccessException(
                    $"Acceso denegado: La tabla '{nombreTabla}' está restringida."
                );

            string? esquemaNormalizado = string.IsNullOrWhiteSpace(esquema) ? null : esquema.Trim();

            return await _repositorioLectura.EliminarAsync(
                nombreTabla,
                esquemaNormalizado,
                nombreClave.Trim(),
                valorClave.Trim()
            );
        }

        public async Task<(int codigo, string mensaje)> VerificarContrasenaAsync(
            string nombreTabla,
            string? esquema,
            string campoUsuario,
            string campoContrasena,
            string valorUsuario,
            string valorContrasena
        )
        {
            if (!_politicaTablasProhibidas.EsTablaPermitida(nombreTabla))
                throw new UnauthorizedAccessException("Tabla restringida");

            string? esquemaNormalizado = string.IsNullOrWhiteSpace(esquema) ? null : esquema.Trim();

            string? hash = await _repositorioLectura.ObtenerHashContrasenaAsync(
                nombreTabla,
                esquemaNormalizado,
                campoUsuario.Trim(),
                campoContrasena.Trim(),
                valorUsuario.Trim()
            );

            if (hash == null)
                return (404, "Usuario no encontrado");

            bool ok = YuApiGenericaCsharp.Services.Utilidades.EncriptacionBCrypt.Verificar(
                valorContrasena,
                hash
            );

            return ok
                ? (200, "Credenciales válidas")
                : (401, "Contraseña incorrecta");
        }
    }
}