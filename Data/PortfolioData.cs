using biggo29.github.io.Models;

namespace biggo29.github.io.Data
{
    public static class PortfolioData
    {
        // Elapsed career years, measured on the Bangladesh anniversary.
        public static int CareerYears
        {
            get
            {
                var start = new DateOnly(2017, 1, 17);
                var today = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(6));
                var years = today.Year - start.Year;
                return today < start.AddYears(years) ? years - 1 : years;
            }
        }

        public static readonly List<ImpactItem> ImpactItems = new()
        {
            new ImpactItem
            {
                Icon = "server",
                Title = "Enterprise Backend Engineering",
                Description = "Led backend engineering for eSpares.co.uk, a high-traffic UK eCommerce platform serving 15,000+ daily users and supporting £1M+ monthly sales.",
                Metric = "15,000+ Daily Users"
            },
            new ImpactItem
            {
                Icon = "link",
                Title = "Microservices Architecture",
                Description = "Architected and delivered 30+ microservices using CQRS, NServiceBus, and Clean Architecture with 99%+ test coverage and near-zero production defects.",
                Metric = "30+ Microservices"
            },
            new ImpactItem
            {
                Icon = "trophy",
                Title = "WSIS Award 2021",
                Description = "Contributed to CBVMP, a national digital services project in Bangladesh.",
                Metric = "WSIS Prize 2021"
            },
            new ImpactItem
            {
                Icon = "sparkles",
                Title = "AI-Assisted Engineering",
                Description = "Integrated Agentic AI workflows (GitHub Copilot, Claude, ChatGPT, Gemini) across engineering teams to accelerate delivery and improve code quality.",
                Metric = "20% Faster Deployments"
            }
        };

        public static readonly List<CaseStudy> CaseStudies = new()
        {
            new CaseStudy
            {
                Title = "UK eCommerce Platform — eSpares.co.uk",
                Role = "Lead Software Engineer",
                Context = "UK online retail",
                Responsibilities = "Led backend delivery and mentored engineers.",
                Architecture = "Event-driven .NET services",
                Outcome = "Improved release speed and reliability.",
                Technologies = new() { "C#", ".NET 8", "ASP.NET Core", "CQRS", "NServiceBus", "Clean Architecture", "Azure DevOps", "SQL Server", "TDD", "XUnit", "MSpec", "Docker" },
                Categories = new() { "DotNet", "Microservices", "Cloud", "Architecture" },
                RepositoryUrl = null,
                LiveUrl = "https://www.espares.co.uk/",
                DetailsUrl = null
            },
            new CaseStudy
            {
                Title = "CBVMP — National Biometric Verification Platform",
                Role = "Backend Engineer",
                Context = "National digital services in Bangladesh",
                Responsibilities = "Contributed to Java development and monitoring.",
                Architecture = "Java and Oracle",
                Outcome = "The project received a WSIS Prize in 2021.",
                Technologies = new() { "Java", "Servlet", "Oracle", "Elasticsearch", "Logstash", "Kibana", "ELK Stack" },
                Categories = new() { "PublicSector", "Architecture" },
                RepositoryUrl = null,
                LiveUrl = null,
                DetailsUrl = "https://www.itu.int/net4/wsis/stocktaking/Prizes/Prizes/Details/16115777478941397"
            },
            new CaseStudy
            {
                Title = "e-TIN Solutions — National Board of Revenue",
                Role = "Backend Engineer",
                Context = "Online taxpayer services",
                Responsibilities = "Developed registration and verification APIs.",
                Architecture = "ASP.NET Core and SQL Server",
                Outcome = "Supported integration with public agencies.",
                Technologies = new() { "C#", "ASP.NET Core", "SQL Server", "RESTful APIs", "Web API" },
                Categories = new() { "DotNet", "PublicSector", "APIs" },
                RepositoryUrl = null,
                LiveUrl = "https://secure.incometax.gov.bd/",
                DetailsUrl = null
            }
        };

        public static readonly List<ArchitecturePrinciple> ArchitecturePrinciples = new()
        {
            new ArchitecturePrinciple
            {
                Icon = "layers",
                Title = "Design for Change",
                Description = "Systems should evolve easily. Abstractions, clear interfaces, and modular boundaries allow features to be added or replaced with minimal friction."
            },
            new ArchitecturePrinciple
            {
                Icon = "box",
                Title = "Explicit Service Boundaries",
                Description = "Clear ownership and contracts between services prevent coupling. Each service should have a well-defined responsibility and interface."
            },
            new ArchitecturePrinciple
            {
                Icon = "bolt",
                Title = "CQRS Where Complexity Justifies It",
                Description = "Separating read and write models improves scalability and clarity in complex domains — applied deliberately, not by default."
            },
            new ArchitecturePrinciple
            {
                Icon = "chart",
                Title = "Observability by Design",
                Description = "Logging, metrics, and tracing should be built in from day one — not added after production incidents. Systems must be understandable in production."
            },
            new ArchitecturePrinciple
            {
                Icon = "arrow-path",
                Title = "Automation Over Manual Operations",
                Description = "CI/CD pipelines, automated tests, and release gates replace manual processes. Reliability and speed improve when humans are removed from repetitive steps."
            },
            new ArchitecturePrinciple
            {
                Icon = "wrench",
                Title = "Maintainability Over Shortcuts",
                Description = "Long-term code health matters more than short-term velocity. Clean architecture, disciplined code reviews, and TDD pay compounding dividends over time."
            }
        };

