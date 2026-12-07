namespace M10_TechExpress.Models
{
    public class ProdutoFisico : Produto
    {
        private double pesoKg;

        public double PesoKg
        {
            get { return pesoKg; }
        }

        public ProdutoFisico(string codigo, string designacao,
            double precoBase, double pesoKg)
            : base(codigo, designacao, precoBase)
        {
            this.pesoKg = pesoKg;
        }

        public override double CalcularPrecoFinal()
        {
            return precoBase + (pesoKg * 2.50);
        }
    }
}