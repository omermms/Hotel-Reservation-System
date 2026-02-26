-- 1. Departments Tables
CREATE TABLE "Departments" (
    "department_id" SERIAL,
    "department_name" VARCHAR(50) NOT NULL,
    "description" TEXT,
    CONSTRAINT "departmentsPK" PRIMARY KEY("department_id"),
    CONSTRAINT "departmentsNameUQ" UNIQUE("department_name") -- Aynı isimde iki departman olamaz
);

-- 2. Room Types Tables
CREATE TABLE "RoomTypes" (
    "room_type_id" SERIAL,
    "type_name" VARCHAR(50) NOT NULL,
    "base_price" DECIMAL(10, 2) NOT NULL DEFAULT 0.00, -- Girilmezse 0 kabul et
    "capacity" INT NOT NULL DEFAULT 1, -- Girilmezse 1 kişi kabul et
    "description" TEXT,
    CONSTRAINT "roomTypesPK" PRIMARY KEY("room_type_id"),
    CONSTRAINT "roomTypesNameUQ" UNIQUE("type_name")
);


-- 3. Services Tables
CREATE TABLE "Services" (
    "service_id" SERIAL,
    "service_name" VARCHAR(50) NOT NULL,
    "unit_price" DECIMAL(10, 2) NOT NULL DEFAULT 0.00,
    CONSTRAINT "servicesPK" PRIMARY KEY("service_id"),
    CONSTRAINT "servicesNameUQ" UNIQUE("service_name")
);

-- 4. Persons Tables
CREATE TABLE "Persons" (
    "person_id" SERIAL,
    "first_name" VARCHAR(50) NOT NULL,
    "last_name" VARCHAR(50) NOT NULL,
    "citizen_id" CHAR(11) NOT NULL,
    "phone_number" VARCHAR(20),
    "email" VARCHAR(100),
    "address" TEXT,
    CONSTRAINT "personsPK" PRIMARY KEY("person_id"),
    CONSTRAINT "personsCitizenUQ" UNIQUE("citizen_id"), -- TC No benzersiz olmalı
    CONSTRAINT "personsEmailUQ" UNIQUE("email")         -- Email benzersiz olmalı
);
-- 5. Employees Tables
CREATE TABLE "Employees" (
    -- person_id, first_name vb. Persons tablosundan miras gelir
    "salary" DECIMAL(10, 2) NOT NULL , -- Asgari ücret default
    "hire_date" DATE DEFAULT CURRENT_DATE,             -- Girilmezse bugünün tarihi
    "department_id" INT NOT NULL,
    CONSTRAINT "employeesPK" PRIMARY KEY("person_id"),
    CONSTRAINT "employeesDepartmentFK" FOREIGN KEY("department_id") REFERENCES "Departments"("department_id")
) INHERITS ("Persons");
-- 6. Customers
CREATE TABLE "Customers" (
    -- person_id, first_name vb. Persons tablosundan miras gelir
    "passport_number" VARCHAR(20),
    "nationality" VARCHAR(50) ,
    "vip_status" BOOLEAN DEFAULT FALSE, -- Varsayılan olarak VIP değil
    CONSTRAINT "customersPK" PRIMARY KEY("person_id"),
    CONSTRAINT "customersPassportUQ" UNIQUE("passport_number")
) INHERITS ("Persons");

-- 7.Rooms Tables
CREATE TABLE "Rooms" (
    "room_id" SERIAL,
    "room_number" VARCHAR(10) NOT NULL,
    "floor_number" INT NOT NULL,
    "status" VARCHAR(20) DEFAULT 'Empty', -- Varsayılan durum: Boş
    "room_type_id" INT NOT NULL,
    CONSTRAINT "roomsPK" PRIMARY KEY("room_id"),
    CONSTRAINT "roomsNumberUQ" UNIQUE("room_number"), -- Oda numarası (101, 102) tekrar edemez
    CONSTRAINT "roomsTypeFK" FOREIGN KEY("room_type_id") REFERENCES "RoomTypes"("room_type_id")
);

