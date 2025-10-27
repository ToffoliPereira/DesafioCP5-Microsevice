using Domain;
using Repository;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace Service
{
    public class CepService : ICepService
    {
        private readonly ICepRepository _cepRepository;
        private readonly ICacheService _cacheService;

        public CepService(ICepRepository cepRepository, ICacheService cacheService)
        {
            _cepRepository = cepRepository;
            _cacheService = cacheService;
        }

        // Consulta no cache, depois banco
        public async Task<Ceps?> ConsultarCepAsync(string cep)
        {
            if (string.IsNullOrWhiteSpace(cep))
                throw new ArgumentException("Insira o CEP.", nameof(cep));

            // Verifica cache
            var cepCache = await _cacheService.GetAsync(cep);
            if (cepCache != null)
            {
                return JsonSerializer.Deserialize<Ceps>(cepCache);
            }

            // Verifica banco
            var cepDb = await _cepRepository.GetCepByCodeAsync(cep);
            if (cepDb != null)
            {
                var serializedCep = JsonSerializer.Serialize(cepDb);
                await _cacheService.SetAsync(cep, serializedCep, TimeSpan.FromHours(1));
            }

            return cepDb;
        }

        public async Task<IEnumerable<Ceps>> GetAllCepsAsync()
        {
            return await _cepRepository.GetAllCepsAsync();
        }

        // Consulta o ViaCEP e retorna os dados completos
        public async Task<ViaCepResponse> ConsultarViaCepAsync(string cep)
        {
            using var httpClient = new HttpClient();

            var cepLimpo = cep.Replace("-", "").Trim();
            var url = $"https://viacep.com.br/ws/{cepLimpo}/json/";

            var response = await httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var viaCepResponse = JsonSerializer.Deserialize<ViaCepResponse>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (viaCepResponse == null || viaCepResponse.Erro)
                throw new ArgumentException("CEP não encontrado no ViaCEP.");

            return viaCepResponse;
        }

        // Novo método para adicionar CEP completo
        public async Task<int> AdicionarCepAsync(string cep)
        {
            // Consulta ViaCEP
            var viaCep = await ConsultarViaCepAsync(cep);

            var cepObj = new Ceps
            {
                Cep = viaCep.Cep.Replace("-", "").Trim(),
                Logradouro = viaCep.Logradouro,
                Complemento = viaCep.Complemento,
                Bairro = viaCep.Bairro,
                Localidade = viaCep.Localidade,
                Uf = viaCep.Uf,
                Ibge = viaCep.Ibge,
                Gia = viaCep.Gia,
                Ddd = viaCep.Ddd,
                Siafi = viaCep.Siafi,
                DataConsulta = DateTime.UtcNow
            };

            return await _cepRepository.AddCepAsync(cepObj);
        }
    }
}
