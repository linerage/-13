using System;
using System.Collections.Generic;

namespace ZooSystem
{
    public abstract class Animal
    {
        public string Species { get; set; }
        public int Age { get; set; }
        public string Habitat { get; set; }
        public string Diet { get; set; }

        public Animal(string species, int age, string habitat, string diet)
        {
            Species = species;
            Age = age;
            Habitat = habitat;
            Diet = diet;
        }
        public virtual string GetInfo()
        {
            return $"{Species}, {Age} лет | Среда: {Habitat} | Рацион: {Diet}";
        }
    }
    public class Mammal : Animal
    {
        public string FurType { get; set; }
        public int GestationPeriod { get; set; } 

        public Mammal(string species, int age, string habitat, string diet,
                     string furType, int gestationPeriod)
            : base(species, age, habitat, diet)
        {
            FurType = furType;
            GestationPeriod = gestationPeriod;
        }
        public override string GetInfo()
        {
            return $"{base.GetInfo()} | Мех: {FurType} | Беременность: {GestationPeriod} мес.";
        }
    }
    public class Bird : Animal
    {
        public double Wingspan { get; set; } 
        public string NestingType { get; set; }

        public Bird(string species, int age, string habitat, string diet,
                   double wingspan, string nestingType)
            : base(species, age, habitat, diet)
        {
            Wingspan = wingspan;
            NestingType = nestingType;
        }

        public override string GetInfo()
        {
            return $"{base.GetInfo()} | Размах крыльев: {Wingspan}м | Гнездование: {NestingType}";
        }
    }
    public class Reptile : Animal
    {
        public string SkinType { get; set; }
        public double EnvironmentTemperature { get; set; } 

        public Reptile(string species, int age, string habitat, string diet,
                      string skinType, double environmentTemperature)
            : base(species, age, habitat, diet)
        {
            SkinType = skinType;
            EnvironmentTemperature = environmentTemperature;
        }

        public override string GetInfo()
        {
            return $"{base.GetInfo()} | Кожа: {SkinType} | Температура: {EnvironmentTemperature}°C";
        }
    }
    public class Fish : Animal
    {
        public string ScaleType { get; set; }
        public int HabitatDepth { get; set; } 

        public Fish(string species, int age, string habitat, string diet,
                   string scaleType, int habitatDepth)
            : base(species, age, habitat, diet)
        {
            ScaleType = scaleType;
            HabitatDepth = habitatDepth;
        }
        public override string GetInfo()
        {
            return $"{base.GetInfo()} | Чешуя: {ScaleType} | Глубина: {HabitatDepth}м";
        }
    }
    public class Zoo
    {
        private List<Animal> animals = new List<Animal>();

        public void AddAnimal(Animal animal)
        {
            animals.Add(animal);
        }
        public void DisplayAllAnimals()
        {
            Console.WriteLine("=== УЧЕТ ЖИВОТНЫХ ЗООПАРКА ===");
            foreach (var animal in animals)
            {
                Console.WriteLine(animal.GetInfo());
            }
        }
    }
    class Program
    {
        static void Main()
        {
            Zoo zoo = new Zoo();
            zoo.AddAnimal(new Mammal("Африканский лев", 5, "Саванна", "Хищник", "Короткий мех", 4));
            zoo.AddAnimal(new Mammal("Азиатский слон", 15, "Тропический лес", "Травоядный", "Толстая кожа", 22));

            zoo.AddAnimal(new Bird("Беркут", 3, "Горы", "Хищник", 2.3, "На скалах"));
            zoo.AddAnimal(new Bird("Фламинго", 2, "Водно-болотные угодья", "Всеядный", 1.5, "На мелководье"));

            zoo.AddAnimal(new Reptile("Королевский питон", 4, "Тропический лес", "Хищник", "Чешуйчатая", 28.5));
            zoo.AddAnimal(new Reptile("Морская черепаха", 25, "Океан", "Всеядный", "Панцирь", 26.0));

            zoo.AddAnimal(new Fish("Большая белая акула", 8, "Океан", "Хищник", "Плакоидная", 300));
            zoo.AddAnimal(new Fish("Золотая рыбка", 1, "Пресноводный водоем", "Всеядный", "Костистая", 2));

            zoo.DisplayAllAnimals();
        }
    }
}