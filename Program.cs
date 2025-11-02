// Program.cs - Louis Venter Portfolio Demo (EXACT CV STYLE – NO PHOTO)
using System;
using System.Collections.Generic;
using System.IO;
using System.Diagnostics;
using System.Text;

namespace LouisPortfolioDemo
{
    // MODELS
    public class Skill { public string Name { get; set; } = ""; }
    public class Project { public string Title { get; set; } = ""; public string Desc { get; set; } = ""; public string Tech { get; set; } = ""; }
    public class Experience { public string Role { get; set; } = ""; public string Company { get; set; } = ""; public string Period { get; set; } = ""; public List<string> Highlights { get; set; } = new(); }

    // CONTROLLER
    class PortfolioController
    {
        private readonly List<Skill> skills = new()
        {
            new Skill { Name = "C#" },
            new Skill { Name = "JavaScript (Node.js, React)" },
            new Skill { Name = "HTML5 / CSS3 / Bootstrap" },
            new Skill { Name = "Responsive Design" },
            new Skill { Name = "SQL / Django" }
        };

        private readonly List<Project> projects = new()
        {
            new Project { Title = "eCommerce App", Desc = "Custom product builder with user specifications", Tech = "React Native, Django" },
            new Project { Title = "Web-Based Application", Desc = "Full-stack app integrating front-end and back-end", Tech = "HTML, CSS, JS, Node.js" },
            new Project { Title = "Software Optimization Prototype", Desc = "Data processing under tight deadlines", Tech = "Python, Research" }
        };

        private readonly List<Experience> experiences = new()
        {
            new Experience
            {
                Role = "Broadcast Operator (Part-time)", Company = "AI Sports Africa", Period = "Mar 2024 - Present",
                Highlights = new() { "Monitored and troubleshot broadcast systems", "Analysed system performance", "Collaborated with team members" }
            },
            new Experience
            {
                Role = "Server", Company = "Impala Hotel", Period = "Feb 2023 - Present",
                Highlights = new() { "Thrived in high-pressure environments", "Trained new employees" }
            },
            new Experience
            {
                Role = "Technician Assistant", Company = "Golden Eye Security", Period = "2021",
                Highlights = new() { "Configured security software systems", "Developed and tested scripts", "Documented technical procedures" }
            }
        };

