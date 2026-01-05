USE QL_BanHang
GO

CREATE TABLE ChucVu (
    MaCV INT PRIMARY KEY IDENTITY(1,1),
    TenCV NVARCHAR(100) NOT NULL
);
go

CREATE TABLE NhanVien (
    MaNV NVARCHAR(50) PRIMARY KEY,
    TenNV NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) UNIQUE,
    DienThoai NVARCHAR(15) UNIQUE,
    DiaChi NVARCHAR(255),
    NgaySinh DATE,
    GioiTinh BIT, -- 1: Nam, 0: Nữ
    TenDangNhap NVARCHAR(50) UNIQUE,
    MatKhau NVARCHAR(255),
    MaCV INT FOREIGN KEY REFERENCES ChucVu(MaCV)
);
go

CREATE TABLE HangHoa (
    MaHH VARCHAR(50) PRIMARY KEY,
    TenHH NVARCHAR(100) NOT NULL,
    DonGia DECIMAL(18,2) CHECK (DonGia >= 0),
    SoLuong INT CHECK (SoLuong >= 0),
    NhaSanXuat VARCHAR(100),
	MaNV nvarchar (50) foreign key references NhanVien(MaNV) 
);
go

CREATE TABLE TaiKhoang (
   id int identity primary key,
   DislayName nvarchar(100) not null,
   UseaName nvarchar(100) not null,
   PassWord nvarchar(100) not null,
   Tybe int ,
   MaNV NVARCHAR(50) FOREIGN KEY REFERENCES NhanVien(MaNV)
);
go

INSERT INTO HangHoa (MaHH, TenHH, DonGia, SoLuong, NhaSanXuat, MaNV)
VALUES 
('MY001', N'Mỳ Hảo Hảo', 5000, 200, N'Acecook', 'NV001'),
('MY002', N'Mỳ Omachi', 7000, 150, N'Masanco', 'NV002'),
('MY003', N'Mỳ Miliket', 4000, 300, N'Miliket', 'NV001'),
('MY004', N'Mỳ Kokomi', 6000, 180, N'Acecook', 'NV002');
EXEC sp_help 'HangHoa';
select * from HangHoa


INSERT INTO ChucVu (TenCV) 
VALUES 
(N'Quản lý'),
(N'Nhân viên bán hàng'),
(N'Nhân viên kho'),
(N'Kế toán');

	
INSERT INTO NhanVien (MaNV, TenNV, Email, DienThoai, DiaChi, NgaySinh, GioiTinh, TenDangNhap, MatKhau, MaCV)
VALUES 
('NV001', N'Nguyễn Văn A', 'nguyenvana@email.com', '0912345678', N'123 Trần Hưng Đạo, Hà Nội', '1990-05-15', 1, 'nva', '123456', 1),
('NV002', N'Trần Thị B', 'tranthib@email.com', '0923456789', N'456 Lê Lợi, TP.HCM', '1995-07-22', 0, 'ttb', '654321', 2),
('NV003', N'Phạm Văn C', 'phamvanc@email.com', '0934567890', N'789 Hai Bà Trưng, Đà Nẵng', '1988-03-10', 1, 'pvc', 'abc123', 3),
('NV004', N'Lê Thị D', 'lethid@email.com', '0945678901', N'101 Nguyễn Huệ, Huế', '1992-12-01', 0, 'ltd', 'def456', 4);

INSERT INTO TaiKhoang (DislayName, UserName, PassWord, Tybe, MaNV)
VALUES 
(N'Nguyễn Văn A', 'nva', '123456', 1, 'NV001'),
(N'Trần Thị B', 'ttb', '654321', 2, 'NV002'),
(N'Phạm Văn C', 'pvc', 'abc123', 2, 'NV003'),
(N'Lê Thị D', 'ltd', 'def456', 3, 'NV004');

EXEC sp_rename 'TaiKhoang.UseaName', 'UserName', 'COLUMN';

go

CREATE PROC USP_GetListTaiKhoang
 @userName nvarchar(100)
 as
 begin 
	select * from TaiKhoang where UserName = @userName
end 
go