-- 8. Reservations Tables
CREATE TABLE "Reservations" (
    "reservation_id" SERIAL,
    "check_in_date" DATE NOT NULL,
    "check_out_date" DATE NOT NULL,
    "total_amount" DECIMAL(10, 2) DEFAULT 0.00,
    "status" VARCHAR(20) DEFAULT 'Active', -- Active, Cancelled, Completed
    "created_at" TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    "customer_id" INT NOT NULL,
    "room_id" INT NOT NULL,
    CONSTRAINT "reservationsPK" PRIMARY KEY("reservation_id"),
    CONSTRAINT "reservationsCustomerFK" FOREIGN KEY("customer_id") REFERENCES "Customers"("person_id"),
    CONSTRAINT "reservationsRoomFK" FOREIGN KEY("room_id") REFERENCES "Rooms"("room_id")
);

-- 9. Payments Tables
CREATE TABLE "Payments" (
    "payment_id" SERIAL,
    "amount" DECIMAL(10, 2) NOT NULL,
    "payment_date" TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    "payment_method" VARCHAR(20) NOT NULL, -- Cash, Credit Card
    "reservation_id" INT NOT NULL,
    CONSTRAINT "paymentsPK" PRIMARY KEY("payment_id"),
    CONSTRAINT "paymentsReservationFK" FOREIGN KEY("reservation_id") REFERENCES "Reservations"("reservation_id")
);

-- 10. Reviews Tables
CREATE TABLE "Reviews" (
    "review_id" SERIAL,
    "rating" INT NOT NULL,
    "comment" TEXT,
    "review_date" DATE DEFAULT CURRENT_DATE,
    "reservation_id" INT NOT NULL,
    CONSTRAINT "reviewsPK" PRIMARY KEY("review_id"),
    CONSTRAINT "reviewsReservationUQ" UNIQUE("reservation_id"), -- Bir rezervasyona sadece 1 yorum yapılabilir
    CONSTRAINT "reviewsReservationFK" FOREIGN KEY("reservation_id") REFERENCES "Reservations"("reservation_id"),
    CONSTRAINT "reviewsRatingChk" CHECK ("rating" >= 1 AND "rating" <= 5) -- Puan 1 ile 5 arasında olmalı
);

-- 11. Service Usages Tables
CREATE TABLE "ServiceUsages" (
    "usage_id" SERIAL,
    "quantity" INT DEFAULT 1,
    "usage_date" TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    "reservation_id" INT NOT NULL,
    "service_id" INT NOT NULL,
    CONSTRAINT "serviceUsagesPK" PRIMARY KEY("usage_id"),
    CONSTRAINT "usagesReservationFK" FOREIGN KEY("reservation_id") REFERENCES "Reservations"("reservation_id"),
    CONSTRAINT "usagesServiceFK" FOREIGN KEY("service_id") REFERENCES "Services"("service_id")
);

-- 1. Departments 
INSERT INTO "Departments" ("department_name", "description") VALUES
('Front Desk', 'Guest reception and check-in operations'),
('Housekeeping', 'Room cleaning and maintenance'),
('Kitchen', 'Restaurant and room service meals'),
('Management', 'Hotel administration and finance'),
('IT Support', 'Technical infrastructure and support'),
('Security', 'Guest and hotel safety'),
('Human Resources', 'Employee recruitment and relations');

-- 2. RoomTypes 
INSERT INTO "RoomTypes" ("type_name", "base_price", "capacity", "description") VALUES
('Standard', 100.00, 2, 'Double bed, basic amenities'),
('Deluxe', 200.00, 2, 'Sea view, balcony, jacuzzi'),
('Suite', 400.00, 4, '2 bedrooms, living room, special service'),
('Presidential', 1500.00, 5, 'Top floor, panoramic view, private butler'),
('Family', 250.00, 4, '1 double bed, 2 single beds, large bathroom');

-- 3. Services 
INSERT INTO "Services" ("service_name", "unit_price") VALUES
('Room Service (Breakfast)', 25.00),
('Dry Cleaning', 15.00),
('SPA Massage', 80.00),
('Airport Transfer', 50.00),
('Minibar Refill', 30.00),
('City Tour Guide', 100.00),
('Extra Bed', 20.00);

