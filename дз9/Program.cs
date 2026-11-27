using System;

//Создание интерфейса
public interface ICipher
{
    string Encode(string text);
    string Decode(string text);
}

//Класс АСipher 
public class ACipher : ICipher
{
    public string Encode(string text)
    {
        char[] chars = text.ToCharArray();
        for (int i = 0; i < chars.Length; i++)
        {
            if (char.IsLetter(chars[i])) 
                chars[i] = (char)(chars[i] + 1); 
        }
        return new string(chars);
    }

    public string Decode(string text)
    {
        char[] chars = text.ToCharArray();
        for (int i = 0; i < chars.Length; i++)
        {
            if (char.IsLetter(chars[i]))
                chars[i] = (char)(chars[i] - 1); 
        }
        return new string(chars);
    }
}

//Класс BCipher 
public class BCipher : ICipher
{
    public string Encode(string text)
    {
        char[] chars = text.ToCharArray();
        for (int i = 0; i < chars.Length; i++)
        {
            if (char.IsLetter(chars[i]))
            {
                // Формула для отзеркаливания буквы
                char baseChar = char.IsUpper(chars[i]) ? 'А' : 'а';
                chars[i] = (char)(baseChar + ('я' - chars[i])); 
            }
        }
        return new string(chars);
    }

    public string Decode(string text)
    {
        return Encode(text); 
    }
}

class Program
{
    static void Main()
    {
        string original = "Привет Мир";
        Console.WriteLine("Оригинал: " + original);

        ICipher aCipher = new ACipher();
        string encodedA = aCipher.Encode(original);
        Console.WriteLine($"ACipher: {encodedA} -> Дешифровка: {aCipher.Decode(encodedA)}");

        ICipher bCipher = new BCipher();
        string encodedB = bCipher.Encode(original);
        Console.WriteLine($"BCipher: {encodedB} -> Дешифровка: {bCipher.Decode(encodedB)}");
    }
}