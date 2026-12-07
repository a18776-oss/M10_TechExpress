
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using M10_TechExpress.Models;

namespace M10_TechExpress
{
    public partial class Form1 : Form
    {
        // Listas da aplicação
        List<Cliente> clientes = new List<Cliente>();
        List<Produto> produtos = new List<Produto>();
        List<Encomenda> encomendas = new List<Encomenda>();

        Encomenda encomendaAtual;
        int numeroEncomenda = 1;

        // Controlos dos clientes
        TextBox txtNif = new TextBox();
        TextBox txtNome = new TextBox();
        TextBox txtMorada = new TextBox();
        DataGridView dgvClientes = new DataGridView();

        // Controlos dos produtos
        TextBox txtCodigo = new TextBox();
        TextBox txtDesignacao = new TextBox();
        TextBox txtPreco = new TextBox();
        TextBox txtPeso = new TextBox();
        TextBox txtTamanho = new TextBox();
        ComboBox cmbTipoProduto = new ComboBox();
        DataGridView dgvProdutos = new DataGridView();

        // Controlos das encomendas
        ComboBox cmbCliente = new ComboBox();
        ComboBox cmbProduto = new ComboBox();
        TextBox txtQuantidade = new TextBox();
        DataGridView dgvLinhas = new DataGridView();
        DataGridView dgvHistorico = new DataGridView();
        Label lblTotal = new Label();

        public Form1()
        {
            InitializeComponent();

            this.Text = "TechExpress | Gestão";
            this.Size = new Size(1100, 700);
            this.MinimumSize = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.Font = new Font("Segoe UI", 10);
            this.ForeColor = Color.FromArgb(31, 41, 55);

            CriarInterface();
        }

        // --------------------------------
        // INTERFACE PRINCIPAL
        // --------------------------------

        private void CriarInterface()
        {
            TabControl abas = new TabControl();
            abas.Dock = DockStyle.Fill;
            abas.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            abas.BackColor = Color.White;

            TabPage tabClientes = new TabPage("Clientes");
            TabPage tabProdutos = new TabPage("Produtos");
            TabPage tabEncomendas = new TabPage("Encomendas");

            tabClientes.BackColor = Color.FromArgb(241, 245, 249);
            tabProdutos.BackColor = Color.FromArgb(241, 245, 249);
            tabEncomendas.BackColor = Color.FromArgb(241, 245, 249);

            CriarAbaClientes(tabClientes);
            CriarAbaProdutos(tabProdutos);
            CriarAbaEncomendas(tabEncomendas);

            abas.TabPages.Add(tabClientes);
            abas.TabPages.Add(tabProdutos);
            abas.TabPages.Add(tabEncomendas);

            this.Controls.Add(abas);
        }

        // --------------------------------
        // CLIENTES
        // --------------------------------

        private void CriarAbaClientes(TabPage tab)
        {
            FlowLayoutPanel painel = new FlowLayoutPanel();
            painel.Dock = DockStyle.Top;
            painel.Height = 125;
            painel.Padding = new Padding(15);
            painel.BackColor = Color.White;

            txtNif.Width = 100;
            txtNome.Width = 150;
            txtMorada.Width = 200;

            ConfigurarCampo(txtNif);
            ConfigurarCampo(txtNome);
            ConfigurarCampo(txtMorada);

            Button btnAdicionar = new Button();
            btnAdicionar.Text = "Registar Cliente";
            ConfigurarBotao(btnAdicionar);
            btnAdicionar.Click += BtnAdicionarCliente_Click;

            painel.Controls.Add(CriarEtiqueta("NIF:"));
            painel.Controls.Add(txtNif);

            painel.Controls.Add(CriarEtiqueta("Nome:"));
            painel.Controls.Add(txtNome);

            painel.Controls.Add(CriarEtiqueta("Morada:"));
            painel.Controls.Add(txtMorada);

            painel.Controls.Add(btnAdicionar);

            ConfigurarGrelha(dgvClientes);

            dgvClientes.Columns.Add("NIF", "NIF");
            dgvClientes.Columns.Add("Nome", "Nome");
            dgvClientes.Columns.Add("Morada", "Morada");

            dgvClientes.Dock = DockStyle.Fill;

            tab.Controls.Add(dgvClientes);
            tab.Controls.Add(painel);
        }

