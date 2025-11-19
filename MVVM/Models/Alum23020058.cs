using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace ExamenSQLite23020058.MVVM.Models
{
    [Table("Alumnos")]
    public class Alum23020058
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [MaxLength(100)]
        public string Nombre { get; set; }

        [MaxLength(12)]
        public string Telefono { get; set; }

        [MaxLength(200)]
        public string Direccion { get; set; }

        public int Edad { get; set; }
    }
}