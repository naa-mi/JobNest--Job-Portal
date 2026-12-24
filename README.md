# JobNest – Job Portal

JobNest is a web-based job portal developed using **ASP.NET MVC, C# and SQL Server**. It provides a platform where candidates can explore job opportunities and apply for jobs, while companies can post vacancies and manage applications.

## Features

### Candidate Module
- Candidate registration and login.
- Browse available job opportunities.
- View job details.
- Apply for jobs.
- Track application status.
- Receive notifications when application status changes.

### Company Module
- Company registration and login.
- Post new job vacancies.
- View and manage posted jobs.
- Edit and delete job postings.
- View candidates who applied for jobs.
- View candidate details and resumes.
- Approve or reject job applications.

### Additional Features
- Role-based navigation for candidates and companies.
- Application status management (Pending, Approved, Rejected).
- Confirmation modal before deleting job postings.
- Responsive and user-friendly interface.

## Technologies Used

| Category | Technology |
|---|---|
| Frontend | HTML, CSS, JavaScript, Bootstrap |
| Backend | C#, ASP.NET MVC |
| Database | Microsoft SQL Server |
| Data Access | Entity Framework |
| UI | Razor Views |

## Application Workflow

1. Candidates and companies register and log in to their respective accounts.
2. Companies publish job vacancies.
3. Candidates browse jobs and submit applications.
4. Companies review applications and candidate details.
5. Companies approve or reject applications.
6. Candidates can view their updated application status through the notifications page.

## Project Structure

```text
JobNest/
│
├── JobSearchMVC/
│   ├── Controllers/
│   ├── Models/
│   ├── Views/
│   ├── Content/
│   ├── Scripts/
│   ├── App_Data/
│   └── Web.config
│
└── README.md
```

## Installation and Setup

1. Clone the repository:

   ```bash
   git clone https://github.com/naa-mi/JobNest--Job-Portal.git
   ```

2. Open the solution in Visual Studio.

3. Configure the SQL Server connection string in `Web.config` to match your local database.

4. Ensure the required database and tables are available.

5. Restore the required NuGet packages.

6. Build and run the application using Visual Studio.

## Author

**Namitha Vijay**

GitHub: [naa-mi](https://github.com/naa-mi)

---

*JobNest – Connecting candidates with opportunities.*
