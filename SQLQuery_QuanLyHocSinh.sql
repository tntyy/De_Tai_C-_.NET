--Tạo DataBase
CREATE DATABASE QLHocSinh
GO 

-- Muốn sử dụng DataBase nào khi nhấn F5
USE QLHocSinh
GO

-- Tạo bảng Lớp
CREATE TABLE Lop
(
	MaLop nvarchar(20) PRIMARY KEY, 
	TenLop nvarchar(50),
	SiSo int,
	GVCN nvarchar(50)
)
GO

-- Tạo bảng Học sinh
CREATE TABLE HocSinh
(
	MaHS nvarchar(20) PRIMARY KEY, 
	HoHS nvarchar(30), 
	TenHS nvarchar(10), 
	GioiTinh nvarchar(5), 
	NgaySinh nvarchar(15), 
	DiaChi nvarchar(100), 
	MaLop nvarchar(20)

	FOREIGN KEY(MaLop) REFERENCES dbo.Lop(MaLop)
)
GO

-- THÊM BẢNG LỚP
INSERT dbo.Lop VALUES('10A1', N'Lớp 10A1', 50, N'Nguyễn Văn An');
INSERT dbo.Lop VALUES('10A2', N'Lớp 10A2', 52, N'Phạm Khánh Băng');
INSERT dbo.Lop VALUES('11A1', N'Lớp 11A1', 45, N'Trần Thanh Toàn');
INSERT dbo.Lop VALUES('11A2', N'Lớp 11A2', 48, N'Trần Thanh Trúc');
INSERT dbo.Lop VALUES('12A1', N'Lớp 12A1', 42, N'Võ Duy Mạnh');
INSERT dbo.Lop VALUES('12A2', N'Lớp 12A2', 43, N'Nguyễn Gia Anh');

-- THÊM BẢNG HỌC SINH
INSERT dbo.HocSinh VALUES('10A1001', N'Nguyễn Gia', N'Khánh', N'Nam', N'01/01/2009', N'Vĩnh Long', N'10A1');
INSERT dbo.HocSinh VALUES('10A1002', N'Phạm', N'Hương', N'Nữ', N'10/05/2009', N'Vĩnh Long', N'10A1');
INSERT dbo.HocSinh VALUES('10A2001', N'Võ Văn', N'Minh', N'Nam', N'07/10/2009', N'Cần Thơ', N'10A2');
INSERT dbo.HocSinh VALUES('10A2002', N'Bùi Thanh', N'Duy', N'Nam', N'09/07/2009', N'Vĩnh Long', N'10A2');
INSERT dbo.HocSinh VALUES('11A1001', N'Nguyễn Thị', N'Mai', N'Nữ', N'08/03/2008', N'Vĩnh Long', N'11A1');
INSERT dbo.HocSinh VALUES('11A1002', N'Trần Bảo', N'Ngọc', N'Nữ', N'20/10/2008', N'Vĩnh Long', N'11A1');
INSERT dbo.HocSinh VALUES('12A1001', N'Nguyễn Văn', N'Đại', N'Nam', N'05/06/2007', N'Vĩnh Long', N'12A1');
INSERT dbo.HocSinh VALUES('12A1002', N'Phạm Minh', N'Phát', N'Nam', N'10/04/2007', N'Vĩnh Long', N'12A1');