-- 4. Employees (their IDs are between 1-10)
INSERT INTO "Employees" ("first_name", "last_name", "citizen_id", "phone_number", "email", "address", "salary", "department_id", "hire_date") VALUES
('James', 'Smith', '10000000001', '555-0101', 'james.smith@hotel.com', 'London, UK', 3500.00, 1, '2023-01-10'),
('Sarah', 'Johnson', '10000000002', '555-0102', 'sarah.j@hotel.com', 'Manchester, UK', 3200.00, 1, '2023-02-15'),
('Michael', 'Brown', '10000000003', '555-0103', 'm.brown@hotel.com', 'Liverpool, UK', 2800.00, 2, '2023-03-01'),
('Emily', 'Davis', '10000000004', '555-0104', 'emily.d@hotel.com', 'Leeds, UK', 2900.00, 2, '2023-04-20'),
('David', 'Wilson', '10000000005', '555-0105', 'david.w@hotel.com', 'Bristol, UK', 4500.00, 3, '2022-11-05'),
('Jessica', 'Martinez', '10000000006', '555-0106', 'jessica.m@hotel.com', 'London, UK', 5000.00, 4, '2020-01-01'),
('Daniel', 'Anderson', '10000000007', '555-0107', 'daniel.a@hotel.com', 'Oxford, UK', 4000.00, 5, '2021-06-15'),
('Laura', 'Thomas', '10000000008', '555-0108', 'laura.t@hotel.com', 'Cambridge, UK', 3100.00, 7, '2022-09-10'),
('Robert', 'Taylor', '10000000009', '555-0109', 'robert.t@hotel.com', 'London, UK', 3000.00, 6, '2023-08-01'),
('Linda', 'Moore', '10000000010', '555-0110', 'linda.m@hotel.com', 'York, UK', 2800.00, 2, '2024-01-05');

-- 5. Customers (their IDs are between 11-25)
INSERT INTO "Customers" ("first_name", "last_name", "citizen_id", "phone_number", "email", "address", "passport_number", "nationality", "vip_status") VALUES
('Alice', 'Wonder', '20000000001', '555-0201', 'alice.w@gmail.com', 'New York, USA', 'A1234567', 'USA', TRUE),
('Bob', 'Builder', '20000000002', '555-0202', 'bob.b@yahoo.com', 'Chicago, USA', 'B2345678', 'USA', FALSE),
('Charlie', 'Chaplin', '20000000003', '555-0203', 'charlie.c@hotmail.com', 'London, UK', 'C3456789', 'UK', TRUE),
('Diana', 'Prince', '20000000004', '555-0204', 'diana.p@gmail.com', 'Paris, France', 'D4567890', 'France', TRUE),
('Evan', 'Wright', '20000000005', '555-0205', 'evan.w@outlook.com', 'Berlin, Germany', 'E5678901', 'Germany', FALSE),
('Fiona', 'Shrek', '20000000006', '555-0206', 'fiona.s@gmail.com', 'Dublin, Ireland', 'F6789012', 'Ireland', FALSE),
('George', 'Martin', '20000000007', '555-0207', 'george.m@aol.com', 'Toronto, Canada', 'G7890123', 'Canada', FALSE),
('Hannah', 'Montana', '20000000008', '555-0208', 'hannah.m@disney.com', 'Los Angeles, USA', 'H8901234', 'USA', TRUE),
('Ian', 'Fleming', '20000000009', '555-0209', 'ian.f@mi6.uk', 'London, UK', 'I9012345', 'UK', FALSE),
('Julia', 'Roberts', '20000000010', '555-0210', 'julia.r@movie.com', 'Rome, Italy', 'J0123456', 'Italy', TRUE),
('Kevin', 'Spacey', '20000000011', '555-0211', 'kevin.s@net.com', 'Madrid, Spain', 'K1234509', 'Spain', FALSE),
('Liam', 'Neeson', '20000000012', '555-0212', 'liam.n@taken.com', 'Belfast, UK', 'L2345610', 'UK', FALSE),
('Maria', 'Sharapova', '20000000013', '555-0213', 'maria.s@tennis.com', 'Moscow, Russia', 'M3456711', 'Russia', TRUE),
('Noah', 'Centineo', '20000000014', '555-0214', 'noah.c@actor.com', 'Miami, USA', 'N4567812', 'USA', FALSE),
('Olivia', 'Wilde', '20000000015', '555-0215', 'olivia.w@director.com', 'Sydney, Australia', 'O5678913', 'Australia', FALSE);
('John', 'Wick', '30000000001', '555-0301', 'john.w@continental.com', 'New York, USA', 'Z1234567', 'USA', FALSE), 
('Lara', 'Croft', '30000000002', '555-0302', 'lara.c@tomb.com', 'London, UK', 'Z2345678', 'UK', FALSE),
('Bruce', 'Wayne', '30000000003', '555-0303', 'bruce.w@wayne.com', 'Gotham, USA', 'Z3456789', 'USA', TRUE),
('Clark', 'Kent', '30000000004', '555-0304', 'clark.k@daily.com', 'Metropolis, USA', 'Z4567890', 'USA', FALSE),
('Peter', 'Parker', '30000000005', '555-0305', 'peter.p@web.com', 'Queens, USA', 'Z5678901', 'USA', FALSE);

