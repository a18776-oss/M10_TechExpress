namespace M10_TechExpress.Models
{
    public class LinhaEncomenda
    {
        private Produto produto;
        private int quantidade;

        public Produto Produto
        {
            get { return produto; }
        }

        public int Quantidade
        {
            get { return quantidade; }
        }

        public LinhaEncomenda(Produto produto, int quantidade)
        {
            this.produto = produto;
            this.quantidade = quantidade;
        }

        public double CalcularSubtotal()
        {
            return produto.CalcularPrecoFinal() * quantidade;
        }
    }
}
