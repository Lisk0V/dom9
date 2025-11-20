using System;

namespace dom9.Classes
{
    internal class ACipher : ICipher
    {
        public string Encode(string text)
        {
            return ShiftText(text, 1);
        }
        public string Decode(string text)
        {
            return ShiftText(text, -1);
        }
        private string ShiftText(string text, int shift)
        {
            char[] result = new char[text.Length];
            for (int i = 0; i < text.Length; i++)
            {
                char currChar = text[i];
                if (char.IsLetter(currChar))
                {
                    char baseChar = char.IsUpper(currChar) ? 'А' : 'а';
                    int alphabetSize = 32; 
                    int shiftedPos = (currChar - baseChar + shift + alphabetSize) % alphabetSize;
                    result[i] = (char)(baseChar + shiftedPos);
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

