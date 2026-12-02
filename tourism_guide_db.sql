-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Nov 25, 2026 at 03:36 PM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `tourism_guide_db`
--

-- --------------------------------------------------------

--
-- Table structure for table `attractions`
--

CREATE TABLE `attractions` (
  `attraction_id` int(11) NOT NULL,
  `attraction_name` varchar(150) NOT NULL,
  `location` varchar(255) DEFAULT NULL,
  `description` text DEFAULT NULL,
  `image_path` varchar(255) DEFAULT NULL,
  `ticket_information` varchar(255) DEFAULT NULL,
  `latitude` decimal(10,7) DEFAULT NULL,
  `longitude` decimal(10,7) DEFAULT NULL,
  `status` enum('Active','Inactive') DEFAULT 'Active',
  `created_at` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `attractions`
--

INSERT INTO `attractions` (`attraction_id`, `attraction_name`, `location`, `description`, `image_path`, `ticket_information`, `latitude`, `longitude`, `status`, `created_at`) VALUES
(1, 'Sigiriya Rock Fortress', 'Sigiriya, Sri Lanka', 'An ancient rock fortress and historical attraction.', NULL, 'Ticket information available at entrance.', 7.9570000, 80.7603000, 'Active', '2026-11-11 13:09:46'),
(2, 'Galle Fort', 'Galle, Sri Lanka', 'A historic fort known for its architecture and coastal views.', NULL, 'Free access to the fort area.', 6.0260000, 80.2168000, 'Active', '2026-11-11 13:09:46'),
(3, 'Nuwara Eliya', 'Nuwara Eliya, Sri Lanka', 'A beautiful hill country destination with tea plantations.', NULL, 'Depends on selected attractions.', 6.9497000, 80.7891000, 'Active', '2026-11-11 13:09:46');

-- --------------------------------------------------------

--
-- Table structure for table `facilities`
--

CREATE TABLE `facilities` (
  `facility_id` int(11) NOT NULL,
  `attraction_id` int(11) NOT NULL,
  `facility_name` varchar(150) NOT NULL,
  `facility_type` enum('Hotel','Restaurant','Transport') NOT NULL,
  `location` varchar(255) DEFAULT NULL,
  `contact_number` varchar(30) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `facilities`
--

INSERT INTO `facilities` (`facility_id`, `attraction_id`, `facility_name`, `facility_type`, `location`, `contact_number`) VALUES
(1, 1, 'Sigiriya Hotel', 'Hotel', 'Sigiriya', '0112345678'),
(2, 1, 'Local Restaurant', 'Restaurant', 'Sigiriya', '0112345679'),
(3, 2, 'Galle Transport Service', 'Transport', 'Galle', '0912345678');

-- --------------------------------------------------------

--
-- Table structure for table `itineraries`
--

CREATE TABLE `itineraries` (
  `itinerary_id` int(11) NOT NULL,
  `itinerary_name` varchar(150) NOT NULL,
  `created_at` timestamp NOT NULL DEFAULT current_timestamp(),
  `description` text DEFAULT NULL,
  `travel_date` date DEFAULT NULL,
  `title` varchar(150) DEFAULT 'New Itinerary',
  `duration` varchar(50) DEFAULT '',
  `total_cost` decimal(10,2) DEFAULT 0.00,
  `destination` varchar(150) DEFAULT '',
  `start_date` date DEFAULT NULL,
  `end_date` date DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `itineraries`
--

INSERT INTO `itineraries` (`itinerary_id`, `itinerary_name`, `created_at`, `description`, `travel_date`, `title`, `duration`, `total_cost`, `destination`, `start_date`, `end_date`) VALUES
(2, 'Southern Coast & Safari', '2026-11-12 13:35:52', '4-day coastal and wildlife adventure featuring Galle Fort and Yala safari.', '2026-12-10', 'Southern Coast & Safari', '4 Days / 3 Nights', 480.00, 'Galle & Yala', '2026-12-10', '2026-12-13'),
(3, 'Hill Country Train Escape', '2026-11-12 13:35:52', '2-day scenic train journey through tea estates and Nine Arches Bridge.', '2026-12-20', 'Hill Country Train Escape', '2 Days / 1 Night', 190.00, 'Kandy to Ella', '2026-12-20', '2026-12-21'),
(4, '', '2026-11-12 13:50:50', 'Polonnaruwa, and Dambulla.', NULL, 'Ancient Cities & Cave Temples', '', 0.00, '3-day historical expedition through Anuradhapura', '2026-11-18', '2026-11-21');

-- --------------------------------------------------------

--
-- Table structure for table `itinerary_details`
--

CREATE TABLE `itinerary_details` (
  `detail_id` int(11) NOT NULL,
  `itinerary_id` int(11) NOT NULL,
  `attraction_id` int(11) NOT NULL,
  `visit_order` int(11) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `itinerary_details`
--

INSERT INTO `itinerary_details` (`detail_id`, `itinerary_id`, `attraction_id`, `visit_order`) VALUES
(3, 2, 3, 1),
(4, 3, 2, 1);

-- --------------------------------------------------------

--
-- Table structure for table `nearby_facilities`
--

CREATE TABLE `nearby_facilities` (
  `facility_id` int(11) NOT NULL,
  `name` varchar(150) NOT NULL,
  `facility_type` varchar(100) DEFAULT NULL,
  `location` varchar(255) DEFAULT NULL,
  `contact_number` varchar(30) DEFAULT NULL,
  `created_at` timestamp NOT NULL DEFAULT current_timestamp(),
  `category` varchar(100) DEFAULT 'Hotel',
  `description` text DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `nearby_facilities`
--

INSERT INTO `nearby_facilities` (`facility_id`, `name`, `facility_type`, `location`, `contact_number`, `created_at`, `category`, `description`) VALUES
(1, 'Hotel Example', 'Hotel', 'Sigiriya', NULL, '2026-11-11 14:22:27', 'Hotel', NULL),
(2, 'Restaurant Example', 'Restaurant', 'Galle', '', '2026-11-11 14:22:27', 'Hotel', 'idygd'),
(3, 'Hotel Sigiriya', 'Hotel', 'Sigiriya', '+94 66 228 6806', '2026-11-12 13:35:52', 'Hotel', 'Eco-friendly resort offering direct views of the Sigiriya Rock Fortress.'),
(4, 'Kandy General Hospital', 'Hospital', 'Kandy', '+94 81 222 2261', '2026-11-12 13:35:52', 'Hospital', 'Main government teaching hospital providing 24/7 emergency medical services.'),
(5, 'Pedlar\'s Inn Cafe', 'Restaurant', 'Galle Fort', '+94 91 222 5333', '2026-11-12 13:35:52', 'Restaurant', 'Popular colonial courtyard restaurant serving local and international cuisine.'),
(6, 'Tissamaharama Tourist Police', 'Police Station', 'Tissamaharama', '+94 47 223 7222', '2026-11-12 13:35:52', 'Hotel', 'Dedicated tourist police post assisting visitors near Yala National Park..'),
(7, 'Ella Railway Station', 'Transport', 'Ella', '+94 57 222 8599', '2026-11-12 13:35:52', 'Transport', 'Scenic hill-country train station connecting Kandy, Nuwara Eliya, and Badulla.'),
(8, 'The Grand Hotel Nuwara Eliya', NULL, 'Nuwara Eliya', '+94 750172057', '2026-11-12 13:48:29', 'Hotel', 'Historic Elizabethan-era luxury hotel surrounded by manicured gardens.');

-- --------------------------------------------------------

--
-- Table structure for table `reviews`
--

CREATE TABLE `reviews` (
  `review_id` int(11) NOT NULL,
  `attraction_id` int(11) NOT NULL,
  `reviewer_name` varchar(100) NOT NULL,
  `rating` int(11) NOT NULL,
  `review_comment` text DEFAULT NULL,
  `created_at` timestamp NOT NULL DEFAULT current_timestamp(),
  `tourist_name` varchar(150) DEFAULT 'Anonymous',
  `attraction_name` varchar(150) DEFAULT '',
  `comment` text DEFAULT NULL,
  `review_date` datetime DEFAULT current_timestamp()
) ;

--
-- Dumping data for table `reviews`
--

INSERT INTO `reviews` (`review_id`, `attraction_id`, `reviewer_name`, `rating`, `review_comment`, `created_at`, `tourist_name`, `attraction_name`, `comment`, `review_date`) VALUES
(1, 1, 'Kasun Perera', 5, 'Breathtaking views from the summit! Best to climb early in the morning.', '2026-11-12 13:35:52', 'Kasun Perera', 'Sigiriya Lion Rock', 'Breathtaking views from the summit! Best to climb early in the morning.', '2026-11-12 00:00:00'),
(2, 3, 'Sarah Jenkins', 2, 'Walking along the ramparts at sunset is unforgettable.', '2026-11-12 13:35:52', 'Sarah Jenkins', 'Galle Dutch Fort', 'Walking along the ramparts at sunset is unforgettable.', '2026-11-12 00:00:00');

-- --------------------------------------------------------

--
-- Table structure for table `tourist_attractions`
--

CREATE TABLE `tourist_attractions` (
  `attraction_id` int(11) NOT NULL,
  `name` varchar(150) NOT NULL,
  `description` text DEFAULT NULL,
  `location` varchar(255) DEFAULT NULL,
  `image` varchar(255) DEFAULT NULL,
  `ticket_price` decimal(10,2) DEFAULT 0.00,
  `created_at` timestamp NOT NULL DEFAULT current_timestamp(),
  `category` varchar(100) DEFAULT 'General',
  `latitude` double DEFAULT 6.9271,
  `longitude` double DEFAULT 79.8612,
  `image_path` varchar(255) DEFAULT ''
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `tourist_attractions`
--

INSERT INTO `tourist_attractions` (`attraction_id`, `name`, `description`, `location`, `image`, `ticket_price`, `created_at`, `category`, `latitude`, `longitude`, `image_path`) VALUES
(1, 'Sigiriya Lion Rock', 'Ancient rock fortress and palace ruin surrounded by extensive gardens and frescoes.', 'Dambulla, Central Province', NULL, 30.00, '2026-11-12 13:35:52', 'Historical', 7.9542, 80.7558, 'sigiriya.jpg'),
(2, 'Galle Fort', 'Historical fort', 'Galle', NULL, 1000.00, '2026-11-11 14:22:27', 'General', 6.9271, 79.8612, ''),
(3, 'Galle Dutch Fort', '16th-century fortified old city founded by the Portuguese and expanded by the Dutch.', 'Galle, Southern Province', NULL, 0.00, '2026-11-12 13:35:52', 'Heritage', 6.0258, 80.2175, 'galle_fort.jpg'),
(4, 'Yala National Park', 'Renowned wildlife sanctuary famous for leopards, elephants, and coastal lagoons.', 'Hambantota, Southern Province', NULL, 25.00, '2026-11-12 13:35:52', 'Wildlife', 6.6207, 81.3775, 'yala.jpg'),
(5, 'Nine Arches Bridge', 'Iconic colonial-era viaduct bridge surrounded by lush green tea plantations.', 'Ella, Uva Province', NULL, 0.00, '2026-11-12 13:35:52', 'Scenic', 6.8768, 81.0608, 'nine_arches.jpg'),
(6, 'Horton Plains National Park', '20.00, \'Nature\', 6.8094, 80.8023', 'Nuwara Eliya, Central Province', NULL, 0.00, '2026-11-12 13:46:28', 'Nature', 6.9271, 79.8612, '59cb117d-fe2d-4fb8-b150-4831875c7c36.jpg');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `attractions`
--
ALTER TABLE `attractions`
  ADD PRIMARY KEY (`attraction_id`);

--
-- Indexes for table `facilities`
--
ALTER TABLE `facilities`
  ADD PRIMARY KEY (`facility_id`),
  ADD KEY `attraction_id` (`attraction_id`);

--
-- Indexes for table `itineraries`
--
ALTER TABLE `itineraries`
  ADD PRIMARY KEY (`itinerary_id`);

--
-- Indexes for table `itinerary_details`
--
ALTER TABLE `itinerary_details`
  ADD PRIMARY KEY (`detail_id`),
  ADD KEY `itinerary_id` (`itinerary_id`),
  ADD KEY `attraction_id` (`attraction_id`);

--
-- Indexes for table `nearby_facilities`
--
ALTER TABLE `nearby_facilities`
  ADD PRIMARY KEY (`facility_id`);

--
-- Indexes for table `reviews`
--
ALTER TABLE `reviews`
  ADD PRIMARY KEY (`review_id`),
  ADD KEY `attraction_id` (`attraction_id`);

--
-- Indexes for table `tourist_attractions`
--
ALTER TABLE `tourist_attractions`
  ADD PRIMARY KEY (`attraction_id`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `attractions`
--
ALTER TABLE `attractions`
  MODIFY `attraction_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT for table `facilities`
--
ALTER TABLE `facilities`
  MODIFY `facility_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT for table `itineraries`
--
ALTER TABLE `itineraries`
  MODIFY `itinerary_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT for table `itinerary_details`
--
ALTER TABLE `itinerary_details`
  MODIFY `detail_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- AUTO_INCREMENT for table `nearby_facilities`
--
ALTER TABLE `nearby_facilities`
  MODIFY `facility_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=9;

--
-- AUTO_INCREMENT for table `reviews`
--
ALTER TABLE `reviews`
  MODIFY `review_id` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `tourist_attractions`
--
ALTER TABLE `tourist_attractions`
  MODIFY `attraction_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=7;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `facilities`
--
ALTER TABLE `facilities`
  ADD CONSTRAINT `facilities_ibfk_1` FOREIGN KEY (`attraction_id`) REFERENCES `attractions` (`attraction_id`);

--
-- Constraints for table `itinerary_details`
--
ALTER TABLE `itinerary_details`
  ADD CONSTRAINT `itinerary_details_ibfk_1` FOREIGN KEY (`itinerary_id`) REFERENCES `itineraries` (`itinerary_id`) ON DELETE CASCADE,
  ADD CONSTRAINT `itinerary_details_ibfk_2` FOREIGN KEY (`attraction_id`) REFERENCES `attractions` (`attraction_id`);

--
-- Constraints for table `reviews`
--
ALTER TABLE `reviews`
  ADD CONSTRAINT `reviews_ibfk_1` FOREIGN KEY (`attraction_id`) REFERENCES `attractions` (`attraction_id`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
