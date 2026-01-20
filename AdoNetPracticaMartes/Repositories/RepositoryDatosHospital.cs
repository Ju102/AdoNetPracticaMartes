using Microsoft.Data.SqlClient;
using Microsoft.Data;
using System;
using System.Data;
using System.Collections.Generic;
using System.Text;
using AdoNetPracticaMartes.Helpers;
using Microsoft.Extensions.Configuration;
using AdoNetPracticaMartes.Models;

#region STORED PROCEDURES
/* Conseguir lista de hospitales
  create procedure SP_GET_ALL_HOSPITALES
  as
  select NOMBRE from HOSPITAL
  go
*/

/* Conseguir datos de plantilla de un hospital
create procedure SP_PLANTILLA_HOSPITAL_OUT
(@nombre NVARCHAR(50), @suma INT OUT, @media INT OUT, @numpersonas INT OUT)
as
	declare @cod INT
	
	select @cod = HOSPITAL_COD from HOSPITAL where NOMBRE = @nombre

	-- Consultas
	select APELLIDO, FUNCION as OCUPACION, SALARIO from PLANTILLA where HOSPITAL_COD = @cod
	union
	select APELLIDO, ESPECIALIDAD as OCUPACION, SALARIO from DOCTOR where HOSPITAL_COD = @cod

	-- Datos a devolver
select @suma = ISNULL(SUM(SALARIO), 0), @media = ISNULL(AVG(SALARIO), 0), @numpersonas = COUNT(*)
    from
        (select SALARIO from PLANTILLA where HOSPITAL_COD = @cod
        union ALL
        select SALARIO from DOCTOR where HOSPITAL_COD = @cod) as PersonalTotal
go
*/

/* ALT. para conseguir datos de plantilla de un hospital
create view V_PLANTILLA_HOSPITAL
as
	select APELLIDO, ESPECIALIDAD as OCUPACION, SALARIO, HOSPITAL_COD from DOCTOR 
	UNION 
	select APELLIDO, FUNCION, SALARIO, HOSPITAL_COD from PLANTILLA 
go

create procedure SP_V_PLANTILLA_HOSPITAL_OUT
(@nombre NVARCHAR(50), @suma INT OUT, @media INT OUT, @numpersonas INT OUT)
as
	declare @cod INT
	declare @numdoctores INT
	declare @numplantilla INT
	
	select @cod = HOSPITAL_COD from HOSPITAL where NOMBRE = @nombre
	select @numdoctores = COUNT(DOCTOR_NO) from DOCTOR where HOSPITAL_COD = @cod

	-- Consultas
	select * from V_PLANTILLA_HOSPITAL where HOSPITAL_COD = @cod

	-- Datos a devolver
	select @suma = isnull(SUM(SALARIO), 0) , @media = isnull(AVG(SALARIO),0), @numpersonas = COUNT(*)
		from V_PLANTILLA_HOSPITAL where HOSPITAL_COD=@cod 
go
*/
#endregion

namespace AdoNetPracticaMartes.Repositories
{
    public class RepositoryDatosHospital
    {
        private SqlConnection cn;
        private SqlCommand com;
        private SqlDataReader reader;

        public RepositoryDatosHospital()
        {
            IConfigurationRoot config = HelperConfiguration.GetConfiguration();
            string connectionString = config.GetConnectionString("sqlLocalTajamar");
            this.cn = new SqlConnection(connectionString);
            this.com = new SqlCommand();
            this.com.Connection = this.cn;
        }

        public async Task<List<string>> GetHospitalesAsync()
        {
            List<string> hospitales = new List<string>();
            string sql = "SP_GET_ALL_HOSPITALES";

            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;

            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();

            while (await this.reader.ReadAsync())
            {
                string hospital = this.reader["NOMBRE"].ToString();
                hospitales.Add(hospital);
            }

            await this.reader.CloseAsync();
            await this.cn.CloseAsync();

            return hospitales;
        }

        public async Task<DatosHospital> GetDatosHospitalByNombreAsync(string nombreHospital)
        {
            DatosHospital datos = new DatosHospital();
            string sql = "SP_V_PLANTILLA_HOSPITAL_OUT";

            // Parametros de entrada
            SqlParameter paramNombreHospital = new SqlParameter();
            paramNombreHospital.ParameterName = "@nombre";
            paramNombreHospital.Value = nombreHospital;
            this.com.Parameters.Add(paramNombreHospital);

            // Parametros de salida
            SqlParameter paramSuma = new SqlParameter();
            paramSuma.Direction = ParameterDirection.Output;
            paramSuma.ParameterName = "@suma";
            paramSuma.Value = 0;
            this.com.Parameters.Add(paramSuma);

            SqlParameter paramMedia = new SqlParameter();
            paramMedia.Direction = ParameterDirection.Output;
            paramMedia.ParameterName = "@media";
            paramMedia.Value = 0;
            this.com.Parameters.Add(paramMedia);

            SqlParameter paramPersonas = new SqlParameter();
            paramPersonas.Direction = ParameterDirection.Output;
            paramPersonas.ParameterName = "@numpersonas";
            paramPersonas.Value = 0;
            this.com.Parameters.Add(paramPersonas);

            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;

            await this.cn.OpenAsync();

            this.reader = await this.com.ExecuteReaderAsync();

            while (await this.reader.ReadAsync())
            {
                string apellido = this.reader["APELLIDO"].ToString();
                string ocupacion = this.reader["OCUPACION"].ToString();
                string salario = this.reader["SALARIO"].ToString();
                datos.DatosEmpleadoHospital.Add(apellido + " - " + ocupacion + " - " + salario);
            }

            await this.reader.CloseAsync();

            datos.SumaSalarial = int.Parse(paramSuma.Value.ToString());
            datos.MediaSalarial = int.Parse(paramMedia.Value.ToString());
            datos.NumeroPersonas = int.Parse(paramPersonas.Value.ToString());

            await this.cn.CloseAsync();
            this.com.Parameters.Clear();

            return datos;

        }
    }
}
