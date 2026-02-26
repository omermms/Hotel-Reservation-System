# 🏨 Hotel Reservation System

This application, developed in C# as a user interface (Windows Form App), uses a PostgreSQL database to manage fundamental entities in the hospitality domain (Reservations, Rooms, Customers, Departments, etc.) and their structural relationships. It was developed as a collaborative group project.

The system allows for standard Search, Insert, Update, and Delete (CRUD) operations. Furthermore, unlike standard data management systems, it leverages advanced database features such as Stored Functions and Triggers to automate critical business logic.

## 🚀 Project Features & Business Rules

The application utilizes the following database rules and triggers to ensure data consistency and automation:

* **Automatic Price Calculator (`func_calc_price`):** When a reservation is created, the total amount is automatically calculated using the check-in and check-out dates and the room's daily base price.
* **Dynamic Room Status Update (`func_sync_room_status`):** When a reservation status is set to 'Active', the assigned room is updated to 'Occupied'. If the reservation is 'Completed' or 'Cancelled', the room status is reverted to 'Empty'.
* **Loyalty Program / Automatic VIP Upgrade (`func_upgrade_vip`):** Customers with 5 or more reservations in the system are automatically upgraded to VIP status (`vip_status = TRUE`).
* **Maximum Stay Limit (`func_check_max_days`):** The maximum length of stay for a single reservation is limited to 30 days.

## 🗄️ Database Architecture

The project is designed in accordance with the Relational Model on PostgreSQL and utilizes advanced features such as table inheritance:

* **Inheritance:** The `Customers` and `Employees` tables are designed to inherit from the base `Persons` table, which holds fundamental personal information (first name, last name, citizen ID, email, phone number, etc.).
* **Relational Integrity:**
  * A department must have at least one employee, and an employee can belong to only one department.
  * Rooms must be registered under one of the specific room types defined in the system.
  * A reservation must belong to only one customer, must be assigned to only one room, and can have at most one review.
  * If a customer requests extra services for a reservation, usage information (including quantity and usage date) is stored and tracked via a bridge table (`Service Usages`).

## 🛠️ Technologies Used

* **Frontend:** C# (Windows Forms Application)
* **Database:** PostgreSQL (Tables, Inheritance, Stored Functions, Triggers)

---

**Note:** For more detailed technical information regarding database schemas (ER Diagrams), SQL codes, interface screenshots, and comprehensive business rules, please refer to the detailed **project report** included in the project directory. This project is still under development.