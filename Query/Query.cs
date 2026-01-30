using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;
using Sms.Modal;
using Sms.Modal.Sms.Modal;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sms.Query
{
    public class Query
    {
        private readonly IConfiguration _config;

        public Query(IConfiguration config)
        {
            _config = config;
        }

        //Admin On Boarding Form Starts
        public async Task<EmployeeOnPersonalResponse?> GetPersonalDetails(string employeeId)
        {
            using var conn = new NpgsqlConnection(_config.GetConnectionString("DefaultConnection"));
            await conn.OpenAsync();

            var sql = @"
                SELECT 
                    employee_id AS EmployeeId, 
                    first_name AS EmployeeFirstName, 
                    last_name AS EmployeeLastName, 
                    date_of_birth AS EmployeeDateOfBirth,
                    gender AS EmployeeGender, 
                    marital_status AS MaritalStatus, 
                    blood_group AS BloodGroup
                FROM csms.employee.employee 
                WHERE employee_id = @Id;";

            return await conn.QueryFirstOrDefaultAsync<EmployeeOnPersonalResponse>(sql, new { Id = employeeId });
        }


        public async Task<EmployeeOnContactResponse?> GetContactDetails(string employeeId)
        {
            using var conn = new NpgsqlConnection(_config.GetConnectionString("DefaultConnection"));
            await conn.OpenAsync();

            var sql = @"
        SELECT 
            e.employee_id AS EmployeeId, 
            e.email AS EmailAddress, 
            c.phone_number AS PhoneNumber, 
            c.emergency_contact_name AS EmergencyContactName,
            c.emergency_contact_phone AS EmergencyContactPhone,
            c.alternate_phone_number AS ALternatePhoneNumber,
            a.current_address AS CurrentAddress,    -- 'a' (Address table) alias use panrom
            a.permanent_address AS PermanentAddress  -- 'a' (Address table) alias use panrom
        FROM employee.employee e
        LEFT JOIN employee.employee_contact c ON e.employee_id = c.employee_id
        LEFT JOIN employee.employee_address a ON e.employee_id = a.employee_id -- Moonavadhu table join
        WHERE e.employee_id = @Id;";

            return await conn.QueryFirstOrDefaultAsync<EmployeeOnContactResponse>(sql, new { Id = employeeId });
        }





        public async Task<EmployeeOnEmploymentResponse?> GetEmploymentDetails(string employeeId)
        {
            using var conn = new NpgsqlConnection(_config.GetConnectionString("DefaultConnection"));
            await conn.OpenAsync();

            var sql = @"
        SELECT 
            employee_id AS EmployeeId, 
            department AS Department, 
            designation AS Designation, 
            reporting_manager AS ReportingManager, 
            join_date AS JoiningDate, 
            employment_type AS EmploymentType, 
            probation_period AS ProbationPeriod
        FROM employee.employee 
        WHERE employee_id = @Id;";

            return await conn.QueryFirstOrDefaultAsync<EmployeeOnEmploymentResponse>(sql, new { Id = employeeId });
        }







        // 'int' ku badhula 'string' nu maathidunga
        public async Task<EmployeeOnEducationResponse?> GetEducationExperienceByEmployeeId(string employeeId)
        {
            string connectionString = _config.GetConnectionString("DefaultConnection") ?? "";

            using var conn = new NpgsqlConnection(connectionString);
            await conn.OpenAsync();

            try
            {
                var sql = @"
        SELECT 
            employee_id AS EmployeeId, 
            highest_qualification AS HighestQualification, 
            university AS University, 
            graduation_year AS GraduationYear, 
            previous_company AS PreviousCompany, 
            previous_designation AS PreviousDesignation, 
            total_experience AS TotalExperience
        FROM employee.employee_education_experience
        WHERE employee_id = @EmployeeId;";

                // Dapper automatic-ah string-ah map pannikkum
                return await conn.QueryFirstOrDefaultAsync<EmployeeOnEducationResponse>(sql, new { EmployeeId = employeeId });
            }
            catch (Exception ex)
            {
                throw new Exception("Error while fetching education details: " + ex.Message);
            }
        }
        //Admin On Boarding Form ends.

        //Admin Attendance Starts.


        public async Task<List<LeaveRequestResponse>> GetAllLeaveRequests([Service] IConfiguration config)
        {
            using var conn = new NpgsqlConnection(config.GetConnectionString("DefaultConnection"));

            var sql = @"
            SELECT leave_id as LeaveId, employee_id as EmployeeId, leave_type as LeaveType, 
                   start_date as StartDate, end_date as EndDate, total_days as TotalDays, 
                   reason as Reason, status as Status
            FROM employee.leave_requests 
            ORDER BY leave_id DESC;";

            var result = await conn.QueryAsync<LeaveRequestResponse>(sql);
            return result.ToList();
        }

    }
    }
