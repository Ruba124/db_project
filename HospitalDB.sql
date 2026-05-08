-- ============================================================
-- Hospital Management System - Database Script
-- Phase 2: CREATE TABLE + INSERT INTO
-- ============================================================

USE master;
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = 'HospitalDB')
    DROP DATABASE HospitalDB;
GO

CREATE DATABASE HospitalDB;
GO

USE HospitalDB;
GO

-- ============================================================
-- TABLE CREATION
-- ============================================================

CREATE TABLE Room (
    RoomNo      INT PRIMARY KEY,
    Type        NVARCHAR(50)  NOT NULL,
    Status      NVARCHAR(20)  NOT NULL CHECK (Status IN ('Available','Occupied','Maintenance')),
    Capacity    INT           NOT NULL
);

CREATE TABLE Patient (
    PID         INT PRIMARY KEY IDENTITY(1,1),
    F_name      NVARCHAR(50)  NOT NULL,
    L_name      NVARCHAR(50)  NOT NULL,
    Gender      NCHAR(1)      NOT NULL CHECK (Gender IN ('M','F')),
    DOB         DATE          NOT NULL,
    Room_No     INT           NULL REFERENCES Room(RoomNo)
);

CREATE TABLE Patient_Phones (
    PID         INT           NOT NULL REFERENCES Patient(PID) ON DELETE CASCADE,
    Phone       NVARCHAR(20)  NOT NULL,
    PRIMARY KEY (PID, Phone)
);

CREATE TABLE Contact_Person (
    PID         INT           NOT NULL REFERENCES Patient(PID) ON DELETE CASCADE,
    Name        NVARCHAR(100) NOT NULL,
    Relation    NVARCHAR(50)  NOT NULL,
    PRIMARY KEY (PID, Name)
);

CREATE TABLE Department (
    DepID       INT PRIMARY KEY IDENTITY(1,1),
    DepName     NVARCHAR(100) NOT NULL,
    DocID       INT           NULL   -- FK added after Doctor table
);

CREATE TABLE Doctor (
    DocID           INT PRIMARY KEY IDENTITY(1,1),
    F_name          NVARCHAR(50)  NOT NULL,
    L_name          NVARCHAR(50)  NOT NULL,
    Specialization  NVARCHAR(100) NOT NULL,
    License_No      NVARCHAR(50)  NOT NULL UNIQUE,
    Hire_Date       DATE          NOT NULL,
    Salary          DECIMAL(10,2) NOT NULL,
    DepID           INT           NULL REFERENCES Department(DepID)
);

ALTER TABLE Department
    ADD CONSTRAINT FK_Dept_Manager FOREIGN KEY (DocID) REFERENCES Doctor(DocID);

CREATE TABLE Doc_Phone (
    Doc_ID      INT           NOT NULL REFERENCES Doctor(DocID) ON DELETE CASCADE,
    Phone       NVARCHAR(20)  NOT NULL,
    PRIMARY KEY (Doc_ID, Phone)
);

CREATE TABLE Nurse (
    Nurse_ID        INT PRIMARY KEY IDENTITY(1,1),
    Name            NVARCHAR(100) NOT NULL,
    License_No      NVARCHAR(50)  NOT NULL UNIQUE,
    Shift           NVARCHAR(20)  NOT NULL CHECK (Shift IN ('Morning','Afternoon','Night')),
    Start_Date      DATE          NOT NULL,
    Salary          DECIMAL(10,2) NOT NULL,
    DepID           INT           NULL REFERENCES Department(DepID),
    Supervisor_ID   INT           NULL REFERENCES Nurse(Nurse_ID)
);

CREATE TABLE Assigned_To (
    Nurse_ID    INT NOT NULL REFERENCES Nurse(Nurse_ID),
    Room_No     INT NOT NULL REFERENCES Room(RoomNo),
    PRIMARY KEY (Nurse_ID, Room_No)
);

CREATE TABLE Appointment (
    AppID       INT PRIMARY KEY IDENTITY(1,1),
    Date        DATE          NOT NULL,
    Time        TIME          NOT NULL,
    Notes       NVARCHAR(300) NULL,
    PID         INT           NOT NULL REFERENCES Patient(PID),
    DocID       INT           NOT NULL REFERENCES Doctor(DocID)
);

