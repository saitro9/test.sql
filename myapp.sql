CREATE TABLE passengers (
    id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(10),
    age INT,
    password VARCHAR(20)
);

CREATE TABLE drivers (
    id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(10),
    license_number VARCHAR(11),
    vehicle VARCHAR(10),
    password VARCHAR(20),
    total_trips INT DEFAULT 0,
    total_earnings DECIMAL(10, 2) DEFAULT 0.00
);
CREATE TABLE rides (
    id INT AUTO_INCREMENT PRIMARY KEY,
    passenger_id INT,
    driver_id INT,
    destination VARCHAR(50),
    fare DECIMAL(10, 2),
    final_fare DECIMAL(10, 2),
    payment_method VARCHAR(50),
    FOREIGN KEY (passenger_id) REFERENCES passengers(id),
    FOREIGN KEY (driver_id) REFERENCES drivers(id)
)

SELECT * FROM passengers;
SELECT * FROM drivers;