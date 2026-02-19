using examenADOCRUD1.Models;
using Microsoft.Data.SqlClient;
using System.Data;
namespace examenADOCRUD1.Data
{
    public class DepartamentoData
    {
        private readonly string _cadenaCon;
        public DepartamentoData(string cadenaCon)
        {
            _cadenaCon = cadenaCon;
        }

        public async Task<List<Departamento>> ListarDeptos()
        {
            var _listaDeptos = new List<Departamento>();
            using (var conn = new SqlConnection(_cadenaCon))
            {
                await conn.OpenAsync();
                var cmd = new SqlCommand("sp_ListarDeps", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                using (var dr = await cmd.ExecuteReaderAsync())
                {
                    while (await dr.ReadAsync())
                    {
                        _listaDeptos.Add(new Departamento
                        {

                            IdDepartamento = Convert.ToInt32(dr["idDepartamento"]),
                            NombreDepartamento = dr["nombreDepartamento"].ToString() ?? ""

                        });
                    }
                }
            }
            return _listaDeptos;
        }
    }
}
