Public Class frmDashboard

    Private CurrentUser As String = "Administrator"

    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub New(username As String)
        InitializeComponent()
        CurrentUser = username
    End Sub

    Private Sub frmDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblWelcome.Text = "Welcome, " & CurrentUser

        SetupBooksGrid()
        SetupMembersGrid()
        SetupBorrowGrid()

        HideAllPanels()
    End Sub

    Private Sub HideAllPanels()
        pnlBooks.Visible = False
        pnlMembersPage.Visible = False
    End Sub

    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        HideAllPanels()
    End Sub

    Private Sub btnBooks_Click(sender As Object, e As EventArgs) Handles btnBooks.Click
        HideAllPanels()
        pnlBooks.Visible = True
        pnlBooks.BringToFront()
    End Sub

    Private Sub btnMembers_Click(sender As Object, e As EventArgs) Handles btnMembers.Click
        HideAllPanels()
        pnlMembersPage.Visible = True
        pnlMembersPage.BringToFront()
    End Sub

    Private Sub btnBorrowBooks_Click(sender As Object, e As EventArgs) Handles btnBorrowBooks.Click
        HideAllPanels()
        pnlBorrowBooksPage.Visible = True
        pnlBorrowBooksPage.BringToFront()
    End Sub

    Private Sub btnReturnBooks_Click(sender As Object, e As EventArgs) Handles btnReturnBooks.Click
        MessageBox.Show("Return Books section will open here.")
    End Sub

    Private Sub btnReports_Click(sender As Object, e As EventArgs) Handles btnReports.Click
        MessageBox.Show("Reports section will open here.")
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        frmLogin.Show()
        Me.Hide()
    End Sub

    Private Sub SetupBooksGrid()
        dgvBooks.Columns.Clear()

        dgvBooks.ColumnHeadersVisible = True
        dgvBooks.EnableHeadersVisualStyles = False
        dgvBooks.ColumnHeadersHeight = 35
        dgvBooks.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvBooks.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(37, 99, 235)
        dgvBooks.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)

        dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvBooks.AllowUserToAddRows = False
        dgvBooks.ReadOnly = True

        dgvBooks.Columns.Add("colBookID", "ID")
        dgvBooks.Columns.Add("colBookTitle", "Title")
        dgvBooks.Columns.Add("colCopyright", "Copyright")
        dgvBooks.Columns.Add("colEdition", "Edition")
        dgvBooks.Columns.Add("colAuthor", "Author")
        dgvBooks.Columns.Add("colCourseCode", "Course Code")
        dgvBooks.Columns.Add("colInventoryBarcode", "Barcode")
        dgvBooks.Columns.Add("colCopies", "Copies")
        dgvBooks.Columns.Add("colBookStatus", "Status")
    End Sub

    Private Sub SetupMembersGrid()
        dgvMembers.Columns.Clear()

        dgvMembers.ColumnHeadersVisible = True
        dgvMembers.EnableHeadersVisualStyles = False
        dgvMembers.ColumnHeadersHeight = 35
        dgvMembers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvMembers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(37, 99, 235)
        dgvMembers.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)

        dgvMembers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvMembers.AllowUserToAddRows = False
        dgvMembers.ReadOnly = True

        dgvMembers.Columns.Add("colMemberStudentID", "Student ID")
        dgvMembers.Columns.Add("colMemberName", "Full Name")
        dgvMembers.Columns.Add("colMemberCourse", "Course")
        dgvMembers.Columns.Add("colMemberYear", "Year Level")
        dgvMembers.Columns.Add("colMemberContact", "Contact No")
    End Sub
    Private Sub SetupBorrowGrid()
        dgvBorrowBooks.Columns.Clear()

        dgvBorrowBooks.ColumnHeadersVisible = True
        dgvBorrowBooks.EnableHeadersVisualStyles = False
        dgvBorrowBooks.ColumnHeadersHeight = 35
        dgvBorrowBooks.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvBorrowBooks.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(37, 99, 235)
        dgvBorrowBooks.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)

        dgvBorrowBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvBorrowBooks.AllowUserToAddRows = False
        dgvBorrowBooks.ReadOnly = True

        dgvBorrowBooks.Columns.Add("colBorrowStudentID", "Student ID")
        dgvBorrowBooks.Columns.Add("colBorrowStudentName", "Student Name")
        dgvBorrowBooks.Columns.Add("colBorrowBookTitle", "Book Title")
        dgvBorrowBooks.Columns.Add("colBorrowBarcode", "Barcode")
        dgvBorrowBooks.Columns.Add("colBorrowDate", "Borrow Date")
        dgvBorrowBooks.Columns.Add("colBorrowDueDate", "Due Date")
        dgvBorrowBooks.Columns.Add("colBorrowStatus", "Status")

    End Sub

    Private Sub btnAddBook_Click(sender As Object, e As EventArgs) Handles btnAddBook.Click
        dgvBooks.Rows.Add(
            dgvBooks.Rows.Count + 1,
            txtBookTitle.Text,
            txtCopyright.Text,
            txtEdition.Text,
            txtAuthor.Text,
            txtCourseCode.Text,
            txtBookBarcode.Text,
            txtCopies.Text,
            "Available"
        )

        txtBookTitle.Clear()
        txtCopyright.Clear()
        txtEdition.Clear()
        txtAuthor.Clear()
        txtCourseCode.Clear()
        txtBookBarcode.Clear()
        txtCopies.Clear()
    End Sub

    Private Sub btnAddMember_Click(sender As Object, e As EventArgs)
        dgvMembers.Rows.Add(
            txtStudentID.Text,
            txtFullName.Text,
            txtCourse.Text,
            txtYearLevel.Text,
            txtContactNo.Text
        )

        txtStudentID.Clear()
        txtFullName.Clear()
        txtCourse.Clear()
        txtYearLevel.Clear()
        txtContactNo.Clear()
    End Sub

    Private Sub Guna2HtmlLabel15_Click(sender As Object, e As EventArgs) Handles lblDueDate.Click

    End Sub
End Class