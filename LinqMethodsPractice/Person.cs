namespace LinqMethodsPractice;

public class Person
{
    public long Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public int CityId { get; set; }
    
    public Person()
    {
    }

    public Person(string name, int age, int cityId)
    {
        Name = name;
        Age = age;
        CityId = cityId;
    }
}