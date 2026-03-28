using DynamicTaskLoader.attributes;
using DynamicTaskLoader.utils;
using System;
using System.Collections.Generic;
using System.Text;

using TaskMarker = DynamicTaskLoader.attributes.TaskMarker;

namespace DynamicTaskLoader.tasks
{
    [TaskMarker("FizzBuzz", Difficulty.EASY)]
    public class FizzBuzzTask : ITask
    {
        public void ExecuteTask()
        {
            int minimum = Input.GetInput<int>("Minimum?");
            int maximum = Input.GetInput("Maximum?", Input.MINIMUM, minimum);

            for(int i = minimum; i <= maximum; i++)
            {
                string output = CheckNumber(i);
                Input.Output(output);
            }
        }

        private string CheckNumber(int number)
        {
            if (number % 15 == 0) return "FizzBuzz";
            else if (number % 5 == 0) return "Fizz";
            else if (number % 3 == 0) return "Buzz";
            else return number.ToString();
        }
    }
}
