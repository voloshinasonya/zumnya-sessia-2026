namespace StudentResultsApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer? components = null;
        private System.Windows.Forms.ListBox lstResults = null!;
        private System.Windows.Forms.Button btnSuccessful = null!;
        private System.Windows.Forms.Label lblAverage = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lstResults = new System.Windows.Forms.ListBox();
            btnSuccessful = new System.Windows.Forms.Button();
            lblAverage = new System.Windows.Forms.Label();
            SuspendLayout();

            lstResults.FormattingEnabled = true;
            lstResults.ItemHeight = 20;
            lstResults.Location = new System.Drawing.Point(20, 20);
            lstResults.Name = "lstResults";
            lstResults.Size = new System.Drawing.Size(260, 144);
            lstResults.TabIndex = 0;

            btnSuccessful.Location = new System.Drawing.Point(20, 180);
            btnSuccessful.Name = "btnSuccessful";
            btnSuccessful.Size = new System.Drawing.Size(120, 35);
            btnSuccessful.TabIndex = 1;
            btnSuccessful.Text = "Успішні";
            btnSuccessful.UseVisualStyleBackColor = true;
            btnSuccessful.Click += btnSuccessful_Click;

            lblAverage.AutoSize = true;
            lblAverage.Location = new System.Drawing.Point(20, 230);
            lblAverage.Name = "lblAverage";
            lblAverage.Size = new System.Drawing.Size(120, 20);
            lblAverage.TabIndex = 2;
            lblAverage.Text = "Середній бал: 0.00";

            ClientSize = new System.Drawing.Size(300, 275);
            Controls.Add(lstResults);
            Controls.Add(btnSuccessful);
            Controls.Add(lblAverage);
            Name = "Form1";
            Text = "Результати студентів";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}