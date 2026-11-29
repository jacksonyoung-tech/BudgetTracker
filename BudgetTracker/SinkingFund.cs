using System;
using System.Collections.Generic;
using System.Text;

namespace BudgetTracker
{
    public class SinkingFund
    {
        public SinkingFund(Bill bill)
        {
            this.Bill = bill;
        }
        public Bill Bill { get; }
        public decimal CurrentSavedAmount { get; set; }       
        public ContributionFrequency ContributionFrequency { get; set; }
        public decimal PlannedContribution { get; set; }

    }
}
