namespace Project1.Entities
{
    public class TaskItem
    {
    public int Id {get;set;}
    public string? Title {get;set;}
    public string? Description {get;set;}
    public Boolean IsCompleted {get;set;}
    public DateTime DueDate {get;set;}
    public DateTime Created_at {get;set;}

    }
}