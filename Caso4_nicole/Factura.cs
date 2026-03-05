using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Caso4_nicole
{
    public class Factura
    {
        private int _numFactura;
        private DateTime _fechaFact;
        private double _montoFact;

        
        static private double acumulado;
        static private int n;

        public Factura(int numFactura, DateTime fechaFact, double montoFact)
        {
            this._numFactura = numFactura;
            this._fechaFact = fechaFact;
            this._montoFact = montoFact;

            
            acumulado += montoFact;
            n++;
        }

        public int numFactura => _numFactura;
        public DateTime fechaFact => _fechaFact;
        public double montoFact => _montoFact;

        // Métodos de cálculo
        public int totalFacturas() => n;

        public double calculaTotalSubtotal() => acumulado;

        public double calculaComision()
        {
            return 0.12 * calculaTotalSubtotal();
        }
    }
}
