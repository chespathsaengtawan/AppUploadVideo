using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Oracle.ManagedDataAccess.Client;

namespace AppUploadVideo
{
    public class BSM
    {

        public OracleConnection conn()
        {
            //var connectionString = "USER ID=BSMUSERU2A;PASSWORD=U2a2$ypwd;DATA SOURCE=10.151.25.145:1521/BSM;";
            // create connection
            OracleConnection con = new OracleConnection();

            // create connection string using builder
            OracleConnectionStringBuilder ocsb = new OracleConnectionStringBuilder();
            //ocsb.Add()
            ocsb.Password = "U2a2$ypwd";
            ocsb.UserID = "BSMUSERU2A";
            ocsb.DataSource = "10.151.25.145:1521/BSM";

            // connect
            con.ConnectionString = ocsb.ConnectionString;
            con.Open();

            using (var command = con.CreateCommand())
            {
                command.CommandText = "ALTER SESSION SET NLS_DATE_FORMAT='YYYY-MM-DD HH24:MI:SS'";
                command.ExecuteNonQuery();
            }

            return con;
        }

        public OracleDataReader GetDateShift(string datefile, string shiftid)
        {
            OracleCommand cmd = conn().CreateCommand();
            string sql = "SELECT " +
                        "D.TYPE_ID " +
                        ",D.CALEND_CODE " +
                        ",D.SYS_SHIFT " +
                        ",D.PROD_SHIFT " +
                        ",D.START_TIME " +
                        ",D.END_TIME " +
                        ",D.YEAR " +
                        ",D.QTR_NO " +
                        ",D.MONTH_NO " +
                        ",D.WEEK " +
                        ",D.DAY " +
                        ",D.START_DATE " +
                        ",D.END_DATE " +
                        ",CASE WHEN D.SYS_SHIFT = 4 THEN 'NIGHT' ELSE 'DAY' END AS SHIFT_NAME " +
                        ",TO_CHAR(D.START_DATE, 'yyyy-mm-dd') AS UTL_START_DATE " +
                        ",TO_CHAR(D.END_DATE, 'yyyy-mm-dd') AS UTL_END_DATE " +
                        ",TO_CHAR(D.END_DATE, 'dd MON yyyy') AS UTL_DATE " +
                        "FROM ACTLV_CALENDAR_SHIFT_NEW D " +
                        "WHERE TO_CHAR(D.END_DATE, 'yyyy-mm-dd') = :DATE_FILE " +
                        "AND CASE WHEN D.SYS_SHIFT = 4 THEN 'N' ELSE 'D' END = :SHIFTID " +
                        "AND D.calend_code = 'UTL' " +
                        "AND D.type_id = '2' ";

            //DateTime dt = DateTime.ParseExact(datefile, "yyyyMMddHHmmss", null);
            //string formatted = dt.ToString("yyyy-MM-dd HH:mm:ss");

            cmd.CommandText = sql;
            cmd.Parameters.Add(new OracleParameter("DATE_FILE", datefile));
            cmd.Parameters.Add(new OracleParameter("SHIFTID", shiftid));
            var reader = cmd.ExecuteReader();
            return reader;
        }
    }
}
