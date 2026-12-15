using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppUtn.Entidades
{
    public class FacturaDetalle
    {
        [Key]
        public int Id { get; set; } //PK
        public int Cantidad { get; set; }
        public double PrecioUnitario { get; set; }
        public double Suntotal { get; set; }
        public double Iva { get; set; }
        public double Total { get; set; }
        public int FacturaId { get; set; } //FK
        public int ProductoId { get; set; } //FK

        public Factura? Factura { get; set; }//NAVIGATION PROPERTY

        public Producto? Producto { get; set; }//NAVIGATION PROPERTY
    }
}
