namespace M10_TechExpress.Models
{
    public class Cliente
    {
        private string nif;
        private string nome;
        private string morada;

        public string Nif
        {
            get { return nif; }
        }

        public string Nome
        {
            get { return nome; }
        }

        public string Morada
        {
            get { return morada; }
        }

        public Cliente(string nif, string nome, string morada)
        {
            this.nif = nif;
            this.nome = nome;
            this.morada = morada;
        }

        public override string ToString()
        {
            return nome;
        }
    }
}
