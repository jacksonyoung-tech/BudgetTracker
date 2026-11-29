using Microsoft.VisualBasic;

namespace BudgetTracker
{
    public partial class BudgetTracker : Form
    {
        //List to store the bills entered by the user
        List<Bill> bills = new List<Bill>();
        private void CalculateBudget()
        {
            //This method calculates the total bills and subtracts it from the income to get the leftover amount
            decimal income;
            decimal totalBills = 0;
            decimal leftOver;
            decimal savingsAllocation = 0.5m; // 50% of leftover amount for savings
            decimal personalAllocation = 0.3m; // 30% of leftover amount for personal spending
            decimal emergencyAllocation = 0.2m; // 20% of leftover amount for emergency fund
            decimal savings;
            decimal personal;
            decimal emergency;
            DateTime payDate = dtpPayDate.Value.Date;
            int month = payDate.Month;
            int year = payDate.Year;
            DateTime firstDayOfMonth = new DateTime(year, month, 1);
            DateTime lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
            int numberOfPayCycles = 0;

            if (decimal.TryParse(txtIncome.Text, out income))
            {
                if (cmbPayFrequency.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a pay frequency.");
                    return;
                }

                if (cmbPayFrequency.SelectedItem is IncomeFrequency payFrequency)
                {
                    while (payDate <= lastDayOfMonth)
                    {
                        numberOfPayCycles++;
                        payDate = GetNextPayDate(payDate, payFrequency);

                    }
                }
                income *= numberOfPayCycles;

                foreach (Bill bill in bills)
                {
                    totalBills += CalculateMonthlyBillTotal(bill, firstDayOfMonth, lastDayOfMonth);
                }
                leftOver = income - totalBills;
                if (leftOver < 0)
                {
                    txtCalculate.Text = $"You are over budget by {Math.Abs(leftOver).ToString("C")}. Please review your bills.";
                }
                else
                {
                    savings = leftOver * savingsAllocation;
                    personal = leftOver * personalAllocation;
                    emergency = leftOver * emergencyAllocation;
                    txtCalculate.Text = $"Remaining Money: {leftOver.ToString("C")}{Environment.NewLine}Savings: {savings.ToString("C")}{Environment.NewLine}Personal: {personal.ToString("C")}{Environment.NewLine}Emergency: {emergency.ToString("C")}";
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid income amount.");
            }
        }
        private decimal CalculateMonthlyBillTotal(Bill bill, DateTime firstDayOfMonth, DateTime lastDayOfMonth)
        {
            // Implementation for calculating monthly bill total
            int numberOfOccurrences = 0;
            DateTime nextDueDate = bill.DueDate;
            DateTime originalDueDate = bill.DueDate;            
            int originalDay = originalDueDate.Day;            

            while (nextDueDate < firstDayOfMonth)
            {               
                if (bill.Frequency == BillFrequency.OneOff)
                {
                    return 0m; // One-off bills that are due before the first day of the month are not counted
                }
                else if (bill.Frequency == BillFrequency.Weekly)
                {
                    nextDueDate = nextDueDate.AddDays(7);
                }
                else if (bill.Frequency == BillFrequency.Fortnightly)
                {
                    nextDueDate = nextDueDate.AddDays(14);
                }
                else if (bill.Frequency == BillFrequency.Monthly)
                {
                    DateTime nextMonthDate = nextDueDate.AddMonths(1);
                    int daysInMonth = DateTime.DaysInMonth(nextMonthDate.Year, nextMonthDate.Month);
                    int adjustedDay = Math.Min(originalDay, daysInMonth);

                    nextDueDate = new DateTime(nextMonthDate.Year, nextMonthDate.Month, adjustedDay);
                }
                else if (bill.Frequency == BillFrequency.Quarterly)
                {
                    DateTime nextQuarterDate = nextDueDate.AddMonths(3);
                    int daysInMonth = DateTime.DaysInMonth(nextQuarterDate.Year, nextQuarterDate.Month);
                    int adjustedDay = Math.Min(originalDay, daysInMonth);

                    nextDueDate = new DateTime(nextQuarterDate.Year, nextQuarterDate.Month, adjustedDay);
                }
                else if (bill.Frequency == BillFrequency.EverySixMonths)
                {
                    DateTime nextEverySixMonthDate = nextDueDate.AddMonths(6);
                    int daysInMonth = DateTime.DaysInMonth(nextEverySixMonthDate.Year, nextEverySixMonthDate.Month);
                    int adjustedDay = Math.Min(originalDay, daysInMonth);

                    nextDueDate = new DateTime(nextEverySixMonthDate.Year, nextEverySixMonthDate.Month, adjustedDay);
                }
                else if (bill.Frequency == BillFrequency.Yearly)
                {
                    DateTime nextYearDate = nextDueDate.AddYears(1);
                    int daysInMonth = DateTime.DaysInMonth(nextYearDate.Year, nextYearDate.Month);
                    int adjustedDay = Math.Min(originalDay, daysInMonth);

                    nextDueDate = new DateTime(nextYearDate.Year, nextYearDate.Month, adjustedDay);
                }
            }
            while (nextDueDate <= lastDayOfMonth)
            {
                numberOfOccurrences++;
                if (bill.Frequency == BillFrequency.OneOff)
                {
                    break; // One-off bills are only counted once
                }
                else if (bill.Frequency == BillFrequency.Weekly)
                {
                    nextDueDate = nextDueDate.AddDays(7);
                }
                else if (bill.Frequency == BillFrequency.Fortnightly)
                {
                    nextDueDate = nextDueDate.AddDays(14);
                }
                else if (bill.Frequency == BillFrequency.Monthly)
                {
                    DateTime nextMonthDate = nextDueDate.AddMonths(1);
                    int daysInMonth = DateTime.DaysInMonth(nextMonthDate.Year, nextMonthDate.Month);
                    int adjustedDay = Math.Min(originalDay, daysInMonth);

                    nextDueDate = new DateTime(nextMonthDate.Year, nextMonthDate.Month, adjustedDay);
                }
                else if (bill.Frequency == BillFrequency.Quarterly)
                {
                    DateTime nextQuarterDate = nextDueDate.AddMonths(3);
                    int daysInMonth = DateTime.DaysInMonth(nextQuarterDate.Year, nextQuarterDate.Month);
                    int adjustedDay = Math.Min(originalDay, daysInMonth);

                    nextDueDate = new DateTime(nextQuarterDate.Year, nextQuarterDate.Month, adjustedDay);
                }
                else if (bill.Frequency == BillFrequency.EverySixMonths)
                {
                    DateTime nextEverySixMonthDate = nextDueDate.AddMonths(6);
                    int daysInMonth = DateTime.DaysInMonth(nextEverySixMonthDate.Year, nextEverySixMonthDate.Month);
                    int adjustedDay = Math.Min(originalDay, daysInMonth);

                    nextDueDate = new DateTime(nextEverySixMonthDate.Year, nextEverySixMonthDate.Month, adjustedDay);
                }
                else if (bill.Frequency == BillFrequency.Yearly)
                {
                    DateTime nextYearDate = nextDueDate.AddYears(1);
                    int daysInMonth = DateTime.DaysInMonth(nextYearDate.Year, nextYearDate.Month);
                    int adjustedDay = Math.Min(originalDay, daysInMonth);

                    nextDueDate = new DateTime(nextYearDate.Year, nextYearDate.Month, adjustedDay);
                }
            }
            return bill.Amount * numberOfOccurrences;
        }
        private decimal CalculateSinkingFundContribution(SinkingFund sinkingFund, IncomeFrequency payFrequency, DateTime nextPayDate)
        {
            decimal remainingAmount = sinkingFund.Bill.Amount - sinkingFund.CurrentSavedAmount;
            if (remainingAmount <= 0)
            {
                return 0m; // No contribution needed if the bill is already fully funded
            }
            DateTime currentDay = nextPayDate.Date;
            TimeSpan timeUntilDue = sinkingFund.Bill.DueDate - currentDay;
            if (timeUntilDue <= TimeSpan.Zero)
            {
                return remainingAmount; // If the due date has passed, contribute the remaining amount
            }

            int numberOfPayCycles = 0;
            while (currentDay <= sinkingFund.Bill.DueDate)
            {
                numberOfPayCycles++;
                currentDay = GetNextPayDate(currentDay, payFrequency);
            }
            return remainingAmount / numberOfPayCycles;
        }
        private DateTime GetNextPayDate(DateTime currentPayDate, IncomeFrequency payFrequency)
        {
            int originalPayDay = currentPayDate.Day;
            DateTime nextPayDate = currentPayDate;
            if (payFrequency == IncomeFrequency.Weekly)
            {
                nextPayDate = nextPayDate.AddDays(7);
            }
            else if (payFrequency == IncomeFrequency.Fortnightly)
            {
                nextPayDate = nextPayDate.AddDays(14);
            }
            else if (payFrequency == IncomeFrequency.Monthly)
            {
                nextPayDate = nextPayDate.AddMonths(1);
                int daysInMonth = DateTime.DaysInMonth(nextPayDate.Year, nextPayDate.Month);
                int adjustedDay = Math.Min(originalPayDay, daysInMonth);
                nextPayDate = new DateTime(nextPayDate.Year, nextPayDate.Month, adjustedDay);
            }
            else
            {
                throw new InvalidOperationException("Unsupported pay frequency.");
            }
            return nextPayDate;
        }
        public BudgetTracker()
        {
            InitializeComponent();
            
            cmbPayFrequency.Text = "-- Select Frequency --";
            cmbPayFrequency.Items.Add(IncomeFrequency.Weekly);
            cmbPayFrequency.Items.Add(IncomeFrequency.Fortnightly);
            cmbPayFrequency.Items.Add(IncomeFrequency.Monthly);

            cmbBillFrequency.Text = "-- Select Frequency --";
            cmbBillFrequency.Items.Add(BillFrequency.OneOff);
            cmbBillFrequency.Items.Add(BillFrequency.Weekly);
            cmbBillFrequency.Items.Add(BillFrequency.Fortnightly);
            cmbBillFrequency.Items.Add(BillFrequency.Monthly);
            cmbBillFrequency.Items.Add(BillFrequency.Quarterly);
            cmbBillFrequency.Items.Add(BillFrequency.EverySixMonths);
            cmbBillFrequency.Items.Add(BillFrequency.Yearly);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            decimal bill;
            //If statement to check if the amount entered is a valid decimal number
            if (decimal.TryParse(txtAmount.Text, out bill))
            {
                /*Nested if statement to check if the description is not empty or whitespace.
                 If it is not empty, it will capitalize the first letter of the description and add the bill to the list*/
                if (!string.IsNullOrWhiteSpace(txtDescription.Text))
                {
                    if (cmbBillFrequency.SelectedIndex == -1)
                    {
                    MessageBox.Show("Please select a bill frequency.");
                    return;
                    }
                
                    txtDescription.Text = txtDescription.Text.Substring(0, 1).ToUpper() + txtDescription.Text.Substring(1);
                    bills.Add(new Bill { Amount = bill, Description = txtDescription.Text, DueDate = dtpDueDate.Value.Date, Frequency = (BillFrequency)cmbBillFrequency.SelectedItem });
                    lstBills.Items.Add($"Bill: {txtDescription.Text} | Due Date: {dtpDueDate.Value.Date.ToString("d")} | Amount: {bill.ToString("C")} | Frequency: {cmbBillFrequency.SelectedItem}");
                    txtAmount.Clear();
                    txtDescription.Clear();
                    cmbBillFrequency.SelectedIndex = -1;
                    cmbBillFrequency.Text = "-- Select Frequency --";
                }
                else
                {
                    MessageBox.Show("Please enter a valid description.");
                    txtDescription.Clear();
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid number.");
                txtAmount.Clear();
            }

        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            CalculateBudget(); // Call the method to calculate the budget when the button is clicked
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            int selectedIndex = lstBills.SelectedIndex;
            if (selectedIndex != -1)
            {
                bills.RemoveAt(selectedIndex);
                lstBills.Items.RemoveAt(selectedIndex);

                CalculateBudget(); // Recalculate the budget after removing a bill

                MessageBox.Show("Bill removed successfully.");

            }
            else
            {
                MessageBox.Show("Please select a bill to remove.");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            lstBills.Items.Clear();
            bills.Clear();
            txtCalculate.Clear();
            txtIncome.Clear();
            txtAmount.Clear();
            txtDescription.Clear();
            cmbPayFrequency.SelectedIndex = -1; // Reset to default selection
            cmbPayFrequency.Text = "-- Select Frequency --"; // Reset the text to default
            cmbBillFrequency.SelectedIndex = -1; // Reset to default selection
            cmbBillFrequency.Text = "-- Select Frequency --"; // Reset the text to default

            MessageBox.Show("Everything has been cleared.");
        }
    }

}