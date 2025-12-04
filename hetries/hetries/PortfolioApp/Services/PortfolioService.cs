using PortfolioApp.Models;

namespace PortfolioApp.Services;

public class PortfolioService
{
    private ProfileModel _profile = new()
    {
        Id = 1,
        FullName = "John Doe",
        Title = "Full Stack Developer",
        Bio = "Passionate software developer with 5+ years of experience building web applications using modern technologies.",
        Email = "john.doe@example.com",
        Phone = "+1 (555) 123-4567",
        Location = "San Francisco, CA",
        ProfileImage = "https://via.placeholder.com/200",
        LinkedInUrl = "https://linkedin.com",
        GithubUrl = "https://github.com",
        TwitterUrl = "https://twitter.com",
        ResumePdfUrl = "#"
    };

    private List<SkillModel> _skills = new()
    {
        new SkillModel { Id = 1, Name = "C#", Proficiency = 95, Category = "Backend", Icon = "💻" },
        new SkillModel { Id = 2, Name = "Blazor", Proficiency = 90, Category = "Frontend", Icon = "⚡" },
        new SkillModel { Id = 3, Name = "JavaScript", Proficiency = 85, Category = "Frontend", Icon = "📝" },
        new SkillModel { Id = 4, Name = "SQL Server", Proficiency = 88, Category = "Database", Icon = "🗄️" },
        new SkillModel { Id = 5, Name = "React", Proficiency = 80, Category = "Frontend", Icon = "⚛️" },
        new SkillModel { Id = 6, Name = "Azure", Proficiency = 75, Category = "Cloud", Icon = "☁️" }
    };

    private List<ProjectModel> _projects = new()
    {
        new ProjectModel
        {
            Id = 1,
            Title = "E-Commerce Platform",
            Description = "A full-stack e-commerce platform built with Blazor and ASP.NET Core with real-time updates and payment integration.",
            Technologies = "C#, Blazor, SQL Server, Stripe",
            ImageUrl = "https://via.placeholder.com/400x250",
            ProjectUrl = "https://project1.com",
            GithubUrl = "https://github.com/project1",
            CreatedDate = new DateTime(2023, 6, 1),
            Featured = true
        },
        new ProjectModel
        {
            Id = 2,
            Title = "Task Management Application",
            Description = "Real-time task management application with team collaboration features and notifications.",
            Technologies = "Blazor, SignalR, MongoDB, Azure",
            ImageUrl = "https://via.placeholder.com/400x250",
            ProjectUrl = "https://project2.com",
            GithubUrl = "https://github.com/project2",
            CreatedDate = new DateTime(2023, 8, 15),
            Featured = true
        },
        new ProjectModel
        {
            Id = 3,
            Title = "Analytics Dashboard",
            Description = "Interactive analytics dashboard with real-time data visualization and reporting capabilities.",
            Technologies = "React, Node.js, PostgreSQL, Chart.js",
            ImageUrl = "https://via.placeholder.com/400x250",
            ProjectUrl = "https://project3.com",
            GithubUrl = "https://github.com/project3",
            CreatedDate = new DateTime(2023, 3, 20),
            Featured = false
        }
    };

    private List<EducationModel> _education = new()
    {
        new EducationModel
        {
            Id = 1,
            Institution = "San Francisco State University",
            Degree = "Bachelor of Science",
            Field = "Computer Science",
            StartDate = new DateTime(2016, 9, 1),
            EndDate = new DateTime(2020, 5, 31),
            Description = "Graduated with honors. Focus on software development and web technologies.",
            GPA = "3.8"
        },
        new EducationModel
        {
            Id = 2,
            Institution = "Microsoft",
            Degree = "Certification",
            Field = "Azure Developer Associate",
            StartDate = new DateTime(2022, 1, 1),
            EndDate = new DateTime(2022, 6, 30),
            Description = "Certified Azure Developer Associate",
            GPA = "N/A"
        }
    };

    public ProfileModel GetProfile()
    {
        return _profile;
    }

    public void UpdateProfile(ProfileModel profile)
    {
        _profile = profile;
    }

    public List<SkillModel> GetSkills()
    {
        return _skills;
    }

    public void AddSkill(SkillModel skill)
    {
        skill.Id = _skills.Count > 0 ? _skills.Max(s => s.Id) + 1 : 1;
        _skills.Add(skill);
    }

    public void UpdateSkill(SkillModel skill)
    {
        var existingSkill = _skills.FirstOrDefault(s => s.Id == skill.Id);
        if (existingSkill != null)
        {
            _skills.Remove(existingSkill);
            _skills.Add(skill);
        }
    }

    public void DeleteSkill(int id)
    {
        _skills.RemoveAll(s => s.Id == id);
    }

    public List<ProjectModel> GetProjects()
    {
        return _projects;
    }

    public void AddProject(ProjectModel project)
    {
        project.Id = _projects.Count > 0 ? _projects.Max(p => p.Id) + 1 : 1;
        _projects.Add(project);
    }

    public void UpdateProject(ProjectModel project)
    {
        var existingProject = _projects.FirstOrDefault(p => p.Id == project.Id);
        if (existingProject != null)
        {
            _projects.Remove(existingProject);
            _projects.Add(project);
        }
    }

    public void DeleteProject(int id)
    {
        _projects.RemoveAll(p => p.Id == id);
    }

    public List<EducationModel> GetEducation()
    {
        return _education;
    }

    public void AddEducation(EducationModel education)
    {
        education.Id = _education.Count > 0 ? _education.Max(e => e.Id) + 1 : 1;
        _education.Add(education);
    }

    public void UpdateEducation(EducationModel education)
    {
        var existingEducation = _education.FirstOrDefault(e => e.Id == education.Id);
        if (existingEducation != null)
        {
            _education.Remove(existingEducation);
            _education.Add(education);
        }
    }

    public void DeleteEducation(int id)
    {
        _education.RemoveAll(e => e.Id == id);
    }
}
