namespace LinqClassTasks;

public class City
{
    public long Id { get; set; }
    public string Name { get; set; }

    public City(long id,string name)
    {
        Id = id;
        Name = name;
    }
}