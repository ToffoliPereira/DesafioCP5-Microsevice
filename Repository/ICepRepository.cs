using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public interface ICepRepository
    {
        Task<IEnumerable<Ceps>> GetAllCepsAsync();
        Task<int> AddCepAsync(Ceps cep);
        Task<Ceps?> GetCepByCodeAsync(string cep);
    }
}
