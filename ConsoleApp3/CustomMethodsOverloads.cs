using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class CustomMethodsOverloads
    {
        public static string CustomSubstring(string str, int startIndex)
        {
            string result = "";
            if (str == null)
            {
                Console.WriteLine("Input string is null.");
            }
            else if (startIndex<0 || startIndex >= str.Length)
            {
                Console.WriteLine("Start index is out of range.");
            }
            else
            {
                for (int i = startIndex; i< str.Length; i++) { 
                    result += str[i];
                }
            }
            return result;
        }
        public static string CustomSubstring(string str, int startIndex, int Length)
        {
            string result = "";
            if (str == null)
            {
                Console.WriteLine("Input string is null.");
            }
            else if (startIndex < 0 || startIndex >= str.Length)
            {
                Console.WriteLine("Start index is out of range.");
            }
            else
            {
                for (int i = startIndex; i<startIndex + Length && i < str.Length; i++)
                {
                    result += str[i];
                }
            }
            return result;
        }
        public static bool CustomContains(string text, string word)
        {
            word = word.ToLower();
            text = text.ToLower();
            
            for (int i = 0; i<= text.Length - word.Length; i++)
            {
                bool same = true;
                for (int j = 0; j < word.Length; j++) { 
                    if (text[i + j] != word[j])
                    {
                        same = false;
                        break;
                    }
                    if (same)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }
}

