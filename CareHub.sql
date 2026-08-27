Create DATABASE CareHub
GO

USE CareHub
GO

CREATE TABLE Users
(
    Id INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(300) NOT NULL,
    Role NVARCHAR(50) NOT NULL
);

CREATE TABLE Doctors
(
    Id INT PRIMARY KEY IDENTITY(1,1),
    UserId INT NULL,
    FullName NVARCHAR(150) NOT NULL,
    Specialization NVARCHAR(100),
    Phone NVARCHAR(20),

    FOREIGN KEY (UserId) REFERENCES Users(Id)
);

CREATE TABLE Patients
(
    Id INT PRIMARY KEY IDENTITY(1,1),
    FullName NVARCHAR(150) NOT NULL,
    Age INT,
    Gender NVARCHAR(20),
    Diagnosis NVARCHAR(300)
);

CREATE TABLE Appointments
(
    Id INT PRIMARY KEY IDENTITY(1,1),
    PatientId INT NOT NULL,
    DoctorId INT NOT NULL,
    AppointmentDate DATETIME NOT NULL,
    Status NVARCHAR(50) NOT NULL DEFAULT 'Scheduled',

    FOREIGN KEY (PatientId) REFERENCES Patients(Id),
    FOREIGN KEY (DoctorId) REFERENCES Doctors(Id)
);



