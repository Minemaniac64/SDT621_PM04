using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PayrollSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                // Once the button is clicked, read the contractor name from input field
                string contractorName = txbName.Text;

                // Check if contractor name is empty
                if (string.IsNullOrWhiteSpace(contractorName))
                {
                    MessageBox.Show("Contractor name cannot be empty");
                    return;
                }

                // Convert hours worked input to double
                // TryParse prevents crash if user enters non-numeric values
                if (!double.TryParse(txbHoursWorked.Text, out double hoursWorked))
                {
                    MessageBox.Show("Please enter a valid numeric value for hours worked");
                    return;
                }

                // Ensure hours worked is not negative
                if (hoursWorked < 0)
                {
                    MessageBox.Show("Hours worked cannot be negative");
                    return;
                }

                // Convert dependants input to integer
                // TryParse prevents invalid numeric input errors
                if (!int.TryParse(txbDependants.Text, out int dependants))
                {
                    MessageBox.Show("Please enter a valid numeric value for dependants");
                    return;
                }

                // Ensure dependants is not negative
                if (dependants < 0)
                {
                    MessageBox.Show("Dependants cannot be negative");
                    return;
                }

                // Limit dependants to a reasonable maximum value
                if (dependants > 10)
                {
                    MessageBox.Show("Dependants cannot exceed 10");
                    return;
                }

                // Setting hourly rate (fixed value)
                double hourlyRate = 950.00;

                // Calculating gross pay (hours worked * hourly rate)
                double grossPay = hoursWorked * hourlyRate;

                // Calculating PAYE deduction (tax adjusted by dependants)
                double PAYE = (grossPay - (grossPay * 0.0575 * dependants)) * 0.25;

                // Calculating UIF deduction (1% of gross pay)
                double UIF = grossPay * 0.01;

                // Calculating membership fee (13% of gross pay)
                double membershipFee = grossPay * 0.13;

                // Calculating total deductions
                double totalDeduction = PAYE + UIF + membershipFee;

                // Calculating net pay after deductions
                double netPay = grossPay - UIF - PAYE - membershipFee;

                // Display gross pay formatted as currency
                txbGrossPay.Text = $"{grossPay:C2}";

                // Display PAYE deduction
                txbPAYEDeduction.Text = $"{PAYE:C2}";

                // Display UIF deduction
                txbUIFDeduction.Text = $"{UIF:C2}";

                // Display membership fee
                txbMemebershipFee.Text = $"{membershipFee:C2}";

                // Display total deductions
                txbTotalDeduction.Text = $"{totalDeduction:C2}";

                // Display final net pay
                txbNetPay.Text = $"{netPay:C2}";
            }
            catch (Exception ex)
            {
                // Handles unexpected runtime errors
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            // Clearing contractor input field
            txbName.Clear();

            // Clearing hours worked input field
            txbHoursWorked.Clear();

            // Clearing dependants input field
            txbDependants.Clear();

            // Clearing gross pay output field
            txbGrossPay.Clear();

            // Clearing PAYE output field
            txbPAYEDeduction.Clear();

            // Clearing UIF output field
            txbUIFDeduction.Clear();

            // Clearing membership fee output field
            txbMemebershipFee.Clear();

            // Clearing total deduction output field
            txbTotalDeduction.Clear();

            // Clearing net pay output field
            txbNetPay.Clear();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            // Closing the application
            Environment.Exit(0);
        }
    }
}