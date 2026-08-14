namespace Rabbit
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
            dataGridView1 = new DataGridView();
            matricula = new DataGridViewTextBoxColumn();
            rt1 = new RichTextBox();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { matricula });
            dataGridView1.Location = new Point(47, 57);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(502, 435);
            dataGridView1.TabIndex = 0;
            // 
            // matricula
            // 
            matricula.HeaderText = "Matrícula";
            matricula.Name = "matricula";
            // 
            // rt1
            // 
            rt1.Location = new Point(596, 59);
            rt1.Name = "rt1";
            rt1.Size = new Size(739, 596);
            rt1.TabIndex = 1;
            rt1.Text = "";
            // 
            // button1
            // 
            button1.Location = new Point(146, 587);
            button1.Name = "button1";
            button1.Size = new Size(269, 68);
            button1.TabIndex = 2;
            button1.Text = "OK";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1429, 771);
            Controls.Add(button1);
            Controls.Add(rt1);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Ingreso";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn matricula;
        private RichTextBox rt1;
        private Button button1;
    }
}
