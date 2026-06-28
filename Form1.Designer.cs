namespace CIFRADO
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtValor = new TextBox();
            btnCifrar = new Button();
            lblCifrado = new Label();
            SuspendLayout();
            // 
            // txtValor
            // 
            txtValor.Location = new Point(158, 64);
            txtValor.Multiline = true;
            txtValor.Name = "txtValor";
            txtValor.Size = new Size(537, 128);
            txtValor.TabIndex = 0;
            // 
            // btnCifrar
            // 
            btnCifrar.Font = new Font("Segoe UI", 20F);
            btnCifrar.Location = new Point(565, 209);
            btnCifrar.Name = "btnCifrar";
            btnCifrar.Size = new Size(130, 59);
            btnCifrar.TabIndex = 1;
            btnCifrar.Text = "Cifrar";
            btnCifrar.UseVisualStyleBackColor = true;
            btnCifrar.Click += btnCifrar_Click;
            // 
            // lblCifrado
            // 
            lblCifrado.AutoSize = true;
            lblCifrado.Font = new Font("Segoe UI", 20F);
            lblCifrado.Location = new Point(158, 330);
            lblCifrado.Name = "lblCifrado";
            lblCifrado.Size = new Size(90, 37);
            lblCifrado.TabIndex = 2;
            lblCifrado.Text = "label1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblCifrado);
            Controls.Add(btnCifrar);
            Controls.Add(txtValor);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtValor;
        private Button btnCifrar;
        private Label lblCifrado;
    }
}
