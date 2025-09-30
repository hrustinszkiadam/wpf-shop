CREATE DATABASE IF NOT EXISTS shop CHARACTER SET utf8mb4 COLLATE utf8mb4_hungarian_ci;

USE shop;

CREATE TABLE IF NOT EXISTS customers (
  id INT AUTO_INCREMENT PRIMARY KEY,
  name VARCHAR(100) NOT NULL,
  email VARCHAR(100) NOT NULL,
  isActive BOOLEAN NOT NULL
);

CREATE TABLE IF NOT EXISTS orders (
  id INT AUTO_INCREMENT PRIMARY KEY,
  customerId INT,
  product VARCHAR(100) NOT NULL,
  quantity INT NOT NULL,
  orderDate DATE NOT NULL,
  delivered BOOLEAN NOT NULL,
  FOREIGN KEY (customerId) REFERENCES customers(id)
);

INSERT INTO customers (name, email, isActive) VALUES
('Kovács Gábor', 'gabor@example.com', TRUE),
('Nagy Petra', 'petra@example.com', TRUE),
('Kiss Béla', 'bela@example.com', FALSE);

INSERT INTO orders (customerId, product, quantity, orderDate, delivered) VALUES
(1, 'Notebook', 2, '2024-11-01', TRUE),
(2, 'Egér', 5, '2024-11-02', FALSE);
