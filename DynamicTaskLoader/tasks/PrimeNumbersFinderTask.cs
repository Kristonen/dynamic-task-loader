using System;
using System.Collections.Generic;
using System.Text;
using DynamicTaskLoader.attributes;
using DynamicTaskLoader.utils;
using TaskMarker = DynamicTaskLoader.attributes.TaskMarker;

namespace DynamicTaskLoader.tasks
{
    [TaskMarker("Prime-Numbers-Finder", Difficulty.NORMAL)]
    internal class PrimeNumbersFinderTask : ITask
    {
        public void ExecuteTask()
        {
            int minimum = Input.GetInput<int>("Minimum?");
            int maximum = Input.GetInput("Maximum?", Input.MINIMUM, minimum);

            for (int i = minimum; i <= maximum; i++)
            {
                if(IsPrimeNumber(i)) Console.WriteLine(i);
            }
        }

        private bool IsPrimeNumber(int number)
        {
            if (number == 1) return false;
            if (number == 2) return true;
            if (number % 2 == 0) return false;
            for(int i = 3; i < number; i += 2)
            {
                if(number % i == 0) return false;
            }
            return true;
        }
    }
}