        private void BtnAdicionarCliente_Click(object sender, EventArgs e)
        {
            if (txtNif.Text.Trim() == "")
            {
                MessageBox.Show("Introduza o NIF do cliente.");
                return;
            }

            if (txtNome.Text.Trim() == "")
            {
                MessageBox.Show("Introduza o nome do cliente.");
                return;
            }

            if (txtMorada.Text.Trim() == "")
            {
                MessageBox.Show("Introduza a morada do cliente.");
                return;
            }

            Cliente cliente = new Cliente(
                txtNif.Text,
                txtNome.Text,
                txtMorada.Text
            );

            clientes.Add(cliente);

            dgvClientes.Rows.Add(
                cliente.Nif,
                cliente.Nome,
                cliente.Morada
            );

            cmbCliente.Items.Add(cliente);

            txtNif.Clear();
            txtNome.Clear();
            txtMorada.Clear();

            MessageBox.Show("Cliente registado com sucesso!");
        }

        // --------------------------------
        // PRODUTOS
        // --------------------------------

        private void CriarAbaProdutos(TabPage tab)
        {
            FlowLayoutPanel painel = new FlowLayoutPanel();
            painel.Dock = DockStyle.Top;
            painel.Height = 155;
            painel.Padding = new Padding(15);
            painel.BackColor = Color.White;

            txtCodigo.Width = 75;
            txtDesignacao.Width = 120;
            txtPreco.Width = 75;
            txtPeso.Width = 70;
            txtTamanho.Width = 75;

            ConfigurarCampo(txtCodigo);
            ConfigurarCampo(txtDesignacao);
            ConfigurarCampo(txtPreco);
            ConfigurarCampo(txtPeso);
            ConfigurarCampo(txtTamanho);

            cmbTipoProduto.Width = 110;
            cmbTipoProduto.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbTipoProduto.Items.Add("Físico");
            cmbTipoProduto.Items.Add("Digital");
            cmbTipoProduto.SelectedIndex = 0;

            ConfigurarCombo(cmbTipoProduto);

            Button btnAdicionar = new Button();
            btnAdicionar.Text = "Registar Produto";
            ConfigurarBotao(btnAdicionar);
            btnAdicionar.Click += BtnAdicionarProduto_Click;

            painel.Controls.Add(CriarEtiqueta("Código:"));
            painel.Controls.Add(txtCodigo);

            painel.Controls.Add(CriarEtiqueta("Designação:"));
            painel.Controls.Add(txtDesignacao);

            painel.Controls.Add(CriarEtiqueta("Preço:"));
            painel.Controls.Add(txtPreco);

            painel.Controls.Add(CriarEtiqueta("Tipo:"));
            painel.Controls.Add(cmbTipoProduto);

            painel.Controls.Add(CriarEtiqueta("Peso (kg):"));
            painel.Controls.Add(txtPeso);

            painel.Controls.Add(CriarEtiqueta("Tamanho (MB):"));
            painel.Controls.Add(txtTamanho);

            painel.Controls.Add(btnAdicionar);

            ConfigurarGrelha(dgvProdutos);

            dgvProdutos.Columns.Add("Codigo", "Código");
            dgvProdutos.Columns.Add("Designacao", "Designação");
            dgvProdutos.Columns.Add("Tipo", "Tipo");
            dgvProdutos.Columns.Add("PrecoBase", "Preço Base");
            dgvProdutos.Columns.Add("PrecoFinal", "Preço Final");

            dgvProdutos.Dock = DockStyle.Fill;

            tab.Controls.Add(dgvProdutos);
            tab.Controls.Add(painel);
        }

        private void BtnAdicionarProduto_Click(object sender, EventArgs e)
        {
            double preco;
            double valorExtra;

            if (txtCodigo.Text.Trim() == "" ||
                txtDesignacao.Text.Trim() == "")
            {
                MessageBox.Show("Preencha o código e a designação.");
                return;
            }

            if (!double.TryParse(txtPreco.Text, out preco) || preco < 0)
            {
                MessageBox.Show("Introduza um preço válido.");
                return;
            }

            Produto produto;

            if (cmbTipoProduto.SelectedIndex == 0)
            {
                if (!double.TryParse(txtPeso.Text, out valorExtra) ||
                    valorExtra <= 0)
                {
                    MessageBox.Show("Introduza um peso válido.");
                    return;
                }

                produto = new ProdutoFisico(
                    txtCodigo.Text,
                    txtDesignacao.Text,
                    preco,
                    valorExtra
                );
            }
            else
            {
                if (!double.TryParse(txtTamanho.Text, out valorExtra) ||
                    valorExtra <= 0)
                {
                    MessageBox.Show("Introduza um tamanho válido.");
                    return;
                }

                produto = new ProdutoDigital(
                    txtCodigo.Text,
                    txtDesignacao.Text,
                    preco,
                    valorExtra
                );
            }

            produtos.Add(produto);
            cmbProduto.Items.Add(produto);

            string tipo = "Digital";

            if (produto is ProdutoFisico)
            {
                tipo = "Físico";
            }

            dgvProdutos.Rows.Add(
                produto.Codigo,
                produto.Designacao,
                tipo,
                produto.PrecoBase.ToString("0.00") + " €",
                produto.CalcularPrecoFinal().ToString("0.00") + " €"
            );

            txtCodigo.Clear();
            txtDesignacao.Clear();
            txtPreco.Clear();
            txtPeso.Clear();
            txtTamanho.Clear();

            MessageBox.Show("Produto registado com sucesso!");
        }