CREATE TABLE Bill (
    Bill_ID         INT PRIMARY KEY IDENTITY(1,1),
    Cost            DECIMAL(10,2) NOT NULL,
    Tax             DECIMAL(5,2)  NOT NULL DEFAULT 0,
    Status          NVARCHAR(20)  NOT NULL CHECK (Status IN ('Paid','Unpaid','Pending')),
    Payment_Method  NVARCHAR(30)  NULL,
    App_ID          INT           NOT NULL UNIQUE REFERENCES Appointment(AppID)
);

CREATE TABLE Medication (
    Code            NVARCHAR(20)  PRIMARY KEY,
    Med_Name        NVARCHAR(100) NOT NULL,
    Price           DECIMAL(10,2) NOT NULL,
    Form            NVARCHAR(50)  NOT NULL,
    Expiry_Date     DATE          NOT NULL,
    Company_Name    NVARCHAR(100) NOT NULL,
    Country         NVARCHAR(50)  NOT NULL
);

CREATE TABLE Med_Side_Effects (
    Code        NVARCHAR(20)  NOT NULL REFERENCES Medication(Code) ON DELETE CASCADE,
    Side_Effect NVARCHAR(100) NOT NULL,
    PRIMARY KEY (Code, Side_Effect)
);

CREATE TABLE Prescribes (
    Doc_ID      INT           NOT NULL REFERENCES Doctor(DocID),
    PID         INT           NOT NULL REFERENCES Patient(PID),
    Code        NVARCHAR(20)  NOT NULL REFERENCES Medication(Code),
    PRIMARY KEY (Doc_ID, PID, Code)
);

GO

-- ============================================================
-- STORED PROCEDURES
-- ============================================================

-- Get all patients
CREATE PROCEDURE GetAllPatients
AS
BEGIN
    SELECT PID,
           F_name + ' ' + L_name AS FullName,
           Gender,
           DATEDIFF(YEAR, DOB, GETDATE()) AS Age,
           DOB,
           Room_No
    FROM   Patient
    ORDER  BY PID;
END;
GO

-- Get all doctors
CREATE PROCEDURE GetAllDoctors
AS
BEGIN
    SELECT d.DocID,
           d.F_name + ' ' + d.L_name AS FullName,
           d.Specialization,
           d.License_No,
           d.Hire_Date,
           d.Salary,
           dep.DepName
    FROM   Doctor d
    LEFT   JOIN Department dep ON d.DepID = dep.DepID
    ORDER  BY d.DocID;
END;
GO

-- Get all appointments with patient and doctor names
CREATE PROCEDURE GetAllAppointments
AS
BEGIN
    SELECT a.AppID,
           a.Date,
           a.Time,
           p.F_name + ' ' + p.L_name AS PatientName,
           doc.F_name + ' ' + doc.L_name AS DoctorName,
           a.Notes
    FROM   Appointment a
    JOIN   Patient p   ON a.PID   = p.PID
    JOIN   Doctor  doc ON a.DocID = doc.DocID
    ORDER  BY a.Date DESC, a.Time DESC;
END;
GO

-- Insert new patient
CREATE PROCEDURE InsertPatient
    @FName   NVARCHAR(50),
    @LName   NVARCHAR(50),
    @Gender  NCHAR(1),
    @DOB     DATE,
    @RoomNo  INT = NULL
AS
BEGIN
    INSERT INTO Patient (F_name, L_name, Gender, DOB, Room_No)
    VALUES (@FName, @LName, @Gender, @DOB, @RoomNo);
    SELECT SCOPE_IDENTITY() AS NewPID;
END;
GO

-- Update patient
CREATE PROCEDURE UpdatePatient
    @PID     INT,
    @FName   NVARCHAR(50),
    @LName   NVARCHAR(50),
    @Gender  NCHAR(1),
    @DOB     DATE,
    @RoomNo  INT = NULL
AS
BEGIN
    UPDATE Patient
    SET    F_name  = @FName,
           L_name  = @LName,
           Gender  = @Gender,
           DOB     = @DOB,
           Room_No = @RoomNo
    WHERE  PID = @PID;
END;
GO

-- Delete patient
CREATE PROCEDURE DeletePatient
    @PID INT
AS
BEGIN
    DELETE FROM Patient WHERE PID = @PID;
END;
GO

-- Insert appointment
CREATE PROCEDURE InsertAppointment
    @Date   DATE,
    @Time   TIME,
    @Notes  NVARCHAR(300),
    @PID    INT,
    @DocID  INT
