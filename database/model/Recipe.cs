namespace lab1;

public class Recipe
{
    public long Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public int Steps { get; set; }

    public Recipe(string title, string description, int steps)
    {
        Title = title;
        Description = description;
        Steps = steps;
    }

    public string GetTitle() => Title;
    public string GetDescription() => Description;
    public int GetSteps() => Steps;

    public void SetTitle(string title) => Title = title;
    public void SetDescription(string description) => Description = description;
    public void SetSteps(int steps) => Steps = steps;
}