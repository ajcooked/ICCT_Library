CREATE DATABASE IF NOT EXISTS db_library;
USE db_library;

-- Disable foreign key checks to allow dropping tables in any order
SET FOREIGN_KEY_CHECKS = 0;

-- Drop existing tables to ensure a clean schema installation
DROP TABLE IF EXISTS tbl_transactions;
DROP TABLE IF EXISTS tbl_book_copies;
DROP TABLE IF EXISTS tbl_books;
DROP TABLE IF EXISTS tbl_students;
DROP TABLE IF EXISTS tbl_categories;
DROP TABLE IF EXISTS tbl_users;

SET FOREIGN_KEY_CHECKS = 1;

-- 1. tbl_users: Tracks Librarians / Administrators
CREATE TABLE tbl_users (
    user_id INT AUTO_INCREMENT PRIMARY KEY,
    username VARCHAR(50) NOT NULL UNIQUE,
    password VARCHAR(255) NOT NULL,
    fullname VARCHAR(100) NOT NULL,
    role VARCHAR(20) NOT NULL DEFAULT 'Librarian',
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- 2. tbl_categories: Normalizes categories/genres
CREATE TABLE tbl_categories (
    category_id INT AUTO_INCREMENT PRIMARY KEY,
    category_name VARCHAR(100) NOT NULL UNIQUE
) ENGINE=InnoDB;

-- 3. tbl_books: General book information
CREATE TABLE tbl_books (
    book_id INT AUTO_INCREMENT PRIMARY KEY,
    isbn VARCHAR(13) NOT NULL UNIQUE,
    title VARCHAR(255) NOT NULL,
    author VARCHAR(255) NOT NULL,
    category_id INT NULL,
    publisher VARCHAR(255) NULL,
    publish_year INT NULL,
    FOREIGN KEY (category_id) 
        REFERENCES tbl_categories(category_id) 
        ON DELETE SET NULL 
        ON UPDATE CASCADE
) ENGINE=InnoDB;

-- 4. tbl_book_copies: Tracks physical copies
CREATE TABLE tbl_book_copies (
    copy_id INT AUTO_INCREMENT PRIMARY KEY,
    book_id INT NOT NULL,
    barcode VARCHAR(50) NOT NULL UNIQUE,
    status ENUM('Available', 'Borrowed', 'Reserved', 'Damaged', 'Lost') NOT NULL DEFAULT 'Available',
    location_shelf VARCHAR(50) NULL,
    FOREIGN KEY (book_id) 
        REFERENCES tbl_books(book_id) 
        ON DELETE CASCADE 
        ON UPDATE CASCADE
) ENGINE=InnoDB;

-- 5. tbl_students: Library members
CREATE TABLE tbl_students (
    student_id INT AUTO_INCREMENT PRIMARY KEY,
    student_number VARCHAR(50) NOT NULL UNIQUE,
    first_name VARCHAR(100) NOT NULL,
    last_name VARCHAR(100) NOT NULL,
    email VARCHAR(150) NOT NULL UNIQUE,
    contact_number VARCHAR(15) NULL,
    course VARCHAR(100) NULL,
    status ENUM('Active', 'Suspended', 'Inactive') NOT NULL DEFAULT 'Active',
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- 6. tbl_transactions: Borrows and returns
CREATE TABLE tbl_transactions (
    transaction_id INT AUTO_INCREMENT PRIMARY KEY,
    student_id INT NOT NULL,
    copy_id INT NOT NULL,
    borrow_date DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    due_date DATETIME NOT NULL,
    return_date DATETIME NULL,
    issued_by_user_id INT NOT NULL,
    received_by_user_id INT NULL,
    status ENUM('Borrowed', 'Returned', 'Overdue', 'Lost') NOT NULL DEFAULT 'Borrowed',
    fine_amount DECIMAL(10, 2) NOT NULL DEFAULT 0.00,
    notes TEXT NULL,
    FOREIGN KEY (student_id) 
        REFERENCES tbl_students(student_id) 
        ON DELETE RESTRICT 
        ON UPDATE CASCADE,
    FOREIGN KEY (copy_id) 
        REFERENCES tbl_book_copies(copy_id) 
        ON DELETE RESTRICT 
        ON UPDATE CASCADE,
    FOREIGN KEY (issued_by_user_id) 
        REFERENCES tbl_users(user_id) 
        ON DELETE RESTRICT 
        ON UPDATE CASCADE,
    FOREIGN KEY (received_by_user_id) 
        REFERENCES tbl_users(user_id) 
        ON DELETE RESTRICT 
        ON UPDATE CASCADE
) ENGINE=InnoDB;

-- Triggers for automation
DELIMITER //

CREATE TRIGGER trg_before_borrow_insert
BEFORE INSERT ON tbl_transactions
FOR EACH ROW
BEGIN
    DECLARE copy_status VARCHAR(20);
    SELECT status INTO copy_status FROM tbl_book_copies WHERE copy_id = NEW.copy_id;
    IF copy_status != 'Available' THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Transaction Rejected: The chosen physical copy is currently unavailable.';
    END IF;
END //

CREATE TRIGGER trg_after_borrow_insert
AFTER INSERT ON tbl_transactions
FOR EACH ROW
BEGIN
    UPDATE tbl_book_copies SET status = 'Borrowed' WHERE copy_id = NEW.copy_id;
END //

CREATE TRIGGER trg_after_return_update
AFTER UPDATE ON tbl_transactions
FOR EACH ROW
BEGIN
    IF NEW.return_date IS NOT NULL AND OLD.return_date IS NULL THEN
        UPDATE tbl_book_copies SET status = 'Available' WHERE copy_id = NEW.copy_id;
    END IF;
END //

DELIMITER ;

-- Inventory Summary View
CREATE VIEW vw_book_inventory_summary AS
SELECT 
    b.book_id,
    b.isbn,
    b.title,
    b.author,
    c.category_name,
    COUNT(bc.copy_id) AS total_inventory,
    SUM(CASE WHEN bc.status = 'Available' THEN 1 ELSE 0 END) AS physical_copies_available
FROM tbl_books b
LEFT JOIN tbl_categories c ON b.category_id = c.category_id
LEFT JOIN tbl_book_copies bc ON b.book_id = bc.book_id
GROUP BY b.book_id, b.isbn, b.title, b.author, c.category_name;

-- Default Admin User for testing
INSERT INTO tbl_users (username, password, fullname, role) VALUES ('admin', 'admin123', 'System Administrator', 'Admin');
