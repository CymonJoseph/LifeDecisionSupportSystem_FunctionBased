using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LifeDecisionSupportSystem_FunctionBased
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // 1. INPUT VALIDATION
        bool IsEmpty(string input)
        {
            return string.IsNullOrWhiteSpace(input);
        }

        bool IsNumeric(string input)
        {
            return double.TryParse(input, out _);
        }

        // 2. FINANCIAL FEASIBILITY
        string CheckAffordability(double budget, double cost)
        {
            if (cost <= budget * 0.5)
                return "Affordable";
            else if (cost <= budget)
                return "Not Affordable";
            else
                return "Critical";
        }

        // 3. PRIORITY SCORE
        int ConvertUrgency(string urgency)
        {
            switch (urgency)
            {
                case "Low": return 1;
                case "Medium": return 2;
                case "High": return 3;
                default: return 0;
            }
        }

        int ComputePriority(int importance, string urgency)
        {
            return importance * ConvertUrgency(urgency);
        }

        // 4. RISK EVALUATION
        string EvaluateRisk(string risk)
        {
            switch (risk)
            {
                case "Low": return "Safe";
                case "Medium": return "Moderate";
                case "High": return "High Risk";
                default: return "Unknown";
            }
        }

        // 5. DECISION ENGINE
        string GenerateDecision(string affordability, int priority, string risk)
        {
            if (risk == "High Risk")
                return "Not Recommended";

            if (affordability == "Critical")
                return "Not Recommended";

            if (priority >= 15 && affordability == "Affordable")
                return "Proceed Immediately";

            if (priority >= 8)
                return "Proceed with Caution";

            return "Delay Decision";
        }

        // 6. EXPLANATION
        string GenerateExplanation(string affordability, int priority, string risk, string decision)
        {
            return $"Based on affordability ({affordability}), priority ({priority}), and risk ({risk}), decision is {decision}.";
        }

        // 7. DISPLAY FUNCTION
        void DisplayResult(string aff, int priority, string risk, string decision, string explanation)
        {
            label6.Text = "Affordability: " + aff;
            label7.Text = "Priority Score: " + priority;
            label8.Text = "Risk: " + risk;
            label9.Text = "Decision: " + decision;
            label10.Text = explanation;
        }

        // 8. RESET FUNCTION
        void ResetFields()
        {
            textBox1.Clear();
            textBox2.Clear();
            comboBox1.SelectedIndex = -1;
            numericUpDown1.Value = 1;
            comboBox2.SelectedIndex = -1;

            label6.Text = "";
            label7.Text = "";
            label8.Text = "";
            label9.Text = "";
            label10.Text = "";
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Empty validation
            if (IsEmpty(textBox1.Text) || IsEmpty(textBox2.Text))
            {
                MessageBox.Show("Please fill all required fields.");
                return;
            }

            // 2. Numeric validation
            if (!IsNumeric(textBox1.Text) || !IsNumeric(textBox2.Text))
            {
                MessageBox.Show("Budget and Cost must be numeric.");
                return;
            }

            // 3. ComboBox validation (IMPORTANT FIX)
            if (comboBox1.SelectedIndex == -1 || comboBox2.SelectedIndex == -1)
            {
                MessageBox.Show("Please select urgency and risk level.");
                return;
            }

            // 4. Convert inputs
            double budget = Convert.ToDouble(textBox1.Text);
            double cost = Convert.ToDouble(textBox2.Text);
            int importance = (int)numericUpDown1.Value;
            string urgency = comboBox1.Text;
            string risk = comboBox2.Text;

            // 5. Processing
            string affordability = CheckAffordability(budget, cost);
            int priority = ComputePriority(importance, urgency);
            string riskResult = EvaluateRisk(risk);
            string decision = GenerateDecision(affordability, priority, riskResult);
            string explanation = GenerateExplanation(affordability, priority, riskResult, decision);

            // 6. Display output
            DisplayResult(affordability, priority, riskResult, decision, explanation);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ResetFields();
        }
    }
}
