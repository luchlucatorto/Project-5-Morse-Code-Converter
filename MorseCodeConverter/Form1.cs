// Name: Luciano Lucatorto
// Date: 6/21/2026

using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

namespace MorseCodeConverter
{
    public partial class Form1 : Form
    {
        // Dictionary that holds all of the Alphabet, Number, and special character translations for morse code
        Dictionary<char, string> morseCode =
            new Dictionary<char, string>()
        {
            {'A', ".-"},
            {'B', "-..."},
            {'C', "-.-."},
            {'D', "-.."},
            {'E', "."},
            {'F', "..-."},
            {'G', "--."},
            {'H', "...."},
            {'I', ".."},
            {'J', ".---"},
            {'K', "-.-"},
            {'L', ".-.."},
            {'M', "--"},
            {'N', "-."},
            {'O', "---"},
            {'P', ".--."},
            {'Q', "--.-"},
            {'R', ".-."},
            {'S', "..."},
            {'T', "-"},
            {'U', "..-"},
            {'V', "...-"},
            {'W', ".--"},
            {'X', "-..-"},
            {'Y', "-.--"},
            {'Z', "--.."},

            {'0', "-----"},
            {'1', ".----"},
            {'2', "..---"},
            {'3', "...--"},
            {'4', "....-"},
            {'5', "....."},
            {'6', "-...."},
            {'7', "--..."},
            {'8', "---.."},
            {'9', "----."},

            {' ', "/"},
            {',', "--..--"},
            {'.', ".-.-.-"},
            {'?', "..--.."}
        };

        public Form1()
        {
            InitializeComponent();
        }

        // Button to convert from english to morse code
        private void btnConvert_Click(object sender, EventArgs e)
        {
            string input = txtInput.Text.ToUpper();
            StringBuilder output = new StringBuilder();

            foreach (char ch in input)
            {
                if (morseCode.ContainsKey(ch))
                {
                    output.Append(morseCode[ch] + " ");
                }
            }

            lblOutput.Text = output.ToString();
        }

        // Button to exit the applicaiton
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}