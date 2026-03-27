CREATE DATABASE WalletDB
ON (NAME = walletdb_dat, FILENAME = 'D:\LIFEDB\WalletDB.mdf')
LOG ON (NAME = walletdb_log, FILENAME = 'D:\LIFEDB\WalletDB.ldf');
GO


create table Users
(
	UserId int primary key identity(1,1),
	UserName nvarchar(10) not null unique,
	UserPwd nvarchar(20) not null
)
create table Wallets
(
	WalletId int primary key identity(1,1),
	UserId int references  Users(UserId) not null,
	Balance decimal(10,2) not null default 0.00 check(balance>=0)
)
create table Transactions
(
	TransactionId int primary key identity(1,1),
	WalletId int references Wallets(WalletId) not null,
	Amount decimal(10,2) NOT NULL,
	Note nvarchar(20),
	HappenedTime date not null
)
----------------------·Ö½çÏß--------------------------------
select * from users
select * from Wallets
select * from Transactions
drop database WalletDB
