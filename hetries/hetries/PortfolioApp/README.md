# Portfolio Web App - Blazor

A professional, responsive portfolio web application built with Blazor WebAssembly that showcases your skills, projects, education, and profile. Features an integrated admin panel for real-time content management.

## Features

- **Responsive Design**: Works seamlessly on desktop, tablet, and mobile devices
- **Dark Theme**: Professional dark theme with gradient accents
- **Portfolio Sections**:
  - Profile/Hero Section with social links
  - Skills with proficiency indicators
  - Featured Projects with tech tags
  - Education timeline
  - Contact information and social links

- **Admin Panel**:
  - Edit profile information
  - Manage skills (add, edit, delete)
  - Manage projects (add, edit, delete)
  - Manage education (add, edit, delete)
  - Real-time updates reflected on main portfolio

- **Professional UI**:
  - Smooth animations and transitions
  - Interactive hover effects
  - Clean, modern design
  - Accessibility-focused

## Technology Stack

- **Framework**: .NET 8.0 Blazor WebAssembly
- **Language**: C#
- **Styling**: CSS3 with CSS Grid and Flexbox
- **Components**: Razor Components
- **State Management**: In-memory service layer

## Project Structure

```
PortfolioApp/
├── Components/
│   ├── Layout/
│   │   └── MainLayout.razor          # Main layout wrapper
│   ├── Home.razor                    # Main portfolio page
│   ├── Admin.razor                   # Admin dashboard
│   ├── EditProfile.razor             # Profile editor
│   ├── ManageSkills.razor            # Skills management
│   ├── ManageProjects.razor          # Projects management
│   └── ManageEducation.razor         # Education management
├── Models/
│   ├── ProfileModel.cs               # Profile data model
│   ├── SkillModel.cs                 # Skill data model
│   ├── ProjectModel.cs               # Project data model
│   └── EducationModel.cs             # Education data model
├── Services/
│   └── PortfolioService.cs           # Service layer with in-memory data
├── wwwroot/
│   ├── css/
│   │   ├── app.css                   # Base styles
│   │   └── portfolio.css             # Portfolio-specific styles
│   └── index.html                    # HTML entry point
├── App.razor                         # Router configuration
├── Program.cs                        # Application entry point
└── PortfolioApp.csproj              # Project configuration
```

## Getting Started

### Prerequisites
- .NET 8.0 SDK or later
- Visual Studio Code or Visual Studio 2022

### Installation

1. **Clone or navigate to the project folder**
   ```bash
   cd PortfolioApp
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Run the application**
   ```bash
   dotnet run
   ```

4. **Open your browser**
   Navigate to `https://localhost:7207` (or the URL shown in console)

## Usage

### Main Portfolio Page
- Displays your profile, skills, projects, and education
- Click "Admin Panel" button in navbar or the settings icon in the bottom right
- Scroll through sections to view all content

### Admin Panel
1. **Profile Section**: Edit your personal information, bio, contact details, and social links
2. **Skills Section**: Add new skills with categories and proficiency levels
3. **Projects Section**: Add featured projects with descriptions and links
4. **Education Section**: Add educational qualifications and certifications

All changes are saved in-memory and reflected immediately on the main portfolio.

## Customization

### Updating Initial Data
Edit the `PortfolioService.cs` file to change default portfolio data:

```csharp
private ProfileModel _profile = new()
{
    FullName = "Your Name",
    Title = "Your Title",
    Bio = "Your bio...",
    // ... other fields
};
```

### Styling
Modify `wwwroot/css/portfolio.css` to customize:
- Colors (CSS custom properties at the top)
- Fonts
- Spacing and layouts
- Animations

### Adding Features
The service-based architecture makes it easy to:
- Add database persistence (replace in-memory storage)
- Add authentication
- Add email notifications
- Add analytics

## Color Scheme

The application uses a professional dark theme with the following colors:

- **Primary**: #6366f1 (Indigo)
- **Secondary**: #ec4899 (Pink)
- **Background**: #0f172a (Dark Blue)
- **Surface**: #1e293b (Slate)
- **Success**: #10b981 (Green)
- **Danger**: #ef4444 (Red)

## Responsive Breakpoints

- **Desktop**: 1024px+ (Full layout)
- **Tablet**: 768px - 1023px (Adjusted grid layout)
- **Mobile**: Below 768px (Single column layout)

## Performance

- Lightweight WebAssembly bundle
- CSS Grid and Flexbox for efficient layouts
- Hardware-accelerated animations
- Optimized for mobile devices

## Accessibility

- Semantic HTML structure
- ARIA labels where appropriate
- High contrast color scheme
- Keyboard navigation support
- Focus indicators on interactive elements

## Browser Support

- Chrome/Edge 90+
- Firefox 88+
- Safari 14+
- Mobile browsers (iOS Safari, Chrome Mobile)

## Future Enhancements

- Database integration (SQL Server/PostgreSQL)
- User authentication and authorization
- Email contact form
- Blog section
- Dark/Light theme toggle
- Multi-language support
- Analytics integration
- Export resume functionality

## License

This project is open source and available under the MIT License.

## Support

For issues or questions, please refer to the code comments or create an issue in your repository.

---

**Built with ❤️ using Blazor WebAssembly**