        // --------------------------------
        // ENCOMENDAS
        // --------------------------------

        private void CriarAbaEncomendas(TabPage tab)
        {
            FlowLayoutPanel painel = new FlowLayoutPanel();
            painel.Dock = DockStyle.Top;
            painel.Height = 150;
            painel.Padding = new Padding(15);
            painel.BackColor = Color.White;

            cmbCliente.Width = 150;
            cmbProduto.Width = 150;
            txtQuantidade.Width = 65;

            cmbCliente.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbProduto.DropDownStyle =
                ComboBoxStyle.DropDownList;

            ConfigurarCombo(cmbCliente);
            ConfigurarCombo(cmbProduto);
            ConfigurarCampo(txtQuantidade);

            Button btnCriar = new Button();
            btnCriar.Text = "Nova Encomenda";
            ConfigurarBotao(btnCriar);
            btnCriar.Click += BtnCriarEncomenda_Click;

            Button btnAdicionar = new Button();
            btnAdicionar.Text = "Adicionar Produto";
            ConfigurarBotao(btnAdicionar);
            btnAdicionar.Click += BtnAdicionarLinha_Click;

            Button btnFinalizar = new Button();
            btnFinalizar.Text = "Finalizar Encomenda";
            ConfigurarBotao(btnFinalizar);
            btnFinalizar.Click += BtnFinalizarEncomenda_Click;

            Button btnEliminar = new Button();
            btnEliminar.Text = "Eliminar Encomenda";
            ConfigurarBotao(btnEliminar);
            btnEliminar.Click += BtnEliminarEncomenda_Click;

            painel.Controls.Add(CriarEtiqueta("Cliente:"));
            painel.Controls.Add(cmbCliente);
            painel.Controls.Add(btnCriar);

            painel.Controls.Add(CriarEtiqueta("Produto:"));
            painel.Controls.Add(cmbProduto);

            painel.Controls.Add(CriarEtiqueta("Quantidade:"));
            painel.Controls.Add(txtQuantidade);

            painel.Controls.Add(btnAdicionar);
            painel.Controls.Add(btnFinalizar);
            painel.Controls.Add(btnEliminar);

            ConfigurarGrelha(dgvLinhas);

            dgvLinhas.Columns.Add("Produto", "Produto");
            dgvLinhas.Columns.Add("Quantidade", "Quantidade");
            dgvLinhas.Columns.Add("Subtotal", "Subtotal");

            dgvLinhas.Dock = DockStyle.Fill;

            ConfigurarGrelha(dgvHistorico);

            dgvHistorico.Columns.Add("Numero", "N.º Encomenda");
            dgvHistorico.Columns.Add("Data", "Data");
            dgvHistorico.Columns.Add("Cliente", "Cliente");
            dgvHistorico.Columns.Add("Total", "Total");

            dgvHistorico.Dock = DockStyle.Bottom;
            dgvHistorico.Height = 180;

            lblTotal.Text = "Total: 0,00 €";
            lblTotal.Dock = DockStyle.Bottom;
            lblTotal.Height = 40;
            lblTotal.TextAlign = ContentAlignment.MiddleRight;
            lblTotal.Padding = new Padding(0, 0, 20, 0);
            lblTotal.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(22, 133, 232);
            lblTotal.BackColor = Color.White;

            tab.Controls.Add(dgvHistorico);
            tab.Controls.Add(lblTotal);
            tab.Controls.Add(dgvLinhas);
            tab.Controls.Add(painel);
        }

        private void BtnCriarEncomenda_Click(object sender, EventArgs e)
        {
            if (cmbCliente.SelectedItem == null)
            {
                MessageBox.Show("Selecione um cliente.");
                return;
            }

            if (encomendaAtual != null)
            {
                MessageBox.Show("Finalize a encomenda atual primeiro.");
                return;
            }

            Cliente cliente = (Cliente)cmbCliente.SelectedItem;

            encomendaAtual = new Encomenda(numeroEncomenda, cliente);

            dgvLinhas.Rows.Clear();
            lblTotal.Text = "Total: 0,00 €";

            MessageBox.Show("Nova encomenda criada!");
        }

