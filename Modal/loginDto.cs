using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Contracts;
using HotChocolate.Types;

namespace Sms.Modal
{
    //Admin On boarding starts
    public class EmployeeOnPersonalInput
    {
        // '?' pottadhanaala GraphQL-la idhu optional field-ah maaridum
        
        public string? EmployeeFirstName { get; set; }
        public string? EmployeeLastName { get; set; }
        public string? EmployeeDateOfBirth { get; set; }
        public string? EmployeeGender { get; set; }
        public string? MaritalStatus { get; set; }
        public string? BloodGroup { get; set; }
    }

    public class EmployeeOnPersonalResponse
    {
        public string? EmployeeId { get; set; }
        public string? EmployeeFirstName { get; set; }
        public string? EmployeeLastName { get; set; }
        public string? EmployeeDateOfBirth { get; set; }
        public string? EmployeeGender { get; set; }
        public string? MaritalStatus { get; set; }
        public string? BloodGroup { get; set; }
    }

    public class EmployeeOnContactInput
    {
        // Step 1-la generate aana EmployeeId-ah inga pass pannanum
        public string EmployeeId { get; set; } = string.Empty;
        public string? EmailAddress { get; set; }
        public string? PhoneNumber { get; set; }
        public string? AlternatePhoneNumber { get; set; }
        public string? EmergencyContactName { get; set; }
        public string? EmergencyContactPhone { get; set; }
        public string? CurrentAddress { get; set; }
        public string? PermanentAddress { get; set; }
    }

    public class EmployeeOnContactResponse
    {
        public string EmployeeId { get; set; } = string.Empty;
        public string? EmailAddress { get; set; }
        public string? PhoneNumber { get; set; }
        public string? AlternatePhoneNumber { get; set; }
        public string? EmergencyContactName { get; set; }
        public string? EmergencyContactPhone { get; set; }
        public string? CurrentAddress { get; set; }
        public string? PermanentAddress { get; set; }
    }




    public class EmployeeOnEmploymentInput
    {
        public string EmployeeId { get; set; } = string.Empty;

        // Ellame string-ah mathiyaachu bro
        public string? Department { get; set; }
        public string? Designation { get; set; }
        public string? ReportingManager { get; set; }
        public string? JoiningDate { get; set; }
        public string? EmploymentType { get; set; }
        public string? ProbationPeriod { get; set; }
    }

    public class EmployeeOnEmploymentResponse
    {
        public string EmployeeId { get; set; } = string.Empty;

        public string? Department { get; set; }
        public string? Designation { get; set; }
        public string? ReportingManager { get; set; }
        public string? JoiningDate { get; set; }
        public string? EmploymentType { get; set; }
        public string? ProbationPeriod { get; set; }
    }





    namespace Sms.Modal
    {
        public class EmployeeOnEducationInput
        {
            public string EmployeeId { get; set; } = string.Empty;
            public string? HighestQualification { get; set; } = string.Empty;
            public string? University { get; set; } = string.Empty;
            public string? GraduationYear { get; set; } = string.Empty;
            public string? PreviousCompany { get; set; } 
            public string? PreviousDesignation { get; set; }
            public string? TotalExperience { get; set; }
        }

        public class EmployeeOnEducationResponse
        {
            public string EmployeeId { get; set; } = string.Empty;
            public string? HighestQualification { get; set; }
            public string? University { get; set; }
            public string? GraduationYear { get; set; }
            public string? PreviousCompany { get; set; }
            public string? PreviousDesignation { get; set; }
            public string? TotalExperience { get; set; }
        }
    }




    //Admin On boarding ends.





    //Leave Management starts.
    // 1. Response Model (Data-va thiruppi anuppa)
    public class LeaveRequestResponse
    {
        public int LeaveId { get; set; }
        public string? EmployeeId { get; set; }
        public string? LeaveType { get; set; }
        public string? StartDate { get; set; }
        public string? EndDate { get; set; }
        public int TotalDays { get; set; }
        public string? Reason { get; set; }
        public string? Status { get; set; }
    }

    // 2. Employee Leave Apply Panna Input
    public class ApplyLeaveInput
    {
        public string EmployeeId { get; set; } = string.Empty;
        public string LeaveType { get; set; } = string.Empty;

        // String-ku badhula DateTime use pannunga
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public int TotalDays { get; set; }
        public string Reason { get; set; } = string.Empty;
    }
    // 3. Admin Status Update Panna Input (Tick / X)
    public class LeaveStatusUpdateInput
    {
        public int LeaveId { get; set; }
        public string Status { get; set; } = string.Empty; // "APPROVED" or "REJECTED"
    }








}