namespace PortfolioApp.Models;

public class ProfileModel
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string ProfileImage { get; set; } = string.Empty;
    public string LinkedInUrl { get; set; } = string.Empty;
    public string GithubUrl { get; set; } = string.Empty;
    public string TwitterUrl { get; set; } = string.Empty;
    public string? ResumePdfUrl { get; set; }
}
