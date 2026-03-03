CREATE TABLE customers 
(
    id SERIAL PRIMARY KEY,
    fullname VARCHAR(100) NOT NULL
);

CREATE TABLE orders 
(
    id SERIAL PRIMARY KEY,
    customer_id INT REFERENCES customers(id),
    amount NUMERIC(12,2) NOT NULL,
    created_at TIMESTAMP NOT NULL DEFAULT NOW()
);
insert into customers (fullname)
values ('Hajdarov Bobur'),
('Sarikhonov Sukhrob');
insert into orders (customer_id,amount)
values (1,5000),
(2,4000);