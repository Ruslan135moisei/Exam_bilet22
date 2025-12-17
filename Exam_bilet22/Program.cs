using System;
using System.Collections.Generic;

public class EmployeeProfile
{
    public PersonalInfo PersonalInfo { get; set; }
    public ContactInfo ContactInfo { get; set; }
    public string Role { get; set; }
    public string Department { get; set; }
    public List<string> Permissions { get; set; } = new();
    public List<string> Certifications { get; set; } = new();
    public DateTime EmploymentDate { get; set; }

    public override string ToString()
    {
        return
            $"Name: {PersonalInfo?.Name} {PersonalInfo?.Surname}\n" +
            $"BirthDate: {PersonalInfo?.BirthDate:yyyy-MM-dd}\n" +
            $"Email: {ContactInfo?.Email}, Phone: {ContactInfo?.Phone}\n" +
            $"Role: {Role}, Department: {Department}\n" +
            $"EmploymentDate: {EmploymentDate:yyyy-MM-dd}\n" +
            $"Permissions: {string.Join(", ", Permissions)}\n" +
            $"Certifications: {string.Join(", ", Certifications)}\n";
    }
}

public class PersonalInfo
{
    public string Name { get; }
    public string Surname { get; }
    public DateTime BirthDate { get; }

    public PersonalInfo(string name, string surname, DateTime birthDate)
    {
        Name = name;
        Surname = surname;
        BirthDate = birthDate;
    }
}

public class ContactInfo
{
    public string Email { get; }
    public string Phone { get; }

    public ContactInfo(string email, string phone)
    {
        Email = email;
        Phone = phone;
    }
}

public interface IEmployeeProfileBuilder
{
    IEmployeeProfileBuilder SetPersonalInfo(string name, string surname, DateTime birthDate);
    IEmployeeProfileBuilder SetContactInfo(string email, string phone);
    IEmployeeProfileBuilder SetRole(string role);
    IEmployeeProfileBuilder AssignDepartment(string department);
    IEmployeeProfileBuilder GrantPermissions(IEnumerable<string> permissions);
    IEmployeeProfileBuilder AddCertifications(IEnumerable<string> certifications);
    IEmployeeProfileBuilder SetEmploymentDate(DateTime employmentDate);

    EmployeeProfile Build();
}

public class EmployeeProfileBuilder : IEmployeeProfileBuilder
{
    private readonly EmployeeProfile _profile = new();

    public IEmployeeProfileBuilder SetPersonalInfo(string name, string surname, DateTime birthDate)
    {
        _profile.PersonalInfo = new PersonalInfo(name, surname, birthDate);
        return this;
    }

    public IEmployeeProfileBuilder SetContactInfo(string email, string phone)
    {
        _profile.ContactInfo = new ContactInfo(email, phone);
        return this;
    }

    public IEmployeeProfileBuilder SetRole(string role)
    {
        _profile.Role = role;
        return this;
    }

    public IEmployeeProfileBuilder AssignDepartment(string department)
    {
        _profile.Department = department;
        return this;
    }

    public IEmployeeProfileBuilder GrantPermissions(IEnumerable<string> permissions)
    {
        _profile.Permissions.AddRange(permissions);
        return this;
    }

    public IEmployeeProfileBuilder AddCertifications(IEnumerable<string> certifications)
    {
        _profile.Certifications.AddRange(certifications);
        return this;
    }

    public IEmployeeProfileBuilder SetEmploymentDate(DateTime employmentDate)
    {
        _profile.EmploymentDate = employmentDate;
        return this;
    }

    public EmployeeProfile Build()
    {
        if (_profile.PersonalInfo == null)
            throw new InvalidOperationException("PersonalInfo is required.");

        if (_profile.ContactInfo == null)
            throw new InvalidOperationException("ContactInfo is required.");

        if (string.IsNullOrWhiteSpace(_profile.Role))
            throw new InvalidOperationException("Role is required.");

        return _profile;
    }
}

public class ProfileDirector
{
    public EmployeeProfile BuildManagerProfile(
        IEmployeeProfileBuilder builder,
        string name, string surname, DateTime birthDate,
        string email, string phone,
        string department, DateTime employmentDate)
    {
        return builder
            .SetPersonalInfo(name, surname, birthDate)
            .SetContactInfo(email, phone)
            .SetRole("Manager")
            .AssignDepartment(department)
            .SetEmploymentDate(employmentDate)
            .GrantPermissions(new[] { "ViewReports", "ApproveRequests" })
            .AddCertifications(new[] { "Leadership Training" })
            .Build();
    }

    public EmployeeProfile BuildDeveloperProfile(
        IEmployeeProfileBuilder builder,
        string name, string surname, DateTime birthDate,
        string email, string phone,
        string department, DateTime employmentDate)
    {
        return builder
            .SetPersonalInfo(name, surname, birthDate)
            .SetContactInfo(email, phone)
            .SetRole("Developer")
            .AssignDepartment(department)
            .SetEmploymentDate(employmentDate)
            .GrantPermissions(new[] { "RepoAccess", "ReadDocs" })
            .AddCertifications(new[] { "Secure Coding" })
            .Build();
    }

    public EmployeeProfile BuildAdminProfile(
        IEmployeeProfileBuilder builder,
        string name, string surname, DateTime birthDate,
        string email, string phone,
        string department, DateTime employmentDate)
    {
        return builder
            .SetPersonalInfo(name, surname, birthDate)
            .SetContactInfo(email, phone)
            .SetRole("Admin")
            .AssignDepartment(department)
            .SetEmploymentDate(employmentDate)
            .GrantPermissions(new[] { "DBAccess", "SystemSettings", "UserManagement" })
            .AddCertifications(new[] { "Infrastructure Basics", "Security Ops" })
            .Build();
    }
}

public static class Program
{
    public static void Main()
    {
        var director = new ProfileDirector();

        var managerProfile = director.BuildManagerProfile(
            builder: new EmployeeProfileBuilder(),
            name: "Ruslan",
            surname: "Moiseev",
            birthDate: new DateTime(2006, 5, 13),
            email: "erevan@mail.ru",
            phone: "+7(777)-777-77-77",
            department: "HR",
            employmentDate: new DateTime(2025, 12, 1)
        );

        Console.WriteLine("=== Manager Profile ===");
        Console.WriteLine(managerProfile);

        var customProfile = new EmployeeProfileBuilder()
            .SetPersonalInfo("Evgeniy", "Kim", new DateTime(1991, 3, 19))
            .SetContactInfo("dana@corp.com", "+7(701)-111-22-33")
            .SetRole("Developer")
            .AssignDepartment("IT")
            .GrantPermissions(new[] { "RepoAccess" })
            .GrantPermissions(new[] { "ReadDocs" })
            .AddCertifications(new[] { "C# Basics" })
            .SetEmploymentDate(DateTime.Today)
            .Build();

        Console.WriteLine("=== Custom Profile ===");
        Console.WriteLine(customProfile);
    }
}