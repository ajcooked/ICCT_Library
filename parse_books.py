import csv
import os

# File paths
input_file = 'Book Records Masterlist - Clean Book Records Masterlist.csv'
output_file = 'import_books.sql'

try:
    # Check if input file exists in the current directory
    if not os.path.exists(input_file):
        # Try to look for it in the root if not found
        input_file = os.path.join(os.getcwd(), input_file)

    with open(input_file, mode='r', encoding='utf-8') as f:
        reader = csv.reader(f)
        header = next(reader)
        
        books = []
        categories = set()
        
        for row in reader:
            if not row or len(row) < 6:
                continue
            
            # Mapping based on provided CSV content:
            # 0: No, 1: Title, 2: Copyright (Year), 3: Edition, 4: Author, 5: Course Code
            title = row[1]
            year = row[2]
            author = row[4]
            course_code = row[5] if row[5] else 'General'
            
            books.append({
                'title': title,
                'year': year,
                'author': author,
                'category': course_code
            })
            categories.add(course_code)

    with open(output_file, 'w', encoding='utf-8') as sql_file:
        sql_file.write("USE db_library;\n\n")
        
        # Insert Categories first to satisfy Foreign Key constraints
        sql_file.write("-- Inserting Categories\n")
        cat_list = sorted(list(categories))
        cat_vals = ", ".join(["('{}')".format(c.replace("'", "''")) for c in cat_list])
        if cat_vals:
            sql_file.write("INSERT IGNORE INTO tbl_categories (category_name) VALUES {};\n\n".format(cat_vals))
        else:
            sql_file.write("-- No categories found\n\n")
        
        # Insert Books
        sql_file.write("-- Inserting Books\n")
        for i, book in enumerate(books, 1):
            isbn = "ISBN-{:04d}".format(i)
            title = book['title'].replace("'", "''")
            author = book['author'].replace("'", "''")
            year = book['year']
            # Clean year: extract first 4 digits if possible
            year_digits = ''.join(filter(str.isdigit, year))[:4]
            year_val = year_digits if year_digits else "NULL"
            category = book['category'].replace("'", "''")
            
            # Note: publish_year is INT in schema
            sql_file.write("INSERT INTO tbl_books (isbn, title, author, category_id, publish_year) VALUES ('{}', '{}', '{}', (SELECT category_id FROM tbl_categories WHERE category_name = '{}'), {});\n".format(
                isbn, title, author, category, year_val
            ))

    print("Successfully generated {}".format(output_file))

except Exception as e:
    print("Error: {}".format(e))
