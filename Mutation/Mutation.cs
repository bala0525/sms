using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;
using Sms.Modal;
using Sms.Modal.Sms.Modal;
using System.Collections.Generic;
using System.Drawing;

namespace Sms.Mutation
{
    public class Mutation
    {
        private readonly IConfiguration _config;

        public Mutation(IConfiguration config)
        {
            _config = config;
        }
        //Admin On Boarding form starts.


        public async Task<EmployeeOnPersonalResponse> CreatePersonalInformation(EmployeeOnPersonalInput input)
        {
            using var conn = new NpgsqlConnection(_config.GetConnectionString("DefaultConnection"));
            await conn.OpenAsync();

            // Removed employee_id from columns and values since it's auto-generated
            var sql = @"
        INSERT INTO csms.employee.employee 
        (first_name, last_name, date_of_birth, gender, marital_status, blood_group)
        VALUES 
        (@EmployeeFirstName, @EmployeeLastName, @EmployeeDateOfBirth::date, @EmployeeGender, @MaritalStatus, @BloodGroup)
        RETURNING
            employee_id AS EmployeeId, 
            first_name AS EmployeeFirstName, 
            last_name AS EmployeeLastName, 
            date_of_birth AS EmployeeDateOfBirth,
            gender AS EmployeeGender, 
            marital_status AS MaritalStatus, 
            blood_group AS BloodGroup;";

            return await conn.QuerySingleAsync<EmployeeOnPersonalResponse>(sql, input);
        }




        public async Task<EmployeeOnContactResponse> CreateContactDetails(EmployeeOnContactInput input)
        {
            using var conn = new NpgsqlConnection(_config.GetConnectionString("DefaultConnection"));
            await conn.OpenAsync();
            using var trans = await conn.BeginTransactionAsync();

            try
            {
                // 1. Employee Table - Email update pannittu, personal details-ah RETURNING moolama edukkurom
                var updateEmailSql = @"
            UPDATE employee.employee 
            SET email = @EmailAddress 
            WHERE employee_id = @EmployeeId
            RETURNING 
                employee_id AS EmployeeId, 
                first_name AS EmployeeFirstName, 
                last_name AS EmployeeLastName, 
                date_of_birth AS EmployeeDateOfBirth,
                gender AS EmployeeGender, 
                marital_status AS MaritalStatus, 
                blood_group AS BloodGroup,
                email AS EmailAddress;";

                // QuerySingleAsync use panni personal details-ah capture panrom
                var personalInfo = await conn.QuerySingleAsync<EmployeeOnContactResponse>(updateEmailSql, input, trans);

                // 2. Contact Table - UPSERT + RETURNING
                var upsertContactSql = @"
            INSERT INTO employee.employee_contact 
            (employee_id, phone_number, alternate_phone_number, emergency_contact_name, emergency_contact_phone)
            VALUES 
            (@EmployeeId, @PhoneNumber, @AlternatePhoneNumber, @EmergencyContactName, @EmergencyContactPhone)
            ON CONFLICT (employee_id) 
            DO UPDATE SET 
                phone_number = EXCLUDED.phone_number,
                alternate_phone_number = EXCLUDED.alternate_phone_number,
                emergency_contact_name = EXCLUDED.emergency_contact_name,
                emergency_contact_phone = EXCLUDED.emergency_contact_phone
            RETURNING phone_number, alternate_phone_number, emergency_contact_name, emergency_contact_phone;";

                var contactDetails = await conn.QuerySingleAsync<dynamic>(upsertContactSql, input, trans);

                // 3. Address Table - UPSERT + RETURNING
                var upsertAddressSql = @"
            INSERT INTO employee.employee_address 
            (employee_id, current_address, permanent_address)
            VALUES 
            (@EmployeeId, @CurrentAddress, @PermanentAddress)
            ON CONFLICT (employee_id) 
            DO UPDATE SET 
                current_address = EXCLUDED.current_address,
                permanent_address = EXCLUDED.permanent_address
            RETURNING current_address, permanent_address;";

                var addressDetails = await conn.QuerySingleAsync<dynamic>(upsertAddressSql, input, trans);

                await trans.CommitAsync();

                // 4. Ellaathaiyum combine panni return panrom
                personalInfo.PhoneNumber = contactDetails.phone_number;
                personalInfo.AlternatePhoneNumber = contactDetails.alternate_phone_number;
                personalInfo.EmergencyContactName = contactDetails.emergency_contact_name;
                personalInfo.EmergencyContactPhone = contactDetails.emergency_contact_phone;
                personalInfo.CurrentAddress = addressDetails.current_address;
                personalInfo.PermanentAddress = addressDetails.permanent_address;

                return personalInfo;
            }
            catch (Exception ex)
            {
                await trans.RollbackAsync();
                throw new Exception("Update has been failed: " + ex.Message);
            }
        }