        public static readonly List<CapabilityGroup> CapabilityGroups = new()
        {
            new CapabilityGroup
            {
                Title = "Core Backend Development",
                Description = "Building scalable, production-grade server-side systems",
                Items = new() { "C#", "ASP.NET Core", "RESTful APIs", "Web API", "EF Core", "LINQ", "Async Programming", "Dependency Injection", "Middleware", "Output Caching" }
            },
            new CapabilityGroup
            {
                Title = "Architecture & Patterns",
                Description = "Designing maintainable, scalable system architectures",
                Items = new() { "Clean Architecture", "CQRS", "Event-Driven Architecture", "Microservices", "Domain-Driven Design", "NServiceBus", "Scheduled Jobs (Cron)" }
            },
            new CapabilityGroup
            {
                Title = "API & Security",
                Description = "Secure, standards-compliant API design",
                Items = new() { "Swagger / OpenAPI", "JWT", "OAuth2", "RBAC", "Secure API Design", "GDPR Compliance" }
            },
            new CapabilityGroup
            {
                Title = "Cloud & DevOps",
                Description = "Delivering and operating reliable production systems",
                Items = new() { "Azure DevOps", "CI/CD Pipeline Design", "Docker", "Observability", "Dynatrace", "Azure Application Insights", "Release Governance" }
            },
            new CapabilityGroup
            {
                Title = "Databases",
                Description = "High-volume data storage and query optimization",
                Items = new() { "Microsoft SQL Server", "Oracle", "MySQL" }
            },
            new CapabilityGroup
            {
                Title = "Testing & Quality",
                Description = "Engineering reliability through disciplined quality practices",
                Items = new() { "TDD", "XUnit", "MSpec", "Moq", "Unit Testing", "Integration Testing", "Code Reviews", "99%+ Coverage" }
            },
            new CapabilityGroup
            {
                Title = "AI-Assisted Development",
                Description = "Leveraging AI tooling for accelerated, high-quality delivery",
                Items = new() { "GitHub Copilot", "ChatGPT", "Claude", "Gemini", "Prompt Engineering", "Agentic AI Workflows" }
            },
            new CapabilityGroup
            {
                Title = "Leadership & Collaboration",
                Description = "Guiding teams and driving cross-functional delivery",
                Items = new() { "Technical Leadership", "Agile / Scrum", "Mentoring", "Code Review", "Stakeholder Management", "Task Estimation", "Confluence", "Draw.io" }
            }
        };

