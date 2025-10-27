using Domain;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Service
{
    public interface ICepService
    {
        Task<Ceps?> ConsultarCepAsync(string cep);
        Task<IEnumerable<Ceps>> GetAllCepsAsync();
        Task<ViaCepResponse> ConsultarViaCepAsync(string cep);
        Task<int> AdicionarCepAsync(string cep);
    }
}