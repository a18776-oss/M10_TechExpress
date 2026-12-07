namespace M10_TechExpress.Models
{
    public class Produto
    {
        protected string codigo;
        protected string designacao;
        protected double precoBase;

        public string Codigo
        {
            get { return codigo; }
        }

        public string Designacao
        {
            get { return designacao; }
        }

        public double PrecoBase
        {
            get { return precoBase; }
        }

        public Produto(string codigo, string designacao, double precoBase)
        {
            this.codigo = codigo;
            this.designacao = designacao;
            this.precoBase = precoBase;
        }

        public virtual double CalcularPrecoFinal()
        {
            return precoBase;
        }

        public override string ToString()
        {
            return designacao;
        }
    }
}