-- 6. Rooms 
INSERT INTO "Rooms" ("room_number", "floor_number", "status", "room_type_id") VALUES
('101', 1, 'Occupied', 1), ('102', 1, 'Empty', 1), ('103', 1, 'Occupied', 1), ('104', 1, 'Cleaning', 1), ('105', 1, 'Empty', 1), ('106', 1, 'Empty', 1),
('201', 2, 'Occupied', 2), ('202', 2, 'Empty', 2), ('203', 2, 'Occupied', 2), ('204', 2, 'Maintenance', 2), ('205', 2, 'Empty', 2), ('206', 2, 'Occupied', 2),
('301', 3, 'Occupied', 5), ('302', 3, 'Empty', 5), ('303', 3, 'Occupied', 3), ('304', 3, 'Empty', 3), ('305', 3, 'Cleaning', 3), ('306', 3, 'Empty', 3),
('401', 4, 'Occupied', 4), ('402', 4, 'Empty', 4), ('403', 4, 'Empty', 4), ('404', 4, 'Reserved', 4), ('405', 4, 'Empty', 4), ('406', 4, 'Empty', 4);

-- 7. Reservations 
INSERT INTO "Reservations" ("check_in_date", "check_out_date", "total_amount", "status", "customer_id", "room_id") VALUES
('2024-01-10', '2024-01-15', 500.00, 'Completed', 11, 1),
('2024-02-01', '2024-02-05', 800.00, 'Completed', 12, 7),
('2024-03-10', '2024-03-12', 400.00, 'Completed', 13, 13),
('2024-04-05', '2024-04-10', 2000.00, 'Completed', 14, 19),
('2024-05-20', '2024-05-25', 1000.00, 'Cancelled', 15, 2),
('2024-06-01', '2024-06-07', 600.00, 'Completed', 16, 3),
('2024-06-15', '2024-06-20', 1200.00, 'Active', 17, 8),
('2024-07-01', '2024-07-04', 4500.00, 'Active', 18, 20),
('2024-07-10', '2024-07-15', 750.00, 'Active', 19, 14),
('2024-08-01', '2024-08-05', 1000.00, 'Reserved', 20, 4),
('2024-08-10', '2024-08-12', 300.00, 'Reserved', 21, 5),
('2024-09-01', '2024-09-10', 2500.00, 'Completed', 22, 9),
('2024-09-15', '2024-09-20', 1500.00, 'Completed', 23, 15),
('2024-10-01', '2024-10-05', 800.00, 'Cancelled', 24, 10),
('2024-10-10', '2024-10-15', 600.00, 'Completed', 25, 6),
('2024-11-01', '2024-11-03', 400.00, 'Completed', 11, 2),
('2024-11-05', '2024-11-10', 2000.00, 'Active', 13, 21),
('2024-12-01', '2024-12-05', 1000.00, 'Reserved', 14, 16),
('2024-12-20', '2024-12-25', 3000.00, 'Reserved', 18, 22),
('2025-01-01', '2025-01-05', 500.00, 'Reserved', 12, 11);
('2025-12-12', '2025-12-18', 600.00, 'Active', 11, 3),
('2025-12-15', '2025-12-19', 400.00, 'Active', 12, 5),
('2026-02-14', '2026-02-18', 800.00, 'Reserved', 29, 7),
('2025-12-14', '2025-12-20', 1200.00, 'Active', 13, 10),
('2025-12-10', '2025-12-17', 1400.00, 'Active', 14, 12),
('2025-02-10', '2025-02-12', 200.00, 'Completed', 26, 1), 
('2025-12-13', '2025-12-25', 4800.00, 'Active', 15, 17),
('2025-12-16', '2025-12-21', 7500.00, 'Active', 16, 19),
('2025-12-11', '2025-12-18', 10500.00, 'Active', 17, 24),
('2025-04-15', '2025-04-18', 300.00, 'Completed', 26, 2),
('2025-12-30', '2026-01-05', 600.00, 'Reserved', 30, 2),
('2025-06-20', '2025-06-25', 500.00, 'Completed', 26, 3), 
('2026-03-01', '2026-03-10', 2250.00, 'Reserved', 11, 14),

