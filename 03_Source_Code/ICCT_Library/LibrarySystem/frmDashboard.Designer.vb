<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmDashboard
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle37 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle38 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle39 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle40 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle41 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle42 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle43 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle44 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle45 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle46 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle47 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle48 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.pnlSidebar = New Guna.UI2.WinForms.Guna2Panel()
        Me.btnLogout = New Guna.UI2.WinForms.Guna2Button()
        Me.btnReports = New Guna.UI2.WinForms.Guna2Button()
        Me.btnReturnBooks = New Guna.UI2.WinForms.Guna2Button()
        Me.btnBorrowBooks = New Guna.UI2.WinForms.Guna2Button()
        Me.btnMembers = New Guna.UI2.WinForms.Guna2Button()
        Me.btnBooks = New Guna.UI2.WinForms.Guna2Button()
        Me.btnDashboard = New Guna.UI2.WinForms.Guna2Button()
        Me.lblTitle = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.pnlHeader = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblWelcome = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel1 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.pnlBooksCard = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblTotalBooksCount = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.lblBooksTitle = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.pnlMembers = New Guna.UI2.WinForms.Guna2Panel()
        Me.Guna2HtmlLabel2 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.lblTotalMembersCount = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.pnlBorrowedBooks = New Guna.UI2.WinForms.Guna2Panel()
        Me.Guna2HtmlLabel3 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.lblBorrowedBooksCount = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel4 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2Separator1 = New Guna.UI2.WinForms.Guna2Separator()
        Me.pnlRecentActivity = New Guna.UI2.WinForms.Guna2Panel()
        Me.dgvRecentActivity = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.colDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colStudentName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colActivityBookTitle = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colTransactionBarcode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colAction = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.pnlBooks = New Guna.UI2.WinForms.Guna2Panel()
        Me.dgvBooks = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.colBookID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colTitle = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colCopyright = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colEdition = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colAuthor = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colCourseCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colBookBarcode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colCopies = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colBookStatus = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Guna2Panel3 = New Guna.UI2.WinForms.Guna2Panel()
        Me.btnDeleteBook = New Guna.UI2.WinForms.Guna2Button()
        Me.btnUpdateBook = New Guna.UI2.WinForms.Guna2Button()
        Me.txtCopies = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtBookBarcode = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtCourseCode = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Guna2HtmlLabel7 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel6 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2Separator2 = New Guna.UI2.WinForms.Guna2Separator()
        Me.btnAddBook = New Guna.UI2.WinForms.Guna2Button()
        Me.txtAuthor = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtEdition = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtCopyright = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtBookTitle = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Guna2HtmlLabel5 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2Separator3 = New Guna.UI2.WinForms.Guna2Separator()
        Me.pnlMembersPage = New Guna.UI2.WinForms.Guna2Panel()
        Me.dgvMembers = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.colMemberStudentID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colMemberName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colMemberCourse = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colMemberYear = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colMemberContact = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Guna2Panel2 = New Guna.UI2.WinForms.Guna2Panel()
        Me.btnDeleteMember = New Guna.UI2.WinForms.Guna2Button()
        Me.btnUpdateMember = New Guna.UI2.WinForms.Guna2Button()
        Me.txtContactNo = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Guna2HtmlLabel8 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel9 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2Separator4 = New Guna.UI2.WinForms.Guna2Separator()
        Me.btnAddMember = New Guna.UI2.WinForms.Guna2Button()
        Me.txtYearLevel = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtCourse = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtFullName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtStudentID = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Guna2HtmlLabel10 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.pnlBorrowBooksPage = New Guna.UI2.WinForms.Guna2Panel()
        Me.dgvBorrowBooks = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.colBorrowStudentID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colBorrowStudentName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colBorrowBookTitle = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colBorrowBarcode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colBorrowDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colBorrowDueDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colBorrowStatus = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Guna2Panel4 = New Guna.UI2.WinForms.Guna2Panel()
        Me.Guna2HtmlLabel11 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel12 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2Separator5 = New Guna.UI2.WinForms.Guna2Separator()
        Me.btnBorrowBook = New Guna.UI2.WinForms.Guna2Button()
        Me.txtBorrowBarcode = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtBorrowStudentID = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Guna2HtmlLabel13 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.dtpBorrowDate = New Guna.UI2.WinForms.Guna2DateTimePicker()
        Me.dtpDueDate = New Guna.UI2.WinForms.Guna2DateTimePicker()
        Me.lblBorrowDate = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.lblDueDate = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.pnlSidebar.SuspendLayout()
        Me.pnlHeader.SuspendLayout()
        Me.pnlBooksCard.SuspendLayout()
        Me.pnlMembers.SuspendLayout()
        Me.pnlBorrowedBooks.SuspendLayout()
        Me.pnlRecentActivity.SuspendLayout()
        CType(Me.dgvRecentActivity, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlBooks.SuspendLayout()
        CType(Me.dgvBooks, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlMembersPage.SuspendLayout()
        CType(Me.dgvMembers, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlBorrowBooksPage.SuspendLayout()
        CType(Me.dgvBorrowBooks, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlSidebar
        '
        Me.pnlSidebar.Controls.Add(Me.btnLogout)
        Me.pnlSidebar.Controls.Add(Me.btnReports)
        Me.pnlSidebar.Controls.Add(Me.btnReturnBooks)
        Me.pnlSidebar.Controls.Add(Me.btnBorrowBooks)
        Me.pnlSidebar.Controls.Add(Me.btnMembers)
        Me.pnlSidebar.Controls.Add(Me.btnBooks)
        Me.pnlSidebar.Controls.Add(Me.btnDashboard)
        Me.pnlSidebar.Controls.Add(Me.lblTitle)
        Me.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlSidebar.FillColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.pnlSidebar.Location = New System.Drawing.Point(0, 0)
        Me.pnlSidebar.Margin = New System.Windows.Forms.Padding(4)
        Me.pnlSidebar.Name = "pnlSidebar"
        Me.pnlSidebar.Size = New System.Drawing.Size(327, 881)
        Me.pnlSidebar.TabIndex = 0
        '
        'btnLogout
        '
        Me.btnLogout.BorderRadius = 8
        Me.btnLogout.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnLogout.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnLogout.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnLogout.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnLogout.FillColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.btnLogout.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLogout.ForeColor = System.Drawing.Color.OrangeRed
        Me.btnLogout.Location = New System.Drawing.Point(39, 620)
        Me.btnLogout.Margin = New System.Windows.Forms.Padding(4)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Size = New System.Drawing.Size(240, 59)
        Me.btnLogout.TabIndex = 7
        Me.btnLogout.Text = "Logout "
        '
        'btnReports
        '
        Me.btnReports.BorderRadius = 8
        Me.btnReports.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnReports.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnReports.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnReports.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnReports.FillColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.btnReports.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReports.ForeColor = System.Drawing.Color.White
        Me.btnReports.Location = New System.Drawing.Point(39, 472)
        Me.btnReports.Margin = New System.Windows.Forms.Padding(4)
        Me.btnReports.Name = "btnReports"
        Me.btnReports.Size = New System.Drawing.Size(240, 62)
        Me.btnReports.TabIndex = 6
        Me.btnReports.Text = "Reports "
        '
        'btnReturnBooks
        '
        Me.btnReturnBooks.BorderRadius = 8
        Me.btnReturnBooks.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnReturnBooks.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnReturnBooks.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnReturnBooks.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnReturnBooks.FillColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.btnReturnBooks.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReturnBooks.ForeColor = System.Drawing.Color.White
        Me.btnReturnBooks.Location = New System.Drawing.Point(39, 419)
        Me.btnReturnBooks.Margin = New System.Windows.Forms.Padding(4)
        Me.btnReturnBooks.Name = "btnReturnBooks"
        Me.btnReturnBooks.Size = New System.Drawing.Size(240, 59)
        Me.btnReturnBooks.TabIndex = 5
        Me.btnReturnBooks.Text = "Return Books "
        '
        'btnBorrowBooks
        '
        Me.btnBorrowBooks.BorderRadius = 8
        Me.btnBorrowBooks.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnBorrowBooks.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnBorrowBooks.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnBorrowBooks.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnBorrowBooks.FillColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.btnBorrowBooks.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBorrowBooks.ForeColor = System.Drawing.Color.White
        Me.btnBorrowBooks.Location = New System.Drawing.Point(39, 369)
        Me.btnBorrowBooks.Margin = New System.Windows.Forms.Padding(4)
        Me.btnBorrowBooks.Name = "btnBorrowBooks"
        Me.btnBorrowBooks.Size = New System.Drawing.Size(240, 54)
        Me.btnBorrowBooks.TabIndex = 4
        Me.btnBorrowBooks.Text = "Borrow Books"
        '
        'btnMembers
        '
        Me.btnMembers.BorderRadius = 8
        Me.btnMembers.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnMembers.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnMembers.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnMembers.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnMembers.FillColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.btnMembers.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMembers.ForeColor = System.Drawing.Color.White
        Me.btnMembers.Location = New System.Drawing.Point(39, 313)
        Me.btnMembers.Margin = New System.Windows.Forms.Padding(4)
        Me.btnMembers.Name = "btnMembers"
        Me.btnMembers.Size = New System.Drawing.Size(240, 62)
        Me.btnMembers.TabIndex = 3
        Me.btnMembers.Text = "Members "
        '
        'btnBooks
        '
        Me.btnBooks.BorderRadius = 8
        Me.btnBooks.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnBooks.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnBooks.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnBooks.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnBooks.FillColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.btnBooks.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBooks.ForeColor = System.Drawing.Color.White
        Me.btnBooks.Location = New System.Drawing.Point(39, 255)
        Me.btnBooks.Margin = New System.Windows.Forms.Padding(4)
        Me.btnBooks.Name = "btnBooks"
        Me.btnBooks.Size = New System.Drawing.Size(240, 62)
        Me.btnBooks.TabIndex = 2
        Me.btnBooks.Text = "Books"
        '
        'btnDashboard
        '
        Me.btnDashboard.BorderRadius = 10
        Me.btnDashboard.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton
        Me.btnDashboard.Checked = True
        Me.btnDashboard.CheckedState.CustomBorderColor = System.Drawing.Color.Transparent
        Me.btnDashboard.CheckedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.btnDashboard.CustomBorderColor = System.Drawing.Color.Transparent
        Me.btnDashboard.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnDashboard.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnDashboard.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnDashboard.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnDashboard.FillColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.btnDashboard.FocusedColor = System.Drawing.Color.Transparent
        Me.btnDashboard.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDashboard.ForeColor = System.Drawing.Color.White
        Me.btnDashboard.HoverState.BorderColor = System.Drawing.Color.Transparent
        Me.btnDashboard.HoverState.CustomBorderColor = System.Drawing.Color.Transparent
        Me.btnDashboard.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(175, Byte), Integer))
        Me.btnDashboard.Location = New System.Drawing.Point(39, 199)
        Me.btnDashboard.Margin = New System.Windows.Forms.Padding(4)
        Me.btnDashboard.Name = "btnDashboard"
        Me.btnDashboard.Size = New System.Drawing.Size(240, 60)
        Me.btnDashboard.TabIndex = 1
        Me.btnDashboard.Tag = ""
        Me.btnDashboard.Text = "Dashboard"
        '
        'lblTitle
        '
        Me.lblTitle.BackColor = System.Drawing.Color.Transparent
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle.ForeColor = System.Drawing.Color.White
        Me.lblTitle.Location = New System.Drawing.Point(39, 4)
        Me.lblTitle.Margin = New System.Windows.Forms.Padding(4)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(187, 162)
        Me.lblTitle.TabIndex = 1
        Me.lblTitle.Text = "ICCT<br>Library<br>Management<br>System"
        '
        'pnlHeader
        '
        Me.pnlHeader.Controls.Add(Me.lblWelcome)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.FillColor = System.Drawing.Color.White
        Me.pnlHeader.Location = New System.Drawing.Point(327, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(1273, 76)
        Me.pnlHeader.TabIndex = 1
        '
        'lblWelcome
        '
        Me.lblWelcome.BackColor = System.Drawing.Color.Transparent
        Me.lblWelcome.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.lblWelcome.Location = New System.Drawing.Point(94, 28)
        Me.lblWelcome.Name = "lblWelcome"
        Me.lblWelcome.Size = New System.Drawing.Size(219, 27)
        Me.lblWelcome.TabIndex = 2
        Me.lblWelcome.Text = "Welcome, Administrator"
        '
        'Guna2HtmlLabel1
        '
        Me.Guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel1.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(15, Byte), Integer), CType(CType(23, Byte), Integer), CType(CType(42, Byte), Integer))
        Me.Guna2HtmlLabel1.Location = New System.Drawing.Point(421, 96)
        Me.Guna2HtmlLabel1.Name = "Guna2HtmlLabel1"
        Me.Guna2HtmlLabel1.Size = New System.Drawing.Size(153, 34)
        Me.Guna2HtmlLabel1.TabIndex = 2
        Me.Guna2HtmlLabel1.Text = "DASHBOARD"
        '
        'pnlBooksCard
        '
        Me.pnlBooksCard.BackColor = System.Drawing.Color.Transparent
        Me.pnlBooksCard.BorderColor = System.Drawing.Color.Gainsboro
        Me.pnlBooksCard.BorderRadius = 20
        Me.pnlBooksCard.BorderThickness = 1
        Me.pnlBooksCard.Controls.Add(Me.lblTotalBooksCount)
        Me.pnlBooksCard.Controls.Add(Me.lblBooksTitle)
        Me.pnlBooksCard.FillColor = System.Drawing.Color.White
        Me.pnlBooksCard.Location = New System.Drawing.Point(421, 187)
        Me.pnlBooksCard.Name = "pnlBooksCard"
        Me.pnlBooksCard.ShadowDecoration.Depth = 10
        Me.pnlBooksCard.ShadowDecoration.Enabled = True
        Me.pnlBooksCard.Size = New System.Drawing.Size(250, 130)
        Me.pnlBooksCard.TabIndex = 3
        '
        'lblTotalBooksCount
        '
        Me.lblTotalBooksCount.BackColor = System.Drawing.Color.Transparent
        Me.lblTotalBooksCount.Font = New System.Drawing.Font("Segoe UI", 26.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalBooksCount.Location = New System.Drawing.Point(22, 55)
        Me.lblTotalBooksCount.Name = "lblTotalBooksCount"
        Me.lblTotalBooksCount.Size = New System.Drawing.Size(23, 49)
        Me.lblTotalBooksCount.TabIndex = 1
        Me.lblTotalBooksCount.Text = "0"
        '
        'lblBooksTitle
        '
        Me.lblBooksTitle.BackColor = System.Drawing.Color.Transparent
        Me.lblBooksTitle.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBooksTitle.ForeColor = System.Drawing.SystemColors.MenuHighlight
        Me.lblBooksTitle.Location = New System.Drawing.Point(20, 20)
        Me.lblBooksTitle.Name = "lblBooksTitle"
        Me.lblBooksTitle.Size = New System.Drawing.Size(86, 22)
        Me.lblBooksTitle.TabIndex = 0
        Me.lblBooksTitle.Text = "Total Books"
        Me.lblBooksTitle.TextAlignment = System.Drawing.ContentAlignment.TopCenter
        '
        'pnlMembers
        '
        Me.pnlMembers.BackColor = System.Drawing.Color.Transparent
        Me.pnlMembers.BorderColor = System.Drawing.Color.Gainsboro
        Me.pnlMembers.BorderRadius = 20
        Me.pnlMembers.BorderThickness = 1
        Me.pnlMembers.Controls.Add(Me.Guna2HtmlLabel2)
        Me.pnlMembers.Controls.Add(Me.lblTotalMembersCount)
        Me.pnlMembers.FillColor = System.Drawing.Color.White
        Me.pnlMembers.Location = New System.Drawing.Point(785, 187)
        Me.pnlMembers.Name = "pnlMembers"
        Me.pnlMembers.ShadowDecoration.Depth = 10
        Me.pnlMembers.ShadowDecoration.Enabled = True
        Me.pnlMembers.Size = New System.Drawing.Size(250, 130)
        Me.pnlMembers.TabIndex = 4
        '
        'Guna2HtmlLabel2
        '
        Me.Guna2HtmlLabel2.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel2.Font = New System.Drawing.Font("Segoe UI", 26.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel2.Location = New System.Drawing.Point(22, 55)
        Me.Guna2HtmlLabel2.Name = "Guna2HtmlLabel2"
        Me.Guna2HtmlLabel2.Size = New System.Drawing.Size(23, 49)
        Me.Guna2HtmlLabel2.TabIndex = 1
        Me.Guna2HtmlLabel2.Text = "0"
        '
        'lblTotalMembersCount
        '
        Me.lblTotalMembersCount.BackColor = System.Drawing.Color.Transparent
        Me.lblTotalMembersCount.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalMembersCount.ForeColor = System.Drawing.Color.YellowGreen
        Me.lblTotalMembersCount.Location = New System.Drawing.Point(20, 20)
        Me.lblTotalMembersCount.Name = "lblTotalMembersCount"
        Me.lblTotalMembersCount.Size = New System.Drawing.Size(69, 22)
        Me.lblTotalMembersCount.TabIndex = 0
        Me.lblTotalMembersCount.Text = "Members"
        Me.lblTotalMembersCount.TextAlignment = System.Drawing.ContentAlignment.TopCenter
        '
        'pnlBorrowedBooks
        '
        Me.pnlBorrowedBooks.BackColor = System.Drawing.Color.Transparent
        Me.pnlBorrowedBooks.BorderColor = System.Drawing.Color.Gainsboro
        Me.pnlBorrowedBooks.BorderRadius = 20
        Me.pnlBorrowedBooks.BorderThickness = 1
        Me.pnlBorrowedBooks.Controls.Add(Me.Guna2HtmlLabel3)
        Me.pnlBorrowedBooks.Controls.Add(Me.lblBorrowedBooksCount)
        Me.pnlBorrowedBooks.FillColor = System.Drawing.Color.White
        Me.pnlBorrowedBooks.Location = New System.Drawing.Point(1151, 187)
        Me.pnlBorrowedBooks.Name = "pnlBorrowedBooks"
        Me.pnlBorrowedBooks.ShadowDecoration.Depth = 10
        Me.pnlBorrowedBooks.ShadowDecoration.Enabled = True
        Me.pnlBorrowedBooks.Size = New System.Drawing.Size(250, 130)
        Me.pnlBorrowedBooks.TabIndex = 5
        '
        'Guna2HtmlLabel3
        '
        Me.Guna2HtmlLabel3.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel3.Font = New System.Drawing.Font("Segoe UI", 26.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel3.Location = New System.Drawing.Point(22, 55)
        Me.Guna2HtmlLabel3.Name = "Guna2HtmlLabel3"
        Me.Guna2HtmlLabel3.Size = New System.Drawing.Size(23, 49)
        Me.Guna2HtmlLabel3.TabIndex = 1
        Me.Guna2HtmlLabel3.Text = "0"
        '
        'lblBorrowedBooksCount
        '
        Me.lblBorrowedBooksCount.BackColor = System.Drawing.Color.Transparent
        Me.lblBorrowedBooksCount.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBorrowedBooksCount.ForeColor = System.Drawing.Color.DarkOrange
        Me.lblBorrowedBooksCount.Location = New System.Drawing.Point(20, 20)
        Me.lblBorrowedBooksCount.Name = "lblBorrowedBooksCount"
        Me.lblBorrowedBooksCount.Size = New System.Drawing.Size(119, 22)
        Me.lblBorrowedBooksCount.TabIndex = 0
        Me.lblBorrowedBooksCount.Text = "Borrowed Books"
        Me.lblBorrowedBooksCount.TextAlignment = System.Drawing.ContentAlignment.TopCenter
        '
        'Guna2HtmlLabel4
        '
        Me.Guna2HtmlLabel4.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel4.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel4.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel4.Location = New System.Drawing.Point(399, 390)
        Me.Guna2HtmlLabel4.Name = "Guna2HtmlLabel4"
        Me.Guna2HtmlLabel4.Size = New System.Drawing.Size(151, 32)
        Me.Guna2HtmlLabel4.TabIndex = 6
        Me.Guna2HtmlLabel4.Text = "Recent Activity"
        '
        'Guna2Separator1
        '
        Me.Guna2Separator1.Location = New System.Drawing.Point(384, 335)
        Me.Guna2Separator1.Name = "Guna2Separator1"
        Me.Guna2Separator1.Size = New System.Drawing.Size(1055, 60)
        Me.Guna2Separator1.TabIndex = 7
        '
        'pnlRecentActivity
        '
        Me.pnlRecentActivity.BorderRadius = 10
        Me.pnlRecentActivity.Controls.Add(Me.dgvRecentActivity)
        Me.pnlRecentActivity.FillColor = System.Drawing.Color.White
        Me.pnlRecentActivity.Location = New System.Drawing.Point(399, 428)
        Me.pnlRecentActivity.Name = "pnlRecentActivity"
        Me.pnlRecentActivity.Size = New System.Drawing.Size(1002, 315)
        Me.pnlRecentActivity.TabIndex = 8
        '
        'dgvRecentActivity
        '
        Me.dgvRecentActivity.AllowUserToAddRows = False
        Me.dgvRecentActivity.AllowUserToDeleteRows = False
        DataGridViewCellStyle37.BackColor = System.Drawing.Color.White
        Me.dgvRecentActivity.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle37
        Me.dgvRecentActivity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        DataGridViewCellStyle38.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle38.BackColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle38.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle38.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle38.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle38.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle38.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvRecentActivity.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle38
        Me.dgvRecentActivity.ColumnHeadersHeight = 19
        Me.dgvRecentActivity.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        Me.dgvRecentActivity.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colDate, Me.colStudentName, Me.colActivityBookTitle, Me.colTransactionBarcode, Me.colAction})
        DataGridViewCellStyle39.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle39.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle39.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle39.ForeColor = System.Drawing.Color.Chartreuse
        DataGridViewCellStyle39.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle39.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        DataGridViewCellStyle39.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvRecentActivity.DefaultCellStyle = DataGridViewCellStyle39
        Me.dgvRecentActivity.GridColor = System.Drawing.Color.White
        Me.dgvRecentActivity.Location = New System.Drawing.Point(0, 0)
        Me.dgvRecentActivity.Name = "dgvRecentActivity"
        Me.dgvRecentActivity.ReadOnly = True
        Me.dgvRecentActivity.RowHeadersVisible = False
        Me.dgvRecentActivity.Size = New System.Drawing.Size(1002, 315)
        Me.dgvRecentActivity.TabIndex = 0
        Me.dgvRecentActivity.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White
        Me.dgvRecentActivity.ThemeStyle.GridColor = System.Drawing.Color.White
        Me.dgvRecentActivity.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgvRecentActivity.ThemeStyle.HeaderStyle.Height = 19
        Me.dgvRecentActivity.ThemeStyle.ReadOnly = True
        Me.dgvRecentActivity.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgvRecentActivity.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.Chartreuse
        '
        'colDate
        '
        Me.colDate.HeaderText = "Date"
        Me.colDate.Name = "colDate"
        Me.colDate.ReadOnly = True
        '
        'colStudentName
        '
        Me.colStudentName.HeaderText = "Student Name"
        Me.colStudentName.Name = "colStudentName"
        Me.colStudentName.ReadOnly = True
        '
        'colActivityBookTitle
        '
        Me.colActivityBookTitle.HeaderText = "Book Title"
        Me.colActivityBookTitle.Name = "colActivityBookTitle"
        Me.colActivityBookTitle.ReadOnly = True
        '
        'colTransactionBarcode
        '
        Me.colTransactionBarcode.HeaderText = "Barcode"
        Me.colTransactionBarcode.Name = "colTransactionBarcode"
        Me.colTransactionBarcode.ReadOnly = True
        '
        'colAction
        '
        Me.colAction.HeaderText = "Status"
        Me.colAction.Name = "colAction"
        Me.colAction.ReadOnly = True
        '
        'pnlBooks
        '
        Me.pnlBooks.BackColor = System.Drawing.Color.White
        Me.pnlBooks.Controls.Add(Me.dgvBooks)
        Me.pnlBooks.Controls.Add(Me.Guna2Panel3)
        Me.pnlBooks.Controls.Add(Me.btnDeleteBook)
        Me.pnlBooks.Controls.Add(Me.btnUpdateBook)
        Me.pnlBooks.Controls.Add(Me.txtCopies)
        Me.pnlBooks.Controls.Add(Me.txtBookBarcode)
        Me.pnlBooks.Controls.Add(Me.txtCourseCode)
        Me.pnlBooks.Controls.Add(Me.Guna2HtmlLabel7)
        Me.pnlBooks.Controls.Add(Me.Guna2HtmlLabel6)
        Me.pnlBooks.Controls.Add(Me.Guna2Separator2)
        Me.pnlBooks.Controls.Add(Me.btnAddBook)
        Me.pnlBooks.Controls.Add(Me.txtAuthor)
        Me.pnlBooks.Controls.Add(Me.txtEdition)
        Me.pnlBooks.Controls.Add(Me.txtCopyright)
        Me.pnlBooks.Controls.Add(Me.txtBookTitle)
        Me.pnlBooks.Controls.Add(Me.Guna2HtmlLabel5)
        Me.pnlBooks.FillColor = System.Drawing.Color.White
        Me.pnlBooks.Location = New System.Drawing.Point(327, 0)
        Me.pnlBooks.Name = "pnlBooks"
        Me.pnlBooks.Size = New System.Drawing.Size(1127, 907)
        Me.pnlBooks.TabIndex = 9
        Me.pnlBooks.Visible = False
        '
        'dgvBooks
        '
        Me.dgvBooks.AllowUserToAddRows = False
        DataGridViewCellStyle40.BackColor = System.Drawing.Color.White
        Me.dgvBooks.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle40
        Me.dgvBooks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        DataGridViewCellStyle41.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle41.BackColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle41.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle41.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle41.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle41.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle41.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvBooks.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle41
        Me.dgvBooks.ColumnHeadersHeight = 4
        Me.dgvBooks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        Me.dgvBooks.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colBookID, Me.colTitle, Me.colCopyright, Me.colEdition, Me.colAuthor, Me.colCourseCode, Me.colBookBarcode, Me.colCopies, Me.colBookStatus})
        DataGridViewCellStyle42.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle42.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle42.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle42.ForeColor = System.Drawing.Color.Chartreuse
        DataGridViewCellStyle42.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle42.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        DataGridViewCellStyle42.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvBooks.DefaultCellStyle = DataGridViewCellStyle42
        Me.dgvBooks.GridColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvBooks.Location = New System.Drawing.Point(458, 155)
        Me.dgvBooks.Name = "dgvBooks"
        Me.dgvBooks.ReadOnly = True
        Me.dgvBooks.RowHeadersVisible = False
        Me.dgvBooks.Size = New System.Drawing.Size(587, 378)
        Me.dgvBooks.TabIndex = 6
        Me.dgvBooks.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White
        Me.dgvBooks.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgvBooks.ThemeStyle.HeaderStyle.Height = 4
        Me.dgvBooks.ThemeStyle.ReadOnly = True
        Me.dgvBooks.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgvBooks.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.Chartreuse
        '
        'colBookID
        '
        Me.colBookID.HeaderText = "ID"
        Me.colBookID.Name = "colBookID"
        Me.colBookID.ReadOnly = True
        '
        'colTitle
        '
        Me.colTitle.FillWeight = 73.85786!
        Me.colTitle.HeaderText = "Title"
        Me.colTitle.Name = "colTitle"
        Me.colTitle.ReadOnly = True
        '
        'colCopyright
        '
        Me.colCopyright.FillWeight = 73.85786!
        Me.colCopyright.HeaderText = "Copyright"
        Me.colCopyright.Name = "colCopyright"
        Me.colCopyright.ReadOnly = True
        '
        'colEdition
        '
        Me.colEdition.HeaderText = "Edition"
        Me.colEdition.Name = "colEdition"
        Me.colEdition.ReadOnly = True
        '
        'colAuthor
        '
        Me.colAuthor.HeaderText = "Author"
        Me.colAuthor.Name = "colAuthor"
        Me.colAuthor.ReadOnly = True
        '
        'colCourseCode
        '
        Me.colCourseCode.HeaderText = "Course Code"
        Me.colCourseCode.Name = "colCourseCode"
        Me.colCourseCode.ReadOnly = True
        '
        'colBookBarcode
        '
        Me.colBookBarcode.HeaderText = "Barcode"
        Me.colBookBarcode.Name = "colBookBarcode"
        Me.colBookBarcode.ReadOnly = True
        '
        'colCopies
        '
        Me.colCopies.HeaderText = "Copies"
        Me.colCopies.Name = "colCopies"
        Me.colCopies.ReadOnly = True
        '
        'colBookStatus
        '
        Me.colBookStatus.HeaderText = "Status"
        Me.colBookStatus.Name = "colBookStatus"
        Me.colBookStatus.ReadOnly = True
        '
        'Guna2Panel3
        '
        Me.Guna2Panel3.BackgroundImage = Global.LibrarySystem.My.Resources.Resources.icct_logo
        Me.Guna2Panel3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Guna2Panel3.Location = New System.Drawing.Point(880, 12)
        Me.Guna2Panel3.Name = "Guna2Panel3"
        Me.Guna2Panel3.Size = New System.Drawing.Size(165, 74)
        Me.Guna2Panel3.TabIndex = 15
        '
        'btnDeleteBook
        '
        Me.btnDeleteBook.BorderRadius = 15
        Me.btnDeleteBook.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnDeleteBook.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnDeleteBook.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnDeleteBook.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnDeleteBook.FillColor = System.Drawing.Color.Red
        Me.btnDeleteBook.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDeleteBook.ForeColor = System.Drawing.Color.White
        Me.btnDeleteBook.Location = New System.Drawing.Point(57, 658)
        Me.btnDeleteBook.Name = "btnDeleteBook"
        Me.btnDeleteBook.Size = New System.Drawing.Size(150, 40)
        Me.btnDeleteBook.TabIndex = 14
        Me.btnDeleteBook.Text = "Delete Book"
        '
        'btnUpdateBook
        '
        Me.btnUpdateBook.BorderRadius = 15
        Me.btnUpdateBook.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnUpdateBook.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnUpdateBook.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnUpdateBook.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnUpdateBook.FillColor = System.Drawing.Color.DarkGreen
        Me.btnUpdateBook.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUpdateBook.ForeColor = System.Drawing.Color.White
        Me.btnUpdateBook.Location = New System.Drawing.Point(57, 612)
        Me.btnUpdateBook.Name = "btnUpdateBook"
        Me.btnUpdateBook.Size = New System.Drawing.Size(150, 40)
        Me.btnUpdateBook.TabIndex = 13
        Me.btnUpdateBook.Text = "Update Book"
        '
        'txtCopies
        '
        Me.txtCopies.BorderColor = System.Drawing.Color.Silver
        Me.txtCopies.BorderRadius = 8
        Me.txtCopies.BorderThickness = 2
        Me.txtCopies.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtCopies.DefaultText = ""
        Me.txtCopies.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtCopies.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtCopies.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtCopies.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtCopies.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtCopies.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtCopies.ForeColor = System.Drawing.Color.Black
        Me.txtCopies.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtCopies.Location = New System.Drawing.Point(57, 493)
        Me.txtCopies.Name = "txtCopies"
        Me.txtCopies.PlaceholderText = " Enter Copies"
        Me.txtCopies.SelectedText = ""
        Me.txtCopies.Size = New System.Drawing.Size(300, 40)
        Me.txtCopies.TabIndex = 12
        '
        'txtBookBarcode
        '
        Me.txtBookBarcode.BorderColor = System.Drawing.Color.Silver
        Me.txtBookBarcode.BorderRadius = 8
        Me.txtBookBarcode.BorderThickness = 2
        Me.txtBookBarcode.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtBookBarcode.DefaultText = ""
        Me.txtBookBarcode.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtBookBarcode.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtBookBarcode.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtBookBarcode.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtBookBarcode.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtBookBarcode.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtBookBarcode.ForeColor = System.Drawing.Color.Black
        Me.txtBookBarcode.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtBookBarcode.Location = New System.Drawing.Point(57, 438)
        Me.txtBookBarcode.Name = "txtBookBarcode"
        Me.txtBookBarcode.PlaceholderText = " Enter Barcode"
        Me.txtBookBarcode.SelectedText = ""
        Me.txtBookBarcode.Size = New System.Drawing.Size(300, 40)
        Me.txtBookBarcode.TabIndex = 11
        '
        'txtCourseCode
        '
        Me.txtCourseCode.BorderColor = System.Drawing.Color.Silver
        Me.txtCourseCode.BorderRadius = 8
        Me.txtCourseCode.BorderThickness = 2
        Me.txtCourseCode.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtCourseCode.DefaultText = ""
        Me.txtCourseCode.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtCourseCode.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtCourseCode.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtCourseCode.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtCourseCode.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtCourseCode.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtCourseCode.ForeColor = System.Drawing.Color.Black
        Me.txtCourseCode.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtCourseCode.Location = New System.Drawing.Point(57, 383)
        Me.txtCourseCode.Name = "txtCourseCode"
        Me.txtCourseCode.PlaceholderText = " Enter Course Code"
        Me.txtCourseCode.SelectedText = ""
        Me.txtCourseCode.Size = New System.Drawing.Size(300, 40)
        Me.txtCourseCode.TabIndex = 10
        '
        'Guna2HtmlLabel7
        '
        Me.Guna2HtmlLabel7.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel7.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel7.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel7.Location = New System.Drawing.Point(458, 117)
        Me.Guna2HtmlLabel7.Name = "Guna2HtmlLabel7"
        Me.Guna2HtmlLabel7.Size = New System.Drawing.Size(86, 32)
        Me.Guna2HtmlLabel7.TabIndex = 9
        Me.Guna2HtmlLabel7.Text = "Book List"
        '
        'Guna2HtmlLabel6
        '
        Me.Guna2HtmlLabel6.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel6.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel6.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel6.Location = New System.Drawing.Point(57, 117)
        Me.Guna2HtmlLabel6.Name = "Guna2HtmlLabel6"
        Me.Guna2HtmlLabel6.Size = New System.Drawing.Size(164, 32)
        Me.Guna2HtmlLabel6.TabIndex = 8
        Me.Guna2HtmlLabel6.Text = "Book Information"
        '
        'Guna2Separator2
        '
        Me.Guna2Separator2.BackColor = System.Drawing.Color.Transparent
        Me.Guna2Separator2.FillColor = System.Drawing.Color.Silver
        Me.Guna2Separator2.Location = New System.Drawing.Point(57, 92)
        Me.Guna2Separator2.Name = "Guna2Separator2"
        Me.Guna2Separator2.Size = New System.Drawing.Size(988, 19)
        Me.Guna2Separator2.TabIndex = 7
        '
        'btnAddBook
        '
        Me.btnAddBook.BorderRadius = 15
        Me.btnAddBook.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnAddBook.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnAddBook.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAddBook.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnAddBook.FillColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.btnAddBook.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAddBook.ForeColor = System.Drawing.Color.White
        Me.btnAddBook.Location = New System.Drawing.Point(57, 566)
        Me.btnAddBook.Name = "btnAddBook"
        Me.btnAddBook.Size = New System.Drawing.Size(150, 40)
        Me.btnAddBook.TabIndex = 5
        Me.btnAddBook.Text = "Add Book"
        '
        'txtAuthor
        '
        Me.txtAuthor.BorderColor = System.Drawing.Color.Silver
        Me.txtAuthor.BorderRadius = 8
        Me.txtAuthor.BorderThickness = 2
        Me.txtAuthor.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtAuthor.DefaultText = ""
        Me.txtAuthor.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtAuthor.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtAuthor.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtAuthor.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtAuthor.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtAuthor.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtAuthor.ForeColor = System.Drawing.Color.Black
        Me.txtAuthor.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtAuthor.Location = New System.Drawing.Point(57, 326)
        Me.txtAuthor.Name = "txtAuthor"
        Me.txtAuthor.PlaceholderText = " Enter Author"
        Me.txtAuthor.SelectedText = ""
        Me.txtAuthor.Size = New System.Drawing.Size(300, 40)
        Me.txtAuthor.TabIndex = 4
        '
        'txtEdition
        '
        Me.txtEdition.BorderColor = System.Drawing.Color.Silver
        Me.txtEdition.BorderRadius = 8
        Me.txtEdition.BorderThickness = 2
        Me.txtEdition.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtEdition.DefaultText = ""
        Me.txtEdition.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtEdition.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtEdition.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEdition.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtEdition.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEdition.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtEdition.ForeColor = System.Drawing.Color.Black
        Me.txtEdition.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtEdition.Location = New System.Drawing.Point(57, 271)
        Me.txtEdition.Name = "txtEdition"
        Me.txtEdition.PlaceholderText = "Enter Edition"
        Me.txtEdition.SelectedText = ""
        Me.txtEdition.Size = New System.Drawing.Size(300, 40)
        Me.txtEdition.TabIndex = 3
        '
        'txtCopyright
        '
        Me.txtCopyright.BorderColor = System.Drawing.Color.Silver
        Me.txtCopyright.BorderRadius = 8
        Me.txtCopyright.BorderThickness = 2
        Me.txtCopyright.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtCopyright.DefaultText = ""
        Me.txtCopyright.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtCopyright.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtCopyright.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtCopyright.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtCopyright.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtCopyright.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtCopyright.ForeColor = System.Drawing.Color.Black
        Me.txtCopyright.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtCopyright.Location = New System.Drawing.Point(57, 217)
        Me.txtCopyright.Name = "txtCopyright"
        Me.txtCopyright.PlaceholderText = "Enter Copyright"
        Me.txtCopyright.SelectedText = ""
        Me.txtCopyright.Size = New System.Drawing.Size(300, 40)
        Me.txtCopyright.TabIndex = 2
        '
        'txtBookTitle
        '
        Me.txtBookTitle.BorderColor = System.Drawing.Color.Silver
        Me.txtBookTitle.BorderRadius = 8
        Me.txtBookTitle.BorderThickness = 2
        Me.txtBookTitle.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtBookTitle.DefaultText = ""
        Me.txtBookTitle.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtBookTitle.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtBookTitle.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtBookTitle.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtBookTitle.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtBookTitle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtBookTitle.ForeColor = System.Drawing.Color.Black
        Me.txtBookTitle.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtBookTitle.Location = New System.Drawing.Point(57, 164)
        Me.txtBookTitle.Name = "txtBookTitle"
        Me.txtBookTitle.PlaceholderText = "Enter Book Title"
        Me.txtBookTitle.SelectedText = ""
        Me.txtBookTitle.Size = New System.Drawing.Size(300, 40)
        Me.txtBookTitle.TabIndex = 1
        '
        'Guna2HtmlLabel5
        '
        Me.Guna2HtmlLabel5.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel5.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel5.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel5.Location = New System.Drawing.Point(57, 27)
        Me.Guna2HtmlLabel5.Name = "Guna2HtmlLabel5"
        Me.Guna2HtmlLabel5.Size = New System.Drawing.Size(96, 47)
        Me.Guna2HtmlLabel5.TabIndex = 0
        Me.Guna2HtmlLabel5.Text = "Books"
        '
        'Guna2Separator3
        '
        Me.Guna2Separator3.Location = New System.Drawing.Point(384, 61)
        Me.Guna2Separator3.Name = "Guna2Separator3"
        Me.Guna2Separator3.Size = New System.Drawing.Size(988, 29)
        Me.Guna2Separator3.TabIndex = 10
        '
        'pnlMembersPage
        '
        Me.pnlMembersPage.BackColor = System.Drawing.Color.White
        Me.pnlMembersPage.Controls.Add(Me.dgvMembers)
        Me.pnlMembersPage.Controls.Add(Me.Guna2Panel2)
        Me.pnlMembersPage.Controls.Add(Me.btnDeleteMember)
        Me.pnlMembersPage.Controls.Add(Me.btnUpdateMember)
        Me.pnlMembersPage.Controls.Add(Me.txtContactNo)
        Me.pnlMembersPage.Controls.Add(Me.Guna2HtmlLabel8)
        Me.pnlMembersPage.Controls.Add(Me.Guna2HtmlLabel9)
        Me.pnlMembersPage.Controls.Add(Me.Guna2Separator4)
        Me.pnlMembersPage.Controls.Add(Me.btnAddMember)
        Me.pnlMembersPage.Controls.Add(Me.txtYearLevel)
        Me.pnlMembersPage.Controls.Add(Me.txtCourse)
        Me.pnlMembersPage.Controls.Add(Me.txtFullName)
        Me.pnlMembersPage.Controls.Add(Me.txtStudentID)
        Me.pnlMembersPage.Controls.Add(Me.Guna2HtmlLabel10)
        Me.pnlMembersPage.FillColor = System.Drawing.Color.White
        Me.pnlMembersPage.Location = New System.Drawing.Point(327, 0)
        Me.pnlMembersPage.Name = "pnlMembersPage"
        Me.pnlMembersPage.Size = New System.Drawing.Size(1135, 881)
        Me.pnlMembersPage.TabIndex = 19
        Me.pnlMembersPage.Visible = False
        '
        'dgvMembers
        '
        Me.dgvMembers.AllowUserToAddRows = False
        DataGridViewCellStyle43.BackColor = System.Drawing.Color.White
        Me.dgvMembers.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle43
        Me.dgvMembers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        DataGridViewCellStyle44.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle44.BackColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle44.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle44.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle44.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle44.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle44.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvMembers.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle44
        Me.dgvMembers.ColumnHeadersHeight = 4
        Me.dgvMembers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        Me.dgvMembers.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colMemberStudentID, Me.colMemberName, Me.colMemberCourse, Me.colMemberYear, Me.colMemberContact})
        DataGridViewCellStyle45.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle45.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle45.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle45.ForeColor = System.Drawing.Color.Chartreuse
        DataGridViewCellStyle45.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle45.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        DataGridViewCellStyle45.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvMembers.DefaultCellStyle = DataGridViewCellStyle45
        Me.dgvMembers.GridColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvMembers.Location = New System.Drawing.Point(458, 155)
        Me.dgvMembers.Name = "dgvMembers"
        Me.dgvMembers.ReadOnly = True
        Me.dgvMembers.RowHeadersVisible = False
        Me.dgvMembers.Size = New System.Drawing.Size(587, 378)
        Me.dgvMembers.TabIndex = 6
        Me.dgvMembers.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White
        Me.dgvMembers.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgvMembers.ThemeStyle.HeaderStyle.Height = 4
        Me.dgvMembers.ThemeStyle.ReadOnly = True
        Me.dgvMembers.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgvMembers.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.Chartreuse
        '
        'colMemberStudentID
        '
        Me.colMemberStudentID.HeaderText = "Student ID"
        Me.colMemberStudentID.Name = "colMemberStudentID"
        Me.colMemberStudentID.ReadOnly = True
        '
        'colMemberName
        '
        Me.colMemberName.HeaderText = "Full Name"
        Me.colMemberName.Name = "colMemberName"
        Me.colMemberName.ReadOnly = True
        '
        'colMemberCourse
        '
        Me.colMemberCourse.HeaderText = "Course"
        Me.colMemberCourse.Name = "colMemberCourse"
        Me.colMemberCourse.ReadOnly = True
        '
        'colMemberYear
        '
        Me.colMemberYear.HeaderText = "Year Level"
        Me.colMemberYear.Name = "colMemberYear"
        Me.colMemberYear.ReadOnly = True
        '
        'colMemberContact
        '
        Me.colMemberContact.HeaderText = "Contact No"
        Me.colMemberContact.Name = "colMemberContact"
        Me.colMemberContact.ReadOnly = True
        '
        'Guna2Panel2
        '
        Me.Guna2Panel2.BackgroundImage = Global.LibrarySystem.My.Resources.Resources.icct_logo
        Me.Guna2Panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Guna2Panel2.Location = New System.Drawing.Point(880, 12)
        Me.Guna2Panel2.Name = "Guna2Panel2"
        Me.Guna2Panel2.Size = New System.Drawing.Size(165, 74)
        Me.Guna2Panel2.TabIndex = 15
        '
        'btnDeleteMember
        '
        Me.btnDeleteMember.BorderRadius = 15
        Me.btnDeleteMember.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnDeleteMember.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnDeleteMember.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnDeleteMember.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnDeleteMember.FillColor = System.Drawing.Color.Red
        Me.btnDeleteMember.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDeleteMember.ForeColor = System.Drawing.Color.White
        Me.btnDeleteMember.Location = New System.Drawing.Point(57, 539)
        Me.btnDeleteMember.Name = "btnDeleteMember"
        Me.btnDeleteMember.Size = New System.Drawing.Size(150, 40)
        Me.btnDeleteMember.TabIndex = 14
        Me.btnDeleteMember.Text = "Delete Member"
        '
        'btnUpdateMember
        '
        Me.btnUpdateMember.BorderRadius = 15
        Me.btnUpdateMember.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnUpdateMember.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnUpdateMember.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnUpdateMember.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnUpdateMember.FillColor = System.Drawing.Color.DarkGreen
        Me.btnUpdateMember.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUpdateMember.ForeColor = System.Drawing.Color.White
        Me.btnUpdateMember.Location = New System.Drawing.Point(57, 493)
        Me.btnUpdateMember.Name = "btnUpdateMember"
        Me.btnUpdateMember.Size = New System.Drawing.Size(150, 40)
        Me.btnUpdateMember.TabIndex = 13
        Me.btnUpdateMember.Text = "Update Member"
        '
        'txtContactNo
        '
        Me.txtContactNo.BorderColor = System.Drawing.Color.Silver
        Me.txtContactNo.BorderRadius = 8
        Me.txtContactNo.BorderThickness = 2
        Me.txtContactNo.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtContactNo.DefaultText = ""
        Me.txtContactNo.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtContactNo.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtContactNo.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtContactNo.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtContactNo.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtContactNo.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtContactNo.ForeColor = System.Drawing.Color.Black
        Me.txtContactNo.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtContactNo.Location = New System.Drawing.Point(57, 383)
        Me.txtContactNo.Name = "txtContactNo"
        Me.txtContactNo.PlaceholderText = "Contact No"
        Me.txtContactNo.SelectedText = ""
        Me.txtContactNo.Size = New System.Drawing.Size(300, 40)
        Me.txtContactNo.TabIndex = 10
        '
        'Guna2HtmlLabel8
        '
        Me.Guna2HtmlLabel8.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel8.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel8.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel8.Location = New System.Drawing.Point(458, 117)
        Me.Guna2HtmlLabel8.Name = "Guna2HtmlLabel8"
        Me.Guna2HtmlLabel8.Size = New System.Drawing.Size(118, 32)
        Me.Guna2HtmlLabel8.TabIndex = 9
        Me.Guna2HtmlLabel8.Text = "Member List"
        '
        'Guna2HtmlLabel9
        '
        Me.Guna2HtmlLabel9.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel9.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel9.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel9.Location = New System.Drawing.Point(57, 117)
        Me.Guna2HtmlLabel9.Name = "Guna2HtmlLabel9"
        Me.Guna2HtmlLabel9.Size = New System.Drawing.Size(196, 32)
        Me.Guna2HtmlLabel9.TabIndex = 8
        Me.Guna2HtmlLabel9.Text = "Member Information"
        '
        'Guna2Separator4
        '
        Me.Guna2Separator4.BackColor = System.Drawing.Color.Transparent
        Me.Guna2Separator4.FillColor = System.Drawing.Color.Silver
        Me.Guna2Separator4.Location = New System.Drawing.Point(57, 92)
        Me.Guna2Separator4.Name = "Guna2Separator4"
        Me.Guna2Separator4.Size = New System.Drawing.Size(988, 19)
        Me.Guna2Separator4.TabIndex = 7
        '
        'btnAddMember
        '
        Me.btnAddMember.BorderRadius = 15
        Me.btnAddMember.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnAddMember.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnAddMember.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAddMember.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnAddMember.FillColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.btnAddMember.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAddMember.ForeColor = System.Drawing.Color.White
        Me.btnAddMember.Location = New System.Drawing.Point(57, 447)
        Me.btnAddMember.Name = "btnAddMember"
        Me.btnAddMember.Size = New System.Drawing.Size(150, 40)
        Me.btnAddMember.TabIndex = 5
        Me.btnAddMember.Text = "Add Member"
        '
        'txtYearLevel
        '
        Me.txtYearLevel.BorderColor = System.Drawing.Color.Silver
        Me.txtYearLevel.BorderRadius = 8
        Me.txtYearLevel.BorderThickness = 2
        Me.txtYearLevel.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtYearLevel.DefaultText = ""
        Me.txtYearLevel.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtYearLevel.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtYearLevel.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtYearLevel.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtYearLevel.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtYearLevel.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtYearLevel.ForeColor = System.Drawing.Color.Black
        Me.txtYearLevel.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtYearLevel.Location = New System.Drawing.Point(57, 326)
        Me.txtYearLevel.Name = "txtYearLevel"
        Me.txtYearLevel.PlaceholderText = " Year Level"
        Me.txtYearLevel.SelectedText = ""
        Me.txtYearLevel.Size = New System.Drawing.Size(300, 40)
        Me.txtYearLevel.TabIndex = 4
        '
        'txtCourse
        '
        Me.txtCourse.BorderColor = System.Drawing.Color.Silver
        Me.txtCourse.BorderRadius = 8
        Me.txtCourse.BorderThickness = 2
        Me.txtCourse.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtCourse.DefaultText = ""
        Me.txtCourse.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtCourse.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtCourse.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtCourse.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtCourse.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtCourse.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtCourse.ForeColor = System.Drawing.Color.Black
        Me.txtCourse.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtCourse.Location = New System.Drawing.Point(57, 271)
        Me.txtCourse.Name = "txtCourse"
        Me.txtCourse.PlaceholderText = "Course "
        Me.txtCourse.SelectedText = ""
        Me.txtCourse.Size = New System.Drawing.Size(300, 40)
        Me.txtCourse.TabIndex = 3
        '
        'txtFullName
        '
        Me.txtFullName.BorderColor = System.Drawing.Color.Silver
        Me.txtFullName.BorderRadius = 8
        Me.txtFullName.BorderThickness = 2
        Me.txtFullName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtFullName.DefaultText = ""
        Me.txtFullName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtFullName.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtFullName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtFullName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtFullName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtFullName.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtFullName.ForeColor = System.Drawing.Color.Black
        Me.txtFullName.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtFullName.Location = New System.Drawing.Point(57, 217)
        Me.txtFullName.Name = "txtFullName"
        Me.txtFullName.PlaceholderText = " Full Name (ex. Juan Dela Cruz)"
        Me.txtFullName.SelectedText = ""
        Me.txtFullName.Size = New System.Drawing.Size(300, 40)
        Me.txtFullName.TabIndex = 2
        '
        'txtStudentID
        '
        Me.txtStudentID.BorderColor = System.Drawing.Color.Silver
        Me.txtStudentID.BorderRadius = 8
        Me.txtStudentID.BorderThickness = 2
        Me.txtStudentID.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtStudentID.DefaultText = ""
        Me.txtStudentID.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtStudentID.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtStudentID.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtStudentID.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtStudentID.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtStudentID.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtStudentID.ForeColor = System.Drawing.Color.Black
        Me.txtStudentID.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtStudentID.Location = New System.Drawing.Point(57, 164)
        Me.txtStudentID.Name = "txtStudentID"
        Me.txtStudentID.PlaceholderText = "Student ID "
        Me.txtStudentID.SelectedText = ""
        Me.txtStudentID.Size = New System.Drawing.Size(300, 40)
        Me.txtStudentID.TabIndex = 1
        '
        'Guna2HtmlLabel10
        '
        Me.Guna2HtmlLabel10.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel10.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel10.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel10.Location = New System.Drawing.Point(57, 27)
        Me.Guna2HtmlLabel10.Name = "Guna2HtmlLabel10"
        Me.Guna2HtmlLabel10.Size = New System.Drawing.Size(144, 47)
        Me.Guna2HtmlLabel10.TabIndex = 0
        Me.Guna2HtmlLabel10.Text = "Members"
        '
        'pnlBorrowBooksPage
        '
        Me.pnlBorrowBooksPage.BackColor = System.Drawing.Color.White
        Me.pnlBorrowBooksPage.Controls.Add(Me.lblDueDate)
        Me.pnlBorrowBooksPage.Controls.Add(Me.lblBorrowDate)
        Me.pnlBorrowBooksPage.Controls.Add(Me.dtpDueDate)
        Me.pnlBorrowBooksPage.Controls.Add(Me.dtpBorrowDate)
        Me.pnlBorrowBooksPage.Controls.Add(Me.dgvBorrowBooks)
        Me.pnlBorrowBooksPage.Controls.Add(Me.Guna2Panel4)
        Me.pnlBorrowBooksPage.Controls.Add(Me.Guna2HtmlLabel11)
        Me.pnlBorrowBooksPage.Controls.Add(Me.Guna2HtmlLabel12)
        Me.pnlBorrowBooksPage.Controls.Add(Me.Guna2Separator5)
        Me.pnlBorrowBooksPage.Controls.Add(Me.btnBorrowBook)
        Me.pnlBorrowBooksPage.Controls.Add(Me.txtBorrowBarcode)
        Me.pnlBorrowBooksPage.Controls.Add(Me.txtBorrowStudentID)
        Me.pnlBorrowBooksPage.Controls.Add(Me.Guna2HtmlLabel13)
        Me.pnlBorrowBooksPage.FillColor = System.Drawing.Color.White
        Me.pnlBorrowBooksPage.Location = New System.Drawing.Point(327, 0)
        Me.pnlBorrowBooksPage.Name = "pnlBorrowBooksPage"
        Me.pnlBorrowBooksPage.Size = New System.Drawing.Size(1135, 885)
        Me.pnlBorrowBooksPage.TabIndex = 21
        Me.pnlBorrowBooksPage.Visible = False
        '
        'dgvBorrowBooks
        '
        Me.dgvBorrowBooks.AllowUserToAddRows = False
        DataGridViewCellStyle46.BackColor = System.Drawing.Color.White
        Me.dgvBorrowBooks.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle46
        Me.dgvBorrowBooks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        DataGridViewCellStyle47.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle47.BackColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle47.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle47.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle47.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle47.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle47.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvBorrowBooks.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle47
        Me.dgvBorrowBooks.ColumnHeadersHeight = 4
        Me.dgvBorrowBooks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        Me.dgvBorrowBooks.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colBorrowStudentID, Me.colBorrowStudentName, Me.colBorrowBookTitle, Me.colBorrowBarcode, Me.colBorrowDate, Me.colBorrowDueDate, Me.colBorrowStatus})
        DataGridViewCellStyle48.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle48.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle48.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle48.ForeColor = System.Drawing.Color.Chartreuse
        DataGridViewCellStyle48.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle48.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        DataGridViewCellStyle48.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvBorrowBooks.DefaultCellStyle = DataGridViewCellStyle48
        Me.dgvBorrowBooks.GridColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvBorrowBooks.Location = New System.Drawing.Point(458, 155)
        Me.dgvBorrowBooks.Name = "dgvBorrowBooks"
        Me.dgvBorrowBooks.ReadOnly = True
        Me.dgvBorrowBooks.RowHeadersVisible = False
        Me.dgvBorrowBooks.Size = New System.Drawing.Size(587, 378)
        Me.dgvBorrowBooks.TabIndex = 6
        Me.dgvBorrowBooks.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White
        Me.dgvBorrowBooks.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgvBorrowBooks.ThemeStyle.HeaderStyle.Height = 4
        Me.dgvBorrowBooks.ThemeStyle.ReadOnly = True
        Me.dgvBorrowBooks.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgvBorrowBooks.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.Chartreuse
        '
        'colBorrowStudentID
        '
        Me.colBorrowStudentID.HeaderText = "Student ID"
        Me.colBorrowStudentID.Name = "colBorrowStudentID"
        Me.colBorrowStudentID.ReadOnly = True
        '
        'colBorrowStudentName
        '
        Me.colBorrowStudentName.HeaderText = "Student Name"
        Me.colBorrowStudentName.Name = "colBorrowStudentName"
        Me.colBorrowStudentName.ReadOnly = True
        '
        'colBorrowBookTitle
        '
        Me.colBorrowBookTitle.HeaderText = "Book Title"
        Me.colBorrowBookTitle.Name = "colBorrowBookTitle"
        Me.colBorrowBookTitle.ReadOnly = True
        '
        'colBorrowBarcode
        '
        Me.colBorrowBarcode.HeaderText = "Barcode"
        Me.colBorrowBarcode.Name = "colBorrowBarcode"
        Me.colBorrowBarcode.ReadOnly = True
        '
        'colBorrowDate
        '
        Me.colBorrowDate.HeaderText = "Borrow Date"
        Me.colBorrowDate.Name = "colBorrowDate"
        Me.colBorrowDate.ReadOnly = True
        '
        'colBorrowDueDate
        '
        Me.colBorrowDueDate.HeaderText = "Due Date"
        Me.colBorrowDueDate.Name = "colBorrowDueDate"
        Me.colBorrowDueDate.ReadOnly = True
        '
        'colBorrowStatus
        '
        Me.colBorrowStatus.HeaderText = "Status"
        Me.colBorrowStatus.Name = "colBorrowStatus"
        Me.colBorrowStatus.ReadOnly = True
        '
        'Guna2Panel4
        '
        Me.Guna2Panel4.BackgroundImage = Global.LibrarySystem.My.Resources.Resources.icct_logo
        Me.Guna2Panel4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Guna2Panel4.Location = New System.Drawing.Point(880, 12)
        Me.Guna2Panel4.Name = "Guna2Panel4"
        Me.Guna2Panel4.Size = New System.Drawing.Size(165, 74)
        Me.Guna2Panel4.TabIndex = 15
        '
        'Guna2HtmlLabel11
        '
        Me.Guna2HtmlLabel11.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel11.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel11.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel11.Location = New System.Drawing.Point(458, 117)
        Me.Guna2HtmlLabel11.Name = "Guna2HtmlLabel11"
        Me.Guna2HtmlLabel11.Size = New System.Drawing.Size(105, 32)
        Me.Guna2HtmlLabel11.TabIndex = 9
        Me.Guna2HtmlLabel11.Text = "Borrow List"
        '
        'Guna2HtmlLabel12
        '
        Me.Guna2HtmlLabel12.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel12.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel12.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel12.Location = New System.Drawing.Point(57, 117)
        Me.Guna2HtmlLabel12.Name = "Guna2HtmlLabel12"
        Me.Guna2HtmlLabel12.Size = New System.Drawing.Size(183, 32)
        Me.Guna2HtmlLabel12.TabIndex = 8
        Me.Guna2HtmlLabel12.Text = "Borrow Information"
        '
        'Guna2Separator5
        '
        Me.Guna2Separator5.BackColor = System.Drawing.Color.Transparent
        Me.Guna2Separator5.FillColor = System.Drawing.Color.Silver
        Me.Guna2Separator5.Location = New System.Drawing.Point(57, 92)
        Me.Guna2Separator5.Name = "Guna2Separator5"
        Me.Guna2Separator5.Size = New System.Drawing.Size(988, 19)
        Me.Guna2Separator5.TabIndex = 7
        '
        'btnBorrowBook
        '
        Me.btnBorrowBook.BorderRadius = 15
        Me.btnBorrowBook.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnBorrowBook.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnBorrowBook.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnBorrowBook.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnBorrowBook.FillColor = System.Drawing.Color.FromArgb(CType(CType(37, Byte), Integer), CType(CType(99, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.btnBorrowBook.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBorrowBook.ForeColor = System.Drawing.Color.White
        Me.btnBorrowBook.Location = New System.Drawing.Point(57, 438)
        Me.btnBorrowBook.Name = "btnBorrowBook"
        Me.btnBorrowBook.Size = New System.Drawing.Size(150, 40)
        Me.btnBorrowBook.TabIndex = 5
        Me.btnBorrowBook.Text = "Borrow Book"
        '
        'txtBorrowBarcode
        '
        Me.txtBorrowBarcode.BorderColor = System.Drawing.Color.Silver
        Me.txtBorrowBarcode.BorderRadius = 8
        Me.txtBorrowBarcode.BorderThickness = 2
        Me.txtBorrowBarcode.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtBorrowBarcode.DefaultText = ""
        Me.txtBorrowBarcode.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtBorrowBarcode.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtBorrowBarcode.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtBorrowBarcode.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtBorrowBarcode.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtBorrowBarcode.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtBorrowBarcode.ForeColor = System.Drawing.Color.Black
        Me.txtBorrowBarcode.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtBorrowBarcode.Location = New System.Drawing.Point(57, 217)
        Me.txtBorrowBarcode.Name = "txtBorrowBarcode"
        Me.txtBorrowBarcode.PlaceholderText = "Scan Book Barcode"
        Me.txtBorrowBarcode.SelectedText = ""
        Me.txtBorrowBarcode.Size = New System.Drawing.Size(300, 40)
        Me.txtBorrowBarcode.TabIndex = 2
        '
        'txtBorrowStudentID
        '
        Me.txtBorrowStudentID.BorderColor = System.Drawing.Color.Silver
        Me.txtBorrowStudentID.BorderRadius = 8
        Me.txtBorrowStudentID.BorderThickness = 2
        Me.txtBorrowStudentID.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtBorrowStudentID.DefaultText = ""
        Me.txtBorrowStudentID.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtBorrowStudentID.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtBorrowStudentID.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtBorrowStudentID.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtBorrowStudentID.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtBorrowStudentID.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtBorrowStudentID.ForeColor = System.Drawing.Color.Black
        Me.txtBorrowStudentID.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtBorrowStudentID.Location = New System.Drawing.Point(57, 164)
        Me.txtBorrowStudentID.Name = "txtBorrowStudentID"
        Me.txtBorrowStudentID.PlaceholderText = "Scan or Enter Student ID"
        Me.txtBorrowStudentID.SelectedText = ""
        Me.txtBorrowStudentID.Size = New System.Drawing.Size(300, 40)
        Me.txtBorrowStudentID.TabIndex = 1
        '
        'Guna2HtmlLabel13
        '
        Me.Guna2HtmlLabel13.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel13.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel13.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel13.Location = New System.Drawing.Point(57, 27)
        Me.Guna2HtmlLabel13.Name = "Guna2HtmlLabel13"
        Me.Guna2HtmlLabel13.Size = New System.Drawing.Size(218, 47)
        Me.Guna2HtmlLabel13.TabIndex = 0
        Me.Guna2HtmlLabel13.Text = "Borrow Books"
        '
        'dtpBorrowDate
        '
        Me.dtpBorrowDate.Checked = True
        Me.dtpBorrowDate.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dtpBorrowDate.Format = System.Windows.Forms.DateTimePickerFormat.[Long]
        Me.dtpBorrowDate.Location = New System.Drawing.Point(57, 278)
        Me.dtpBorrowDate.MaxDate = New Date(9998, 12, 31, 0, 0, 0, 0)
        Me.dtpBorrowDate.MinDate = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.dtpBorrowDate.Name = "dtpBorrowDate"
        Me.dtpBorrowDate.Size = New System.Drawing.Size(300, 36)
        Me.dtpBorrowDate.TabIndex = 16
        Me.dtpBorrowDate.Value = New Date(2026, 6, 12, 23, 4, 33, 542)
        '
        'dtpDueDate
        '
        Me.dtpDueDate.Checked = True
        Me.dtpDueDate.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dtpDueDate.Format = System.Windows.Forms.DateTimePickerFormat.[Long]
        Me.dtpDueDate.Location = New System.Drawing.Point(57, 359)
        Me.dtpDueDate.MaxDate = New Date(9998, 12, 31, 0, 0, 0, 0)
        Me.dtpDueDate.MinDate = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.dtpDueDate.Name = "dtpDueDate"
        Me.dtpDueDate.Size = New System.Drawing.Size(300, 36)
        Me.dtpDueDate.TabIndex = 17
        Me.dtpDueDate.Value = New Date(2026, 6, 12, 23, 4, 33, 542)
        '
        'lblBorrowDate
        '
        Me.lblBorrowDate.BackColor = System.Drawing.Color.Transparent
        Me.lblBorrowDate.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBorrowDate.ForeColor = System.Drawing.Color.Black
        Me.lblBorrowDate.Location = New System.Drawing.Point(57, 323)
        Me.lblBorrowDate.Name = "lblBorrowDate"
        Me.lblBorrowDate.Size = New System.Drawing.Size(98, 19)
        Me.lblBorrowDate.TabIndex = 18
        Me.lblBorrowDate.Text = "Set Borrow Date"
        '
        'lblDueDate
        '
        Me.lblDueDate.BackColor = System.Drawing.Color.Transparent
        Me.lblDueDate.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDueDate.ForeColor = System.Drawing.Color.Black
        Me.lblDueDate.Location = New System.Drawing.Point(57, 404)
        Me.lblDueDate.Name = "lblDueDate"
        Me.lblDueDate.Size = New System.Drawing.Size(79, 19)
        Me.lblDueDate.TabIndex = 19
        Me.lblDueDate.Text = "Set Due Date"
        '
        'frmDashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 17.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.ClientSize = New System.Drawing.Size(1600, 881)
        Me.Controls.Add(Me.pnlBorrowBooksPage)
        Me.Controls.Add(Me.pnlMembersPage)
        Me.Controls.Add(Me.pnlBooks)
        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.pnlRecentActivity)
        Me.Controls.Add(Me.Guna2Separator1)
        Me.Controls.Add(Me.Guna2HtmlLabel4)
        Me.Controls.Add(Me.pnlBorrowedBooks)
        Me.Controls.Add(Me.pnlMembers)
        Me.Controls.Add(Me.pnlBooksCard)
        Me.Controls.Add(Me.Guna2HtmlLabel1)
        Me.Controls.Add(Me.pnlSidebar)
        Me.Controls.Add(Me.Guna2Separator3)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.Color.Chartreuse
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "frmDashboard"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "s"
        Me.pnlSidebar.ResumeLayout(False)
        Me.pnlSidebar.PerformLayout()
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.pnlBooksCard.ResumeLayout(False)
        Me.pnlBooksCard.PerformLayout()
        Me.pnlMembers.ResumeLayout(False)
        Me.pnlMembers.PerformLayout()
        Me.pnlBorrowedBooks.ResumeLayout(False)
        Me.pnlBorrowedBooks.PerformLayout()
        Me.pnlRecentActivity.ResumeLayout(False)
        CType(Me.dgvRecentActivity, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlBooks.ResumeLayout(False)
        Me.pnlBooks.PerformLayout()
        CType(Me.dgvBooks, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlMembersPage.ResumeLayout(False)
        Me.pnlMembersPage.PerformLayout()
        CType(Me.dgvMembers, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlBorrowBooksPage.ResumeLayout(False)
        Me.pnlBorrowBooksPage.PerformLayout()
        CType(Me.dgvBorrowBooks, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents pnlSidebar As Guna.UI2.WinForms.Guna2Panel

    Private Sub Label1_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub pnlSidebar_Paint(sender As Object, e As PaintEventArgs) Handles pnlSidebar.Paint

    End Sub

    Friend WithEvents lblTitle As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents btnLogout As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnReports As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnReturnBooks As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnBorrowBooks As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnMembers As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnBooks As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnDashboard As Guna.UI2.WinForms.Guna2Button

    Private Sub Dashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click

    End Sub

    Friend WithEvents pnlHeader As Guna.UI2.WinForms.Guna2Panel





    Friend WithEvents lblWelcome As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel1 As Guna.UI2.WinForms.Guna2HtmlLabel

    Private Sub Guna2HtmlLabel1_Click(sender As Object, e As EventArgs) Handles Guna2HtmlLabel1.Click

    End Sub

    Friend WithEvents pnlBooksCard As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblBooksTitle As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents lblTotalBooksCount As Guna.UI2.WinForms.Guna2HtmlLabel

    Private Sub Guna2HtmlLabel2_Click(sender As Object, e As EventArgs) Handles lblTotalBooksCount.Click

    End Sub

    Friend WithEvents pnlMembers As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents Guna2HtmlLabel2 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents lblTotalMembersCount As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents pnlBorrowedBooks As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents Guna2HtmlLabel3 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents lblBorrowedBooksCount As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel4 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2Separator1 As Guna.UI2.WinForms.Guna2Separator
    Friend WithEvents pnlRecentActivity As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents dgvRecentActivity As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents pnlBooks As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents Guna2HtmlLabel5 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents txtAuthor As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtEdition As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtCopyright As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtBookTitle As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents dgvBooks As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents btnAddBook As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents Guna2Separator2 As Guna.UI2.WinForms.Guna2Separator
    Friend WithEvents Guna2HtmlLabel7 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel6 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents txtCourseCode As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtBookBarcode As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtCopies As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents colDate As DataGridViewTextBoxColumn
    Friend WithEvents colStudentName As DataGridViewTextBoxColumn
    Friend WithEvents colActivityBookTitle As DataGridViewTextBoxColumn
    Friend WithEvents colTransactionBarcode As DataGridViewTextBoxColumn
    Friend WithEvents colAction As DataGridViewTextBoxColumn
    Friend WithEvents btnDeleteBook As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnUpdateBook As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents Guna2Panel3 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents colBookID As DataGridViewTextBoxColumn
    Friend WithEvents colTitle As DataGridViewTextBoxColumn
    Friend WithEvents colCopyright As DataGridViewTextBoxColumn
    Friend WithEvents colEdition As DataGridViewTextBoxColumn
    Friend WithEvents colAuthor As DataGridViewTextBoxColumn
    Friend WithEvents colCourseCode As DataGridViewTextBoxColumn
    Friend WithEvents colBookBarcode As DataGridViewTextBoxColumn
    Friend WithEvents colCopies As DataGridViewTextBoxColumn
    Friend WithEvents colBookStatus As DataGridViewTextBoxColumn
    Friend WithEvents Guna2Separator3 As Guna.UI2.WinForms.Guna2Separator
    Friend WithEvents pnlMembersPage As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents dgvMembers As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents colMemberStudentID As DataGridViewTextBoxColumn
    Friend WithEvents colMemberName As DataGridViewTextBoxColumn
    Friend WithEvents colMemberCourse As DataGridViewTextBoxColumn
    Friend WithEvents colMemberYear As DataGridViewTextBoxColumn
    Friend WithEvents colMemberContact As DataGridViewTextBoxColumn
    Friend WithEvents Guna2Panel2 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents btnDeleteMember As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnUpdateMember As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents txtContactNo As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Guna2HtmlLabel8 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel9 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2Separator4 As Guna.UI2.WinForms.Guna2Separator
    Friend WithEvents btnAddMember As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents txtYearLevel As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtCourse As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtFullName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtStudentID As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Guna2HtmlLabel10 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents pnlBorrowBooksPage As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents dgvBorrowBooks As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents colBorrowStudentID As DataGridViewTextBoxColumn
    Friend WithEvents colBorrowStudentName As DataGridViewTextBoxColumn
    Friend WithEvents colBorrowBookTitle As DataGridViewTextBoxColumn
    Friend WithEvents colBorrowBarcode As DataGridViewTextBoxColumn
    Friend WithEvents colBorrowDate As DataGridViewTextBoxColumn
    Friend WithEvents colBorrowDueDate As DataGridViewTextBoxColumn
    Friend WithEvents colBorrowStatus As DataGridViewTextBoxColumn
    Friend WithEvents Guna2Panel4 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents Guna2HtmlLabel11 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel12 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2Separator5 As Guna.UI2.WinForms.Guna2Separator
    Friend WithEvents btnBorrowBook As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents txtBorrowBarcode As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtBorrowStudentID As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Guna2HtmlLabel13 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents lblDueDate As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents lblBorrowDate As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents dtpDueDate As Guna.UI2.WinForms.Guna2DateTimePicker
    Friend WithEvents dtpBorrowDate As Guna.UI2.WinForms.Guna2DateTimePicker
End Class
