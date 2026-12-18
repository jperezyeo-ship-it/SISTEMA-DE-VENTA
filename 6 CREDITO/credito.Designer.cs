namespace _6_CREDITO
{
    partial class credito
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.labelCartera_clientes = new System.Windows.Forms.Label();
            this.buttonnuevocliente = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.buttonCORTE = new System.Windows.Forms.Button();
            this.buttonCREDITO = new System.Windows.Forms.Button();
            this.buttonINVENTARIO = new System.Windows.Forms.Button();
            this.buttonCOMPRAS = new System.Windows.Forms.Button();
            this.buttonPRODUCTOS = new System.Windows.Forms.Button();
            this.buttonVENTA = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.USUARIO = new System.Windows.Forms.Label();
            this.textBoxNOMBRE_USSUARIO = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.labelNOMBRE_CLIENTE = new System.Windows.Forms.Label();
            this.labelNUMEROCLIENTE = new System.Windows.Forms.Label();
            this.textBox_TELEFONO = new System.Windows.Forms.TextBox();
            this.labeLVALORDE_CREDITO = new System.Windows.Forms.Label();
            this.textBoxMONTO_AUTORIZADO = new System.Windows.Forms.TextBox();
            this.labelcuadrocliente = new System.Windows.Forms.Label();
            this.labelSTATUS = new System.Windows.Forms.Label();
            this.labelcuadro_cliente_saldo = new System.Windows.Forms.Label();
            this.buttonguardar_cliente = new System.Windows.Forms.Button();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.dataGridView2);
            this.panel2.Controls.Add(this.buttonguardar_cliente);
            this.panel2.Controls.Add(this.labelcuadro_cliente_saldo);
            this.panel2.Controls.Add(this.labelSTATUS);
            this.panel2.Controls.Add(this.labelcuadrocliente);
            this.panel2.Controls.Add(this.labeLVALORDE_CREDITO);
            this.panel2.Controls.Add(this.textBoxMONTO_AUTORIZADO);
            this.panel2.Controls.Add(this.labelNUMEROCLIENTE);
            this.panel2.Controls.Add(this.textBox_TELEFONO);
            this.panel2.Controls.Add(this.labelNOMBRE_CLIENTE);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.textBoxNOMBRE_USSUARIO);
            this.panel2.Controls.Add(this.buttonnuevocliente);
            this.panel2.Controls.Add(this.dataGridView1);
            this.panel2.Location = new System.Drawing.Point(174, 66);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(963, 405);
            this.panel2.TabIndex = 66;
            // 
            // labelCartera_clientes
            // 
            this.labelCartera_clientes.AutoSize = true;
            this.labelCartera_clientes.BackColor = System.Drawing.Color.White;
            this.labelCartera_clientes.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCartera_clientes.Location = new System.Drawing.Point(13, 446);
            this.labelCartera_clientes.Name = "labelCartera_clientes";
            this.labelCartera_clientes.Size = new System.Drawing.Size(160, 20);
            this.labelCartera_clientes.TabIndex = 49;
            this.labelCartera_clientes.Text = "CLIENTES CON LINEA";
            // 
            // buttonnuevocliente
            // 
            this.buttonnuevocliente.BackColor = System.Drawing.Color.White;
            this.buttonnuevocliente.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonnuevocliente.ForeColor = System.Drawing.Color.Black;
            this.buttonnuevocliente.Location = new System.Drawing.Point(187, 22);
            this.buttonnuevocliente.Name = "buttonnuevocliente";
            this.buttonnuevocliente.Size = new System.Drawing.Size(139, 33);
            this.buttonnuevocliente.TabIndex = 34;
            this.buttonnuevocliente.Text = "Nuevo Cliente";
            this.buttonnuevocliente.UseVisualStyleBackColor = false;
            this.buttonnuevocliente.Click += new System.EventHandler(this.buttonnuevocliente_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(388, 87);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(561, 118);
            this.dataGridView1.TabIndex = 33;
            // 
            // buttonCORTE
            // 
            this.buttonCORTE.BackColor = System.Drawing.Color.Teal;
            this.buttonCORTE.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonCORTE.ForeColor = System.Drawing.Color.White;
            this.buttonCORTE.Location = new System.Drawing.Point(17, 390);
            this.buttonCORTE.Name = "buttonCORTE";
            this.buttonCORTE.Size = new System.Drawing.Size(151, 45);
            this.buttonCORTE.TabIndex = 65;
            this.buttonCORTE.Text = "CORTE";
            this.buttonCORTE.UseVisualStyleBackColor = false;
            // 
            // buttonCREDITO
            // 
            this.buttonCREDITO.BackColor = System.Drawing.Color.Teal;
            this.buttonCREDITO.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonCREDITO.ForeColor = System.Drawing.Color.White;
            this.buttonCREDITO.Location = new System.Drawing.Point(17, 330);
            this.buttonCREDITO.Name = "buttonCREDITO";
            this.buttonCREDITO.Size = new System.Drawing.Size(151, 45);
            this.buttonCREDITO.TabIndex = 64;
            this.buttonCREDITO.Text = "CREDITO";
            this.buttonCREDITO.UseVisualStyleBackColor = false;
            // 
            // buttonINVENTARIO
            // 
            this.buttonINVENTARIO.BackColor = System.Drawing.Color.Teal;
            this.buttonINVENTARIO.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonINVENTARIO.ForeColor = System.Drawing.Color.White;
            this.buttonINVENTARIO.Location = new System.Drawing.Point(17, 273);
            this.buttonINVENTARIO.Name = "buttonINVENTARIO";
            this.buttonINVENTARIO.Size = new System.Drawing.Size(151, 45);
            this.buttonINVENTARIO.TabIndex = 63;
            this.buttonINVENTARIO.Text = "INVENTARIO";
            this.buttonINVENTARIO.UseVisualStyleBackColor = false;
            // 
            // buttonCOMPRAS
            // 
            this.buttonCOMPRAS.BackColor = System.Drawing.Color.Teal;
            this.buttonCOMPRAS.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonCOMPRAS.ForeColor = System.Drawing.Color.White;
            this.buttonCOMPRAS.Location = new System.Drawing.Point(17, 213);
            this.buttonCOMPRAS.Name = "buttonCOMPRAS";
            this.buttonCOMPRAS.Size = new System.Drawing.Size(151, 45);
            this.buttonCOMPRAS.TabIndex = 62;
            this.buttonCOMPRAS.Text = "COMPRAS";
            this.buttonCOMPRAS.UseVisualStyleBackColor = false;
            // 
            // buttonPRODUCTOS
            // 
            this.buttonPRODUCTOS.BackColor = System.Drawing.Color.Teal;
            this.buttonPRODUCTOS.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonPRODUCTOS.ForeColor = System.Drawing.Color.White;
            this.buttonPRODUCTOS.Location = new System.Drawing.Point(17, 153);
            this.buttonPRODUCTOS.Name = "buttonPRODUCTOS";
            this.buttonPRODUCTOS.Size = new System.Drawing.Size(151, 45);
            this.buttonPRODUCTOS.TabIndex = 61;
            this.buttonPRODUCTOS.Text = "PRODUCTOS";
            this.buttonPRODUCTOS.UseVisualStyleBackColor = false;
            // 
            // buttonVENTA
            // 
            this.buttonVENTA.BackColor = System.Drawing.Color.Teal;
            this.buttonVENTA.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonVENTA.ForeColor = System.Drawing.Color.White;
            this.buttonVENTA.Location = new System.Drawing.Point(17, 92);
            this.buttonVENTA.Name = "buttonVENTA";
            this.buttonVENTA.Size = new System.Drawing.Size(151, 45);
            this.buttonVENTA.TabIndex = 60;
            this.buttonVENTA.Text = "VENTA";
            this.buttonVENTA.UseVisualStyleBackColor = false;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Teal;
            this.panel1.Controls.Add(this.USUARIO);
            this.panel1.Location = new System.Drawing.Point(4, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1136, 56);
            this.panel1.TabIndex = 67;
            // 
            // USUARIO
            // 
            this.USUARIO.AutoSize = true;
            this.USUARIO.BackColor = System.Drawing.Color.Teal;
            this.USUARIO.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.USUARIO.Location = new System.Drawing.Point(9, 7);
            this.USUARIO.Name = "USUARIO";
            this.USUARIO.Size = new System.Drawing.Size(70, 23);
            this.USUARIO.TabIndex = 0;
            this.USUARIO.Text = "Usuario";
            // 
            // textBoxNOMBRE_USSUARIO
            // 
            this.textBoxNOMBRE_USSUARIO.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxNOMBRE_USSUARIO.Location = new System.Drawing.Point(16, 92);
            this.textBoxNOMBRE_USSUARIO.Name = "textBoxNOMBRE_USSUARIO";
            this.textBoxNOMBRE_USSUARIO.Size = new System.Drawing.Size(310, 30);
            this.textBoxNOMBRE_USSUARIO.TabIndex = 60;
            this.textBoxNOMBRE_USSUARIO.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(160, 20);
            this.label1.TabIndex = 61;
            this.label1.Text = "CLIENTES CON LINEA";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // labelNOMBRE_CLIENTE
            // 
            this.labelNOMBRE_CLIENTE.AutoSize = true;
            this.labelNOMBRE_CLIENTE.BackColor = System.Drawing.Color.White;
            this.labelNOMBRE_CLIENTE.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNOMBRE_CLIENTE.Location = new System.Drawing.Point(12, 66);
            this.labelNOMBRE_CLIENTE.Name = "labelNOMBRE_CLIENTE";
            this.labelNOMBRE_CLIENTE.Size = new System.Drawing.Size(74, 20);
            this.labelNOMBRE_CLIENTE.TabIndex = 62;
            this.labelNOMBRE_CLIENTE.Text = "NOMBRE";
            // 
            // labelNUMEROCLIENTE
            // 
            this.labelNUMEROCLIENTE.AutoSize = true;
            this.labelNUMEROCLIENTE.BackColor = System.Drawing.Color.White;
            this.labelNUMEROCLIENTE.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNUMEROCLIENTE.Location = new System.Drawing.Point(12, 137);
            this.labelNUMEROCLIENTE.Name = "labelNUMEROCLIENTE";
            this.labelNUMEROCLIENTE.Size = new System.Drawing.Size(84, 20);
            this.labelNUMEROCLIENTE.TabIndex = 64;
            this.labelNUMEROCLIENTE.Text = "TELEFONO";
            // 
            // textBox_TELEFONO
            // 
            this.textBox_TELEFONO.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox_TELEFONO.Location = new System.Drawing.Point(16, 163);
            this.textBox_TELEFONO.Name = "textBox_TELEFONO";
            this.textBox_TELEFONO.Size = new System.Drawing.Size(310, 30);
            this.textBox_TELEFONO.TabIndex = 63;
            // 
            // labeLVALORDE_CREDITO
            // 
            this.labeLVALORDE_CREDITO.AutoSize = true;
            this.labeLVALORDE_CREDITO.BackColor = System.Drawing.Color.White;
            this.labeLVALORDE_CREDITO.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labeLVALORDE_CREDITO.Location = new System.Drawing.Point(12, 210);
            this.labeLVALORDE_CREDITO.Name = "labeLVALORDE_CREDITO";
            this.labeLVALORDE_CREDITO.Size = new System.Drawing.Size(167, 20);
            this.labeLVALORDE_CREDITO.TabIndex = 66;
            this.labeLVALORDE_CREDITO.Text = "MONTO AUTORIZADO";
            // 
            // textBoxMONTO_AUTORIZADO
            // 
            this.textBoxMONTO_AUTORIZADO.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxMONTO_AUTORIZADO.Location = new System.Drawing.Point(16, 236);
            this.textBoxMONTO_AUTORIZADO.Name = "textBoxMONTO_AUTORIZADO";
            this.textBoxMONTO_AUTORIZADO.Size = new System.Drawing.Size(310, 30);
            this.textBoxMONTO_AUTORIZADO.TabIndex = 65;
            // 
            // labelcuadrocliente
            // 
            this.labelcuadrocliente.AutoSize = true;
            this.labelcuadrocliente.BackColor = System.Drawing.Color.White;
            this.labelcuadrocliente.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelcuadrocliente.Location = new System.Drawing.Point(384, 51);
            this.labelcuadrocliente.Name = "labelcuadrocliente";
            this.labelcuadrocliente.Size = new System.Drawing.Size(68, 20);
            this.labelcuadrocliente.TabIndex = 67;
            this.labelcuadrocliente.Text = "CLIENTE";
            // 
            // labelSTATUS
            // 
            this.labelSTATUS.AutoSize = true;
            this.labelSTATUS.BackColor = System.Drawing.Color.White;
            this.labelSTATUS.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSTATUS.Location = new System.Drawing.Point(878, 51);
            this.labelSTATUS.Name = "labelSTATUS";
            this.labelSTATUS.Size = new System.Drawing.Size(71, 20);
            this.labelSTATUS.TabIndex = 68;
            this.labelSTATUS.Text = "ESTATUS";
            // 
            // labelcuadro_cliente_saldo
            // 
            this.labelcuadro_cliente_saldo.AutoSize = true;
            this.labelcuadro_cliente_saldo.BackColor = System.Drawing.Color.White;
            this.labelcuadro_cliente_saldo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelcuadro_cliente_saldo.Location = new System.Drawing.Point(646, 51);
            this.labelcuadro_cliente_saldo.Name = "labelcuadro_cliente_saldo";
            this.labelcuadro_cliente_saldo.Size = new System.Drawing.Size(58, 20);
            this.labelcuadro_cliente_saldo.TabIndex = 69;
            this.labelcuadro_cliente_saldo.Text = "SALDO";
            // 
            // buttonguardar_cliente
            // 
            this.buttonguardar_cliente.BackColor = System.Drawing.Color.Green;
            this.buttonguardar_cliente.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonguardar_cliente.ForeColor = System.Drawing.Color.White;
            this.buttonguardar_cliente.Location = new System.Drawing.Point(16, 284);
            this.buttonguardar_cliente.Name = "buttonguardar_cliente";
            this.buttonguardar_cliente.Size = new System.Drawing.Size(310, 39);
            this.buttonguardar_cliente.TabIndex = 70;
            this.buttonguardar_cliente.Text = "GUARDAR CLIENTE";
            this.buttonguardar_cliente.UseVisualStyleBackColor = false;
            // 
            // dataGridView2
            // 
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(388, 247);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersWidth = 51;
            this.dataGridView2.RowTemplate.Height = 24;
            this.dataGridView2.Size = new System.Drawing.Size(561, 150);
            this.dataGridView2.TabIndex = 71;
            // 
            // credito
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1144, 475);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.buttonCORTE);
            this.Controls.Add(this.buttonCREDITO);
            this.Controls.Add(this.buttonINVENTARIO);
            this.Controls.Add(this.buttonCOMPRAS);
            this.Controls.Add(this.buttonPRODUCTOS);
            this.Controls.Add(this.buttonVENTA);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.labelCartera_clientes);
            this.Name = "credito";
            this.Text = "CREDITO";
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label labelCartera_clientes;
        private System.Windows.Forms.Button buttonnuevocliente;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button buttonCORTE;
        private System.Windows.Forms.Button buttonCREDITO;
        private System.Windows.Forms.Button buttonINVENTARIO;
        private System.Windows.Forms.Button buttonCOMPRAS;
        private System.Windows.Forms.Button buttonPRODUCTOS;
        private System.Windows.Forms.Button buttonVENTA;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label USUARIO;
        private System.Windows.Forms.TextBox textBoxNOMBRE_USSUARIO;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelNOMBRE_CLIENTE;
        private System.Windows.Forms.Label labeLVALORDE_CREDITO;
        private System.Windows.Forms.TextBox textBoxMONTO_AUTORIZADO;
        private System.Windows.Forms.Label labelNUMEROCLIENTE;
        private System.Windows.Forms.TextBox textBox_TELEFONO;
        private System.Windows.Forms.Label labelcuadro_cliente_saldo;
        private System.Windows.Forms.Label labelSTATUS;
        private System.Windows.Forms.Label labelcuadrocliente;
        private System.Windows.Forms.Button buttonguardar_cliente;
        private System.Windows.Forms.DataGridView dataGridView2;
    }
}

