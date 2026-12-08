
namespace InventarioGorrasWindowsForms
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelMenu = new Button();
            lblTitulo = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            panelPrincipal = new Panel();
            lblEncabezado = new Label();
            label1 = new Label();
            button7 = new Button();
            panelPrincipal.SuspendLayout();
            SuspendLayout();
             
            // panelMenu
             
            panelMenu.BackColor = Color.MidnightBlue;
            panelMenu.Location = new Point(-7, -1);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(1328, 703);
            panelMenu.TabIndex = 0;
            panelMenu.UseVisualStyleBackColor = false;
            panelMenu.Click += panelMenu_Click;
            
            // lblTitulo
            
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.MidnightBlue;
            lblTitulo.Font = new Font("Arial", 14F);
            lblTitulo.ForeColor = Color.Transparent;
            lblTitulo.Location = new Point(114, 23);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(152, 27);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "INVENTARIO";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            lblTitulo.Click += lblTitulo_Click;
            // 
            // button1
            // 
            button1.Location = new Point(101, 72);
            button1.Name = "button1";
            button1.Size = new Size(180, 40);
            button1.TabIndex = 2;
            button1.Text = "Inicio";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnInicio_Click;
            
            // button2
            
            button2.Location = new Point(101, 118);
            button2.Name = "button2";
            button2.Size = new Size(180, 40);
            button2.TabIndex = 3;
            button2.Text = "Registrar gorra";
            button2.UseVisualStyleBackColor = true;
            button2.Click += btnRegistrar_Click;
            
            // button3
             
            button3.Location = new Point(101, 164);
            button3.Name = "button3";
            button3.Size = new Size(180, 40);
            button3.TabIndex = 4;
            button3.Text = "Inventario";
            button3.UseVisualStyleBackColor = true;
            button3.Click += btnInventario_Click;
            
            // button4
            
            button4.Location = new Point(101, 210);
            button4.Name = "button4";
            button4.Size = new Size(180, 40);
            button4.TabIndex = 5;
            button4.Text = "Modificar";
            button4.UseVisualStyleBackColor = true;
            button4.Click += btnModificar_Click;
            
            // button5
            
            button5.Location = new Point(101, 256);
            button5.Name = "button5";
            button5.Size = new Size(180, 40);
            button5.TabIndex = 6;
            button5.Text = "Eliminar";
            button5.UseVisualStyleBackColor = true;
            button5.Click += btnEliminar_Click;
            
            // button6
            
            button6.Location = new Point(101, 302);
            button6.Name = "button6";
            button6.Size = new Size(180, 40);
            button6.TabIndex = 7;
            button6.Text = "Marcas";
            button6.UseVisualStyleBackColor = true;
            button6.Click += btnMarcas_Click;
            // 
            // panelPrincipal
            // 
            panelPrincipal.BackColor = Color.White;
            panelPrincipal.Controls.Add(lblEncabezado);
            panelPrincipal.Location = new Point(351, 55);
            panelPrincipal.Name = "panelPrincipal";
            panelPrincipal.Size = new Size(585, 366);
            panelPrincipal.TabIndex = 8;
            panelPrincipal.Paint += panelPrincipal_Paint;
            
            // lblEncabezado
            lblEncabezado.AutoSize = true;
            lblEncabezado.BackColor = Color.Transparent;
            lblEncabezado.ForeColor = Color.MidnightBlue;
            lblEncabezado.Location = new Point(0, 0);
            lblEncabezado.Name = "lblEncabezado";
            lblEncabezado.Size = new Size(186, 20);
            lblEncabezado.TabIndex = 0;
            lblEncabezado.Text = "CONTROL DE INVENTARIO";
            lblEncabezado.Click += lblEncabezado_Click;
             
            // label1
            label1.AutoSize = true;
            label1.Location = new Point(170, 352);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 9;
            
            // button7
            button7.Location = new Point(101, 348);
            button7.Name = "button7";
            button7.Size = new Size(180, 40);
            button7.TabIndex = 10;
            button7.Text = "Colores";
            button7.UseVisualStyleBackColor = true;
            button7.Click += btnColores_Click;
            
            // Form1
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1295, 705);
            Controls.Add(button7);
            Controls.Add(label1);
            Controls.Add(panelPrincipal);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(lblTitulo);
            Controls.Add(panelMenu);
            Name = "Form1";
            Text = "Form1";
            panelPrincipal.ResumeLayout(false);
            panelPrincipal.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button panelMenu;
        private Label lblTitulo;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Panel panelPrincipal;
        private Label lblEncabezado;
        private Label label1;
        private Button button7;
    }
}
