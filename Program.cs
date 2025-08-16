using System;
using System.Collections.Generic;
using System.Linq;

namespace TravelPlannerBudget
{
    class BudgetPlan
    {
        public decimal TotalBudget { get; private set; }
        public int Days { get; private set; }
        public Dictionary<string, decimal> Weights { get; private set; }
        public Dictionary<string, decimal> Minima { get; private set; }
        public Dictionary<string, decimal> Allocation { get; private set; }

        public BudgetPlan(decimal totalBudget, int days,
                          Dictionary<string, decimal> weights,
                          Dictionary<string, decimal> minima)
        {
            TotalBudget = totalBudget;
            Days = days;
            Weights = weights;
            Minima = minima;
            Allocation = new Dictionary<string, decimal>();

            if (weights.Values.Sum() <= 0)
                throw new ArgumentException("Total weight must be positive.");

            if (minima.Values.Sum() > totalBudget)
                throw new ArgumentException("Minima exceed total budget.");

            Allocate();
        }

        private void Allocate()
        {
            decimal remaining = TotalBudget;

            // Initial proportional allocation
            foreach (var cat in Weights.Keys)
            {
                decimal portion = (Weights[cat] / Weights.Values.Sum()) * TotalBudget;
                Allocation[cat] = portion;
            }

            // Enforce minima
            foreach (var cat in Minima.Keys)
            {
                if (Allocation[cat] < Minima[cat])
                {
                    decimal diff = Minima[cat] - Allocation[cat];
                    Allocation[cat] = Minima[cat];
                    remaining -= diff; // reduce remaining pool
                }
            }

            // Adjust categories proportionally for fairness
            decimal allocatedSoFar = Allocation.Values.Sum();
            if (allocatedSoFar != TotalBudget)
            {
                decimal scale = TotalBudget / allocatedSoFar;
                foreach (var cat in Allocation.Keys.ToList())
                {
                    Allocation[cat] = Math.Round(Allocation[cat] * scale, 2);
                }
            }
        }

        public void PrintPlan()
        {
            Console.WriteLine($"Total Budget: {TotalBudget:C}, Days: {Days}\n");
            foreach (var cat in Allocation)
            {
                decimal perDay = cat.Value / Days;
                Console.WriteLine($"{cat.Key,-10}: {cat.Value:C} total | {perDay:C} per day");
            }
            Console.WriteLine($"\nCheck: Allocations sum = {Allocation.Values.Sum():C}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            decimal totalBudget = 1000m;
            int days = 5;

            var weights = new Dictionary<string, decimal>
            {
                { "Stay", 40 },
                { "Transport", 25 },
                { "Food", 25 },
                { "Misc", 10 }
            };

            var minima = new Dictionary<string, decimal>
            {
                { "Stay", 300 },
                { "Transport", 100 },
                { "Food", 150 },
                { "Misc", 0 }
            };

            BudgetPlan plan = new BudgetPlan(totalBudget, days, weights, minima);
            plan.PrintPlan();
        }
    }
}
