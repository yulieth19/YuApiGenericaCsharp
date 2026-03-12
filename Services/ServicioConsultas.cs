using YuApiGenericaCsharp.Abstractions;

namespace YuApiGenericaCsharp.Services
{
    public class ServicioConsultas
    {
        private readonly IRepositorioConsultas _repo;
        public ServicioConsultas(IRepositorioConsultas repo)
        {
            _repo = repo;
        }

        public Task<List<Dictionary<string, object>>> EjecutarConsultaAsync(string sql)
        {
            return _repo.EjecutarConsultaAsync(sql);
        }
    }
}
