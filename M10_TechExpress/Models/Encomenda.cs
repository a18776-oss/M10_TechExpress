using System;
using System.Collections.Generic;

namespace M10_TechExpress.Models
{
    public class Encomenda
    {
        private int numero;
        private DateTime data;
        private Cliente cliente;
        private List<LinhaEncomenda> linhas;

        public int Numero
        {
            get { return numero; }
        }

        public DateTime Data
        {
            get { return data; }
        }

        public Cliente Cliente
        {
            get { return cliente; }
        }

        public List<LinhaEncomenda> Linhas
        {
            get { return linhas; }
        }

        public Encomenda(int numero, Cliente cliente)
        {
            this.numero = numero;
            this.cliente = cliente;
            this.data = DateTime.Now;
            this.linhas = new List<LinhaEncomenda>();
        }

        public void AdicionarLinha(LinhaEncomenda linha)
        {
            linhas.Add(linha);
        }

        public double CalcularTotal()
        {
            double total = 0;

            foreach (LinhaEncomenda linha in linhas)
            {
                total += linha.CalcularSubtotal();
            }

            return total;
        }
    }
}
