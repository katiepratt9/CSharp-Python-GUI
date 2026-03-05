using System;
using System.IO;
using System.Windows.Forms;


namespace AcademicCaseRecordManager
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter both username and password.", "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                //read all lines from users.txt
                string[] lines = File.ReadAllLines("users.txt");
                bool found = false;

                foreach (string line in lines)
                {
                    string[] parts = line.Split(',');

                    if (parts.Length == 3)
                    {
                        string user = parts[0].Trim();
                        string pass = parts[1].Trim();
                        string role = parts[2].Trim();

                        if (user == username && pass == password)
                        {
                            found = true;
                            MessageBox.Show($"Login successful! Role: {role}", "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            //pass role and username to Form2
                            Form2 f2 = new Form2(role, username);
                            f2.Show();
                            this.Hide();
                            break;
                        }
                    }
                }

                if (!found)
                {
                    MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show("Error: users.txt file not found!", "File Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error reading users.txt: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
