using System.Collections.Generic;
using System.Threading.Tasks;

namespace YuApiGenericaCsharp.Abstractions
{
    public interface IRepositorioConsultas
    {
        Task<List<Dictionary<string, object>>> EjecutarConsultaAsync(string sql);
    }
}