AS
BEGIN
    INSERT INTO Appointment (Date, Time, Notes, PID, DocID)
    VALUES (@Date, @Time, @Notes, @PID, @DocID);
    SELECT SCOPE_IDENTITY() AS NewAppID;
END;
GO

-- Update appointment
CREATE PROCEDURE UpdateAppointment
    @AppID  INT,
    @Date   DATE,
    @Time   TIME,
    @Notes  NVARCHAR(300),
    @PID    INT,
    @DocID  INT
AS
BEGIN
    UPDATE Appointment
    SET Date  = @Date,
        Time  = @Time,
        Notes = @Notes,
        PID   = @PID,
        DocID = @DocID
    WHERE AppID = @AppID;
END;
GO

-- Delete appointment
CREATE PROCEDURE DeleteAppointment
    @AppID INT
AS
BEGIN
    DELETE FROM Bill        WHERE App_ID = @AppID;
    DELETE FROM Appointment WHERE AppID  = @AppID;
END;
GO

-- Insert doctor
CREATE PROCEDURE InsertDoctor
    @FName          NVARCHAR(50),
    @LName          NVARCHAR(50),
    @Specialization NVARCHAR(100),
    @LicenseNo      NVARCHAR(50),
    @HireDate       DATE,
    @Salary         DECIMAL(10,2),
    @DepID          INT = NULL
AS
BEGIN
    INSERT INTO Doctor (F_name, L_name, Specialization, License_No, Hire_Date, Salary, DepID)
    VALUES (@FName, @LName, @Specialization, @LicenseNo, @HireDate, @Salary, @DepID);
    SELECT SCOPE_IDENTITY() AS NewDocID;
END;
GO

-- Update doctor
CREATE PROCEDURE UpdateDoctor
    @DocID          INT,
    @FName          NVARCHAR(50),
    @LName          NVARCHAR(50),
    @Specialization NVARCHAR(100),
    @Salary         DECIMAL(10,2),
    @DepID          INT = NULL
AS
BEGIN
    UPDATE Doctor
    SET F_name         = @FName,
        L_name         = @LName,
        Specialization = @Specialization,
        Salary         = @Salary,
        DepID          = @DepID
    WHERE DocID = @DocID;
END;
GO

-- Delete doctor
CREATE PROCEDURE DeleteDoctor
    @DocID INT
AS
BEGIN
    DELETE FROM Doctor WHERE DocID = @DocID;
END;
GO

-- Insert bill
CREATE PROCEDURE InsertBill
    @Cost           DECIMAL(10,2),
    @Tax            DECIMAL(5,2),
    @Status         NVARCHAR(20),
    @PaymentMethod  NVARCHAR(30),
    @AppID          INT
AS
BEGIN
    INSERT INTO Bill (Cost, Tax, Status, Payment_Method, App_ID)
    VALUES (@Cost, @Tax, @Status, @PaymentMethod, @AppID);
END;
GO
-- Procedure to get all medications
CREATE PROCEDURE GetAllMedications
AS
BEGIN
    SELECT Code, Med_Name, Price, Form, Expiry_Date, Company_Name, Country 
    FROM Medication;
END;
GO

-- Procedure to insert medication 
CREATE PROCEDURE InsertMedication
    @Code         NVARCHAR(20),
    @MedName      NVARCHAR(100),
    @Price        DECIMAL(10,2),
    @Form         NVARCHAR(50),
    @ExpiryDate   DATE,
    @CompanyName  NVARCHAR(100),
    @Country      NVARCHAR(50)
AS
BEGIN
    INSERT INTO Medication (Code, Med_Name, Price, Form, Expiry_Date, Company_Name, Country)
    VALUES (@Code, @MedName, @Price, @Form, @ExpiryDate, @CompanyName, @Country);
END;
GO

CREATE PROCEDURE DeleteMedication
    @Code NVARCHAR(20)
AS
BEGIN
    
    DELETE FROM Medication 
    WHERE Code = @Code;
END;
GO
-- Procedure to get all medications
CREATE PROCEDURE GetAllMedications
AS
BEGIN
    SELECT Code, Med_Name, Price, Form, Expiry_Date, Company_Name, Country 
    FROM Medication;
END;
GO


