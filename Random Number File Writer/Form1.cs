namespace Random_Number_File_Writer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void generateButton_Click(object sender, EventArgs e)
        {
            // Gets a random generator
            Random rand = new Random();

            // Defines the output file and integer placeholders.
            StreamWriter outputfile;
            int randomInt;
            int amount;

            // Attempts to convert the user's input into an integer
            if (int.TryParse(amountBox.Text, out amount))
            {
                try
                {
                    // Prompts the user to save the file.
                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        // Creates a new file with the filename the user typed.
                        outputfile = File.CreateText(saveFileDialog.FileName);

                        // Loops the amount of times the user requested
                        for (int i = 0; i < amount; i++)
                        {
                            // Adds a random number between 0-100.
                            randomInt = rand.Next(100);
                            outputfile.WriteLine(randomInt.ToString());
                        }

                        // Closes the file it was writing to save all changes.
                        outputfile.Close();

                        // Shows the user it was successfully created!
                        MessageBox.Show("File was successfully created!");
                    }
                }
                catch (Exception ex)
                {
                    // Displays an error
                    MessageBox.Show(ex.Message);
                }

            }
            else
            {
                // If the input cannot be converted into an integer, throws an error
                MessageBox.Show("Please enter a whole number.");
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // Closes the program whenn the exit button is pressed.
            this.Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Focuses on the amount box once the form loads
            amountBox.Focus();
        }
    }
}
