using examenADOCRUD1.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace examenADOCRUD1.Data
{
    public class EmpleadoData
    {
        private readonly string _cadenaCon;
        public EmpleadoData(string cadenaCon)
        {
            _cadenaCon = cadenaCon;
        }

        #region
        public async Task<List<Empleado>> ListarEmpls()
        {
            var _listaEmpls = new List<Empleado>();
            using (var conn = new SqlConnection(_cadenaCon))
            {
                await conn.OpenAsync();
                var cmd = new SqlCommand("sp_ListarEmpls", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                using (var dr = await cmd.ExecuteReaderAsync())
                {
                    while (await dr.ReadAsync())
                    {
                        _listaEmpls.Add(new Empleado
                        {
                            IdEmpleado = Convert.ToInt32(dr["idEmpleado"]),
                            NombreEmpleado = dr["nombreEmpleado"].ToString() ?? "",
                            DepartamentoRef = new Departamento
                            {
                                IdDepartamento = Convert.ToInt32(dr["idDepartamento"]),
                                NombreDepartamento = dr["nombreDepartamento"].ToString() ?? ""
                            }
                        });
                    }
                }
            }
            return _listaEmpls;
        }
        #endregion

        #region
        public async Task<List<Empleado>> ListarEmplsPorDep(int idDep)
        {
            var _listaEmplsPorDep = new List<Empleado>();
            using (var conn = new SqlConnection(_cadenaCon))
            {
                await conn.OpenAsync();
                var cmd = new SqlCommand("sp_ListaEmplsPorDep", conn);
                cmd.Parameters.AddWithValue("@idDepartamento", idDep);
                cmd.CommandType = CommandType.StoredProcedure;

                using (var dr = await cmd.ExecuteReaderAsync())
                {
                    while (await dr.ReadAsync())
                    {
                        _listaEmplsPorDep.Add(new Empleado
                        {
                            IdEmpleado = Convert.ToInt32(dr["idEmpleado"]),
                            NombreEmpleado = dr["nombreEmpleado"].ToString() ?? "",
                            DepartamentoRef = new Departamento
                            {
                                IdDepartamento = Convert.ToInt32(dr["idDepartamento"]),
                                NombreDepartamento = dr["nombreDepartamento"].ToString() ?? ""
                            }

                        });                    }
                }

            }
            return _listaEmplsPorDep;
        }
        #endregion

        #region
        public async Task<Empleado?> ObtenerEmpleado(int idEmpl)
        {
            Empleado? _empleado = null;
            using (var conn = new SqlConnection(_cadenaCon))
            {
                await conn.OpenAsync();
                var cmd = new SqlCommand("sp_ObtenerEmpl", conn);
                cmd.Parameters.AddWithValue("@idEmpleado", idEmpl);
                cmd.CommandType = CommandType.StoredProcedure;
                using (var dr = await cmd.ExecuteReaderAsync())
                {
                    if (await dr.ReadAsync())
                    {
                        _empleado = new Empleado
                        {
                            IdEmpleado = Convert.ToInt32(dr["idEmpleado"]),
                            NombreEmpleado = dr["nombreEmpleado"].ToString() ?? "",
                            DepartamentoRef = new Departamento
                            {
                                IdDepartamento = Convert.ToInt32(dr["idDepartamento"]),
                                NombreDepartamento = dr["nombreDepartamento"].ToString() ?? ""
                            }
                        };
                    }
                }
            }
            return _empleado;
        }
        #endregion

        #region
        public async Task<bool> GuardarEmpleado(Empleado empleado)
        {
            using (var conn = new SqlConnection(_cadenaCon))
            {
                await conn.OpenAsync();
                var cmd = new SqlCommand("sp_GuardarEmpleado", conn);
                cmd.Parameters.AddWithValue("@nombreEmpleado", empleado.NombreEmpleado);
                cmd.Parameters.AddWithValue("@idDepartamento", empleado.DepartamentoRef.IdDepartamento);
                cmd.CommandType = CommandType.StoredProcedure;

                var _filasAfectadas = await cmd.ExecuteNonQueryAsync();
                if (_filasAfectadas >0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }
        #endregion

        #region
        public async Task<bool> EditarEmpleado(Empleado empleado)
        {
            using (var conn = new SqlConnection(_cadenaCon))
            {
                await conn.OpenAsync();
                var cmd = new SqlCommand("sp_EditarEmpleado", conn);
                cmd.Parameters.AddWithValue("@idEmpleado",empleado.IdEmpleado);
                cmd.Parameters.AddWithValue("@nombreEmpleado",empleado.NombreEmpleado);
                cmd.Parameters.AddWithValue("@idDepartamento",empleado.DepartamentoRef.IdDepartamento);
                cmd.CommandType=CommandType.StoredProcedure;

                var _filasAfectadas =await cmd.ExecuteNonQueryAsync();
                if (_filasAfectadas > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }
        #endregion

        #region
        public async Task<bool> EliminarUsuario(int idEmpl)
        {
            using (var conn = new SqlConnection(_cadenaCon))
            {
                await conn.OpenAsync();
                var cmd = new SqlCommand("sp_EliminarEmpl",conn);
                cmd.Parameters.AddWithValue("@idEmpleado",idEmpl);
                cmd.CommandType = CommandType.StoredProcedure;

                var _filasAfectadas = await cmd.ExecuteNonQueryAsync();
                if (_filasAfectadas > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }
        #endregion
    }
}
