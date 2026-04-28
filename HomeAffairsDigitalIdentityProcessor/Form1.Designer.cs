namespace HomeAffairsDigitalIdentityProcessor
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            label2 = new Label();
            txtName = new TextBox();
            cmbCitizen = new TextBox();
            label3 = new Label();
            txtID = new TextBox();
            label4 = new Label();
            btnValidate = new Button();
            label5 = new Label();
            btnGenerate = new Button();
            contextMenuStrip1 = new ContextMenuStrip(components);
            txtOutput = new RichTextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(192, 16);
            label1.Name = "label1";
            label1.Size = new Size(320, 25);
            label1.TabIndex = 0;
            label1.Text = "Home Affairs Digital Identity Processor";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(213, 90);
            label2.Name = "label2";
            label2.Size = new Size(142, 25);
            label2.TabIndex = 1;
            label2.Text = "enter your name";
            // 
            // textBox1
            // 
            txtName.Location = new Point(401, 87);
            txtName.Name = "txtName";
            txtName.Size = new Size(150, 31);
            txtName.TabIndex = 2;
            // 
            // textBox2
            // 
            cmbCitizen.Location = new Point(401, 207);
            cmbCitizen.Name = "cmbCitizen";
            cmbCitizen.Size = new Size(150, 31);
            cmbCitizen.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(192, 210);
            label3.Name = "label3";
            label3.Size = new Size(201, 25);
            label3.TabIndex = 3;
            label3.Text = "CHOOSE YOUR CITIZEN";
            // 
            // textBox3
            // 
            txtID.Location = new Point(401, 142);
            txtID.Name = "txtID";
            txtID.Size = new Size(150, 31);
            txtID.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(213, 145);
            label4.Name = "label4";
            label4.Size = new Size(116, 25);
            label4.TabIndex = 5;
            label4.Text = "enter your ID";
            // 
            // button1
            // 
            btnValidate.Location = new Point(305, 276);
            btnValidate.Name = "btnValidate";
            btnValidate.Size = new Size(124, 45);
            btnValidate.TabIndex = 7;
            btnValidate.Text = "VALIDATE ID";
            btnValidate.UseVisualStyleBackColor = true;
            btnValidate.Click += new EventHandler(this.btnValidate_Click);
            // 
            // label5
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(294, 348);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(138, 25);
            lblResult.TabIndex = 8;
            lblResult.Text = "Validation result";
            // 
            // button2
            // 
            btnGenerate.Location = new Point(314, 388);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(182, 34);
            btnGenerate.TabIndex = 9;
            btnGenerate.Text = "Generate Profile";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += new EventHandler(this.btnGenerate_Click);
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(24, 24);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // richTextBox1
            // 
            txtOutput.Location = new Point(314, 488);
            txtOutput.Name = "txtOutput";
            txtOutput.Size = new Size(266, 196);
            txtOutput.TabIndex = 11;
            txtOutput.Text = "";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 739);
            Controls.Add(txtOutput);
            Controls.Add(button2);
            Controls.Add(lblResult);
            Controls.Add(btnValidate);
            Controls.Add(txtID);
            Controls.Add(label4);
            Controls.Add(cmbCitizen);
            Controls.Add(label3);
            Controls.Add(txtName);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtName;
        private TextBox cmbCitizen;
        private Label label3;
        private TextBox txtID;
        private Label label4;
        private Button btnValidate;
        private Label lblResult;
        private Button btnGenerate;
        private ContextMenuStrip contextMenuStrip1;
        private RichTextBox txtOutput;
    }
}
