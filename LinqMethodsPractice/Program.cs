using LinqMethodsPractice;

var people=new List<Person>()
{
    new Person(name:"Anisa",age:18,cityId:1),
    new Person(name:"Samir",age:22,cityId:2),
    new Person(name:"Damir",age:25,cityId:3),
    new Person(name:"Dilnoza",age:32,cityId:1),
    new Person(name:"Rahima",age:28,cityId:2),
    new Person(name:"Tarona",age:23,cityId:3),
    new Person(name:"Bahrom",age:24,cityId:1)
    
};

var cities=new  List<City>()
{
    new City(1,"Dushanbe"),
    new City(2,"Khujand"),
    new City(3,"Panjakentt"),
};
//Task1
var p5 = from p in people
    where p.Age > 25
    select new
    {
        Name = p.Name,
        Age = p.Age
    };

//Task2
Console.WriteLine("*****************");
var task2=people.OrderBy(p=>p.Age).OrderByDescending(p=>p.Name).ToList();
var sortedPeople = people
    .OrderBy(p => p.Age)        
    .ThenBy(p => p.Name)         
    .Select(p => new
    {
        p.Id,
        p.Name,
        p.Age 
    })
    .ToList();

foreach (var p in sortedPeople)
{
    Console.WriteLine($"{p.Name} {p.Age}");
}

Console.WriteLine("/*********/*/*/*/*");
//Task3
//var task3=people.OrderBy(p=>p.Name.First()).ToList();
var task33 = people.GroupBy(p => p.Name[0].ToString().ToUpper())
    .OrderBy(g => g.Key)
    .Select(g => new
    {
        FirstLetter = g.Key,
        Count = g.Count(),
        People = g.Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Age
                }
            ).OrderBy(p => p.Name)
            .ToList()
    });
foreach (var f in task33)
{
    Console.WriteLine($"{f.FirstLetter} {f.Count.ToString()}");
}

Console.WriteLine("/*/*/*/*/*/**/*/*/*/*/");
//Task4
var cityPeople = people.Join(
    cities,
    p => p.CityId,
    c => c.Id,
    (p, c) => new { p.Name, CityName = c.Name }).ToList();

foreach (var c in cityPeople)
    {
    Console.WriteLine($"{c.Name} {c.CityName}");
    }

List<string> vowels = ["A", "E", "O", "Y", "U", "I"];
//Task5
var task5=people.Where(p=>vowels.Contains(p.Name[0].ToString().ToUpper())).ToList().Sum(p=>p.Age);
Console.WriteLine($"Total  age: {task5}");

//Task6
var task6 = people.GroupBy(p => p.Name[0].ToString().ToUpper()).OrderBy(g=>g.Key)
    .Select(p => new
    {
        peopleCount = p.Count(),
        group = p.Key
    }).ToList();

foreach (var g in task6)
{
    Console.WriteLine($"{g.group} {g.peopleCount}");
    
}
    
//Task7
var task7=people.Join(
    cities,
    p => p.CityId,
    c => c.Id,
    (person, city) => new { person, cityName = city.Name })
    .GroupBy(p => p.cityName).Select(c => new
        {
            CiyName=c.Key,
            Count=c.Count()
        }
    ).OrderByDescending(x=>x.Count).ToList();

foreach (var g in task7)
{
    Console.WriteLine($"{g.CiyName} {g.Count}");
}


//Task8
var task8=people.Where(p=>p.Age>22 ||  p.Age<27)
    .Join(
        cities,
        p => p.CityId,
        c => c.Id,
        (p, city) => new { person=p, cityName = city.Name })
    .Where(c=>c.cityName.StartsWith("D")).Select(x=>new
    {
        Name=x.person.Name,
        Age=x.person.Age,
        CityName=x.cityName
    }).ToList();


foreach (var g in task8)
{
    Console.WriteLine($"{g.Name} {g.Age} {g.CityName}");
}

Console.WriteLine("////////Clastasks///////////");

//CLASSTASKS_29
//Task1
var task1 = people.Where(p => p.Name.Length > 4).ToList();
foreach (var p in task1)
{
    Console.WriteLine($"{p.Name} {p.Name.Length}");
}

//Task2
var task22 = people
    .GroupBy(x => x.CityId)
    .Select(s => s.OrderBy(c => c.Age).First()).ToList();
foreach (var p in task22)
{
    Console.WriteLine($"{p.Name} {p.Age} {p.CityId}");
}


//Task3
var task23 = cities.Select(x => new
{
    CityName = x.Name,
    Residents = people.Where(p => p.CityId == x.Id).ToList(),
    AverageAge = people.Where(p => p.CityId == x.Id).Average(p => p.Age),
});

foreach (var p in task23)
{
    Console.WriteLine($"{p.CityName} {p.AverageAge}");
}
//Task4
var task24 = people.Join(
    cities,
    p => p.CityId,
    c => c.Id,
    (p, city) => new { p.Name, CityName = city.Name })
    .GroupBy(p => p.CityName).Select(c => new
    {
        CityName = c.Key,
        CityResidents=c.Select(x=>x.Name).ToList()
    }
    );
foreach (var resident in task24)
{
    Console.WriteLine($"City: {resident.CityName}");
    foreach (var name in resident.CityResidents)
    {
        Console.WriteLine($" - {name}");
    }
}
//Task5
var task55=people.Join(
    cities,
    p => p.CityId,
    c => c.Id,
    (p, city) => new { p.Name, CityName = city.Name }).Where(p=>p.CityName.StartsWith("D") || p.CityName.StartsWith("Kh"))
    .Select(f=>new
    {
        PersonName=f.Name,
        CityName=f.CityName
    }).ToList();
foreach (var p in task55)
{
    Console.WriteLine($"{p.PersonName} {p.CityName}");
}

