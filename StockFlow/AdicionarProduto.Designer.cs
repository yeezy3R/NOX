namespace StockFlow
{
    partial class AdicionarProduto
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlTopo = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtituloTopo = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.lblPesquisar = new System.Windows.Forms.Label();
            this.txtPesquisa = new System.Windows.Forms.TextBox();
            this.btnMostrarTodos = new System.Windows.Forms.Button();
            this.btnStockBaixo = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.pnlDetalhes = new System.Windows.Forms.Panel();
            this.lblSecaoProduto = new System.Windows.Forms.Label();
            this.lblNome = new System.Windows.Forms.Label();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.lblPreco = new System.Windows.Forms.Label();
            this.txtPreco = new System.Windows.Forms.TextBox();
            this.lblQtd = new System.Windows.Forms.Label();
            this.txtQtd = new System.Windows.Forms.TextBox();
            this.lblCategoria = new System.Windows.Forms.Label();
            this.txtCategoria = new System.Windows.Forms.TextBox();
            this.lblStockMinimo = new System.Windows.Forms.Label();
            this.txtStockMinimo = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.lblSecaoFoto = new System.Windows.Forms.Label();
            this.btnAlterarFoto = new System.Windows.Forms.Button();
            this.btnVerFoto = new System.Windows.Forms.Button();
            this.btnApagarFoto = new System.Windows.Forms.Button();
            this.pnlTopo.SuspendLayout();
            this.pnlDetalhes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTopo
            // 
            this.pnlTopo.Controls.Add(this.button1);
            this.pnlTopo.Controls.Add(this.lblSubtituloTopo);
            this.pnlTopo.Controls.Add(this.lblTitulo);
            this.pnlTopo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(21)))));
            this.pnlTopo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopo.Location = new System.Drawing.Point(0, 0);
            this.pnlTopo.Name = "pnlTopo";
            this.pnlTopo.Size = new System.Drawing.Size(1200, 64);
            this.pnlTopo.TabIndex = 5;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblTitulo.Font = new System.Drawing.Font("Perpetua Titling MT", 22F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(236)))), ((int)(((byte)(240)))));
            this.lblTitulo.Location = new System.Drawing.Point(24, 14);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(84, 34);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Tag = "Titulo";
            this.lblTitulo.Text = "NOX";
            // 
            // lblSubtituloTopo
            // 
            this.lblSubtituloTopo.AutoSize = true;
            this.lblSubtituloTopo.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtituloTopo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSubtituloTopo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(168)))));
            this.lblSubtituloTopo.Location = new System.Drawing.Point(118, 26);
            this.lblSubtituloTopo.Name = "lblSubtituloTopo";
            this.lblSubtituloTopo.Size = new System.Drawing.Size(96, 15);
            this.lblSubtituloTopo.TabIndex = 2;
            this.lblSubtituloTopo.Tag = "Campo";
            this.lblSubtituloTopo.Text = "Gestão de stock";
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(21)))));
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(104)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.button1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.button1.Location = new System.Drawing.Point(1026, 13);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(150, 38);
            this.button1.TabIndex = 0;
            this.button1.Tag = "Secundario";
            this.button1.Text = "Terminar sessão";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // lblPesquisar
            // 
            this.lblPesquisar.AutoSize = true;
            this.lblPesquisar.BackColor = System.Drawing.Color.Transparent;
            this.lblPesquisar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPesquisar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(168)))));
            this.lblPesquisar.Location = new System.Drawing.Point(24, 92);
            this.lblPesquisar.Name = "lblPesquisar";
            this.lblPesquisar.Size = new System.Drawing.Size(60, 15);
            this.lblPesquisar.TabIndex = 6;
            this.lblPesquisar.Tag = "Campo";
            this.lblPesquisar.Text = "Pesquisar";
            // 
            // txtPesquisa
            // 
            this.txtPesquisa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(22)))), ((int)(((byte)(26)))));
            this.txtPesquisa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPesquisa.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPesquisa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.txtPesquisa.Location = new System.Drawing.Point(94, 86);
            this.txtPesquisa.Name = "txtPesquisa";
            this.txtPesquisa.Size = new System.Drawing.Size(300, 27);
            this.txtPesquisa.TabIndex = 0;
            // 
            // btnMostrarTodos
            // 
            this.btnMostrarTodos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(21)))));
            this.btnMostrarTodos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMostrarTodos.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(104)))));
            this.btnMostrarTodos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMostrarTodos.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnMostrarTodos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.btnMostrarTodos.Location = new System.Drawing.Point(406, 82);
            this.btnMostrarTodos.Name = "btnMostrarTodos";
            this.btnMostrarTodos.Size = new System.Drawing.Size(130, 34);
            this.btnMostrarTodos.TabIndex = 1;
            this.btnMostrarTodos.Tag = "Secundario";
            this.btnMostrarTodos.Text = "Mostrar todos";
            this.btnMostrarTodos.UseVisualStyleBackColor = false;
            // 
            // btnStockBaixo
            // 
            this.btnStockBaixo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(21)))));
            this.btnStockBaixo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStockBaixo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(104)))));
            this.btnStockBaixo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStockBaixo.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnStockBaixo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.btnStockBaixo.Location = new System.Drawing.Point(544, 82);
            this.btnStockBaixo.Name = "btnStockBaixo";
            this.btnStockBaixo.Size = new System.Drawing.Size(120, 34);
            this.btnStockBaixo.TabIndex = 2;
            this.btnStockBaixo.Tag = "Secundario";
            this.btnStockBaixo.Text = "Stock baixo";
            this.btnStockBaixo.UseVisualStyleBackColor = false;
            this.btnStockBaixo.Click += new System.EventHandler(this.btnStockBaixo_Click_1);
            // 
            // dataGridView1
            // 
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(21)))));
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(24, 132);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.Size = new System.Drawing.Size(800, 564);
            this.dataGridView1.TabIndex = 3;
            // 
            // pnlDetalhes
            // 
            this.pnlDetalhes.Controls.Add(this.btnApagarFoto);
            this.pnlDetalhes.Controls.Add(this.btnVerFoto);
            this.pnlDetalhes.Controls.Add(this.btnAlterarFoto);
            this.pnlDetalhes.Controls.Add(this.lblSecaoFoto);
            this.pnlDetalhes.Controls.Add(this.btnDelete);
            this.pnlDetalhes.Controls.Add(this.btnRefresh);
            this.pnlDetalhes.Controls.Add(this.btnAdd);
            this.pnlDetalhes.Controls.Add(this.txtStockMinimo);
            this.pnlDetalhes.Controls.Add(this.lblStockMinimo);
            this.pnlDetalhes.Controls.Add(this.txtCategoria);
            this.pnlDetalhes.Controls.Add(this.lblCategoria);
            this.pnlDetalhes.Controls.Add(this.txtQtd);
            this.pnlDetalhes.Controls.Add(this.lblQtd);
            this.pnlDetalhes.Controls.Add(this.txtPreco);
            this.pnlDetalhes.Controls.Add(this.lblPreco);
            this.pnlDetalhes.Controls.Add(this.txtNome);
            this.pnlDetalhes.Controls.Add(this.lblNome);
            this.pnlDetalhes.Controls.Add(this.lblSecaoProduto);
            this.pnlDetalhes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDetalhes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(21)))));
            this.pnlDetalhes.Location = new System.Drawing.Point(848, 84);
            this.pnlDetalhes.Name = "pnlDetalhes";
            this.pnlDetalhes.Size = new System.Drawing.Size(328, 612);
            this.pnlDetalhes.TabIndex = 4;
            // 
            // lblSecaoProduto
            // 
            this.lblSecaoProduto.AutoSize = true;
            this.lblSecaoProduto.BackColor = System.Drawing.Color.Transparent;
            this.lblSecaoProduto.Font = new System.Drawing.Font("Perpetua Titling MT", 12F, System.Drawing.FontStyle.Bold);
            this.lblSecaoProduto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(206)))), ((int)(((byte)(212)))));
            this.lblSecaoProduto.Location = new System.Drawing.Point(20, 18);
            this.lblSecaoProduto.Name = "lblSecaoProduto";
            this.lblSecaoProduto.Size = new System.Drawing.Size(90, 19);
            this.lblSecaoProduto.TabIndex = 20;
            this.lblSecaoProduto.Tag = "Secao";
            this.lblSecaoProduto.Text = "Produto";
            // 
            // lblNome
            // 
            this.lblNome.AutoSize = true;
            this.lblNome.BackColor = System.Drawing.Color.Transparent;
            this.lblNome.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(168)))));
            this.lblNome.Location = new System.Drawing.Point(20, 56);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(38, 15);
            this.lblNome.TabIndex = 21;
            this.lblNome.Tag = "Campo";
            this.lblNome.Text = "Nome";
            // 
            // txtNome
            // 
            this.txtNome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(22)))), ((int)(((byte)(26)))));
            this.txtNome.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNome.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtNome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.txtNome.Location = new System.Drawing.Point(20, 76);
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new System.Drawing.Size(288, 27);
            this.txtNome.TabIndex = 0;
            // 
            // lblPreco
            // 
            this.lblPreco.AutoSize = true;
            this.lblPreco.BackColor = System.Drawing.Color.Transparent;
            this.lblPreco.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPreco.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(168)))));
            this.lblPreco.Location = new System.Drawing.Point(20, 114);
            this.lblPreco.Name = "lblPreco";
            this.lblPreco.Size = new System.Drawing.Size(36, 15);
            this.lblPreco.TabIndex = 22;
            this.lblPreco.Tag = "Campo";
            this.lblPreco.Text = "Preço";
            // 
            // txtPreco
            // 
            this.txtPreco.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(22)))), ((int)(((byte)(26)))));
            this.txtPreco.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPreco.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPreco.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.txtPreco.Location = new System.Drawing.Point(20, 134);
            this.txtPreco.Name = "txtPreco";
            this.txtPreco.Size = new System.Drawing.Size(288, 27);
            this.txtPreco.TabIndex = 1;
            // 
            // lblQtd
            // 
            this.lblQtd.AutoSize = true;
            this.lblQtd.BackColor = System.Drawing.Color.Transparent;
            this.lblQtd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblQtd.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(168)))));
            this.lblQtd.Location = new System.Drawing.Point(20, 172);
            this.lblQtd.Name = "lblQtd";
            this.lblQtd.Size = new System.Drawing.Size(70, 15);
            this.lblQtd.TabIndex = 23;
            this.lblQtd.Tag = "Campo";
            this.lblQtd.Text = "Quantidade";
            // 
            // txtQtd
            // 
            this.txtQtd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(22)))), ((int)(((byte)(26)))));
            this.txtQtd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtQtd.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtQtd.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.txtQtd.Location = new System.Drawing.Point(20, 192);
            this.txtQtd.Name = "txtQtd";
            this.txtQtd.Size = new System.Drawing.Size(288, 27);
            this.txtQtd.TabIndex = 2;
            // 
            // lblCategoria
            // 
            this.lblCategoria.AutoSize = true;
            this.lblCategoria.BackColor = System.Drawing.Color.Transparent;
            this.lblCategoria.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCategoria.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(168)))));
            this.lblCategoria.Location = new System.Drawing.Point(20, 230);
            this.lblCategoria.Name = "lblCategoria";
            this.lblCategoria.Size = new System.Drawing.Size(62, 15);
            this.lblCategoria.TabIndex = 24;
            this.lblCategoria.Tag = "Campo";
            this.lblCategoria.Text = "Categoria";
            // 
            // txtCategoria
            // 
            this.txtCategoria.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(22)))), ((int)(((byte)(26)))));
            this.txtCategoria.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCategoria.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtCategoria.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.txtCategoria.Location = new System.Drawing.Point(20, 250);
            this.txtCategoria.Name = "txtCategoria";
            this.txtCategoria.Size = new System.Drawing.Size(288, 27);
            this.txtCategoria.TabIndex = 3;
            // 
            // lblStockMinimo
            // 
            this.lblStockMinimo.AutoSize = true;
            this.lblStockMinimo.BackColor = System.Drawing.Color.Transparent;
            this.lblStockMinimo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStockMinimo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(168)))));
            this.lblStockMinimo.Location = new System.Drawing.Point(20, 288);
            this.lblStockMinimo.Name = "lblStockMinimo";
            this.lblStockMinimo.Size = new System.Drawing.Size(82, 15);
            this.lblStockMinimo.TabIndex = 25;
            this.lblStockMinimo.Tag = "Campo";
            this.lblStockMinimo.Text = "Stock mínimo";
            // 
            // txtStockMinimo
            // 
            this.txtStockMinimo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(22)))), ((int)(((byte)(26)))));
            this.txtStockMinimo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStockMinimo.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtStockMinimo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.txtStockMinimo.Location = new System.Drawing.Point(20, 308);
            this.txtStockMinimo.Name = "txtStockMinimo";
            this.txtStockMinimo.Size = new System.Drawing.Size(288, 27);
            this.txtStockMinimo.TabIndex = 4;
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(206)))), ((int)(((byte)(212)))));
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(206)))), ((int)(((byte)(212)))));
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnAdd.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(11)))), ((int)(((byte)(13)))));
            this.btnAdd.Location = new System.Drawing.Point(20, 352);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(140, 38);
            this.btnAdd.TabIndex = 5;
            this.btnAdd.Tag = "Principal";
            this.btnAdd.Text = "Adicionar";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(21)))));
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(104)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.btnRefresh.Location = new System.Drawing.Point(168, 352);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(140, 38);
            this.btnRefresh.TabIndex = 6;
            this.btnRefresh.Tag = "Secundario";
            this.btnRefresh.Text = "Guardar";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click_1);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(21)))));
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(104)))), ((int)(((byte)(104)))));
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnDelete.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(104)))), ((int)(((byte)(104)))));
            this.btnDelete.Location = new System.Drawing.Point(20, 398);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(288, 38);
            this.btnDelete.TabIndex = 7;
            this.btnDelete.Tag = "Perigo";
            this.btnDelete.Text = "Apagar produto";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click_1);
            // 
            // lblSecaoFoto
            // 
            this.lblSecaoFoto.AutoSize = true;
            this.lblSecaoFoto.BackColor = System.Drawing.Color.Transparent;
            this.lblSecaoFoto.Font = new System.Drawing.Font("Perpetua Titling MT", 12F, System.Drawing.FontStyle.Bold);
            this.lblSecaoFoto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(206)))), ((int)(((byte)(212)))));
            this.lblSecaoFoto.Location = new System.Drawing.Point(20, 456);
            this.lblSecaoFoto.Name = "lblSecaoFoto";
            this.lblSecaoFoto.Size = new System.Drawing.Size(60, 19);
            this.lblSecaoFoto.TabIndex = 26;
            this.lblSecaoFoto.Tag = "Secao";
            this.lblSecaoFoto.Text = "Foto";
            // 
            // btnAlterarFoto
            // 
            this.btnAlterarFoto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(21)))));
            this.btnAlterarFoto.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAlterarFoto.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(104)))));
            this.btnAlterarFoto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAlterarFoto.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnAlterarFoto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.btnAlterarFoto.Location = new System.Drawing.Point(20, 490);
            this.btnAlterarFoto.Name = "btnAlterarFoto";
            this.btnAlterarFoto.Size = new System.Drawing.Size(288, 38);
            this.btnAlterarFoto.TabIndex = 8;
            this.btnAlterarFoto.Tag = "Secundario";
            this.btnAlterarFoto.Text = "Adicionar / alterar foto";
            this.btnAlterarFoto.UseVisualStyleBackColor = false;
            this.btnAlterarFoto.Click += new System.EventHandler(this.btnAlterarFoto_Click_1);
            // 
            // btnVerFoto
            // 
            this.btnVerFoto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(21)))));
            this.btnVerFoto.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVerFoto.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(104)))));
            this.btnVerFoto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVerFoto.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnVerFoto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(232)))), ((int)(((byte)(236)))));
            this.btnVerFoto.Location = new System.Drawing.Point(20, 536);
            this.btnVerFoto.Name = "btnVerFoto";
            this.btnVerFoto.Size = new System.Drawing.Size(140, 38);
            this.btnVerFoto.TabIndex = 9;
            this.btnVerFoto.Tag = "Secundario";
            this.btnVerFoto.Text = "Ver foto";
            this.btnVerFoto.UseVisualStyleBackColor = false;
            this.btnVerFoto.Click += new System.EventHandler(this.btnVerFoto_Click);
            // 
            // btnApagarFoto
            // 
            this.btnApagarFoto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(21)))));
            this.btnApagarFoto.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnApagarFoto.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(104)))), ((int)(((byte)(104)))));
            this.btnApagarFoto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApagarFoto.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnApagarFoto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(104)))), ((int)(((byte)(104)))));
            this.btnApagarFoto.Location = new System.Drawing.Point(168, 536);
            this.btnApagarFoto.Name = "btnApagarFoto";
            this.btnApagarFoto.Size = new System.Drawing.Size(140, 38);
            this.btnApagarFoto.TabIndex = 10;
            this.btnApagarFoto.Tag = "Perigo";
            this.btnApagarFoto.Text = "Apagar foto";
            this.btnApagarFoto.UseVisualStyleBackColor = false;
            this.btnApagarFoto.Click += new System.EventHandler(this.btnApagarFoto_Click);
            // 
            // AdicionarProduto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(11)))), ((int)(((byte)(13)))));
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.Controls.Add(this.pnlDetalhes);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnStockBaixo);
            this.Controls.Add(this.btnMostrarTodos);
            this.Controls.Add(this.txtPesquisa);
            this.Controls.Add(this.lblPesquisar);
            this.Controls.Add(this.pnlTopo);
            this.MinimumSize = new System.Drawing.Size(1000, 760);
            this.Name = "AdicionarProduto";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "NOX · Stock";
            this.Load += new System.EventHandler(this.AdicionarProduto_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.pnlTopo.ResumeLayout(false);
            this.pnlTopo.PerformLayout();
            this.pnlDetalhes.ResumeLayout(false);
            this.pnlDetalhes.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txtStockMinimo;
        private System.Windows.Forms.TextBox txtCategoria;
        private System.Windows.Forms.TextBox txtPesquisa;
        private System.Windows.Forms.Button btnStockBaixo;
        private System.Windows.Forms.Button btnMostrarTodos;
        private System.Windows.Forms.Button btnAlterarFoto;
        private System.Windows.Forms.Label lblPesquisar;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.Label lblStockMinimo;
        private System.Windows.Forms.Label lblQtd;
        private System.Windows.Forms.Label lblPreco;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.TextBox txtQtd;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.TextBox txtPreco;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnApagarFoto;
        private System.Windows.Forms.Button btnVerFoto;
        private System.Windows.Forms.Panel pnlTopo;
        private System.Windows.Forms.Panel pnlDetalhes;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtituloTopo;
        private System.Windows.Forms.Label lblSecaoProduto;
        private System.Windows.Forms.Label lblSecaoFoto;
    }
}
