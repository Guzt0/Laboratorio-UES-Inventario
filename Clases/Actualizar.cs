using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace Laboratorio_UES_Inventario
{
    class Actualizar
    {
        bdLaboratorioUESDataContext bd = new bdLaboratorioUESDataContext();
        public DataTable Actualizar_gridview(String consulta)
        {
            string maquinaActual = Environment.MachineName;
            bd.Connection.ConnectionString = "Data Source=" + maquinaActual + "\\SQLEXPRESS;Initial Catalog=LaboratorioUES;Integrated Security=True";
            SqlDataAdapter adap = new SqlDataAdapter(consulta, bd.Connection.ConnectionString);
            DataTable tabla = new DataTable();
            adap.Fill(tabla);
            return tabla;
        }
    }
}
