namespace _3MLIDTS_DiegoAguilar_03C_
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnlimpiar = new System.Windows.Forms.Button();
            this.btncalcular = new System.Windows.Forms.Button();
            this.txtcelcius = new System.Windows.Forms.TextBox();
            this.txtfaren = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.LBLfarenheit = new System.Windows.Forms.Label();
            this.LBLkelvins = new System.Windows.Forms.Label();
            this.txtkelv = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.LBLcelcius = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnlimpiar
            // 
            this.btnlimpiar.Location = new System.Drawing.Point(531, 317);
            this.btnlimpiar.Name = "btnlimpiar";
            this.btnlimpiar.Size = new System.Drawing.Size(75, 23);
            this.btnlimpiar.TabIndex = 0;
            this.btnlimpiar.Text = "Limpiar";
            this.btnlimpiar.UseVisualStyleBackColor = true;
            this.btnlimpiar.Click += new System.EventHandler(this.btnlimpiar_Click);
            // 
            // btncalcular
            // 
            this.btncalcular.Location = new System.Drawing.Point(342, 317);
            this.btncalcular.Name = "btncalcular";
            this.btncalcular.Size = new System.Drawing.Size(75, 23);
            this.btncalcular.TabIndex = 1;
            this.btncalcular.Text = "Calcular";
            this.btncalcular.UseVisualStyleBackColor = true;
            this.btncalcular.Click += new System.EventHandler(this.btncalcular_Click);
            // 
            // txtcelcius
            // 
            this.txtcelcius.Location = new System.Drawing.Point(486, 117);
            this.txtcelcius.Name = "txtcelcius";
            this.txtcelcius.Size = new System.Drawing.Size(100, 22);
            this.txtcelcius.TabIndex = 2;
            // 
            // txtfaren
            // 
            this.txtfaren.Location = new System.Drawing.Point(486, 181);
            this.txtfaren.Name = "txtfaren";
            this.txtfaren.Size = new System.Drawing.Size(100, 22);
            this.txtfaren.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(390, 122);
            this.label1.Name = "label1";
            this.label1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label1.Size = new System.Drawing.Size(0, 16);
            this.label1.TabIndex = 4;
            // 
            // LBLfarenheit
            // 
            this.LBLfarenheit.AutoSize = true;
            this.LBLfarenheit.Location = new System.Drawing.Point(390, 184);
            this.LBLfarenheit.Name = "LBLfarenheit";
            this.LBLfarenheit.Size = new System.Drawing.Size(63, 16);
            this.LBLfarenheit.TabIndex = 5;
            this.LBLfarenheit.Text = "Farenheit";
            // 
            // LBLkelvins
            // 
            this.LBLkelvins.AutoSize = true;
            this.LBLkelvins.Location = new System.Drawing.Point(390, 261);
            this.LBLkelvins.Name = "LBLkelvins";
            this.LBLkelvins.Size = new System.Drawing.Size(50, 16);
            this.LBLkelvins.TabIndex = 6;
            this.LBLkelvins.Text = "Kelvins";
            // 
            // txtkelv
            // 
            this.txtkelv.Location = new System.Drawing.Point(486, 255);
            this.txtkelv.Name = "txtkelv";
            this.txtkelv.Size = new System.Drawing.Size(100, 22);
            this.txtkelv.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(450, 55);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(80, 16);
            this.label4.TabIndex = 8;
            this.label4.Text = "Calculadora";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // LBLcelcius
            // 
            this.LBLcelcius.AutoSize = true;
            this.LBLcelcius.Location = new System.Drawing.Point(390, 123);
            this.LBLcelcius.Name = "LBLcelcius";
            this.LBLcelcius.Size = new System.Drawing.Size(54, 16);
            this.LBLcelcius.TabIndex = 9;
            this.LBLcelcius.Text = "Celsius ";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.LBLcelcius);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtkelv);
            this.Controls.Add(this.LBLkelvins);
            this.Controls.Add(this.LBLfarenheit);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtfaren);
            this.Controls.Add(this.txtcelcius);
            this.Controls.Add(this.btncalcular);
            this.Controls.Add(this.btnlimpiar);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnlimpiar;
        private System.Windows.Forms.Button btncalcular;
        private System.Windows.Forms.TextBox txtcelcius;
        private System.Windows.Forms.TextBox txtfaren;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label LBLfarenheit;
        private System.Windows.Forms.Label LBLkelvins;
        private System.Windows.Forms.TextBox txtkelv;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label LBLcelcius;
    }
}

