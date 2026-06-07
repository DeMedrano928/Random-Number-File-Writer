namespace Random_Number_File_Writer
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
            Button generateButton;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            amountLabel = new Label();
            amountBox = new TextBox();
            exitButton = new Button();
            saveFileDialog = new SaveFileDialog();
            generateButton = new Button();
            SuspendLayout();
            // 
            // generateButton
            // 
            resources.ApplyResources(generateButton, "generateButton");
            generateButton.Name = "generateButton";
            generateButton.UseVisualStyleBackColor = true;
            generateButton.Click += generateButton_Click;
            // 
            // amountLabel
            // 
            resources.ApplyResources(amountLabel, "amountLabel");
            amountLabel.Name = "amountLabel";
            // 
            // amountBox
            // 
            resources.ApplyResources(amountBox, "amountBox");
            amountBox.Name = "amountBox";
            // 
            // exitButton
            // 
            resources.ApplyResources(exitButton, "exitButton");
            exitButton.Name = "exitButton";
            exitButton.UseVisualStyleBackColor = true;
            exitButton.Click += exitButton_Click;
            // 
            // saveFileDialog
            // 
            saveFileDialog.DefaultExt = "txt";
            resources.ApplyResources(saveFileDialog, "saveFileDialog");
            // 
            // Form1
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(exitButton);
            Controls.Add(generateButton);
            Controls.Add(amountBox);
            Controls.Add(amountLabel);
            Name = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label amountLabel;
        private TextBox amountBox;
        private Button exitButton;
        private SaveFileDialog saveFileDialog;
    }
}