-- Update bill status
CREATE PROCEDURE UpdateBillStatus
    @BillID         INT,
    @Status         NVARCHAR(20),
    @PaymentMethod  NVARCHAR(30)
AS
BEGIN
    UPDATE Bill
    SET Status         = @Status,
        Payment_Method = @PaymentMethod
    WHERE Bill_ID = @BillID;
END;
GO

-- Get bills with appointment info
CREATE PROCEDURE GetAllBills
AS
BEGIN
    SELECT b.Bill_ID,
           b.Cost,
           b.Tax,
           b.Cost + (b.Cost * b.Tax / 100) AS TotalAmount,
           b.Status,
           b.Payment_Method,
           p.F_name + ' ' + p.L_name AS PatientName,
           a.Date AS AppointmentDate
    FROM   Bill b
    JOIN   Appointment a ON b.App_ID = a.AppID
    JOIN   Patient     p ON a.PID    = p.PID
    ORDER  BY b.Bill_ID DESC;
END;
GO

-- Search patients by name
CREATE PROCEDURE SearchPatients
    @SearchTerm NVARCHAR(100)
AS
BEGIN
    SELECT PID,
           F_name + ' ' + L_name AS FullName,
           Gender,
           DATEDIFF(YEAR, DOB, GETDATE()) AS Age,
           DOB,
           Room_No
    FROM   Patient
    WHERE  F_name LIKE '%' + @SearchTerm + '%'
        OR L_name LIKE '%' + @SearchTerm + '%'
    ORDER  BY PID;
END;
GO

-- Get doctors by specialization
CREATE PROCEDURE GetDoctorsBySpecialization
    @Spec NVARCHAR(100)
AS
BEGIN
    SELECT d.DocID,
           d.F_name + ' ' + d.L_name AS FullName,
           d.Specialization,
           d.Salary,
           dep.DepName
    FROM   Doctor d
    LEFT   JOIN Department dep ON d.DepID = dep.DepID
    WHERE  d.Specialization LIKE '%' + @Spec + '%'
    ORDER  BY d.DocID;
END;
GO

-- ============================================================
-- SEED DATA
-- ============================================================

-- Rooms
INSERT INTO Room (RoomNo, Type, Status, Capacity) VALUES
(101, 'General',   'Available', 4),
(102, 'ICU',       'Occupied',  2),
(103, 'Private',   'Available', 1),
(104, 'General',   'Occupied',  4),
(105, 'Emergency', 'Available', 3);

-- Departments (DocID filled after doctors are inserted)
INSERT INTO Department (DepName) VALUES
('Cardiology'),
('Orthopedics'),
('Neurology'),
('Pediatrics'),
('General Surgery');

-- Doctors
INSERT INTO Doctor (F_name, L_name, Specialization, License_No, Hire_Date, Salary, DepID) VALUES
('Ahmed',   'Hassan',   'Cardiology',     'LIC-001', '2015-03-10', 25000.00, 1),
('Sara',    'Khalil',   'Orthopedics',    'LIC-002', '2018-07-01', 22000.00, 2),
('Mohamed', 'Nasser',   'Neurology',      'LIC-003', '2012-11-20', 28000.00, 3),
('Layla',   'Ibrahim',  'Pediatrics',     'LIC-004', '2020-01-15', 20000.00, 4),
('Khaled',  'Sayed',    'General Surgery','LIC-005', '2010-06-05', 30000.00, 5);

-- Update department managers
UPDATE Department SET DocID = 1 WHERE DepID = 1;
UPDATE Department SET DocID = 2 WHERE DepID = 2;
UPDATE Department SET DocID = 3 WHERE DepID = 3;
UPDATE Department SET DocID = 4 WHERE DepID = 4;
UPDATE Department SET DocID = 5 WHERE DepID = 5;

-- Doctor phones
INSERT INTO Doc_Phone (Doc_ID, Phone) VALUES
(1, '01001234567'),
(2, '01112345678'),
(3, '01223456789'),
(4, '01534567890'),
(5, '01645678901');

-- Patients
INSERT INTO Patient (F_name, L_name, Gender, DOB, Room_No) VALUES
('Ruba',    'Mohamed',  'F', '1995-04-12', 101),
('Omar',    'Ali',      'M', '1988-09-23', NULL),
('Nadia',   'Saleh',    'F', '2000-01-05', 103),
('Youssef', 'Kamal',    'M', '1975-12-30', 102),
('Hana',    'Tarek',    'F', '1992-07-18', NULL);

