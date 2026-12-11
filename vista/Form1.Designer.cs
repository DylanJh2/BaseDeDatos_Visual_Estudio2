namespace UniversidadApp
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
            dvgEstudiantes = new DataGridView();
            btnCargar = new Button();
            ((System.ComponentModel.ISupportInitialize)dvgEstudiantes).BeginInit();
            SuspendLayout();
            // 
            // dvgEstudiantes
            // 
            dvgEstudiantes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvgEstudiantes.Location = new Point(50, 36);
            dvgEstudiantes.Name = "dvgEstudiantes";
            dvgEstudiantes.Size = new Size(240, 150);
            dvgEstudiantes.TabIndex = 0;
            // 
            // btnCargar
            // 
            btnCargar.Location = new Point(50, 210);
            btnCargar.Name = "btnCargar";
            btnCargar.Size = new Size(124, 23);
            btnCargar.TabIndex = 1;
            btnCargar.Text = "Cargar Estudiantes";
            btnCargar.UseVisualStyleBackColor = true;
            btnCargar.Click += btnCargar_Click_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCargar);
            Controls.Add(dvgEstudiantes);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dvgEstudiantes).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dvgEstudiantes;
        private Button btnCargar;
    }
}