        public async Task<EmployeeOnEmploymentResponse> UpdateEmploymentDetails(EmployeeOnEmploymentInput input)
        {
            using var conn = new NpgsqlConnection(_config.GetConnectionString("DefaultConnection"));
            await conn.OpenAsync();

            try
            {
                // SQL query remains the same as your employee table structure
                var sql = @"
            UPDATE employee.employee 
            SET 
                department = @Department, 
                designation = @Designation, 
                reporting_manager = @ReportingManager, 
                join_date = @JoiningDate::date, 
                employment_type = @EmploymentType, 
                probation_period = @ProbationPeriod
            WHERE employee_id = @EmployeeId
            RETURNING 
                employee_id AS EmployeeId, 
                department AS Department, 
                designation AS Designation, 
                reporting_manager AS ReportingManager, 
                join_date AS JoiningDate, 
                employment_type AS EmploymentType, 
                probation_period AS ProbationPeriod;";

                // Ippo direct-ah 'input'-ah pass pannalaam, conversion thevaiyillai
                return await conn.QuerySingleAsync<EmployeeOnEmploymentResponse>(sql, input);
            }
            catch (Exception ex)
            {
                throw new Exception("Emplyee details have not finished fully.: " + ex.Message);
            }
        }


        public async Task<EmployeeOnEducationResponse> CreateEducationExperience(EmployeeOnEducationInput input)
        {
            using var conn = new NpgsqlConnection(_config.GetConnectionString("DefaultConnection"));
            await conn.OpenAsync();

            try
            {
                var sql = @"
        INSERT INTO employee.employee_education_experience 
        (employee_id, highest_qualification, university, graduation_year, previous_company, previous_designation, total_experience)
        VALUES 
        (@EmployeeId, @HighestQualification, @University, @GraduationYear, @PreviousCompany, @PreviousDesignation, @TotalExperience)
        ON CONFLICT (employee_id) 
        DO UPDATE SET 
            highest_qualification = EXCLUDED.highest_qualification,
            university = EXCLUDED.university,
            graduation_year = EXCLUDED.graduation_year,
            previous_company = EXCLUDED.previous_company,
            previous_designation = EXCLUDED.previous_designation,
            total_experience = EXCLUDED.total_experience
        RETURNING 
            employee_id AS EmployeeId, 
            highest_qualification AS HighestQualification, 
            university AS University, 
            graduation_year AS GraduationYear, 
            previous_company AS PreviousCompany, 
            previous_designation AS PreviousDesignation, 
            total_experience AS TotalExperience;";

                // Input object-ai direct-ah pass pandrom, Dapper automatic-ah map pannikkum
                return await conn.QuerySingleAsync<EmployeeOnEducationResponse>(sql, input);
            }
            catch (Exception ex)
            {
                // Neenga ketta madhiri error message handle pannirukken
                throw new Exception("Education experience details have not been finished fully: " + ex.Message);
            }
        }
        //Admin on boarding form ends.          

        //Leave Management Starts from here.
        // String-ku badhula Response class-aiye return type-ah vainga
        public async Task<LeaveRequestResponse> ApplyLeave(ApplyLeaveInput input)
        {
            using var conn = new NpgsqlConnection(
                _config.GetConnectionString("DefaultConnection")
            );

            var sql = @"SELECT * FROM employee.apply_leave(
                    @EmployeeId,
                    @LeaveType,
                    @StartDate,
                    @EndDate,
                    @TotalDays,
                    @Reason
                );";

            return await conn.QueryFirstOrDefaultAsync<LeaveRequestResponse>(sql, input);
        }


        // STEP 2: Admin Tick (Approve) illa X (Reject) Click Panna
        public async Task<LeaveRequestResponse> UpdateLeaveStatus(LeaveStatusUpdateInput input)
        {
            using var conn = new NpgsqlConnection(_config.GetConnectionString("DefaultConnection"));
            await conn.OpenAsync();

            var sql = @"
            UPDATE employee.leave_requests 
            SET status = @Status 
            WHERE leave_id = @LeaveId
            RETURNING leave_id as LeaveId, employee_id as EmployeeId, status as Status;";

            return await conn.QueryFirstOrDefaultAsync<LeaveRequestResponse>(sql, input);
        }









    }
    }
    
