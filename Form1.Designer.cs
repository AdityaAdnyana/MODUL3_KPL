namespace project1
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
            label1 = new Label();
            tbInputName = new TextBox();
            btSubmit = new Button();
            labelOutputName = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(127, 182);
            label1.Name = "label1";
            label1.Size = new Size(154, 37);
            label1.TabIndex = 0;
            label1.Text = "Your Name:";
            // 
            // tbInputName
            // 
            tbInputName.Location = new Point(287, 179);
            tbInputName.Name = "tbInputName";
            tbInputName.Size = new Size(225, 43);
            tbInputName.TabIndex = 1;
            // 
            // btSubmit
            // 
            btSubmit.Location = new Point(309, 330);
            btSubmit.Name = "btSubmit";
            btSubmit.Size = new Size(169, 52);
            btSubmit.TabIndex = 2;
            btSubmit.Text = "Submit";
            btSubmit.UseVisualStyleBackColor = true;
            btSubmit.Click += btSubmit_Click;
            // 
            // labelOutputName
            // 
            labelOutputName.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            labelOutputName.AutoSize = true;
            labelOutputName.Location = new Point(287, 71);
            labelOutputName.Name = "labelOutputName";
            labelOutputName.Size = new Size(227, 37);
            labelOutputName.TabIndex = 3;
            labelOutputName.Text = "                              ";
            labelOutputName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(15F, 37F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(labelOutputName);
            Controls.Add(btSubmit);
            Controls.Add(tbInputName);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Modul 3 Aditya Adnyana";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox tbInputName;
        private Button btSubmit;
        private Label labelOutputName;
    }
}
