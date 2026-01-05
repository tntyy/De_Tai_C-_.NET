use QL_BanHang
go

create table KhachHanh(
	MaKH nvarchar(50) primary key,
	TenKH nvarchar(100),
	MaLoai nvarchar(50),
	DiaChi nvarchar(100),
	DienThoai nvarchar(50),
	TinhTrang nvarchar(50)
);

create table NhanVien(
	MaVN nvarchar(50) primary key,
	Ten
);