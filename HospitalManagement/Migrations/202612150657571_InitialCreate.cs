namespace HospitalManagement.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Appointment",
                c => new
                    {
                        appointment_id = c.Int(nullable: false, identity: true),
                        doctor_id = c.Int(nullable: false),
                        patient_id = c.Int(nullable: false),
                        schedule_id = c.Int(nullable: false),
                        appointment_status = c.String(nullable: false, maxLength: 20),
                        created_at = c.DateTime(nullable: false),
                        updated_at = c.DateTime(),
                    })
                .PrimaryKey(t => t.appointment_id)
                .ForeignKey("dbo.Doctor", t => t.doctor_id)
                .ForeignKey("dbo.Patient", t => t.patient_id)
                .ForeignKey("dbo.Schedule", t => t.schedule_id)
                .Index(t => t.doctor_id)
                .Index(t => t.patient_id)
                .Index(t => t.schedule_id);
            
            CreateTable(
                "dbo.Doctor",
                c => new
                    {
                        doctor_id = c.Int(nullable: false, identity: true),
                        doctor_name = c.String(nullable: false, maxLength: 100),
                        doctor_specialty = c.String(nullable: false, maxLength: 100),
                        doctor_qualification = c.String(maxLength: 255),
                        doctor_dob = c.DateTime(storeType: "date"),
                        doctor_gender = c.String(maxLength: 10),
                        doctor_address = c.String(maxLength: 255),
                        doctor_email = c.String(nullable: false, maxLength: 150),
                        doctor_phone_number = c.String(maxLength: 20),
                        doctor_password_hash = c.String(nullable: false, maxLength: 255),
                        doctor_status = c.String(nullable: false, maxLength: 20),
                        created_at = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.doctor_id);
            
            CreateTable(
                "dbo.Schedule",
                c => new
                    {
                        schedule_id = c.Int(nullable: false, identity: true),
                        doctor_id = c.Int(nullable: false),
                        branch_id = c.Int(nullable: false),
                        schedule_date = c.DateTime(nullable: false, storeType: "date"),
                        slot_number = c.Int(nullable: false),
                        schedule_start_time = c.Time(nullable: false, precision: 7),
                        schedule_end_time = c.Time(nullable: false, precision: 7),
                        schedule_status = c.String(nullable: false, maxLength: 20),
                        created_at = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.schedule_id)
                .ForeignKey("dbo.Branch", t => t.branch_id)
                .ForeignKey("dbo.Doctor", t => t.doctor_id)
                .Index(t => new { t.doctor_id, t.branch_id, t.schedule_date, t.slot_number }, unique: true, name: "IX_Doctor_Branch_Date_Slot");
            
            CreateTable(
                "dbo.Branch",
                c => new
                    {
                        branch_id = c.Int(nullable: false, identity: true),
                        branch_name = c.String(nullable: false, maxLength: 100),
                        branch_address = c.String(nullable: false, maxLength: 255),
                        branch_status = c.String(nullable: false, maxLength: 20),
                        created_at = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.branch_id);
            
            CreateTable(
                "dbo.BranchWorkingHours",
                c => new
                    {
                        working_hour_id = c.Int(nullable: false, identity: true),
                        branch_id = c.Int(nullable: false),
                        day_start_time = c.Time(precision: 7),
                        day_end_time = c.Time(precision: 7),
                        break1_start_time = c.Time(precision: 7),
                        break1_end_time = c.Time(precision: 7),
                        break2_start_time = c.Time(precision: 7),
                        break2_end_time = c.Time(precision: 7),
                        slot_duration = c.Int(nullable: false),
                        is_open = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.working_hour_id)
                .ForeignKey("dbo.Branch", t => t.branch_id)
                .Index(t => t.branch_id, name: "IX_Branch_WorkingHours");
            
            CreateTable(
                "dbo.MedicalNotes",
                c => new
                    {
                        note_id = c.Int(nullable: false, identity: true),
                        appointment_id = c.Int(nullable: false),
                        doctor_id = c.Int(nullable: false),
                        doctor_notes = c.String(nullable: false),
                        created_at = c.DateTime(nullable: false),
                        updated_at = c.DateTime(),
                    })
                .PrimaryKey(t => t.note_id)
                .ForeignKey("dbo.Appointment", t => t.appointment_id)
                .ForeignKey("dbo.Doctor", t => t.doctor_id)
                .Index(t => t.appointment_id)
                .Index(t => t.doctor_id);
            
            CreateTable(
                "dbo.Patient",
                c => new
                    {
                        patient_id = c.Int(nullable: false, identity: true),
                        patient_name = c.String(nullable: false, maxLength: 100),
                        patient_dob = c.DateTime(storeType: "date"),
                        patient_gender = c.String(maxLength: 10),
                        patient_address = c.String(maxLength: 255),
                        patient_email = c.String(nullable: false, maxLength: 150),
                        patient_phone_number = c.String(maxLength: 20),
                        patient_password_hash = c.String(nullable: false, maxLength: 255),
                        patient_status = c.String(nullable: false, maxLength: 20),
                        created_at = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.patient_id);
            
            CreateTable(
                "dbo.Vital",
                c => new
                    {
                        appointment_id = c.Int(nullable: false),
                        patient_height = c.Decimal(precision: 18, scale: 2),
                        patient_weight = c.Decimal(precision: 18, scale: 2),
                        patient_blood_pressure_high = c.Int(),
                        patient_blood_pressure_low = c.Int(),
                        recorded_at = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.appointment_id)
                .ForeignKey("dbo.Appointment", t => t.appointment_id)
                .Index(t => t.appointment_id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Vital", "appointment_id", "dbo.Appointment");
            DropForeignKey("dbo.Appointment", "schedule_id", "dbo.Schedule");
            DropForeignKey("dbo.Appointment", "patient_id", "dbo.Patient");
            DropForeignKey("dbo.MedicalNotes", "doctor_id", "dbo.Doctor");
            DropForeignKey("dbo.MedicalNotes", "appointment_id", "dbo.Appointment");
            DropForeignKey("dbo.Appointment", "doctor_id", "dbo.Doctor");
            DropForeignKey("dbo.Schedule", "doctor_id", "dbo.Doctor");
            DropForeignKey("dbo.Schedule", "branch_id", "dbo.Branch");
            DropForeignKey("dbo.BranchWorkingHours", "branch_id", "dbo.Branch");
            DropIndex("dbo.Vital", new[] { "appointment_id" });
            DropIndex("dbo.MedicalNotes", new[] { "doctor_id" });
            DropIndex("dbo.MedicalNotes", new[] { "appointment_id" });
            DropIndex("dbo.BranchWorkingHours", "IX_Branch_WorkingHours");
            DropIndex("dbo.Schedule", "IX_Doctor_Branch_Date_Slot");
            DropIndex("dbo.Appointment", new[] { "schedule_id" });
            DropIndex("dbo.Appointment", new[] { "patient_id" });
            DropIndex("dbo.Appointment", new[] { "doctor_id" });
            DropTable("dbo.Vital");
            DropTable("dbo.Patient");
            DropTable("dbo.MedicalNotes");
            DropTable("dbo.BranchWorkingHours");
            DropTable("dbo.Branch");
            DropTable("dbo.Schedule");
            DropTable("dbo.Doctor");
            DropTable("dbo.Appointment");
        }
    }
}
