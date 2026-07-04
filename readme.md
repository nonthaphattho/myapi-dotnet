# Vehicle API (.NET + JWT + MySQL)

โปรเจกต์นี้เป็น REST API สำหรับระบบจัดการข้อมูลรถ โดยพัฒนาด้วย **ASP.NET Core Web API (.NET 8)** เชื่อมต่อกับ **MySQL** และใช้ **JWT Authentication** สำหรับระบบ Login

ฟังก์ชันหลักของระบบ:
- Login เพื่อรับ JWT Token
- CRUD ข้อมูลรถ
- ค้นหา / กรอง / เรียง / แบ่งหน้า (pagination) รายการรถ
- เก็บผู้สร้างและผู้แก้ไขข้อมูลจากผู้ใช้ที่ login

---

# Tech Stack

- **.NET 8**
- **ASP.NET Core Web API**
- **Entity Framework Core**
- **Pomelo.EntityFrameworkCore.MySql**
- **MySQL**
- **JWT Authentication**
- **Swagger / Swashbuckle**


# Database

## Database Name
```sql
vehicle_db
```

---

# db.sql

ในโปรเจกต์มีไฟล์ `db.sql` สำหรับใช้สร้างฐานข้อมูล ตาราง และ seed ข้อมูลเริ่มต้น

ตัวอย่างโครงสร้างไฟล์:

```sql
CREATE DATABASE IF NOT EXISTS vehicle_db;
USE vehicle_db;

-- =========================
-- Table: tb_users
-- =========================
CREATE TABLE IF NOT EXISTS tb_users (
    user_id VARCHAR(50) PRIMARY KEY,
    username VARCHAR(100) NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    officer_name VARCHAR(255) NOT NULL,
    role VARCHAR(50) NOT NULL,
    active_status BIT NOT NULL DEFAULT 1,
    is_delete BIT NOT NULL DEFAULT 0,
    created_date DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- =========================
-- Table: tb_vbs_vehicles
-- =========================
CREATE TABLE tb_vbs_vehicles (
    vehicle_id varchar(30) PRIMARY KEY,
    vehicle_name VARCHAR(100),
    vehicle_brand VARCHAR(100),
    vehicle_status VARCHAR(50) DEFAULT '',
    active_status bit,
    is_delete bit,
    created_by varchar(30),
    created_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_by varchar(30),
    updated_date TIMESTAMP,
);

INSERT INTO tb_users
(
    user_id,
    username,
    password_hash,
    officer_name,
    role,
    active_status,
    is_delete
)
VALUES
(
    'U001',
    'admin',
    '$2a$11$X2kzy5zd8iiqJFsT.jyFGu6SJGR2Kxz0tO5v2suYW2Sv4zsDivltS',
    'นายสมชาย รักสนุก',
    'admin',
    1,
    0
);

-- =========================
-- Seed User
-- username: admin
-- password: 123456
-- หมายเหตุ: password_hash ด้านล่างเป็นตัวอย่าง hash
-- ถ้าเปลี่ยนรหัสผ่าน ให้ generate hash ใหม่
-- =========================
```
ตัวอย่าง hash:
```csharp
var hash = BCrypt.Net.BCrypt.HashPassword("1234");
var isValid = BCrypt.Net.BCrypt.Verify("1234", hash);
```
---

# การเชื่อมต่อฐานข้อมูลใน .NET

แก้ไขไฟล์ `appsettings.json` ให้ตรงกับ MySQL ของเครื่องคุณ

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "server=localhost;port=3306;database=vehicle_db;user=YOUR_USER;password=YOUR_PASSWORD;"
  },
  "Jwt": {
    "Key": "THIS_IS_MY_SUPER_SECRET_KEY_1234567890",
    "Issuer": "MyApi",
    "Audience": "MyApiClient",
    "ExpireMinutes": 60
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

### คำอธิบาย
- `server=localhost` → MySQL รันบนเครื่องเดียวกัน
- `port=3306` → พอร์ต default ของ MySQL
- `database=vehicle_db` → ชื่อฐานข้อมูล
- `user` → username ของ MySQL
- `password` → password ของ MySQL

---

# NuGet Packages

ติดตั้ง package ที่จำเป็น:

```bash
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Pomelo.EntityFrameworkCore.MySql
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
dotnet add package Swashbuckle.AspNetCore
dotnet add package BCrypt.Net-Next
```

---

# How to Run

## 1) Clone project
```bash
git clone <your-repository-url>
cd MyApi
```

## 2) Restore packages
```bash
dotnet restore
```

## 3) Import Database
นำไฟล์ `db.sql` ไป import เข้า MySQL ตามหัวข้อ **วิธีสร้างฐานข้อมูลด้วย db.sql**

## 4) ตรวจสอบ appsettings.json
แก้ connection string ให้ตรงกับ MySQL ของเครื่องคุณ


## 5) Run project
```bash
dotnet run
```

หรือ
```bash
dotnet watch run
```

---

# Swagger

เมื่อรันโปรเจกต์แล้ว ให้เปิด Swagger ที่ URL ประมาณนี้:

```bash
http://localhost:5226/swagger
```

> port อาจไม่เท่ากันในแต่ละเครื่อง ให้ดูจาก terminal ตอน `dotnet run`

---

# วิธีใช้ JWT Token ใน Swagger

API บางตัวของระบบถูกป้องกันด้วย `[Authorize]` เช่น
- Create Vehicle
- Get Vehicle List
- Update Vehicle
- Delete Vehicle

ดังนั้นต้อง **Login ก่อน** แล้วนำ token ไปใส่ใน Swagger

---

## Step 1: Login เพื่อเอา Token

เรียก API:

```http
POST /auth/login
```

Body ตัวอย่าง:

```json
{
  "username": "admin",
  "password": "123456"
}
```

ถ้า login สำเร็จ จะได้ response ประมาณนี้:

```json
{
  "statusCode": 200,
  "serverTime": "11/02/2025 15:51:00",
  "response": {
    "userId": "U001",
    "officerName": "system admin",
    "role": "admin",
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
  }
}
```

ให้ copy ค่าใน field `token`

---

## Step 2: กดปุ่ม Authorize ใน Swagger

1. เปิดหน้า Swagger
2. มองหาปุ่ม **Authorize** มุมขวาบน
3. กดปุ่ม **Authorize**
4. จะมีช่องให้ใส่ token

ให้ใส่ในรูปแบบนี้:

```text
eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

ตัวอย่าง:
```text
eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOi...
```

5. กด **Authorize**
6. กด **Close**

หลังจากนั้น API ที่ติด `[Authorize]` จะเรียกได้ผ่าน Swagger โดยไม่ต้องใส่ Header เองทุกครั้ง

---

# Authentication Flow

## 1) Login
เรียก API Login เพื่อรับ token

## 2) Copy token
นำ token ที่ได้จาก login ไปใช้กับ API ที่ต้อง authorize

## 3) ใส่ token ใน Swagger หรือ Postman
รูปแบบ:

```http
Authorization: {token}
```

ตัวอย่าง:
```http
Authorization:  eyJhbGciOiJIUzI1NiIsInR5cCI6...
```

# Suggested .gitignore

```gitignore
bin/
obj/
.vs/
*.user
*.suo
appsettings.Development.json
```

# Author

Project for learning / interview / API practice with:
- ASP.NET Core Web API
- JWT Authentication
- MySQL
- CRUD + Search + Sort + Pagination