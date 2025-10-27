using Dapper;
using Domain;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Repository
{
    public class CepRepository : ICepRepository
    {
        private readonly MySqlConnection _connection;

        public CepRepository(string connectionString)
        {
            _connection = new MySqlConnection(connectionString);
        }

        public async Task<IEnumerable<Ceps>> GetAllCepsAsync()
        {
            await _connection.OpenAsync();
            try
            {
                string sql = @"
                    SELECT Id, Cep, Logradouro, Complemento, Bairro, Localidade, Uf, Ibge, Gia, Ddd, Siafi, DataConsulta
                    FROM Ceps;
                ";
                return await _connection.QueryAsync<Ceps>(sql);
            }
            finally
            {
                await _connection.CloseAsync();
            }
        }

        public async Task<int> AddCepAsync(Ceps cep)
        {
            if (cep == null)
                throw new ArgumentNullException(nameof(cep), "CEP inválido.");

            // Normaliza CEP
            cep.Cep = cep.Cep.Replace("-", "").Trim();

            await _connection.OpenAsync();
            try
            {
                string sql = @"
                    INSERT INTO Ceps 
                        (Cep, Logradouro, Complemento, Bairro, Localidade, Uf, Ibge, Gia, Ddd, Siafi, DataConsulta)
                    VALUES
                        (@Cep, @Logradouro, @Complemento, @Bairro, @Localidade, @Uf, @Ibge, @Gia, @Ddd, @Siafi, @DataConsulta);
                    SELECT LAST_INSERT_ID();
                ";
                return await _connection.ExecuteScalarAsync<int>(sql, cep);
            }
            finally
            {
                await _connection.CloseAsync();
            }
        }

        public async Task<Ceps?> GetCepByCodeAsync(string cep)
        {
            if (string.IsNullOrWhiteSpace(cep))
                throw new ArgumentException("Insira o CEP.", nameof(cep));

            var cepLimpo = cep.Replace("-", "").Trim();

            await _connection.OpenAsync();
            try
            {
                string sql = @"
                    SELECT Id, Cep, Logradouro, Complemento, Bairro, Localidade, Uf, Ibge, Gia, Ddd, Siafi, DataConsulta
                    FROM Ceps
                    WHERE Cep = @Cep
                    LIMIT 1;
                ";
                return await _connection.QueryFirstOrDefaultAsync<Ceps>(sql, new { Cep = cepLimpo });
            }
            finally
            {
                await _connection.CloseAsync();
            }
        }
    }
}
