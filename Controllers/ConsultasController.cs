using Microsoft.AspNetCore.Mvc;
using YuApiGenericaCsharp.Services;

namespace YuApiGenericaCsharp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConsultasController : ControllerBase
    {
        private readonly ServicioConsultas _servicio;
        public ConsultasController(ServicioConsultas servicio)
        {
            _servicio = servicio;
        }

        [HttpGet("test")]
        public async Task<IActionResult> Test()
        {
            try
            {
                var res = await _servicio.EjecutarConsultaAsync("SELECT 1 AS Value");
                return Ok(res);
            }
            catch (Exception ex)
            {
                return Problem(detail: ex.Message, statusCode: 500);
            }
        }

        [HttpPost("consulta")]
        public async Task<IActionResult> EjecutarConsulta([FromBody] Models.ConsultaRequest req)
        {
            var sql = req?.Sql;
            if (string.IsNullOrWhiteSpace(sql)) return BadRequest("SQL is required in JSON body: { \"sql\": \"SELECT ...\" }");
            // Common mistake in Swagger UI: leaving default example value "string"
            if (sql.Trim().ToLowerInvariant() == "string") return BadRequest("Replace the default 'string' example with your SQL. Example body: { \"sql\": \"SELECT 1\" }");
            try
            {
                var res = await _servicio.EjecutarConsultaAsync(sql);
                return Ok(res);
            }
            catch (Exception ex)
            {
                return Problem(detail: ex.Message, statusCode: 500);
            }
        }
    }
}
