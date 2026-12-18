namespace _5_INVENTARIO
{
    partial class inventario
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.USUARIO = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.labelPRODUCTO = new System.Windows.Forms.Label();
            this.labelexistencias = new System.Windows.Forms.Label();
            this.labelCANTIDAD_MERMAR = new System.Windows.Forms.Label();
            this.labelselect = new System.Windows.Forms.Label();
            this.labelLOTE = new System.Windows.Forms.Label();
            this.buttonCOMFIRMAR_MERMA = new System.Windows.Forms.Button();
            this.labelCATA_MERMA = new System.Windows.Forms.Label();
            this.labelMOTIVO_MERMA = new System.Windows.Forms.Label();
            this.textBoxBUSCAR_PRODUCTO = new System.Windows.Forms.TextBox();
            this.buttonCANCELAR = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.buttonCORTE = new System.Windows.Forms.Button();
            this.buttonCREDITO = new System.Windows.Forms.Button();
            this.buttonINVENTARIO = new System.Windows.Forms.Button();
            this.buttonCOMPRAS = new System.Windows.Forms.Button();
            this.buttonPRODUCTOS = new System.Windows.Forms.Button();
            this.buttonVENTA = new System.Windows.Forms.Button();
            this.labelmotivocantidad = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Teal;
            this.panel1.Controls.Add(this.USUARIO);
            this.panel1.Location = new System.Drawing.Point(4, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1136, 56);
            this.panel1.TabIndex = 59;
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
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.labelmotivocantidad);
            this.panel2.Controls.Add(this.labelPRODUCTO);
            this.panel2.Controls.Add(this.labelexistencias);
            this.panel2.Controls.Add(this.labelCANTIDAD_MERMAR);
            this.panel2.Controls.Add(this.labelselect);
            this.panel2.Controls.Add(this.labelLOTE);
            this.panel2.Controls.Add(this.buttonCOMFIRMAR_MERMA);
            this.panel2.Controls.Add(this.labelCATA_MERMA);
            this.panel2.Controls.Add(this.labelMOTIVO_MERMA);
            this.panel2.Controls.Add(this.textBoxBUSCAR_PRODUCTO);
            this.panel2.Controls.Add(this.buttonCANCELAR);
            this.panel2.Controls.Add(this.dataGridView1);
            this.panel2.Location = new System.Drawing.Point(174, 66);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(963, 405);
            this.panel2.TabIndex = 58;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // labelPRODUCTO
            // 
            this.labelPRODUCTO.AutoSize = true;
            this.labelPRODUCTO.BackColor = System.Drawing.Color.White;
            this.labelPRODUCTO.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPRODUCTO.Location = new System.Drawing.Point(95, 111);
            this.labelPRODUCTO.Name = "labelPRODUCTO";
            this.labelPRODUCTO.Size = new System.Drawing.Size(89, 20);
            this.labelPRODUCTO.TabIndex = 58;
            this.labelPRODUCTO.Text = "PRODUCTO";
            // 
            // labelexistencias
            // 
            this.labelexistencias.AutoSize = true;
            this.labelexistencias.BackColor = System.Drawing.Color.White;
            this.labelexistencias.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelexistencias.Location = new System.Drawing.Point(486, 111);
            this.labelexistencias.Name = "labelexistencias";
            this.labelexistencias.Size = new System.Drawing.Size(102, 20);
            this.labelexistencias.TabIndex = 57;
            this.labelexistencias.Text = "EXISTENCIAS";
            this.labelexistencias.Click += new System.EventHandler(this.labelexistencias_Click);
            // 
            // labelCANTIDAD_MERMAR
            // 
            this.labelCANTIDAD_MERMAR.AutoSize = true;
            this.labelCANTIDAD_MERMAR.BackColor = System.Drawing.Color.White;
            this.labelCANTIDAD_MERMAR.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCANTIDAD_MERMAR.Location = new System.Drawing.Point(632, 111);
            this.labelCANTIDAD_MERMAR.Name = "labelCANTIDAD_MERMAR";
            this.labelCANTIDAD_MERMAR.Size = new System.Drawing.Size(114, 20);
            this.labelCANTIDAD_MERMAR.TabIndex = 56;
            this.labelCANTIDAD_MERMAR.Text = "CANT. MERMA";
            // 
            // labelselect
            // 
            this.labelselect.AutoSize = true;
            this.labelselect.BackColor = System.Drawing.Color.White;
            this.labelselect.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelselect.Location = new System.Drawing.Point(11, 112);
            this.labelselect.Name = "labelselect";
            this.labelselect.Size = new System.Drawing.Size(37, 20);
            this.labelselect.TabIndex = 55;
            this.labelselect.Text = "SEL.";
            // 
            // labelLOTE
            // 
            this.labelLOTE.AutoSize = true;
            this.labelLOTE.BackColor = System.Drawing.Color.White;
            this.labelLOTE.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelLOTE.Location = new System.Drawing.Point(267, 112);
            this.labelLOTE.Name = "labelLOTE";
            this.labelLOTE.Size = new System.Drawing.Size(148, 20);
            this.labelLOTE.TabIndex = 54;
            this.labelLOTE.Text = "LOTE / CADUCIDAD";
            this.labelLOTE.Click += new System.EventHandler(this.labelLOTE_Click);
            // 
            // buttonCOMFIRMAR_MERMA
            // 
            this.buttonCOMFIRMAR_MERMA.BackColor = System.Drawing.Color.Red;
            this.buttonCOMFIRMAR_MERMA.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonCOMFIRMAR_MERMA.ForeColor = System.Drawing.Color.White;
            this.buttonCOMFIRMAR_MERMA.Location = new System.Drawing.Point(675, 353);
            this.buttonCOMFIRMAR_MERMA.Name = "buttonCOMFIRMAR_MERMA";
            this.buttonCOMFIRMAR_MERMA.Size = new System.Drawing.Size(274, 44);
            this.buttonCOMFIRMAR_MERMA.TabIndex = 50;
            this.buttonCOMFIRMAR_MERMA.Text = "CONFIRMAR MERMA";
            this.buttonCOMFIRMAR_MERMA.UseVisualStyleBackColor = false;
            // 
            // labelCATA_MERMA
            // 
            this.labelCATA_MERMA.AutoSize = true;
            this.labelCATA_MERMA.BackColor = System.Drawing.Color.White;
            this.labelCATA_MERMA.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCATA_MERMA.Location = new System.Drawing.Point(11, 17);
            this.labelCATA_MERMA.Name = "labelCATA_MERMA";
            this.labelCATA_MERMA.Size = new System.Drawing.Size(195, 20);
            this.labelCATA_MERMA.TabIndex = 49;
            this.labelCATA_MERMA.Text = "PROVEEDOR REGISTRADO";
            // 
            // labelMOTIVO_MERMA
            // 
            this.labelMOTIVO_MERMA.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelMOTIVO_MERMA.AutoSize = true;
            this.labelMOTIVO_MERMA.BackColor = System.Drawing.Color.LightCoral;
            this.labelMOTIVO_MERMA.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelMOTIVO_MERMA.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelMOTIVO_MERMA.Location = new System.Drawing.Point(581, 46);
            this.labelMOTIVO_MERMA.Name = "labelMOTIVO_MERMA";
            this.labelMOTIVO_MERMA.Size = new System.Drawing.Size(368, 22);
            this.labelMOTIVO_MERMA.TabIndex = 39;
            this.labelMOTIVO_MERMA.Text = "MOTIVO GENERAL: CADUCIDAD / ROTURA /ROBO\r\n";
            this.labelMOTIVO_MERMA.Click += new System.EventHandler(this.labelFORMA_DE_PAGO_Click);
            // 
            // textBoxBUSCAR_PRODUCTO
            // 
            this.textBoxBUSCAR_PRODUCTO.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxBUSCAR_PRODUCTO.Location = new System.Drawing.Point(15, 41);
            this.textBoxBUSCAR_PRODUCTO.Name = "textBoxBUSCAR_PRODUCTO";
            this.textBoxBUSCAR_PRODUCTO.Size = new System.Drawing.Size(560, 30);
            this.textBoxBUSCAR_PRODUCTO.TabIndex = 38;
            // 
            // buttonCANCELAR
            // 
            this.buttonCANCELAR.BackColor = System.Drawing.Color.White;
            this.buttonCANCELAR.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonCANCELAR.ForeColor = System.Drawing.Color.Black;
            this.buttonCANCELAR.Location = new System.Drawing.Point(509, 353);
            this.buttonCANCELAR.Name = "buttonCANCELAR";
            this.buttonCANCELAR.Size = new System.Drawing.Size(139, 44);
            this.buttonCANCELAR.TabIndex = 34;
            this.buttonCANCELAR.Text = "CANCELAR";
            this.buttonCANCELAR.UseVisualStyleBackColor = false;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(15, 141);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(934, 188);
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
            this.buttonCORTE.TabIndex = 57;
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
            this.buttonCREDITO.TabIndex = 56;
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
            this.buttonINVENTARIO.TabIndex = 55;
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
            this.buttonCOMPRAS.TabIndex = 54;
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
            this.buttonPRODUCTOS.TabIndex = 53;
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
            this.buttonVENTA.TabIndex = 52;
            this.buttonVENTA.Text = "VENTA";
            this.buttonVENTA.UseVisualStyleBackColor = false;
            // 
            // labelmotivocantidad
            // 
            this.labelmotivocantidad.AutoSize = true;
            this.labelmotivocantidad.BackColor = System.Drawing.Color.White;
            this.labelmotivocantidad.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelmotivocantidad.Location = new System.Drawing.Point(797, 111);
            this.labelmotivocantidad.Name = "labelmotivocantidad";
            this.labelmotivocantidad.Size = new System.Drawing.Size(152, 20);
            this.labelmotivocantidad.TabIndex = 59;
            this.labelmotivocantidad.Text = "MOTIVO ESPECIFICO";
            // 
            // inventario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1144, 475);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.buttonCORTE);
            this.Controls.Add(this.buttonCREDITO);
            this.Controls.Add(this.buttonINVENTARIO);
            this.Controls.Add(this.buttonCOMPRAS);
            this.Controls.Add(this.buttonPRODUCTOS);
            this.Controls.Add(this.buttonVENTA);
            this.Name = "inventario";
            this.Text = "inventario";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label USUARIO;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button buttonCOMFIRMAR_MERMA;
        private System.Windows.Forms.Label labelCATA_MERMA;
        private System.Windows.Forms.Label labelMOTIVO_MERMA;
        private System.Windows.Forms.TextBox textBoxBUSCAR_PRODUCTO;
        private System.Windows.Forms.Button buttonCANCELAR;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button buttonCORTE;
        private System.Windows.Forms.Button buttonCREDITO;
        private System.Windows.Forms.Button buttonINVENTARIO;
        private System.Windows.Forms.Button buttonCOMPRAS;
        private System.Windows.Forms.Button buttonPRODUCTOS;
        private System.Windows.Forms.Button buttonVENTA;
        private System.Windows.Forms.Label labelPRODUCTO;
        private System.Windows.Forms.Label labelexistencias;
        private System.Windows.Forms.Label labelCANTIDAD_MERMAR;
        private System.Windows.Forms.Label labelselect;
        private System.Windows.Forms.Label labelLOTE;
        private System.Windows.Forms.Label labelmotivocantidad;
    }
}

