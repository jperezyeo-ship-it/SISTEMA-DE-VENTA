namespace SISTEMA_DE_VENTA
{
    partial class login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(login));
            this.bienvenida = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.ENTRADA = new FontAwesome.Sharp.IconButton();
            this.ING_CONTRASEÑA = new System.Windows.Forms.TextBox();
            this.USUARIO = new System.Windows.Forms.Label();
            this.CONTRASEÑA = new System.Windows.Forms.Label();
            this.ING_USUARIO = new System.Windows.Forms.TextBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.iconButton1 = new FontAwesome.Sharp.IconButton();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // bienvenida
            // 
            this.bienvenida.AutoSize = true;
            this.bienvenida.BackColor = System.Drawing.Color.Teal;
            this.bienvenida.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bienvenida.Location = new System.Drawing.Point(32, 28);
            this.bienvenida.Name = "bienvenida";
            this.bienvenida.Size = new System.Drawing.Size(185, 28);
            this.bienvenida.TabIndex = 6;
            this.bienvenida.Text = "Bienvienido a caja";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Teal;
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.ENTRADA);
            this.panel1.Controls.Add(this.ING_CONTRASEÑA);
            this.panel1.Controls.Add(this.USUARIO);
            this.panel1.Controls.Add(this.CONTRASEÑA);
            this.panel1.Controls.Add(this.ING_USUARIO);
            this.panel1.Location = new System.Drawing.Point(2, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(286, 446);
            this.panel1.TabIndex = 7;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(68, 71);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(128, 121);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            // 
            // ENTRADA
            // 
            this.ENTRADA.BackColor = System.Drawing.Color.DarkGreen;
            this.ENTRADA.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ENTRADA.ForeColor = System.Drawing.Color.White;
            this.ENTRADA.IconChar = FontAwesome.Sharp.IconChar.SignInAlt;
            this.ENTRADA.IconColor = System.Drawing.Color.White;
            this.ENTRADA.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ENTRADA.IconSize = 30;
            this.ENTRADA.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ENTRADA.Location = new System.Drawing.Point(35, 383);
            this.ENTRADA.Name = "ENTRADA";
            this.ENTRADA.Size = new System.Drawing.Size(211, 44);
            this.ENTRADA.TabIndex = 4;
            this.ENTRADA.Text = "ABRIR CAJA";
            this.ENTRADA.UseVisualStyleBackColor = false;
            this.ENTRADA.Click += new System.EventHandler(this.ENTRADA_Click);
            // 
            // ING_CONTRASEÑA
            // 
            this.ING_CONTRASEÑA.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ING_CONTRASEÑA.Location = new System.Drawing.Point(35, 318);
            this.ING_CONTRASEÑA.Name = "ING_CONTRASEÑA";
            this.ING_CONTRASEÑA.Size = new System.Drawing.Size(211, 34);
            this.ING_CONTRASEÑA.TabIndex = 3;
            this.ING_CONTRASEÑA.UseSystemPasswordChar = true;
            this.ING_CONTRASEÑA.TextChanged += new System.EventHandler(this.ING_CONTRASEÑA_TextChanged);
            // 
            // USUARIO
            // 
            this.USUARIO.AutoSize = true;
            this.USUARIO.BackColor = System.Drawing.Color.Teal;
            this.USUARIO.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.USUARIO.Location = new System.Drawing.Point(31, 204);
            this.USUARIO.Name = "USUARIO";
            this.USUARIO.Size = new System.Drawing.Size(70, 23);
            this.USUARIO.TabIndex = 0;
            this.USUARIO.Text = "Usuario";
            // 
            // CONTRASEÑA
            // 
            this.CONTRASEÑA.AutoSize = true;
            this.CONTRASEÑA.BackColor = System.Drawing.Color.Teal;
            this.CONTRASEÑA.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CONTRASEÑA.Location = new System.Drawing.Point(31, 282);
            this.CONTRASEÑA.Name = "CONTRASEÑA";
            this.CONTRASEÑA.Size = new System.Drawing.Size(99, 23);
            this.CONTRASEÑA.TabIndex = 2;
            this.CONTRASEÑA.Text = "Contraseña";
            // 
            // ING_USUARIO
            // 
            this.ING_USUARIO.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ING_USUARIO.Location = new System.Drawing.Point(35, 230);
            this.ING_USUARIO.Name = "ING_USUARIO";
            this.ING_USUARIO.Size = new System.Drawing.Size(211, 34);
            this.ING_USUARIO.TabIndex = 1;
            this.ING_USUARIO.TextChanged += new System.EventHandler(this.ING_USUARIO_TextChanged);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(284, 2);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(515, 446);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 9;
            this.pictureBox2.TabStop = false;
            // 
            // iconButton1
            // 
            this.iconButton1.BackColor = System.Drawing.Color.Red;
            this.iconButton1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iconButton1.ForeColor = System.Drawing.Color.White;
            this.iconButton1.IconChar = FontAwesome.Sharp.IconChar.SignOut;
            this.iconButton1.IconColor = System.Drawing.Color.White;
            this.iconButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButton1.IconSize = 30;
            this.iconButton1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconButton1.Location = new System.Drawing.Point(568, 385);
            this.iconButton1.Name = "iconButton1";
            this.iconButton1.Size = new System.Drawing.Size(211, 44);
            this.iconButton1.TabIndex = 9;
            this.iconButton1.Text = "SALIR";
            this.iconButton1.UseVisualStyleBackColor = false;
            this.iconButton1.Click += new System.EventHandler(this.iconButton1_Click);
            // 
            // login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.iconButton1);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.bienvenida);
            this.Controls.Add(this.panel1);
            this.Name = "login";
            this.Text = "login";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label bienvenida;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label CONTRASEÑA;
        private System.Windows.Forms.TextBox ING_CONTRASEÑA;
        private System.Windows.Forms.Label USUARIO;
        private System.Windows.Forms.TextBox ING_USUARIO;
        private FontAwesome.Sharp.IconButton ENTRADA;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private FontAwesome.Sharp.IconButton iconButton1;
    }
}

