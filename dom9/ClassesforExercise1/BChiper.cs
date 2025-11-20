using System;

namespace dom9.Classes
{
    internal class BChiper : ICipher
    {
        public string Encode(string text)
        {
            return ReverseText(text);
        }
        public string Decode(string text)
        {
            return ReverseText(text); 
        }
        private string ReverseText(string text)
        {
            char[] result = new char[text.Length];
            for (int i = 0; i < text.Length; i++)
            {
                char currChar = text[i];
                if (char.IsLetter(currChar))
                {
                    char baseChar = char.IsUpper(currChar) ? 'А' : 'а';
                    int alphabetSize = 32;
                    int currentPos = currChar - baseChar;
                    int reversedPos = alphabetSize - 1 - currentPos;
                    result[i] = (char)(baseChar + reversedPos);
                }
                else
                {
                    result[i] = currChar;
                }
            }
            return new string(result);
        }
    }
}

