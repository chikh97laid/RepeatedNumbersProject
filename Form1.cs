using Guna.UI2.WinForms;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;




namespace Repeated_Numbers_Project
{

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // update button values
            UpdateButtons();

        }

        //  Random numbers seed
        Random rand = new Random();

       
        private void UpdateButtons()
        {
            // this function will update all buttons values and make some effect to them
            this.Controls.OfType<Guna2Button>()
                .Where(button => button.Name.StartsWith("guna2Button")) // الأزرار التي تبدأ بهذا الاسم
                .ToList()
                .ForEach(button =>
                {

                    button.Text = rand.Next(0, 10).ToString();
                    button.FillColor = Color.FromArgb(94, 148, 255);
                    button.ForeColor = Color.WhiteSmoke;

                });

            gtbTextEnter.Text = string.Empty;
            gtbTextEnter.Focus();
        }

        private bool IsMatch(Guna2Button btn)
        {
            // this function will compare if the button name starts with 'guna'
            // and it text matches the field text value.
            return btn.Name.StartsWith("guna2Button") && btn.Text == gtbTextEnter.Text;

        }

        private void DisplayMessage(string text, string caption, MessageBoxIcon icon)
        {
            // for displaying a message box to user.
            MessageBox.Show(text, caption, MessageBoxButtons.OK, icon);

            gtbTextEnter.Focus();

        }

        private void HighLightRepeatingNumbers()
        {
            // change the fillcolor of buttons

            int RepeatedCounter = 0;

            this.Controls.OfType<Guna2Button>()
          .Where(button => IsMatch(button))
          .ToList()
          .ForEach(button =>
          {
              button.FillColor = Color.Red;
              button.ForeColor = Color.Green;
              RepeatedCounter++;
          }

          );

            // show a message for frequency digit
            DisplayMessage($"the Digit {gtbTextEnter.Text} is Repeated {RepeatedCounter} Time(s).",
                "Frequency", MessageBoxIcon.Information);          
            return;
        }

        private void guna2ControlBox1_Click(object sender, EventArgs e)
        {
            //close form
            this.Close();
        }

        private void gtbText_Validating(object sender, CancelEventArgs e)
        {
            // for inter a valid number
            if (!(int.TryParse(gtbTextEnter.Text, out int Result)))
            {
                e.Cancel = true;
                gtbTextEnter.Focus();
                errorProvider1.SetError(gtbTextEnter, "You should enter a number!");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(gtbTextEnter, "");
            }
        }

        private void gbtnUpdate_Click(object sender, EventArgs e)
        {
            UpdateButtons();
        }

        private bool isValidNumber(string Input, out int result)
        {
            //check if the number is valid or not
            return int.TryParse(Input, out result);
        }

        private bool isWithinRange(int Number)
        {
            //check if the number within the range
            return Number >= 0 && Number <= 9;
        }

        private void validateInput(string input)
        {
            // if the input is not a number
            if (!isValidNumber(input, out int number))
            {
                DisplayMessage("You should enter a number, not a string.", "Error", MessageBoxIcon.Error);

                gtbTextEnter.Text = string.Empty;
                return;
            }

            // if the number out of the range
            if(!isWithinRange(number))
            {
                DisplayMessage("Enter a number between 0 and 9.", "Error", MessageBoxIcon.Warning);          
                return;
            }

            // the number is valid and meets the requirements.
            HighLightRepeatingNumbers();

        }

        private void gbtnCheckRepeatNum_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(gtbTextEnter.Text))
            {
                DisplayMessage("The field is empty!", "Error", MessageBoxIcon.Warning);

                return;
                
            }

            validateInput(gtbTextEnter.Text);

        }

    }
}