        public static readonly List<ExperienceItem> ExperienceItems = new()
        {
            new ExperienceItem
            {
                Role = "Software Developer (.NET / SharePoint)",
                Company = "Paralucent",
                Client = "Deloitte Canada",
                Duration = "May 2026 – Present",
                Summary = "I work remotely from Bangladesh as an independent contractor, developing bilingual SharePoint workflows and supporting .NET applications.",
                Accomplishments = new()
                {
                    "Built bilingual workflows with SharePoint Online and Azure Logic Apps.",
                    "Investigated .NET issues and verified fixes with regression tests.",
                    "Coordinated QA checks and wrote support guides."
                },
                Technologies = new() { "C#", "ASP.NET Core", "SharePoint Online", "Azure Logic Apps", "SQL Server", "Dynatrace", "Azure Application Insights", "ServiceNow" }
            },
            new ExperienceItem
            {
                Role = "Lead Software Engineer",
                Company = "EchoLogyx Ltd.",
                Client = "Connect Distribution Services Ltd. / ScrewfixSpares (Kingfisher PLC)",
                Duration = "Aug 2024 – Sep 2025",
                Summary = "Led the eSpares backend team and mentored engineers.",
                Accomplishments = new()
                {
                    "Led and mentored 8–10 engineers delivering scalable backend services and RESTful APIs, achieving 99.9% uptime and 20% faster deployment cycles",
                    "Owned end-to-end delivery including business analysis, solution architecture, and stakeholder alignment with UK business and operations teams",
                    "Guided development across microservices and integrations using CQRS, Clean Architecture, and TDD with 99%+ test coverage",
                    "Contributed to both eCommerce and Warehouse Management System (WMS) features including inventory workflows and system integrations",
                    "Integrated Agentic AI workflows (GitHub Copilot, Claude, ChatGPT, Gemini) to accelerate delivery and improve engineering productivity"
                },
                Technologies = new() { "C#", ".NET 8", "ASP.NET Core", "CQRS", "NServiceBus", "Clean Architecture", "Azure DevOps", "SQL Server", "TDD" }
            },
            new ExperienceItem
            {
                Role = "Senior Software Engineer",
                Company = "EchoLogyx Ltd.",
                Client = "Connect Distribution Services Ltd. / ScrewfixSpares (Kingfisher PLC)",
                Duration = "Nov 2020 – Jul 2024",
                Summary = "Developed backend services for UK online retail.",
                Accomplishments = new()
                {
                    "Architected scalable backend services and REST APIs across 30+ microservices using CQRS, NServiceBus, and Azure DevOps",
                    "Achieved 99% unit test coverage through TDD (XUnit, MSpec), reducing production defects to near zero",
                    "Delivered business-driven features in collaboration with product, warehouse, and operations teams",
                    "Optimized SQL Server performance for high-volume workloads supporting 1M+ products across the UK and Ireland"
                },
                Technologies = new() { "C#", "ASP.NET Core", "CQRS", "NServiceBus", "Azure DevOps", "SQL Server", "XUnit", "MSpec" }
            },
            new ExperienceItem
            {
                Role = "Programmer",
                Company = "Synesis IT PLC",
                Client = null,
                Duration = "Dec 2017 – Nov 2020",
                Summary = "Developed national-scale e-Governance platforms and SaaS solutions for government and enterprise clients in Bangladesh.",
                Accomplishments = new()
                {
                    "Contributed to CBVMP, which received a WSIS Prize in 2021.",
                    "Developed real-time log monitoring with Kibana, Elasticsearch, and Logstash, enabling faster issue detection",
                    "Built APIs for online taxpayer services.",
                    "Developed SaaS-based e-Governance solutions using Java, C#, ASP.NET Core, Oracle, and SQL Server"
                },
                Technologies = new() { "Java", "Servlet", "Oracle", "C#", "ASP.NET Core", "SQL Server", "ELK Stack" }
            },
            new ExperienceItem
            {
                Role = ".NET Developer",
                Company = "RMG Networks",
                Client = "Dallas, TX, USA (Remote)",
                Duration = "Jan 2017 – Dec 2017",
                Summary = "Built desktop applications for digital signage solutions for a US-based client, working fully remote.",
                Accomplishments = new()
                {
                    "Built desktop applications for digital signage solutions using C#, WCF, and WPF"
                },
                Technologies = new() { "C#", "WCF", "WPF", "RCF" }
            }
        };

        public static readonly List<Certificate> Certificates = new()
        {
            new Certificate
            {
                Title = "SAP ERP Essential Training",
                Issuer = "LinkedIn Learning",
                IssuedDate = "Mar 01, 2026",
                CredentialId = null,
                CredentialUrl = null,
                FilePath = "/files/certificates/CertificateOfCompletion_SAP ERP Essential Training.pdf",
                Category = "Development"
            },
            new Certificate
            {
                Title = "Claude Code in Action",
                Issuer = "Anthropic",
                IssuedDate = "Mar 29, 2026",
                CredentialId = null,
                CredentialUrl = null,
                FilePath = "/files/certificates/ClaudeCodeInAction.pdf",
                Category = "AI"
            },
            new Certificate
            {
                Title = "Learning Docker",
                Issuer = "LinkedIn Learning",
                IssuedDate = "Aug 10, 2023",
                CredentialId = null,
                CredentialUrl = null,
                FilePath = "/files/certificates/CertificateOfCompletion_Learning Docker.pdf",
                Category = "Cloud"
            },
            new Certificate
            {
                Title = "ASP.NET: Security",
                Issuer = "LinkedIn Learning",
                IssuedDate = "Apr 18, 2022",
                CredentialId = null,
                CredentialUrl = null,
                FilePath = "/files/certificates/CertificateOfCompletion_ASP.NET Security.pdf",
                Category = "Development"
            },
            new Certificate
            {
                Title = "ASP.NET MVC 5 Essential Training",
                Issuer = "LinkedIn Learning",
                IssuedDate = "Mar 23, 2022",
                CredentialId = null,
                CredentialUrl = null,
                FilePath = "/files/certificates/CertificateOfCompletion_ASP.NET MVC 5 Essential Training.pdf",
                Category = "Development"
            },
            new Certificate
            {
                Title = "Learning ASP.NET",
                Issuer = "LinkedIn Learning",
                IssuedDate = "Mar 17, 2022",
                CredentialId = null,
                CredentialUrl = null,
                FilePath = "/files/certificates/CertificateOfCompletion_Learning ASP.NET.pdf",
                Category = "Development"
            }
        };

        public static readonly List<EducationItem> EducationItems = new()
        {
            new EducationItem
            {
                Degree = "M.Sc. in Computer Science and Engineering",
                Institution = "Jahangirnagar University, Dhaka, Bangladesh",
                Duration = "Jan 2018 – Jun 2019",
                ResearchTopic = "Sales forecasting using time series analysis"
            },
            new EducationItem
            {
                Degree = "B.Sc. in Computer Science",
                Institution = "American International University-Bangladesh (AIUB), Dhaka, Bangladesh",
                Duration = "May 2013 – Dec 2016",
                ResearchTopic = "Human health monitoring system using Wireless Sensor Body Area Network (WSBAN)"
            }
        };
    }
}
