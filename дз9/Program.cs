using System;
using System.Collections.Generic;

//Интерфейс 
public interface IGame
{
    void Play(string teamName);
}

//Игры 
public class Beach : IGame { public void Play(string t) => Console.WriteLine($"{t} проходит пляж"); }
public class Mousetrap : IGame { public void Play(string t) => Console.WriteLine($"{t} бежит через мышеловку"); }
public class Sea : IGame { public void Play(string t) => Console.WriteLine($"{t} гребет по морю"); }
public class Fishing : IGame { public void Play(string t) => Console.WriteLine($"{t} ловит рыбу"); }
public class Postmen : IGame { public void Play(string t) => Console.WriteLine($"{t} разносит почту"); }
public class Hill : IGame { public void Play(string t) => Console.WriteLine($"{t} поднимается на горку"); }

//Наша новая игра
public class Labyrinth : IGame { public void Play(string t) => Console.WriteLine($"{t} ищет выход из лабиринта"); }

//Класс
public class BigRace
{
    private List<IGame> _games = new List<IGame>();

    //Добавление игры 
    public void AddGame(IGame game) { _games.Add(game); }

    //Проведение гонок для команд
    public void StartRace(List<string> teams)
    {
        foreach (var game in _games)
        {
            Console.WriteLine($"\n Испытание ");
            foreach (var team in teams)
            {
                game.Play(team);
            }
        }
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Большие гонки. Ведущий: Оливье Ганьян");

        //Создаем команды
        List<string> teams = new List<string> { "Испания", "Франция", "Китай", "Казахстан" };

        //Настраиваем гонку 
        BigRace race = new BigRace();
        race.AddGame(new Beach());
        race.AddGame(new Mousetrap());
        race.AddGame(new Sea());
        race.AddGame(new Fishing());
        race.AddGame(new Postmen());
        race.AddGame(new Hill());
        
        race.AddGame(new Labyrinth());

        //Запуск
        race.StartRace(teams);
    }
}