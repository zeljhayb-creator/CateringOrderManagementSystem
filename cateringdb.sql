-- phpMyAdmin SQL Dump
-- version 5.2.3
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Dec 18, 2026 at 10:50 AM
-- Server version: 10.11.19-MariaDB
-- PHP Version: 8.3.37

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `cateringdb`
--

-- --------------------------------------------------------

--
-- Table structure for table `orders`
--

CREATE TABLE `orders` (
  `OrderId` int(11) NOT NULL,
  `CustomerName` varchar(100) NOT NULL,
  `ContactNumber` varchar(20) NOT NULL,
  `EmailAddress` varchar(100) NOT NULL,
  `EventType` varchar(50) NOT NULL,
  `EventDate` date NOT NULL,
  `NumberOfGuests` int(11) NOT NULL,
  `FoodOrder` varchar(50) NOT NULL,
  `Quantity` int(11) NOT NULL,
  `EventLocation` varchar(255) NOT NULL,
  `AdditionalInstructions` text DEFAULT NULL,
  `OrderStatus` varchar(30) DEFAULT 'Pending'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `orders`
--

INSERT INTO `orders` (`OrderId`, `CustomerName`, `ContactNumber`, `EmailAddress`, `EventType`, `EventDate`, `NumberOfGuests`, `FoodOrder`, `Quantity`, `EventLocation`, `AdditionalInstructions`, `OrderStatus`) VALUES
(1, 'testdb', '09023482322', 'testdb@gmail.com', 'Birthday', '2026-12-18', 44, 'Beef', 55, 'try', 'ice cream', 'Accepted'),
(2, 'testdb2', '0977234152', 'testdb2@gmail.com', 'Wedding', '2026-12-18', 33, 'Beef', 44, 'test2', 'coke', 'Declined'),
(3, 'test3', '09321421412', 'test3@gmail.com', 'Corporate Event', '2026-12-18', 232, 'Pork', 444, 'sdasd', '', 'Accepted');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `orders`
--
ALTER TABLE `orders`
  ADD PRIMARY KEY (`OrderId`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `orders`
--
ALTER TABLE `orders`
  MODIFY `OrderId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