-- 8. Payments 
INSERT INTO "Payments" ("amount", "payment_method", "reservation_id") VALUES
(500.00, 'Credit Card', 1), (800.00, 'Cash', 2), (400.00, 'Credit Card', 3), (2000.00, 'Credit Card', 4),
(600.00, 'Credit Card', 6), (600.00, 'Cash', 7), (4500.00, 'Credit Card', 8), (750.00, 'Credit Card', 9),
(200.00, 'Credit Card', 10), (100.00, 'Cash', 11), (2500.00, 'Credit Card', 12), (1500.00, 'Credit Card', 13),
(600.00, 'Cash', 15), (400.00, 'Credit Card', 16), (1000.00, 'Credit Card', 17),
(200.00, 'Credit Card', 18), (500.00, 'Credit Card', 19), (100.00, 'Cash', 20);

-- 9. Reviews 
INSERT INTO "Reviews" ("rating", "comment", "reservation_id") VALUES
(5, 'Amazing stay, everything was perfect!', 1), (4, 'Good value, breakfast cold.', 2),
(5, 'The suite was incredible.', 3), (3, 'Room was noisy.', 6),
(5, 'Friendly staff.', 12), (4, 'Nice location.', 13),
(2, 'Dirty bathroom.', 15), (5, 'Loved the SPA!', 16);

-- 10. Service Usages 
INSERT INTO "ServiceUsages" ("quantity", "reservation_id", "service_id") VALUES
(2, 1, 1), (1, 3, 4), (1, 4, 3), (5, 7, 5), (1, 8, 6), 
(2, 8, 3), (3, 9, 1), (1, 12, 2), (1, 13, 7), (10, 17, 5);


--Otomatik Fiyat Hesaplayıcı(TRİGGER1)



CREATE OR REPLACE FUNCTION func_calc_price() RETURNS TRIGGER AS $$
DECLARE
    daily_price DECIMAL;
BEGIN
    SELECT base_price INTO daily_price 
    FROM "RoomTypes" rt 
    JOIN "Rooms" r ON r.room_type_id = rt.room_type_id 
    WHERE r.room_id = NEW.room_id;
    

    NEW.total_amount := (NEW.check_out_date - NEW.check_in_date) * daily_price;
    
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_calculate_price
BEFORE INSERT ON "Reservations"
FOR EACH ROW EXECUTE FUNCTION func_calc_price();



--Oda Durumu Güncelleyici (TRİGGER2)


CREATE OR REPLACE FUNCTION func_sync_room_status() RETURNS TRIGGER AS $$
BEGIN

    IF NEW.status = 'Active' THEN
        UPDATE "Rooms" SET status = 'Occupied' WHERE room_id = NEW.room_id;
    

    ELSIF NEW.status = 'Completed' OR NEW.status = 'Cancelled' THEN
        UPDATE "Rooms" SET status = 'Empty' WHERE room_id = NEW.room_id;
    END IF;
    
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_sync_status
AFTER INSERT OR UPDATE ON "Reservations"
FOR EACH ROW EXECUTE FUNCTION func_sync_room_status();