        private void BtnAdicionarLinha_Click(object sender, EventArgs e)
        {
            int quantidade;

            if (encomendaAtual == null)
            {
                MessageBox.Show("Crie primeiro uma encomenda.");
                return;
            }

            if (cmbProduto.SelectedItem == null)
            {
                MessageBox.Show("Selecione um produto.");
                return;
            }

            if (!int.TryParse(txtQuantidade.Text, out quantidade) ||
                quantidade <= 0)
            {
                MessageBox.Show("Introduza uma quantidade válida.");
                return;
            }

            Produto produto = (Produto)cmbProduto.SelectedItem;

            LinhaEncomenda linha = new LinhaEncomenda(
                produto,
                quantidade
            );

            encomendaAtual.AdicionarLinha(linha);

            dgvLinhas.Rows.Add(
                produto.Designacao,
                quantidade,
                linha.CalcularSubtotal().ToString("0.00") + " €"
            );

            lblTotal.Text = "Total: " +
                encomendaAtual.CalcularTotal().ToString("0.00") + " €";

            txtQuantidade.Clear();
        }

        private void BtnFinalizarEncomenda_Click(object sender, EventArgs e)
        {
            if (encomendaAtual == null)
            {
                MessageBox.Show("Não existe nenhuma encomenda aberta.");
                return;
            }

            if (encomendaAtual.Linhas.Count == 0)
            {
                MessageBox.Show("Adicione pelo menos um produto.");
                return;
            }

            encomendas.Add(encomendaAtual);

            dgvHistorico.Rows.Add(
                encomendaAtual.Numero,
                encomendaAtual.Data.ToString("dd/MM/yyyy HH:mm"),
                encomendaAtual.Cliente.Nome,
                encomendaAtual.CalcularTotal().ToString("0.00") + " €"
            );

            numeroEncomenda++;

            encomendaAtual = null;

            dgvLinhas.Rows.Clear();
            lblTotal.Text = "Total: 0,00 €";

            MessageBox.Show("Encomenda registada com sucesso!");
        }

        private void BtnEliminarEncomenda_Click(object sender, EventArgs e)
        {
            if (dgvHistorico.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione uma encomenda no histórico.");
                return;
            }

            int indice = dgvHistorico.SelectedRows[0].Index;

            if (indice >= 0 && indice < encomendas.Count)
            {
                encomendas.RemoveAt(indice);
                dgvHistorico.Rows.RemoveAt(indice);

                MessageBox.Show("Encomenda eliminada com sucesso!");
            }
        }

        // --------------------------------
        // CONFIGURAÇÃO VISUAL
        // --------------------------------

        private Label CriarEtiqueta(string texto)
        {
            Label etiqueta = new Label();

            etiqueta.Text = texto;
            etiqueta.AutoSize = true;
            etiqueta.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            etiqueta.ForeColor = Color.FromArgb(55, 65, 81);
            etiqueta.Margin = new Padding(5, 10, 3, 5);

            return etiqueta;
        }

        private void ConfigurarCampo(TextBox campo)
        {
            campo.Font = new Font("Segoe UI", 9);
            campo.BackColor = Color.White;
            campo.ForeColor = Color.FromArgb(31, 41, 55);
            campo.BorderStyle = BorderStyle.FixedSingle;
            campo.Margin = new Padding(3, 5, 8, 5);
        }

        private void ConfigurarCombo(ComboBox combo)
        {
            combo.Font = new Font("Segoe UI", 9);
            combo.BackColor = Color.White;
            combo.ForeColor = Color.FromArgb(31, 41, 55);
            combo.Margin = new Padding(3, 5, 8, 5);
        }

        private void ConfigurarBotao(Button botao)
        {
            botao.BackColor = Color.FromArgb(22, 133, 232);
            botao.ForeColor = Color.White;
            botao.FlatStyle = FlatStyle.Flat;
            botao.FlatAppearance.BorderSize = 0;
            botao.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            botao.Height = 35;
            botao.Width = 145;
            botao.Cursor = Cursors.Hand;
            botao.Margin = new Padding(5, 5, 5, 5);
        }

        private void ConfigurarGrelha(DataGridView grelha)
        {
            grelha.AllowUserToAddRows = false;
            grelha.ReadOnly = true;
            grelha.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            grelha.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            grelha.RowHeadersVisible = false;

            grelha.BackgroundColor = Color.White;
            grelha.BorderStyle = BorderStyle.None;
            grelha.GridColor = Color.FromArgb(220, 227, 234);

            grelha.EnableHeadersVisualStyles = false;

            grelha.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(17, 24, 39);

            grelha.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            grelha.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            grelha.DefaultCellStyle.Font =
                new Font("Segoe UI", 9);

            grelha.DefaultCellStyle.ForeColor =
                Color.FromArgb(31, 41, 55);

            grelha.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(219, 234, 254);

            grelha.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(31, 41, 55);

            grelha.RowTemplate.Height = 32;
        }
    }
}