        public void GenerateHtml()
        {
            string html = $@"
<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>LOUIS VENTER | Software Developer</title>
    <link href='https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css' rel='stylesheet'>
    <link href='https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.6.0/css/all.min.css' rel='stylesheet'>
    <style>
        :root {{
            --dark: #212529;
            --light-gray: #f8f9fa;
            --red: #dc3545;
        }}
        body {{ font-family: 'Segoe UI', sans-serif; background: white; color: #333; margin:0; }}
        .cv-container {{ max-width: 1100px; margin: 30px auto; background: white; box-shadow: 0 0 30px rgba(0,0,0,0.1); }}
        .header {{ background: var(--dark); color: white; padding: 50px 30px; border-radius: 0 0 40px 40px; text-align: center; }}
        .name {{ font-size: 3.5rem; font-weight: 900; letter-spacing: 3px; margin: 0; }}
        .title {{ font-size: 1.6rem; opacity: 0.9; margin-top: 8px; }}
        .sidebar {{ background: var(--dark); color: white; padding: 40px 30px; }}
        .sidebar h5 {{ color: var(--red); text-transform: uppercase; letter-spacing: 1px; border-bottom: 2px solid var(--red); padding-bottom: 8px; }}
        .contact i {{ color: var(--red); width: 20px; }}
        .link a {{ color: #fff; text-decoration: underline; }}
        .skill-list li {{ margin: 8px 0; }}
        .main {{ padding: 40px 50px; background: var(--light-gray); }}
        .section-title {{ color: var(--red); text-transform: uppercase; letter-spacing: 1px; border-bottom: 2px solid var(--red); padding-bottom: 8px; margin: 30px 0 20px; }}
        .exp-item {{ background: white; padding: 20px; border-radius: 10px; margin-bottom: 20px; box-shadow: 0 2px 10px rgba(0,0,0,0.05); }}
        .period {{ font-weight: bold; color: var(--dark); }}
        .icon-red {{ color: var(--red); }}
        .search-box {{ max-width: 500px; }}
        @media (max-width: 992px) {{
            .sidebar {{ border-radius: 0; }}
            .header {{ border-radius: 0; padding: 30px 20px; }}
            .name {{ font-size: 2.8rem; }}
        }}
    </style>
</head>
<body>
    <div class='cv-container'>
        <!-- HEADER – NO PHOTO -->
        <div class='header'>
            <div class='name'>LOUIS VENTER</div>
            <div class='title'>Software Developer</div>
        </div>

        <div class='row g-0'>
            <!-- SIDEBAR (exact CV left column) -->
            <div class='col-lg-4 sidebar'>
                <h5><i class='fas fa-phone'></i> CONTACT</h5>
                <p><i class='fas fa-phone'></i> 079 230 3724</p>
                <p><i class='fas fa-envelope'></i> louisventer2002@gmail.com</p>
                <div class='link'>
                    <p><i class='fab fa-linkedin'></i> <a href='https://linkedin.com/in/louisventer' target='_blank'>linkedin.com/in/louisventer</a></p>
                    <p><i class='fab fa-github'></i> <a href='https://github.com/LVGitHUb' target='_blank'>github.com/LVGitHUb</a></p>
                </div>

                <h5 class='mt-5'><i class='fas fa-user-graduate'></i> EDUCATION</h5>
                <p><strong>PRAESIGNIS</strong><br>Diploma in Software Testing<br>2025</p>
                <p><strong>EDUVOS</strong><br>BSc in Information Technology<br>2021-2024</p>
                <p><strong>LIGHTENBURG HIGH SCHOOL</strong><br>Matriculated<br>2020</p>

                <h5 class='mt-5'><i class='fas fa-wrench'></i> SKILLS</h5>
                <ul class='skill-list list-unstyled'>
                    <li>• Analytical Thinking</li>
                    <li>• Problem Solving</li>
                    <li>• Flexibility</li>
                    <li>• Software Testing</li>
                </ul>

                <h5 class='mt-5'><i class='fas fa-code'></i> PROGRAMMING</h5>
                <ol>
                    {GenerateProgrammingList()}
                </ol>

                <h5 class='mt-5'><i class='fas fa-language'></i> LANGUAGE</h5>
                <p>English Afrikaans</p>
            </div>

            <!-- MAIN CONTENT (exact CV right column) -->
            <div class='col-lg-8 main'>
                <div class='text-center mb-4'>
                    <input type='text' id='searchInput' class='form-control search-box' placeholder='🔍 Search anything...'>
                </div>

                <h5 class='section-title'><i class='fas fa-user icon-red'></i> PERSONAL SUMMARY</h5>
                <p>I'm a driven and adaptable BSc IT graduate with a passion for software development, eager to apply my problem-solving skills and analytical thinking to deliver innovative solutions in a dynamic team. Committed to continuous learning, I thrive on challenges, demonstrating resilience and a results-oriented mindset to achieve project goals. My strong enthusiasm for coding makes me a motivated contributor ready to grow within a forward-thinking organisation.</p>

                <h5 class='section-title'><i class='fas fa-briefcase icon-red'></i> WORK EXPERIENCE</h5>
                <div id='expContainer'>
                    {GenerateExperiences()}
                </div>

                <h5 class='section-title'><i class='fas fa-project-diagram icon-red'></i> ACADEMIC PROJECTS</h5>
                <div id='projectsContainer' class='row row-cols-1 row-cols-md-2 g-3'>
                    {GenerateProjects()}
                </div>

                <h5 class='section-title'><i class='fas fa-flag icon-red'></i> CAREER GOALS</h5>
                <p>I am seeking a software development role at a forward-thinking technology company where I can apply my skills to build innovative solutions. This opportunity aligns with my goal to grow into a lead developer role, contributing to innovative projects while enhancing my expertise in software design and team collaboration.</p>

                <h5 class='section-title'><i class='fas fa-users icon-red'></i> REFERENCES</h5>
                <div class='row'>
                    <div class='col-md-6'>
                        <p><strong>Eileen Hammann</strong><br>Golden Eye Security<br>083 380 1050</p>
                    </div>
                    <div class='col-md-6'>
                        <p><strong>Jodi De Sousa</strong><br>AI Sport Africa<br>082 080 4011</p>
                    </div>
                </div>
            </div>
        </div>

        <footer class='text-center py-3 text-muted small'>
            Built live with <strong>C# .NET 8</strong> • Exact CV Template (No Photo) • Responsive • jQuery Search • MVC • Razor-style
        </footer>
    </div>

    <script src='https://code.jquery.com/jquery-3.7.1.min.js'></script>
    <script>
        $(document).ready(function() {{
            $('#searchInput').on('keyup', function() {{
                var v = $(this).val().toLowerCase();
                $('#expContainer .exp-item, #projectsContainer .col').filter(function() {{
                    $(this).toggle($(this).text().toLowerCase().indexOf(v) > -1);
                }});
            }});
        }});
    </script>
</body>
</html>";

            File.WriteAllText("louis-cv-portfolio.html", html, Encoding.UTF8);
            Console.WriteLine("✅ louis-cv-portfolio.html generated (NO PHOTO – EXACT CV STYLE)!");
        }

        private string GenerateProgrammingList()
        {
            var sb = new StringBuilder();
            foreach (var s in skills)
                sb.Append($"<li>{s.Name}</li>");
            return sb.ToString();
        }

        private string GenerateExperiences()
        {
            var sb = new StringBuilder();
            foreach (var e in experiences)
            {
                string highlights = "";
                foreach (var h in e.Highlights)
                    highlights += $"<li>{h}</li>";
                sb.Append($@"
                <div class='exp-item'>
                    <h6 class='fw-bold'>{e.Role}</h6>
                    <p class='period'>{e.Company}  {e.Period}</p>
                    <ul class='list-unstyled'>{highlights}</ul>
                </div>");
            }
            return sb.ToString();
        }

        private string GenerateProjects()
        {
            var sb = new StringBuilder();
            foreach (var p in projects)
            {
                sb.Append($@"
                <div class='col'>
                    <div class='card h-100 border-0 shadow-sm'>
                        <div class='card-body'>
                            <h6 class='card-title text-danger fw-bold'>{p.Title}</h6>
                            <p class='card-text small'>{p.Desc}</p>
                            <p class='small'><strong>Tech:</strong> {p.Tech}</p>
                        </div>
                    </div>
                </div>");
            }
            return sb.ToString();
        }

        public string GetJson()
        {
            var data = new { Skills = skills, Projects = projects, Experiences = experiences };
            return System.Text.Json.JsonSerializer.Serialize(data, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
        }
    }

    // MAIN
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("🚀 Louis Venter - C# CV-Exact Portfolio Demo (No Photo)");
            var ctrl = new PortfolioController();
            ctrl.GenerateHtml();

            Console.WriteLine("\n📡 WebAPI JSON Sample:");
            Console.WriteLine(ctrl.GetJson().Substring(0, 400) + "...\n");

            Console.WriteLine("Press any key to open your CV-STYLE site (no photo) in browser...");
            Console.ReadKey();

            string file = Path.Combine(Directory.GetCurrentDirectory(), "louis-cv-portfolio.html");
            Process.Start(new ProcessStartInfo { FileName = file, UseShellExecute = true });
        }
    }
}