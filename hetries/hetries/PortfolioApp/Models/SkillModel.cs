namespace PortfolioApp.Models;

public class SkillModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Proficiency { get; set; } // 1-100
    public string Category { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
}
