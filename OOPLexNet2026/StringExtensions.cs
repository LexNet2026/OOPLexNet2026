using System;
using System.Collections.Generic;
using System.Text;

namespace OOPLexNet2026
{
    internal static class StringExtensions
    {

        //public static string AddString(this string firstWord, string secondWord)
        //{
        //    return $"{firstWord} {secondWord}"; 
        //}

        extension(string text)
        {
            public string AddString(string secondWord)
            {
                return $"{text} {secondWord}"; 
            }

            public bool IsLong
            {
                get { return text.Length > 10; }
            }
        }
    }
}
