namespace M10_TechExpress.Models
{
    public class ProdutoDigital : Produto
    {
        private double tamanhoMB;

        public double TamanhoMB
        {
            get { return tamanhoMB; }
        }

        public ProdutoDigital(string codigo, string designacao,
            double precoBase, double tamanhoMB)
            : base(codigo, designacao, precoBase)
        {
            this.tamanhoMB = tamanhoMB;
        }

        public override double CalcularPrecoFinal()
        {
            return precoBase * 0.90;
        }
    }
}