--Otomatik VIP Yukseltıci(TRİGGER3)


CREATE OR REPLACE FUNCTION func_upgrade_vip() RETURNS TRIGGER AS $$
DECLARE
    visit_count INT;
BEGIN

    SELECT COUNT(*) INTO visit_count FROM "Reservations" WHERE customer_id = NEW.customer_id;
    

    IF visit_count >= 5 THEN
        UPDATE "Customers" SET vip_status = TRUE WHERE customer_id = NEW.customer_id;
    END IF;
    
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_auto_vip_upgrade
AFTER INSERT ON "Reservations"
FOR EACH ROW EXECUTE FUNCTION func_upgrade_vip();



--Maksımum Konaklama Sure Sınırı(TRİGGER4)



CREATE OR REPLACE FUNCTION func_check_max_days()
RETURNS TRIGGER AS $$
DECLARE
    gun_farki INT;
BEGIN
    gun_farki := NEW.check_out_date - NEW.check_in_date;

    IF gun_farki > 30 THEN
        RETURN NULL; 
    END IF;


    RETURN NEW;
END;
$$ LANGUAGE plpgsql;


CREATE TRIGGER trg_limit_stay
BEFORE INSERT ON "Reservations"
FOR EACH ROW
EXECUTE FUNCTION func_check_max_days();










--Tarihe Göre Boş Oda Getir(FUNCTİON1)


CREATE OR REPLACE FUNCTION get_available_rooms(start_date DATE, end_date DATE)
RETURNS TABLE (room_number VARCHAR, type_name VARCHAR, price DECIMAL) AS $$
BEGIN
    RETURN QUERY 
    SELECT r.room_number, rt.type_name, rt.base_price
    FROM "Rooms" r
    JOIN "RoomTypes" rt ON r.room_type_id = rt.room_type_id
    WHERE r.room_id NOT IN (
        -- Çakışan rezervasyonu olan odaları hariç tut
        SELECT res.room_id FROM "Reservations" res
        WHERE res.status = 'Active' 
        AND (start_date < res.check_out_date AND end_date > res.check_in_date)
    );
END;
$$ LANGUAGE plpgsql;

--Toplam Ciro Hesaplama(FUNCTION2)


CREATE OR REPLACE FUNCTION get_total_revenue()
RETURNS DECIMAL AS $$
DECLARE
    total DECIMAL;
BEGIN
    SELECT SUM(total_amount) INTO total FROM "Reservations" WHERE status != 'Cancelled';
    

    IF total IS NULL THEN total := 0; END IF;
    
    RETURN total;
END;
$$ LANGUAGE plpgsql;


--Otelin Doluluk Oranı (FUNCTION3)


CREATE OR REPLACE FUNCTION get_occupancy_rate()
RETURNS INT AS $$
DECLARE
    total_rooms INT;
    occupied_rooms INT;
    rate INT;
BEGIN
    SELECT COUNT(*) INTO total_rooms FROM "Rooms";
    SELECT COUNT(*) INTO occupied_rooms FROM "Rooms" WHERE status = 'Occupied';
    
    IF total_rooms = 0 THEN RETURN 0; END IF;

    rate := (occupied_rooms * 100) / total_rooms;
    RETURN rate;
END;
$$ LANGUAGE plpgsql;

--Bu Odada Kim Kalıyor(FUNTION4)


CREATE OR REPLACE FUNCTION func_who_is_in_room(kapi_no VARCHAR)
RETURNS VARCHAR AS $$
DECLARE
    isim_soyisim VARCHAR;
BEGIN

    SELECT c.first_name || ' ' || c.last_name INTO isim_soyisim
    FROM "Reservations" res
    JOIN "Rooms" r ON res.room_id = r.room_id
    JOIN "Customers" c ON res.customer_id = c.person_id
    WHERE r.room_number = kapi_no AND res.status = 'Active';


    IF isim_soyisim IS NULL THEN
        RETURN 'Oda Boş';
    END IF;

    RETURN isim_soyisim;
END;
$$ LANGUAGE plpgsql;