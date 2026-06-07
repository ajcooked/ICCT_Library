Imports MySql.Data.MySqlClient

Public Class frmDashboard
    Private CurrentUser As String = "Librarian" ' Default placeholder

    Public Sub New()
        ' This call is required by the designer.
        InitializeComponent()
    End Sub

    Public Sub New(username As String)
        InitializeComponent()
        CurrentUser = username
    End Sub

    Private Sub frmDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblWelcome.Text = "Welcome, " & CurrentUser
        ShowPanel(pnlOverview)
        LoadOverviewStats()
    End Sub

    ' Helper method to switch panels
    Private Sub ShowPanel(targetPanel As Panel)
        pnlOverview.Visible = False
        pnlBooks.Visible = False
        pnlStudents.Visible = False
        pnlTransactions.Visible = False

        targetPanel.Visible = True
        targetPanel.Dock = DockStyle.Fill
        targetPanel.BringToFront()
    End Sub

    ' --- SIDEBAR NAVIGATION EVENT HANDLERS ---
    Private Sub btnMenuOverview_Click(sender As Object, e As EventArgs) Handles btnMenuOverview.Click
        ShowPanel(pnlOverview)
        LoadOverviewStats()
    End Sub

    Private Sub btnMenuBooks_Click(sender As Object, e As EventArgs) Handles btnMenuBooks.Click
        ShowPanel(pnlBooks)
        LoadBooksList()
        LoadCategoriesComboBox()
    End Sub

    Private Sub btnMenuStudents_Click(sender As Object, e As EventArgs) Handles btnMenuStudents.Click
        ShowPanel(pnlStudents)
        LoadStudentsList()
    End Sub

    Private Sub btnMenuTransactions_Click(sender As Object, e As EventArgs) Handles btnMenuTransactions.Click
        ShowPanel(pnlTransactions)
        LoadTransactionsList()
        LoadAvailableCopiesComboBox()
        LoadActiveStudentsComboBox()
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Dim response As DialogResult = MessageBox.Show("Are you sure you want to log out?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If response = DialogResult.Yes Then
            Dim loginForm As New frmLogin()
            loginForm.Show()
            Me.Close()
        End If
    End Sub

    ' --- OVERVIEW/DASHBOARD STATS ---
    Private Sub LoadOverviewStats()
        Dim conn As MySqlConnection = DatabaseConnection.GetConnection()
        If conn IsNot Nothing Then
            Try
                ' Get Total Books Count
                Dim cmdBooks As New MySqlCommand("SELECT COUNT(*) FROM tbl_books", conn)
                lblTotalBooksCount.Text = cmdBooks.ExecuteScalar().ToString()

                ' Get Total Students Count
                Dim cmdStudents As New MySqlCommand("SELECT COUNT(*) FROM tbl_students", conn)
                lblTotalStudentsCount.Text = cmdStudents.ExecuteScalar().ToString()

                ' Get Active Borrows
                Dim cmdActiveBorrows As New MySqlCommand("SELECT COUNT(*) FROM tbl_transactions WHERE status = 'Borrowed'", conn)
                lblActiveBorrowsCount.Text = cmdActiveBorrows.ExecuteScalar().ToString()

            Catch ex As Exception
                MessageBox.Show("Error loading statistics: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                conn.Close()
            End Try
        End If
    End Sub

    ' --- BOOKS MANAGEMENT ---
    Private Sub LoadBooksList()
        Dim conn As MySqlConnection = DatabaseConnection.GetConnection()
        If conn IsNot Nothing Then
            Try
                Dim query As String = "SELECT b.book_id, b.isbn, b.title, b.author, c.category_name, b.publisher, b.publish_year FROM tbl_books b LEFT JOIN tbl_categories c ON b.category_id = c.category_id"
                Dim adapter As New MySqlDataAdapter(query, conn)
                Dim dt As New DataTable()
                adapter.Fill(dt)
                dgvBooks.DataSource = dt
            Catch ex As Exception
                MessageBox.Show("Error loading books: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                conn.Close()
            End Try
        End If
    End Sub

    Private Sub LoadCategoriesComboBox()
        Dim conn As MySqlConnection = DatabaseConnection.GetConnection()
        If conn IsNot Nothing Then
            Try
                Dim query As String = "SELECT * FROM tbl_categories"
                Dim adapter As New MySqlDataAdapter(query, conn)
                Dim dt As New DataTable()
                adapter.Fill(dt)

                cmbBookCategory.DisplayMember = "category_name"
                cmbBookCategory.ValueMember = "category_id"
                cmbBookCategory.DataSource = dt
            Catch ex As Exception
                ' Silent or default loading
            Finally
                conn.Close()
            End Try
        End If
    End Sub

    Private Sub btnAddBook_Click(sender As Object, e As EventArgs) Handles btnAddBook.Click
        Dim isbn As String = txtBookISBN.Text.Trim()
        Dim title As String = txtBookTitle.Text.Trim()
        Dim author As String = txtBookAuthor.Text.Trim()
        Dim categoryId As Object = cmbBookCategory.SelectedValue
        Dim publisher As String = txtBookPublisher.Text.Trim()
        Dim publishYear As String = txtBookYear.Text.Trim()

        If isbn = "" Or title = "" Or author = "" Then
            MessageBox.Show("Please fill out all required fields (ISBN, Title, Author)!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim conn As MySqlConnection = DatabaseConnection.GetConnection()
        If conn IsNot Nothing Then
            Try
                Dim query As String = "INSERT INTO tbl_books (isbn, title, author, category_id, publisher, publish_year) VALUES (@isbn, @title, @author, @catId, @publisher, @year)"
                Dim cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@isbn", isbn)
                cmd.Parameters.AddWithValue("@title", title)
                cmd.Parameters.AddWithValue("@author", author)
                cmd.Parameters.AddWithValue("@catId", If(categoryId Is Nothing, DBNull.Value, categoryId))
                cmd.Parameters.AddWithValue("@publisher", If(publisher = "", DBNull.Value, publisher))
                cmd.Parameters.AddWithValue("@year", If(publishYear = "", DBNull.Value, Convert.ToInt32(publishYear)))

                cmd.ExecuteNonQuery()
                MessageBox.Show("Book added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                
                ' Auto-create a physical copy for inventory convenience
                Dim lastId As Long = cmd.LastInsertedId
                Dim copyQuery As String = "INSERT INTO tbl_book_copies (book_id, barcode, status) VALUES (@bookId, @barcode, 'Available')"
                Dim copyCmd As New MySqlCommand(copyQuery, conn)
                copyCmd.Parameters.AddWithValue("@bookId", lastId)
                copyCmd.Parameters.AddWithValue("@barcode", "BC-" & isbn & "-01")
                copyCmd.ExecuteNonQuery()

                ClearBookFields()
                LoadBooksList()
            Catch ex As Exception
                MessageBox.Show("Error adding book: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                conn.Close()
            End Try
        End If
    End Sub

    Private Sub ClearBookFields()
        txtBookISBN.Clear()
        txtBookTitle.Clear()
        txtBookAuthor.Clear()
        txtBookPublisher.Clear()
        txtBookYear.Clear()
    End Sub

    ' --- STUDENTS MANAGEMENT ---
    Private Sub LoadStudentsList()
        Dim conn As MySqlConnection = DatabaseConnection.GetConnection()
        If conn IsNot Nothing Then
            Try
                Dim query As String = "SELECT student_id, student_number, first_name, last_name, email, contact_number, course, status FROM tbl_students"
                Dim adapter As New MySqlDataAdapter(query, conn)
                Dim dt As New DataTable()
                adapter.Fill(dt)
                dgvStudents.DataSource = dt
            Catch ex As Exception
                MessageBox.Show("Error loading students: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                conn.Close()
            End Try
        End If
    End Sub

    Private Sub btnAddStudent_Click(sender As Object, e As EventArgs) Handles btnAddStudent.Click
        Dim studentNo As String = txtStudentNo.Text.Trim()
        Dim firstName As String = txtStudentFirstName.Text.Trim()
        Dim lastName As String = txtStudentLastName.Text.Trim()
        Dim email As String = txtStudentEmail.Text.Trim()
        Dim contact As String = txtStudentContact.Text.Trim()
        Dim course As String = txtStudentCourse.Text.Trim()

        If studentNo = "" Or firstName = "" Or lastName = "" Or email = "" Then
            MessageBox.Show("Please fill out all required student fields!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim conn As MySqlConnection = DatabaseConnection.GetConnection()
        If conn IsNot Nothing Then
            Try
                Dim query As String = "INSERT INTO tbl_students (student_number, first_name, last_name, email, contact_number, course, status) VALUES (@sno, @fname, @lname, @email, @contact, @course, 'Active')"
                Dim cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@sno", studentNo)
                cmd.Parameters.AddWithValue("@fname", firstName)
                cmd.Parameters.AddWithValue("@lname", lastName)
                cmd.Parameters.AddWithValue("@email", email)
                cmd.Parameters.AddWithValue("@contact", If(contact = "", DBNull.Value, contact))
                cmd.Parameters.AddWithValue("@course", If(course = "", DBNull.Value, course))

                cmd.ExecuteNonQuery()
                MessageBox.Show("Student registered successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ClearStudentFields()
                LoadStudentsList()
            Catch ex As Exception
                MessageBox.Show("Error adding student: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                conn.Close()
            End Try
        End If
    End Sub

    Private Sub ClearStudentFields()
        txtStudentNo.Clear()
        txtStudentFirstName.Clear()
        txtStudentLastName.Clear()
        txtStudentEmail.Clear()
        txtStudentContact.Clear()
        txtStudentCourse.Clear()
    End Sub

    ' --- TRANSACTIONS (BORROW / RETURN) ---
    Private Sub LoadTransactionsList()
        Dim conn As MySqlConnection = DatabaseConnection.GetConnection()
        If conn IsNot Nothing Then
            Try
                Dim query As String = "SELECT t.transaction_id, CONCAT(s.first_name, ' ', s.last_name) AS student_name, b.title AS book_title, bc.barcode, t.borrow_date, t.due_date, t.return_date, t.status, t.fine_amount FROM tbl_transactions t JOIN tbl_students s ON t.student_id = s.student_id JOIN tbl_book_copies bc ON t.copy_id = bc.copy_id JOIN tbl_books b ON bc.book_id = b.book_id"
                Dim adapter As New MySqlDataAdapter(query, conn)
                Dim dt As New DataTable()
                adapter.Fill(dt)
                dgvTransactions.DataSource = dt
            Catch ex As Exception
                MessageBox.Show("Error loading transactions: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                conn.Close()
            End Try
        End If
    End Sub

    Private Sub LoadAvailableCopiesComboBox()
        Dim conn As MySqlConnection = DatabaseConnection.GetConnection()
        If conn IsNot Nothing Then
            Try
                Dim query As String = "SELECT bc.copy_id, CONCAT(b.title, ' (Barcode: ', bc.barcode, ')') AS display_name FROM tbl_book_copies bc JOIN tbl_books b ON bc.book_id = b.book_id WHERE bc.status = 'Available'"
                Dim adapter As New MySqlDataAdapter(query, conn)
                Dim dt As New DataTable()
                adapter.Fill(dt)

                cmbSelectBookCopy.DisplayMember = "display_name"
                cmbSelectBookCopy.ValueMember = "copy_id"
                cmbSelectBookCopy.DataSource = dt
            Catch ex As Exception
                ' Silent catch or fallback
            Finally
                conn.Close()
            End Try
        End If
    End Sub

    Private Sub LoadActiveStudentsComboBox()
        Dim conn As MySqlConnection = DatabaseConnection.GetConnection()
        If conn IsNot Nothing Then
            Try
                Dim query As String = "SELECT student_id, CONCAT(first_name, ' ', last_name, ' (', student_number, ')') AS display_name FROM tbl_students WHERE status = 'Active'"
                Dim adapter As New MySqlDataAdapter(query, conn)
                Dim dt As New DataTable()
                adapter.Fill(dt)

                cmbSelectStudent.DisplayMember = "display_name"
                cmbSelectStudent.ValueMember = "student_id"
                cmbSelectStudent.DataSource = dt
            Catch ex As Exception
                ' Silent catch or fallback
            Finally
                conn.Close()
            End Try
        End If
    End Sub

    Private Sub btnIssueBook_Click(sender As Object, e As EventArgs) Handles btnIssueBook.Click
        If cmbSelectStudent.SelectedValue Is Nothing Or cmbSelectBookCopy.SelectedValue Is Nothing Then
            MessageBox.Show("Please select a student and an available book copy!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim studentId As Integer = Convert.ToInt32(cmbSelectStudent.SelectedValue)
        Dim copyId As Integer = Convert.ToInt32(cmbSelectBookCopy.SelectedValue)
        Dim borrowDate As DateTime = DateTime.Now
        Dim dueDate As DateTime = dtpDueDate.Value

        If dueDate <= borrowDate Then
            MessageBox.Show("Due date must be in the future!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim conn As MySqlConnection = DatabaseConnection.GetConnection()
        If conn IsNot Nothing Then
            Try
                ' Check who is logged in - we look up the user ID in tbl_users or use first user as fallback
                Dim userId As Integer = 1 ' System default admin
                Dim userQuery As String = "SELECT user_id FROM tbl_users WHERE username = @user LIMIT 1"
                Dim userCmd As New MySqlCommand(userQuery, conn)
                userCmd.Parameters.AddWithValue("@user", CurrentUser)
                Dim res As Object = userCmd.ExecuteScalar()
                If res IsNot Nothing AndAlso Not IsDBNull(res) Then
                    userId = Convert.ToInt32(res)
                End If

                Dim query As String = "INSERT INTO tbl_transactions (student_id, copy_id, borrow_date, due_date, issued_by_user_id, status) VALUES (@studentId, @copyId, @bDate, @dDate, @userId, 'Borrowed')"
                Dim cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@studentId", studentId)
                cmd.Parameters.AddWithValue("@copyId", copyId)
                cmd.Parameters.AddWithValue("@bDate", borrowDate)
                cmd.Parameters.AddWithValue("@dDate", dueDate)
                cmd.Parameters.AddWithValue("@userId", userId)

                cmd.ExecuteNonQuery()
                MessageBox.Show("Book issued successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                LoadTransactionsList()
                LoadAvailableCopiesComboBox()
                LoadOverviewStats()
            Catch ex As Exception
                MessageBox.Show("Error issuing book: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                conn.Close()
            End Try
        End If
    End Sub

    Private Sub btnReturnBook_Click(sender As Object, e As EventArgs) Handles btnReturnBook.Click
        If dgvTransactions.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a borrowed transaction from the list below to return!", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim selectedRow As DataGridViewRow = dgvTransactions.SelectedRows(0)
        Dim transactionId As Integer = Convert.ToInt32(selectedRow.Cells("transaction_id").Value)
        Dim status As String = selectedRow.Cells("status").Value.ToString()

        If status <> "Borrowed" Then
            MessageBox.Show("This book copy is already returned or resolved!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim conn As MySqlConnection = DatabaseConnection.GetConnection()
        If conn IsNot Nothing Then
            Try
                Dim returnDate As DateTime = DateTime.Now
                Dim dueDate As DateTime = Convert.ToDateTime(selectedRow.Cells("due_date").Value)
                Dim fine As Decimal = 0.00

                ' Calculate simple overdue fine: 10 Pesos per day overdue
                If returnDate > dueDate Then
                    Dim overdueDays As Integer = (returnDate - dueDate).Days
                    If overdueDays > 0 Then
                        fine = overdueDays * 10.00
                    End If
                End If

                ' Check who is logged in
                Dim userId As Integer = 1
                Dim userQuery As String = "SELECT user_id FROM tbl_users WHERE username = @user LIMIT 1"
                Dim userCmd As New MySqlCommand(userQuery, conn)
                userCmd.Parameters.AddWithValue("@user", CurrentUser)
                Dim res As Object = userCmd.ExecuteScalar()
                If res IsNot Nothing AndAlso Not IsDBNull(res) Then
                    userId = Convert.ToInt32(res)
                End If

                Dim query As String = "UPDATE tbl_transactions SET return_date = @rDate, status = 'Returned', received_by_user_id = @userId, fine_amount = @fine WHERE transaction_id = @txId"
                Dim cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@rDate", returnDate)
                cmd.Parameters.AddWithValue("@userId", userId)
                cmd.Parameters.AddWithValue("@fine", fine)
                cmd.Parameters.AddWithValue("@txId", transactionId)

                cmd.ExecuteNonQuery()

                If fine > 0 Then
                    MessageBox.Show("Book returned successfully! An overdue fine of ₱" & fine.ToString("F2") & " has been charged.", "Returned with Fine", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    MessageBox.Show("Book returned successfully on time!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If

                LoadTransactionsList()
                LoadAvailableCopiesComboBox()
                LoadOverviewStats()
            Catch ex As Exception
                MessageBox.Show("Error returning book: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                conn.Close()
            End Try
        End If
    End Sub
End Class
