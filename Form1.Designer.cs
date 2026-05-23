namespace BlueBox_logisticas_projeto
{
    partial class menuFuncionario
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.botaoCadastrarMenu = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // botaoCadastrarMenu
            // 
            this.botaoCadastrarMenu.BackColor = System.Drawing.SystemColors.Highlight;
            this.botaoCadastrarMenu.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.botaoCadastrarMenu.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.botaoCadastrarMenu.Location = new System.Drawing.Point(58, 292);
            this.botaoCadastrarMenu.Name = "botaoCadastrarMenu";
            this.botaoCadastrarMenu.Size = new System.Drawing.Size(323, 73);
            this.botaoCadastrarMenu.TabIndex = 0;
            this.botaoCadastrarMenu.Text = "Cadastrar";
            this.botaoCadastrarMenu.UseVisualStyleBackColor = false;
            this.botaoCadastrarMenu.Click += new System.EventHandler(this.cadastrarMenu_Click);
            // 
            // menuFuncionario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::BlueBox_logisticas_projeto.Properties.Resources.Screenshot_20260523_171140_WhatsApp;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(798, 483);
            this.Controls.Add(this.botaoCadastrarMenu);
            this.Name = "menuFuncionario";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Menu - Funcionário";
            this.Load += new System.EventHandler(this.menuFuncionario_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button botaoCadastrarMenu;
    }
}