-- Patient phones
INSERT INTO Patient_Phones (PID, Phone) VALUES
(1, '01011111111'),
(2, '01022222222'),
(3, '01033333333'),
(4, '01044444444'),
(5, '01055555555');

-- Contact persons
INSERT INTO Contact_Person (PID, Name, Relation) VALUES
(1, 'Mariam Mohamed', 'Sister'),
(2, 'Fatma Ali',      'Mother'),
(3, 'Samir Saleh',    'Father'),
(4, 'Dina Kamal',     'Wife'),
(5, 'Tamer Tarek',    'Brother');

-- Nurses
INSERT INTO Nurse (Name, License_No, Shift, Start_Date, Salary, DepID, Supervisor_ID) VALUES
('Eman Youssef',  'NUR-001', 'Morning',   '2019-03-01', 8000.00, 1, NULL),
('Doaa Ahmed',    'NUR-002', 'Afternoon', '2021-06-15', 7500.00, 1, 1),
('Heba Mostafa',  'NUR-003', 'Night',     '2020-09-10', 7800.00, 2, NULL),
('Amira Hassan',  'NUR-004', 'Morning',   '2022-01-20', 7200.00, 3, 1),
('Noha Salem',    'NUR-005', 'Afternoon', '2018-11-05', 8200.00, 4, 3);

-- Assigned nurses to rooms
INSERT INTO Assigned_To (Nurse_ID, Room_No) VALUES
(1, 101), (1, 103),
(2, 102),
(3, 104),
(4, 101),
(5, 105);

-- Appointments
INSERT INTO Appointment (Date, Time, Notes, PID, DocID) VALUES
('2025-01-10', '09:00', 'Routine checkup',          1, 1),
('2025-01-12', '11:30', 'Follow-up on knee pain',   2, 2),
('2025-01-15', '14:00', 'Headache and dizziness',   3, 3),
('2025-01-18', '08:30', 'Child vaccination',        4, 4),
('2025-01-20', '10:00', 'Post-surgery review',      5, 5),
('2025-02-05', '09:30', 'Heart palpitations',       1, 1),
('2025-02-10', '13:00', 'X-ray follow-up',          2, 2);

-- Bills
INSERT INTO Bill (Cost, Tax, Status, Payment_Method, App_ID) VALUES
(500.00,  14, 'Paid',    'Cash',         1),
(300.00,  14, 'Paid',    'Credit Card',  2),
(450.00,  14, 'Unpaid',  NULL,           3),
(200.00,  14, 'Paid',    'Insurance',    4),
(800.00,  14, 'Pending', NULL,           5),
(600.00,  14, 'Unpaid',  NULL,           6),
(350.00,  14, 'Paid',    'Cash',         7);

-- Medications
INSERT INTO Medication (Code, Med_Name, Price, Form, Expiry_Date, Company_Name, Country) VALUES
('MED001', 'Aspirin',     15.00,  'Tablet',  '2026-12-31', 'Pharma Egypt',  'Egypt'),
('MED002', 'Amoxicillin', 45.00,  'Capsule', '2025-08-01', 'MedCo',         'Germany'),
('MED003', 'Paracetamol', 10.00,  'Syrup',   '2026-06-30', 'HealthPlus',    'Egypt'),
('MED004', 'Ibuprofen',   25.00,  'Tablet',  '2027-01-15', 'GlobalPharma',  'USA'),
('MED005', 'Metformin',   30.00,  'Tablet',  '2025-11-20', 'DiabetoCare',   'India');

-- Medication side effects
INSERT INTO Med_Side_Effects (Code, Side_Effect) VALUES
('MED001', 'Stomach irritation'),
('MED001', 'Bleeding risk'),
('MED002', 'Allergic reaction'),
('MED002', 'Diarrhea'),
('MED003', 'Nausea'),
('MED004', 'Dizziness'),
('MED005', 'Lactic acidosis');

-- Prescriptions
INSERT INTO Prescribes (Doc_ID, PID, Code) VALUES
(1, 1, 'MED001'),
(1, 1, 'MED004'),
(2, 2, 'MED004'),
(3, 3, 'MED003'),
(4, 4, 'MED002'),
(5, 5, 'MED001');

GO
PRINT 'HospitalDB created and seeded successfully.';