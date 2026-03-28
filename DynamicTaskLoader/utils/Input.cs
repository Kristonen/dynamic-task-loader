using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace DynamicTaskLoader.utils
{
    public class Input
    {
        public const int MINIMUM = 0;
        public const int MAXIMUM = 1;
        public const int MINANDMAX = 3;
        public static T GetInput<T>(string description)
        {
            while (true)
            {
                Console.WriteLine(description);
                string input = Console.ReadLine();
                if(TryConvert<T>(input, out T result))
                {
                    return result;
                }
            }
        }

        public static int GetInput(string description, int flag, params int[] numbers)
        {
            while (true)
            {
                Console.WriteLine(description);
                string input = Console.ReadLine();
                if(!TryConvert(input, out int result))
                {
                    continue;
                }
                if (CheckFlag(result, flag, numbers))
                {
                    return result;
                }
            }
        }

        private static bool CheckFlag(int input, int flag, params int[] numbers)
        {
            if (flag == MINIMUM)
            {
                return input > numbers[0];
            }
            else if(flag == MAXIMUM)
            {
                return input < numbers[0];
            }
            else
            {
                return input > numbers[0] && input < numbers[1];
            }
        }

        public static void Output(object obj)
        {
            Console.WriteLine(obj);
        }

        private static bool TryConvert<T>(string input, out T result)
        {
            result = default;
            try
            {
                var converter = TypeDescriptor.GetConverter(typeof(T));
                if (converter != null && converter.CanConvertFrom(typeof(string)))
                {
                    result = (T)converter.ConvertFrom(input);
                    return true;
                }
            }
            catch { }
            return false;
        }
    }
}
