<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDashboard
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.Guna2Elipse1 = New Guna.UI2.WinForms.Guna2Elipse(Me.components)
        Me.pnlSidebar = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblAppTitle = New System.Windows.Forms.Label()
        Me.btnMenuOverview = New Guna.UI2.WinForms.Guna2Button()
        Me.btnMenuBooks = New Guna.UI2.WinForms.Guna2Button()
        Me.btnMenuStudents = New Guna.UI2.WinForms.Guna2Button()
        Me.btnMenuTransactions = New Guna.UI2.WinForms.Guna2Button()
        Me.btnLogout = New Guna.UI2.WinForms.Guna2Button()
        Me.pnlHeader = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblWelcome = New System.Windows.Forms.Label()
        Me.ctrlClose = New Guna.UI2.WinForms.Guna2ControlBox()
        Me.ctrlMinimize = New Guna.UI2.WinForms.Guna2ControlBox()
        Me.pnlMainContent = New System.Windows.Forms.Panel()
        Me.pnlOverview = New System.Windows.Forms.Panel()
        Me.lblOverviewTitle = New System.Windows.Forms.Label()
        Me.cardBooks = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblCardBooksTitle = New System.Windows.Forms.Label()
        Me.lblTotalBooksCount = New System.Windows.Forms.Label()
        Me.cardStudents = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblCardStudentsTitle = New System.Windows.Forms.Label()
        Me.lblTotalStudentsCount = New System.Windows.Forms.Label()
        Me.cardBorrows = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblCardBorrowsTitle = New System.Windows.Forms.Label()
        Me.lblActiveBorrowsCount = New System.Windows.Forms.Label()
        Me.pnlBooks = New System.Windows.Forms.Panel()
        Me.lblBooksTitle = New System.Windows.Forms.Label()
        Me.pnlBooksForm = New System.Windows.Forms.Panel()
        Me.lblBookISBN = New System.Windows.Forms.Label()
        Me.txtBookISBN = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblBookTitle = New System.Windows.Forms.Label()
        Me.txtBookTitle = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblBookAuthor = New System.Windows.Forms.Label()
        Me.txtBookAuthor = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblBookCategory = New System.Windows.Forms.Label()
        Me.cmbBookCategory = New System.Windows.Forms.ComboBox()
        Me.lblBookPublisher = New System.Windows.Forms.Label()
        Me.txtBookPublisher = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblBookYear = New System.Windows.Forms.Label()
        Me.txtBookYear = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnAddBook = New Guna.UI2.WinForms.Guna2Button()
        Me.dgvBooks = New System.Windows.Forms.DataGridView()
        Me.pnlStudents = New System.Windows.Forms.Panel()
        Me.lblStudentsTitle = New System.Windows.Forms.Label()
        Me.pnlStudentsForm = New System.Windows.Forms.Panel()
        Me.lblStudentNo = New System.Windows.Forms.Label()
        Me.txtStudentNo = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblStudentFirstName = New System.Windows.Forms.Label()
        Me.txtStudentFirstName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblStudentLastName = New System.Windows.Forms.Label()
        Me.txtStudentLastName = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblStudentEmail = New System.Windows.Forms.Label()
        Me.txtStudentEmail = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblStudentContact = New System.Windows.Forms.Label()
        Me.txtStudentContact = New Guna.UI2.WinForms.Guna2TextBox()
        Me.lblStudentCourse = New System.Windows.Forms.Label()
        Me.txtStudentCourse = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnAddStudent = New Guna.UI2.WinForms.Guna2Button()
        Me.dgvStudents = New System.Windows.Forms.DataGridView()
        Me.pnlTransactions = New System.Windows.Forms.Panel()
        Me.lblTransactionsTitle = New System.Windows.Forms.Label()
        Me.pnlTransactionsForm = New System.Windows.Forms.Panel()
        Me.lblSelectStudent = New System.Windows.Forms.Label()
        Me.cmbSelectStudent = New System.Windows.Forms.ComboBox()
        Me.lblSelectBookCopy = New System.Windows.Forms.Label()
        Me.cmbSelectBookCopy = New System.Windows.Forms.ComboBox()
        Me.lblDueDate = New System.Windows.Forms.Label()
        Me.dtpDueDate = New Guna.UI2.WinForms.Guna2DateTimePicker()
        Me.btnIssueBook = New Guna.UI2.WinForms.Guna2Button()
        Me.btnReturnBook = New Guna.UI2.WinForms.Guna2Button()
        Me.lblTransGridHeader = New System.Windows.Forms.Label()
        Me.dgvTransactions = New System.Windows.Forms.DataGridView()
        Me.Guna2AnimateWindow1 = New Guna.UI2.WinForms.Guna2AnimateWindow(Me.components)
        Me.Guna2DragControl1 = New Guna.UI2.WinForms.Guna2DragControl(Me.components)
        Me.pnlSidebar.SuspendLayout()
        Me.pnlHeader.SuspendLayout()
        Me.pnlMainContent.SuspendLayout()
        Me.pnlOverview.SuspendLayout()
        Me.cardBooks.SuspendLayout()
        Me.cardStudents.SuspendLayout()
        Me.cardBorrows.SuspendLayout()
        Me.pnlBooks.SuspendLayout()
        Me.pnlBooksForm.SuspendLayout()
        CType(Me.dgvBooks, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlStudents.SuspendLayout()
        Me.pnlStudentsForm.SuspendLayout()
        CType(Me.dgvStudents, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlTransactions.SuspendLayout()
        Me.pnlTransactionsForm.SuspendLayout()
        CType(Me.dgvTransactions, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Guna2Elipse1
        '
        Me.Guna2Elipse1.BorderRadius = 15
        Me.Guna2Elipse1.TargetControl = Me
        '
        'pnlSidebar
        '
        Me.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.pnlSidebar.Controls.Add(Me.lblAppTitle)
        Me.pnlSidebar.Controls.Add(Me.btnMenuOverview)
        Me.pnlSidebar.Controls.Add(Me.btnMenuBooks)
        Me.pnlSidebar.Controls.Add(Me.btnMenuStudents)
        Me.pnlSidebar.Controls.Add(Me.btnMenuTransactions)
        Me.pnlSidebar.Controls.Add(Me.btnLogout)
        Me.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlSidebar.Location = New System.Drawing.Point(0, 0)
        Me.pnlSidebar.Name = "pnlSidebar"
        Me.pnlSidebar.ShadowDecoration.Parent = Me.pnlSidebar
        Me.pnlSidebar.Size = New System.Drawing.Size(220, 700)
        Me.pnlSidebar.TabIndex = 0
        '
        'lblAppTitle
        '
        Me.lblAppTitle.AutoSize = True
        Me.lblAppTitle.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblAppTitle.ForeColor = System.Drawing.Color.White
        Me.lblAppTitle.Location = New System.Drawing.Point(12, 25)
        Me.lblAppTitle.Name = "lblAppTitle"
        Me.lblAppTitle.Size = New System.Drawing.Size(190, 30)
        Me.lblAppTitle.TabIndex = 0
        Me.lblAppTitle.Text = "ICCT Library LMS"
        '
        'btnMenuOverview
        '
        Me.btnMenuOverview.BorderRadius = 5
        Me.btnMenuOverview.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton
        Me.btnMenuOverview.Checked = True
        Me.btnMenuOverview.CheckedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(8, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnMenuOverview.CheckedState.ForeColor = System.Drawing.Color.White
        Me.btnMenuOverview.CheckedState.Parent = Me.btnMenuOverview
        Me.btnMenuOverview.CustomImages.Parent = Me.btnMenuOverview
        Me.btnMenuOverview.FillColor = System.Drawing.Color.Transparent
        Me.btnMenuOverview.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.btnMenuOverview.ForeColor = System.Drawing.Color.LightGray
        Me.btnMenuOverview.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.btnMenuOverview.HoverState.Parent = Me.btnMenuOverview
        Me.btnMenuOverview.Location = New System.Drawing.Point(10, 110)
        Me.btnMenuOverview.Name = "btnMenuOverview"
        Me.btnMenuOverview.ShadowDecoration.Parent = Me.btnMenuOverview
        Me.btnMenuOverview.Size = New System.Drawing.Size(200, 45)
        Me.btnMenuOverview.TabIndex = 1
        Me.btnMenuOverview.Text = "Dashboard"
        Me.btnMenuOverview.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'btnMenuBooks
        '
        Me.btnMenuBooks.BorderRadius = 5
        Me.btnMenuBooks.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton
        Me.btnMenuBooks.CheckedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(8, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnMenuBooks.CheckedState.ForeColor = System.Drawing.Color.White
        Me.btnMenuBooks.CheckedState.Parent = Me.btnMenuBooks
        Me.btnMenuBooks.CustomImages.Parent = Me.btnMenuBooks
        Me.btnMenuBooks.FillColor = System.Drawing.Color.Transparent
        Me.btnMenuBooks.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.btnMenuBooks.ForeColor = System.Drawing.Color.LightGray
        Me.btnMenuBooks.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.btnMenuBooks.HoverState.Parent = Me.btnMenuBooks
        Me.btnMenuBooks.Location = New System.Drawing.Point(10, 170)
        Me.btnMenuBooks.Name = "btnMenuBooks"
        Me.btnMenuBooks.ShadowDecoration.Parent = Me.btnMenuBooks
        Me.btnMenuBooks.Size = New System.Drawing.Size(200, 45)
        Me.btnMenuBooks.TabIndex = 2
        Me.btnMenuBooks.Text = "Books Catalog"
        Me.btnMenuBooks.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'btnMenuStudents
        '
        Me.btnMenuStudents.BorderRadius = 5
        Me.btnMenuStudents.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton
        Me.btnMenuStudents.CheckedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(8, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnMenuStudents.CheckedState.ForeColor = System.Drawing.Color.White
        Me.btnMenuStudents.CheckedState.Parent = Me.btnMenuStudents
        Me.btnMenuStudents.CustomImages.Parent = Me.btnMenuStudents
        Me.btnMenuStudents.FillColor = System.Drawing.Color.Transparent
        Me.btnMenuStudents.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.btnMenuStudents.ForeColor = System.Drawing.Color.LightGray
        Me.btnMenuStudents.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.btnMenuStudents.HoverState.Parent = Me.btnMenuStudents
        Me.btnMenuStudents.Location = New System.Drawing.Point(10, 230)
        Me.btnMenuStudents.Name = "btnMenuStudents"
        Me.btnMenuStudents.ShadowDecoration.Parent = Me.btnMenuStudents
        Me.btnMenuStudents.Size = New System.Drawing.Size(200, 45)
        Me.btnMenuStudents.TabIndex = 3
        Me.btnMenuStudents.Text = "Students List"
        Me.btnMenuStudents.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'btnMenuTransactions
        '
        Me.btnMenuTransactions.BorderRadius = 5
        Me.btnMenuTransactions.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton
        Me.btnMenuTransactions.CheckedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(8, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnMenuTransactions.CheckedState.ForeColor = System.Drawing.Color.White
        Me.btnMenuTransactions.CheckedState.Parent = Me.btnMenuTransactions
        Me.btnMenuTransactions.CustomImages.Parent = Me.btnMenuTransactions
        Me.btnMenuTransactions.FillColor = System.Drawing.Color.Transparent
        Me.btnMenuTransactions.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.btnMenuTransactions.ForeColor = System.Drawing.Color.LightGray
        Me.btnMenuTransactions.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.btnMenuTransactions.HoverState.Parent = Me.btnMenuTransactions
        Me.btnMenuTransactions.Location = New System.Drawing.Point(10, 290)
        Me.btnMenuTransactions.Name = "btnMenuTransactions"
        Me.btnMenuTransactions.ShadowDecoration.Parent = Me.btnMenuTransactions
        Me.btnMenuTransactions.Size = New System.Drawing.Size(200, 45)
        Me.btnMenuTransactions.TabIndex = 4
        Me.btnMenuTransactions.Text = "Borrow / Return"
        Me.btnMenuTransactions.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'btnLogout
        '
        Me.btnLogout.BorderRadius = 5
        Me.btnLogout.CheckedState.Parent = Me.btnLogout
        Me.btnLogout.CustomImages.Parent = Me.btnLogout
        Me.btnLogout.FillColor = System.Drawing.Color.Transparent
        Me.btnLogout.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.btnLogout.ForeColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(8, Byte), Integer))
        Me.btnLogout.HoverState.FillColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.btnLogout.HoverState.Parent = Me.btnLogout
        Me.btnLogout.Location = New System.Drawing.Point(10, 630)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.ShadowDecoration.Parent = Me.btnLogout
        Me.btnLogout.Size = New System.Drawing.Size(200, 45)
        Me.btnLogout.TabIndex = 5
        Me.btnLogout.Text = "Logout"
        Me.btnLogout.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.White
        Me.pnlHeader.Controls.Add(Me.lblWelcome)
        Me.pnlHeader.Controls.Add(Me.ctrlClose)
        Me.pnlHeader.Controls.Add(Me.ctrlMinimize)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(220, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.ShadowDecoration.Parent = Me.pnlHeader
        Me.pnlHeader.Size = New System.Drawing.Size(980, 60)
        Me.pnlHeader.TabIndex = 1
        '
        'lblWelcome
        '
        Me.lblWelcome.AutoSize = True
        Me.lblWelcome.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.lblWelcome.Location = New System.Drawing.Point(20, 20)
        Me.lblWelcome.Name = "lblWelcome"
        Me.lblWelcome.Size = New System.Drawing.Size(188, 21)
        Me.lblWelcome.TabIndex = 0
        Me.lblWelcome.Text = "Welcome, Administrator"
        '
        'ctrlClose
        '
        Me.ctrlClose.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ctrlClose.Animated = True
        Me.ctrlClose.FillColor = System.Drawing.Color.White
        Me.ctrlClose.HoverState.FillColor = System.Drawing.Color.Red
        Me.ctrlClose.HoverState.IconColor = System.Drawing.Color.White
        Me.ctrlClose.HoverState.Parent = Me.ctrlClose
        Me.ctrlClose.IconColor = System.Drawing.Color.Gray
        Me.ctrlClose.Location = New System.Drawing.Point(935, 10)
        Me.ctrlClose.Name = "ctrlClose"
        Me.ctrlClose.ShadowDecoration.Parent = Me.ctrlClose
        Me.ctrlClose.Size = New System.Drawing.Size(35, 30)
        Me.ctrlClose.TabIndex = 2
        '
        'ctrlMinimize
        '
        Me.ctrlMinimize.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ctrlMinimize.Animated = True
        Me.ctrlMinimize.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.MinimizeBox
        Me.ctrlMinimize.FillColor = System.Drawing.Color.White
        Me.ctrlMinimize.HoverState.Parent = Me.ctrlMinimize
        Me.ctrlMinimize.IconColor = System.Drawing.Color.Gray
        Me.ctrlMinimize.Location = New System.Drawing.Point(895, 10)
        Me.ctrlMinimize.Name = "ctrlMinimize"
        Me.ctrlMinimize.ShadowDecoration.Parent = Me.ctrlMinimize
        Me.ctrlMinimize.Size = New System.Drawing.Size(35, 30)
        Me.ctrlMinimize.TabIndex = 1
        '
        'pnlMainContent
        '
        Me.pnlMainContent.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.pnlMainContent.Controls.Add(Me.pnlOverview)
        Me.pnlMainContent.Controls.Add(Me.pnlBooks)
        Me.pnlMainContent.Controls.Add(Me.pnlStudents)
        Me.pnlMainContent.Controls.Add(Me.pnlTransactions)
        Me.pnlMainContent.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlMainContent.Location = New System.Drawing.Point(220, 60)
        Me.pnlMainContent.Name = "pnlMainContent"
        Me.pnlMainContent.Size = New System.Drawing.Size(980, 640)
        Me.pnlMainContent.TabIndex = 2
        '
        'pnlOverview
        '
        Me.pnlOverview.Controls.Add(Me.lblOverviewTitle)
        Me.pnlOverview.Controls.Add(Me.cardBooks)
        Me.pnlOverview.Controls.Add(Me.cardStudents)
        Me.pnlOverview.Controls.Add(Me.cardBorrows)
        Me.pnlOverview.Location = New System.Drawing.Point(6, 6)
        Me.pnlOverview.Name = "pnlOverview"
        Me.pnlOverview.Size = New System.Drawing.Size(968, 628)
        Me.pnlOverview.TabIndex = 0
        '
        'lblOverviewTitle
        '
        Me.lblOverviewTitle.AutoSize = True
        Me.lblOverviewTitle.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblOverviewTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.lblOverviewTitle.Location = New System.Drawing.Point(24, 20)
        Me.lblOverviewTitle.Name = "lblOverviewTitle"
        Me.lblOverviewTitle.Size = New System.Drawing.Size(252, 32)
        Me.lblOverviewTitle.TabIndex = 0
        Me.lblOverviewTitle.Text = "Dashboard Overview"
        '
        'cardBooks
        '
        Me.cardBooks.BackColor = System.Drawing.Color.Transparent
        Me.cardBooks.BorderRadius = 10
        Me.cardBooks.Controls.Add(Me.lblCardBooksTitle)
        Me.cardBooks.Controls.Add(Me.lblTotalBooksCount)
        Me.cardBooks.FillColor = System.Drawing.Color.White
        Me.cardBooks.Location = New System.Drawing.Point(30, 80)
        Me.cardBooks.Name = "cardBooks"
        Me.cardBooks.ShadowDecoration.BorderRadius = 10
        Me.cardBooks.ShadowDecoration.Enabled = True
        Me.cardBooks.ShadowDecoration.Parent = Me.cardBooks
        Me.cardBooks.Size = New System.Drawing.Size(260, 130)
        Me.cardBooks.TabIndex = 1
        '
        'lblCardBooksTitle
        '
        Me.lblCardBooksTitle.AutoSize = True
        Me.lblCardBooksTitle.BackColor = System.Drawing.Color.Transparent
        Me.lblCardBooksTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblCardBooksTitle.ForeColor = System.Drawing.Color.Gray
        Me.lblCardBooksTitle.Location = New System.Drawing.Point(15, 15)
        Me.lblCardBooksTitle.Name = "lblCardBooksTitle"
        Me.lblCardBooksTitle.Size = New System.Drawing.Size(94, 21)
        Me.lblCardBooksTitle.TabIndex = 0
        Me.lblCardBooksTitle.Text = "Total Books"
        '
        'lblTotalBooksCount
        '
        Me.lblTotalBooksCount.AutoSize = True
        Me.lblTotalBooksCount.BackColor = System.Drawing.Color.Transparent
        Me.lblTotalBooksCount.Font = New System.Drawing.Font("Segoe UI", 28.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalBooksCount.ForeColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.lblTotalBooksCount.Location = New System.Drawing.Point(15, 50)
        Me.lblTotalBooksCount.Name = "lblTotalBooksCount"
        Me.lblTotalBooksCount.Size = New System.Drawing.Size(44, 51)
        Me.lblTotalBooksCount.TabIndex = 1
        Me.lblTotalBooksCount.Text = "0"
        '
        'cardStudents
        '
        Me.cardStudents.BackColor = System.Drawing.Color.Transparent
        Me.cardStudents.BorderRadius = 10
        Me.cardStudents.Controls.Add(Me.lblCardStudentsTitle)
        Me.cardStudents.Controls.Add(Me.lblTotalStudentsCount)
        Me.cardStudents.FillColor = System.Drawing.Color.White
        Me.cardStudents.Location = New System.Drawing.Point(320, 80)
        Me.cardStudents.Name = "cardStudents"
        Me.cardStudents.ShadowDecoration.BorderRadius = 10
        Me.cardStudents.ShadowDecoration.Enabled = True
        Me.cardStudents.ShadowDecoration.Parent = Me.cardStudents
        Me.cardStudents.Size = New System.Drawing.Size(260, 130)
        Me.cardStudents.TabIndex = 2
        '
        'lblCardStudentsTitle
        '
        Me.lblCardStudentsTitle.AutoSize = True
        Me.lblCardStudentsTitle.BackColor = System.Drawing.Color.Transparent
        Me.lblCardStudentsTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblCardStudentsTitle.ForeColor = System.Drawing.Color.Gray
        Me.lblCardStudentsTitle.Location = New System.Drawing.Point(15, 15)
        Me.lblCardStudentsTitle.Name = "lblCardStudentsTitle"
        Me.lblCardStudentsTitle.Size = New System.Drawing.Size(159, 21)
        Me.lblCardStudentsTitle.TabIndex = 0
        Me.lblCardStudentsTitle.Text = "Registered Students"
        '
        'lblTotalStudentsCount
        '
        Me.lblTotalStudentsCount.AutoSize = True
        Me.lblTotalStudentsCount.BackColor = System.Drawing.Color.Transparent
        Me.lblTotalStudentsCount.Font = New System.Drawing.Font("Segoe UI", 28.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalStudentsCount.ForeColor = System.Drawing.Color.FromArgb(CType(CType(8, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblTotalStudentsCount.Location = New System.Drawing.Point(15, 50)
        Me.lblTotalStudentsCount.Name = "lblTotalStudentsCount"
        Me.lblTotalStudentsCount.Size = New System.Drawing.Size(44, 51)
        Me.lblTotalStudentsCount.TabIndex = 1
        Me.lblTotalStudentsCount.Text = "0"
        '
        'cardBorrows
        '
        Me.cardBorrows.BackColor = System.Drawing.Color.Transparent
        Me.cardBorrows.BorderRadius = 10
        Me.cardBorrows.Controls.Add(Me.lblCardBorrowsTitle)
        Me.cardBorrows.Controls.Add(Me.lblActiveBorrowsCount)
        Me.cardBorrows.FillColor = System.Drawing.Color.White
        Me.cardBorrows.Location = New System.Drawing.Point(610, 80)
        Me.cardBorrows.Name = "cardBorrows"
        Me.cardBorrows.ShadowDecoration.BorderRadius = 10
        Me.cardBorrows.ShadowDecoration.Enabled = True
        Me.cardBorrows.ShadowDecoration.Parent = Me.cardBorrows
        Me.cardBorrows.Size = New System.Drawing.Size(260, 130)
        Me.cardBorrows.TabIndex = 3
        '
        'lblCardBorrowsTitle
        '
        Me.lblCardBorrowsTitle.AutoSize = True
        Me.lblCardBorrowsTitle.BackColor = System.Drawing.Color.Transparent
        Me.lblCardBorrowsTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblCardBorrowsTitle.ForeColor = System.Drawing.Color.Gray
        Me.lblCardBorrowsTitle.Location = New System.Drawing.Point(15, 15)
        Me.lblCardBorrowsTitle.Name = "lblCardBorrowsTitle"
        Me.lblCardBorrowsTitle.Size = New System.Drawing.Size(133, 21)
        Me.lblCardBorrowsTitle.TabIndex = 0
        Me.lblCardBorrowsTitle.Text = "Active Borrowed"
        '
        'lblActiveBorrowsCount
        '
        Me.lblActiveBorrowsCount.AutoSize = True
        Me.lblActiveBorrowsCount.BackColor = System.Drawing.Color.Transparent
        Me.lblActiveBorrowsCount.Font = New System.Drawing.Font("Segoe UI", 28.0!, System.Drawing.FontStyle.Bold)
        Me.lblActiveBorrowsCount.ForeColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(8, Byte), Integer))
        Me.lblActiveBorrowsCount.Location = New System.Drawing.Point(15, 50)
        Me.lblActiveBorrowsCount.Name = "lblActiveBorrowsCount"
        Me.lblActiveBorrowsCount.Size = New System.Drawing.Size(44, 51)
        Me.lblActiveBorrowsCount.TabIndex = 1
        Me.lblActiveBorrowsCount.Text = "0"
        '
        'pnlBooks
        '
        Me.pnlBooks.Controls.Add(Me.lblBooksTitle)
        Me.pnlBooks.Controls.Add(Me.pnlBooksForm)
        Me.pnlBooks.Controls.Add(Me.dgvBooks)
        Me.pnlBooks.Location = New System.Drawing.Point(6, 6)
        Me.pnlBooks.Name = "pnlBooks"
        Me.pnlBooks.Size = New System.Drawing.Size(968, 628)
        Me.pnlBooks.TabIndex = 1
        '
        'lblBooksTitle
        '
        Me.lblBooksTitle.AutoSize = True
        Me.lblBooksTitle.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblBooksTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.lblBooksTitle.Location = New System.Drawing.Point(24, 20)
        Me.lblBooksTitle.Name = "lblBooksTitle"
        Me.lblBooksTitle.Size = New System.Drawing.Size(228, 32)
        Me.lblBooksTitle.TabIndex = 0
        Me.lblBooksTitle.Text = "Books Information"
        '
        'pnlBooksForm
        '
        Me.pnlBooksForm.BackColor = System.Drawing.Color.White
        Me.pnlBooksForm.Controls.Add(Me.lblBookISBN)
        Me.pnlBooksForm.Controls.Add(Me.txtBookISBN)
        Me.pnlBooksForm.Controls.Add(Me.lblBookTitle)
        Me.pnlBooksForm.Controls.Add(Me.txtBookTitle)
        Me.pnlBooksForm.Controls.Add(Me.lblBookAuthor)
        Me.pnlBooksForm.Controls.Add(Me.txtBookAuthor)
        Me.pnlBooksForm.Controls.Add(Me.lblBookCategory)
        Me.pnlBooksForm.Controls.Add(Me.cmbBookCategory)
        Me.pnlBooksForm.Controls.Add(Me.lblBookPublisher)
        Me.pnlBooksForm.Controls.Add(Me.txtBookPublisher)
        Me.pnlBooksForm.Controls.Add(Me.lblBookYear)
        Me.pnlBooksForm.Controls.Add(Me.txtBookYear)
        Me.pnlBooksForm.Controls.Add(Me.btnAddBook)
        Me.pnlBooksForm.Location = New System.Drawing.Point(30, 70)
        Me.pnlBooksForm.Name = "pnlBooksForm"
        Me.pnlBooksForm.Size = New System.Drawing.Size(320, 530)
        Me.pnlBooksForm.TabIndex = 1
        '
        'lblBookISBN
        '
        Me.lblBookISBN.AutoSize = True
        Me.lblBookISBN.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblBookISBN.Location = New System.Drawing.Point(15, 15)
        Me.lblBookISBN.Name = "lblBookISBN"
        Me.lblBookISBN.Size = New System.Drawing.Size(37, 17)
        Me.lblBookISBN.TabIndex = 0
        Me.lblBookISBN.Text = "ISBN"
        '
        'txtBookISBN
        '
        Me.txtBookISBN.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtBookISBN.DefaultText = ""
        Me.txtBookISBN.DisabledState.Parent = Me.txtBookISBN
        Me.txtBookISBN.FocusedState.Parent = Me.txtBookISBN
        Me.txtBookISBN.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtBookISBN.HoverState.Parent = Me.txtBookISBN
        Me.txtBookISBN.Location = New System.Drawing.Point(15, 35)
        Me.txtBookISBN.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.txtBookISBN.Name = "txtBookISBN"
        Me.txtBookISBN.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtBookISBN.PlaceholderText = ""
        Me.txtBookISBN.SelectedText = ""
        Me.txtBookISBN.ShadowDecoration.Parent = Me.txtBookISBN
        Me.txtBookISBN.Size = New System.Drawing.Size(290, 30)
        Me.txtBookISBN.TabIndex = 1
        '
        'lblBookTitle
        '
        Me.lblBookTitle.AutoSize = True
        Me.lblBookTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblBookTitle.Location = New System.Drawing.Point(15, 80)
        Me.lblBookTitle.Name = "lblBookTitle"
        Me.lblBookTitle.Size = New System.Drawing.Size(33, 17)
        Me.lblBookTitle.TabIndex = 2
        Me.lblBookTitle.Text = "Title"
        '
        'txtBookTitle
        '
        Me.txtBookTitle.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtBookTitle.DefaultText = ""
        Me.txtBookTitle.DisabledState.Parent = Me.txtBookTitle
        Me.txtBookTitle.FocusedState.Parent = Me.txtBookTitle
        Me.txtBookTitle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtBookTitle.HoverState.Parent = Me.txtBookTitle
        Me.txtBookTitle.Location = New System.Drawing.Point(15, 100)
        Me.txtBookTitle.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.txtBookTitle.Name = "txtBookTitle"
        Me.txtBookTitle.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtBookTitle.PlaceholderText = ""
        Me.txtBookTitle.SelectedText = ""
        Me.txtBookTitle.ShadowDecoration.Parent = Me.txtBookTitle
        Me.txtBookTitle.Size = New System.Drawing.Size(290, 30)
        Me.txtBookTitle.TabIndex = 3
        '
        'lblBookAuthor
        '
        Me.lblBookAuthor.AutoSize = True
        Me.lblBookAuthor.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblBookAuthor.Location = New System.Drawing.Point(15, 145)
        Me.lblBookAuthor.Name = "lblBookAuthor"
        Me.lblBookAuthor.Size = New System.Drawing.Size(51, 17)
        Me.lblBookAuthor.TabIndex = 4
        Me.lblBookAuthor.Text = "Author"
        '
        'txtBookAuthor
        '
        Me.txtBookAuthor.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtBookAuthor.DefaultText = ""
        Me.txtBookAuthor.DisabledState.Parent = Me.txtBookAuthor
        Me.txtBookAuthor.FocusedState.Parent = Me.txtBookAuthor
        Me.txtBookAuthor.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtBookAuthor.HoverState.Parent = Me.txtBookAuthor
        Me.txtBookAuthor.Location = New System.Drawing.Point(15, 165)
        Me.txtBookAuthor.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.txtBookAuthor.Name = "txtBookAuthor"
        Me.txtBookAuthor.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtBookAuthor.PlaceholderText = ""
        Me.txtBookAuthor.SelectedText = ""
        Me.txtBookAuthor.ShadowDecoration.Parent = Me.txtBookAuthor
        Me.txtBookAuthor.Size = New System.Drawing.Size(290, 30)
        Me.txtBookAuthor.TabIndex = 5
        '
        'lblBookCategory
        '
        Me.lblBookCategory.AutoSize = True
        Me.lblBookCategory.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblBookCategory.Location = New System.Drawing.Point(15, 210)
        Me.lblBookCategory.Name = "lblBookCategory"
        Me.lblBookCategory.Size = New System.Drawing.Size(64, 17)
        Me.lblBookCategory.TabIndex = 6
        Me.lblBookCategory.Text = "Category"
        '
        'cmbBookCategory
        '
        Me.cmbBookCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbBookCategory.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbBookCategory.Location = New System.Drawing.Point(15, 230)
        Me.cmbBookCategory.Name = "cmbBookCategory"
        Me.cmbBookCategory.Size = New System.Drawing.Size(290, 25)
        Me.cmbBookCategory.TabIndex = 7
        '
        'lblBookPublisher
        '
        Me.lblBookPublisher.AutoSize = True
        Me.lblBookPublisher.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblBookPublisher.Location = New System.Drawing.Point(15, 275)
        Me.lblBookPublisher.Name = "lblBookPublisher"
        Me.lblBookPublisher.Size = New System.Drawing.Size(64, 17)
        Me.lblBookPublisher.TabIndex = 8
        Me.lblBookPublisher.Text = "Publisher"
        '
        'txtBookPublisher
        '
        Me.txtBookPublisher.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtBookPublisher.DefaultText = ""
        Me.txtBookPublisher.DisabledState.Parent = Me.txtBookPublisher
        Me.txtBookPublisher.FocusedState.Parent = Me.txtBookPublisher
        Me.txtBookPublisher.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtBookPublisher.HoverState.Parent = Me.txtBookPublisher
        Me.txtBookPublisher.Location = New System.Drawing.Point(15, 295)
        Me.txtBookPublisher.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.txtBookPublisher.Name = "txtBookPublisher"
        Me.txtBookPublisher.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtBookPublisher.PlaceholderText = ""
        Me.txtBookPublisher.SelectedText = ""
        Me.txtBookPublisher.ShadowDecoration.Parent = Me.txtBookPublisher
        Me.txtBookPublisher.Size = New System.Drawing.Size(290, 30)
        Me.txtBookPublisher.TabIndex = 9
        '
        'lblBookYear
        '
        Me.lblBookYear.AutoSize = True
        Me.lblBookYear.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblBookYear.Location = New System.Drawing.Point(15, 340)
        Me.lblBookYear.Name = "lblBookYear"
        Me.lblBookYear.Size = New System.Drawing.Size(82, 17)
        Me.lblBookYear.TabIndex = 10
        Me.lblBookYear.Text = "Publish Year"
        '
        'txtBookYear
        '
        Me.txtBookYear.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtBookYear.DefaultText = ""
        Me.txtBookYear.DisabledState.Parent = Me.txtBookYear
        Me.txtBookYear.FocusedState.Parent = Me.txtBookYear
        Me.txtBookYear.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtBookYear.HoverState.Parent = Me.txtBookYear
        Me.txtBookYear.Location = New System.Drawing.Point(15, 360)
        Me.txtBookYear.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.txtBookYear.Name = "txtBookYear"
        Me.txtBookYear.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtBookYear.PlaceholderText = ""
        Me.txtBookYear.SelectedText = ""
        Me.txtBookYear.ShadowDecoration.Parent = Me.txtBookYear
        Me.txtBookYear.Size = New System.Drawing.Size(290, 30)
        Me.txtBookYear.TabIndex = 11
        '
        'btnAddBook
        '
        Me.btnAddBook.BorderRadius = 5
        Me.btnAddBook.CheckedState.Parent = Me.btnAddBook
        Me.btnAddBook.CustomImages.Parent = Me.btnAddBook
        Me.btnAddBook.FillColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnAddBook.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnAddBook.ForeColor = System.Drawing.Color.White
        Me.btnAddBook.HoverState.Parent = Me.btnAddBook
        Me.btnAddBook.Location = New System.Drawing.Point(15, 420)
        Me.btnAddBook.Name = "btnAddBook"
        Me.btnAddBook.ShadowDecoration.Parent = Me.btnAddBook
        Me.btnAddBook.Size = New System.Drawing.Size(290, 40)
        Me.btnAddBook.TabIndex = 12
        Me.btnAddBook.Text = "Register Book"
        '
        'dgvBooks
        '
        Me.dgvBooks.AllowUserToAddRows = False
        Me.dgvBooks.AllowUserToDeleteRows = False
        Me.dgvBooks.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvBooks.BackgroundColor = System.Drawing.Color.White
        Me.dgvBooks.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.dgvBooks.GridColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.dgvBooks.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvBooks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvBooks.Location = New System.Drawing.Point(370, 70)
        Me.dgvBooks.Name = "dgvBooks"
        Me.dgvBooks.ReadOnly = True
        Me.dgvBooks.RowHeadersVisible = False
        Me.dgvBooks.EnableHeadersVisualStyles = False
        Me.dgvBooks.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.dgvBooks.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.dgvBooks.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White
        Me.dgvBooks.ColumnHeadersDefaultCellStyle.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.dgvBooks.ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.dgvBooks.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(8, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvBooks.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White
        Me.dgvBooks.DefaultCellStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dgvBooks.DefaultCellStyle.Padding = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.dgvBooks.Size = New System.Drawing.Size(570, 530)
        Me.dgvBooks.TabIndex = 2
        '
        'pnlStudents
        '
        Me.pnlStudents.Controls.Add(Me.lblStudentsTitle)
        Me.pnlStudents.Controls.Add(Me.pnlStudentsForm)
        Me.pnlStudents.Controls.Add(Me.dgvStudents)
        Me.pnlStudents.Location = New System.Drawing.Point(6, 6)
        Me.pnlStudents.Name = "pnlStudents"
        Me.pnlStudents.Size = New System.Drawing.Size(968, 628)
        Me.pnlStudents.TabIndex = 2
        '
        'lblStudentsTitle
        '
        Me.lblStudentsTitle.AutoSize = True
        Me.lblStudentsTitle.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblStudentsTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.lblStudentsTitle.Location = New System.Drawing.Point(24, 20)
        Me.lblStudentsTitle.Name = "lblStudentsTitle"
        Me.lblStudentsTitle.Size = New System.Drawing.Size(228, 32)
        Me.lblStudentsTitle.TabIndex = 0
        Me.lblStudentsTitle.Text = "Students Directory"
        '
        'pnlStudentsForm
        '
        Me.pnlStudentsForm.BackColor = System.Drawing.Color.White
        Me.pnlStudentsForm.Controls.Add(Me.lblStudentNo)
        Me.pnlStudentsForm.Controls.Add(Me.txtStudentNo)
        Me.pnlStudentsForm.Controls.Add(Me.lblStudentFirstName)
        Me.pnlStudentsForm.Controls.Add(Me.txtStudentFirstName)
        Me.pnlStudentsForm.Controls.Add(Me.lblStudentLastName)
        Me.pnlStudentsForm.Controls.Add(Me.txtStudentLastName)
        Me.pnlStudentsForm.Controls.Add(Me.lblStudentEmail)
        Me.pnlStudentsForm.Controls.Add(Me.txtStudentEmail)
        Me.pnlStudentsForm.Controls.Add(Me.lblStudentContact)
        Me.pnlStudentsForm.Controls.Add(Me.txtStudentContact)
        Me.pnlStudentsForm.Controls.Add(Me.lblStudentCourse)
        Me.pnlStudentsForm.Controls.Add(Me.txtStudentCourse)
        Me.pnlStudentsForm.Controls.Add(Me.btnAddStudent)
        Me.pnlStudentsForm.Location = New System.Drawing.Point(30, 70)
        Me.pnlStudentsForm.Name = "pnlStudentsForm"
        Me.pnlStudentsForm.Size = New System.Drawing.Size(320, 530)
        Me.pnlStudentsForm.TabIndex = 1
        '
        'lblStudentNo
        '
        Me.lblStudentNo.AutoSize = True
        Me.lblStudentNo.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblStudentNo.Location = New System.Drawing.Point(15, 15)
        Me.lblStudentNo.Name = "lblStudentNo"
        Me.lblStudentNo.Size = New System.Drawing.Size(110, 17)
        Me.lblStudentNo.TabIndex = 0
        Me.lblStudentNo.Text = "Student Number"
        '
        'txtStudentNo
        '
        Me.txtStudentNo.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtStudentNo.DefaultText = ""
        Me.txtStudentNo.DisabledState.Parent = Me.txtStudentNo
        Me.txtStudentNo.FocusedState.Parent = Me.txtStudentNo
        Me.txtStudentNo.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtStudentNo.HoverState.Parent = Me.txtStudentNo
        Me.txtStudentNo.Location = New System.Drawing.Point(15, 35)
        Me.txtStudentNo.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.txtStudentNo.Name = "txtStudentNo"
        Me.txtStudentNo.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtStudentNo.PlaceholderText = ""
        Me.txtStudentNo.SelectedText = ""
        Me.txtStudentNo.ShadowDecoration.Parent = Me.txtStudentNo
        Me.txtStudentNo.Size = New System.Drawing.Size(290, 30)
        Me.txtStudentNo.TabIndex = 1
        '
        'lblStudentFirstName
        '
        Me.lblStudentFirstName.AutoSize = True
        Me.lblStudentFirstName.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblStudentFirstName.Location = New System.Drawing.Point(15, 80)
        Me.lblStudentFirstName.Name = "lblStudentFirstName"
        Me.lblStudentFirstName.Size = New System.Drawing.Size(74, 17)
        Me.lblStudentFirstName.TabIndex = 2
        Me.lblStudentFirstName.Text = "First Name"
        '
        'txtStudentFirstName
        '
        Me.txtStudentFirstName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtStudentFirstName.DefaultText = ""
        Me.txtStudentFirstName.DisabledState.Parent = Me.txtStudentFirstName
        Me.txtStudentFirstName.FocusedState.Parent = Me.txtStudentFirstName
        Me.txtStudentFirstName.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtStudentFirstName.HoverState.Parent = Me.txtStudentFirstName
        Me.txtStudentFirstName.Location = New System.Drawing.Point(15, 100)
        Me.txtStudentFirstName.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.txtStudentFirstName.Name = "txtStudentFirstName"
        Me.txtStudentFirstName.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtStudentFirstName.PlaceholderText = ""
        Me.txtStudentFirstName.SelectedText = ""
        Me.txtStudentFirstName.ShadowDecoration.Parent = Me.txtStudentFirstName
        Me.txtStudentFirstName.Size = New System.Drawing.Size(290, 30)
        Me.txtStudentFirstName.TabIndex = 3
        '
        'lblStudentLastName
        '
        Me.lblStudentLastName.AutoSize = True
        Me.lblStudentLastName.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblStudentLastName.Location = New System.Drawing.Point(15, 145)
        Me.lblStudentLastName.Name = "lblStudentLastName"
        Me.lblStudentLastName.Size = New System.Drawing.Size(72, 17)
        Me.lblStudentLastName.TabIndex = 4
        Me.lblStudentLastName.Text = "Last Name"
        '
        'txtStudentLastName
        '
        Me.txtStudentLastName.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtStudentLastName.DefaultText = ""
        Me.txtStudentLastName.DisabledState.Parent = Me.txtStudentLastName
        Me.txtStudentLastName.FocusedState.Parent = Me.txtStudentLastName
        Me.txtStudentLastName.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtStudentLastName.HoverState.Parent = Me.txtStudentLastName
        Me.txtStudentLastName.Location = New System.Drawing.Point(15, 165)
        Me.txtStudentLastName.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.txtStudentLastName.Name = "txtStudentLastName"
        Me.txtStudentLastName.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtStudentLastName.PlaceholderText = ""
        Me.txtStudentLastName.SelectedText = ""
        Me.txtStudentLastName.ShadowDecoration.Parent = Me.txtStudentLastName
        Me.txtStudentLastName.Size = New System.Drawing.Size(290, 30)
        Me.txtStudentLastName.TabIndex = 5
        '
        'lblStudentEmail
        '
        Me.lblStudentEmail.AutoSize = True
        Me.lblStudentEmail.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblStudentEmail.Location = New System.Drawing.Point(15, 210)
        Me.lblStudentEmail.Name = "lblStudentEmail"
        Me.lblStudentEmail.Size = New System.Drawing.Size(40, 17)
        Me.lblStudentEmail.TabIndex = 6
        Me.lblStudentEmail.Text = "Email"
        '
        'txtStudentEmail
        '
        Me.txtStudentEmail.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtStudentEmail.DefaultText = ""
        Me.txtStudentEmail.DisabledState.Parent = Me.txtStudentEmail
        Me.txtStudentEmail.FocusedState.Parent = Me.txtStudentEmail
        Me.txtStudentEmail.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtStudentEmail.HoverState.Parent = Me.txtStudentEmail
        Me.txtStudentEmail.Location = New System.Drawing.Point(15, 230)
        Me.txtStudentEmail.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.txtStudentEmail.Name = "txtStudentEmail"
        Me.txtStudentEmail.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtStudentEmail.PlaceholderText = ""
        Me.txtStudentEmail.SelectedText = ""
        Me.txtStudentEmail.ShadowDecoration.Parent = Me.txtStudentEmail
        Me.txtStudentEmail.Size = New System.Drawing.Size(290, 30)
        Me.txtStudentEmail.TabIndex = 7
        '
        'lblStudentContact
        '
        Me.lblStudentContact.AutoSize = True
        Me.lblStudentContact.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblStudentContact.Location = New System.Drawing.Point(15, 275)
        Me.lblStudentContact.Name = "lblStudentContact"
        Me.lblStudentContact.Size = New System.Drawing.Size(109, 17)
        Me.lblStudentContact.TabIndex = 8
        Me.lblStudentContact.Text = "Contact Number"
        '
        'txtStudentContact
        '
        Me.txtStudentContact.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtStudentContact.DefaultText = ""
        Me.txtStudentContact.DisabledState.Parent = Me.txtStudentContact
        Me.txtStudentContact.FocusedState.Parent = Me.txtStudentContact
        Me.txtStudentContact.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtStudentContact.HoverState.Parent = Me.txtStudentContact
        Me.txtStudentContact.Location = New System.Drawing.Point(15, 295)
        Me.txtStudentContact.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.txtStudentContact.Name = "txtStudentContact"
        Me.txtStudentContact.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtStudentContact.PlaceholderText = ""
        Me.txtStudentContact.SelectedText = ""
        Me.txtStudentContact.ShadowDecoration.Parent = Me.txtStudentContact
        Me.txtStudentContact.Size = New System.Drawing.Size(290, 30)
        Me.txtStudentContact.TabIndex = 9
        '
        'lblStudentCourse
        '
        Me.lblStudentCourse.AutoSize = True
        Me.lblStudentCourse.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblStudentCourse.Location = New System.Drawing.Point(15, 340)
        Me.lblStudentCourse.Name = "lblStudentCourse"
        Me.lblStudentCourse.Size = New System.Drawing.Size(50, 17)
        Me.lblStudentCourse.TabIndex = 10
        Me.lblStudentCourse.Text = "Course"
        '
        'txtStudentCourse
        '
        Me.txtStudentCourse.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtStudentCourse.DefaultText = ""
        Me.txtStudentCourse.DisabledState.Parent = Me.txtStudentCourse
        Me.txtStudentCourse.FocusedState.Parent = Me.txtStudentCourse
        Me.txtStudentCourse.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtStudentCourse.HoverState.Parent = Me.txtStudentCourse
        Me.txtStudentCourse.Location = New System.Drawing.Point(15, 360)
        Me.txtStudentCourse.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.txtStudentCourse.Name = "txtStudentCourse"
        Me.txtStudentCourse.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtStudentCourse.PlaceholderText = ""
        Me.txtStudentCourse.SelectedText = ""
        Me.txtStudentCourse.ShadowDecoration.Parent = Me.txtStudentCourse
        Me.txtStudentCourse.Size = New System.Drawing.Size(290, 30)
        Me.txtStudentCourse.TabIndex = 11
        '
        'btnAddStudent
        '
        Me.btnAddStudent.BorderRadius = 5
        Me.btnAddStudent.CheckedState.Parent = Me.btnAddStudent
        Me.btnAddStudent.CustomImages.Parent = Me.btnAddStudent
        Me.btnAddStudent.FillColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.btnAddStudent.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnAddStudent.ForeColor = System.Drawing.Color.White
        Me.btnAddStudent.HoverState.Parent = Me.btnAddStudent
        Me.btnAddStudent.Location = New System.Drawing.Point(15, 420)
        Me.btnAddStudent.Name = "btnAddStudent"
        Me.btnAddStudent.ShadowDecoration.Parent = Me.btnAddStudent
        Me.btnAddStudent.Size = New System.Drawing.Size(290, 40)
        Me.btnAddStudent.TabIndex = 12
        Me.btnAddStudent.Text = "Add Student"
        '
        'dgvStudents
        '
        Me.dgvStudents.AllowUserToAddRows = False
        Me.dgvStudents.AllowUserToDeleteRows = False
        Me.dgvStudents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvStudents.BackgroundColor = System.Drawing.Color.White
        Me.dgvStudents.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.dgvStudents.GridColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.dgvStudents.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvStudents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvStudents.Location = New System.Drawing.Point(370, 70)
        Me.dgvStudents.Name = "dgvStudents"
        Me.dgvStudents.ReadOnly = True
        Me.dgvStudents.RowHeadersVisible = False
        Me.dgvStudents.EnableHeadersVisualStyles = False
        Me.dgvStudents.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.dgvStudents.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.dgvStudents.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White
        Me.dgvStudents.ColumnHeadersDefaultCellStyle.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.dgvStudents.ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.dgvStudents.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(8, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvStudents.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White
        Me.dgvStudents.DefaultCellStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dgvStudents.DefaultCellStyle.Padding = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.dgvStudents.Size = New System.Drawing.Size(570, 530)
        Me.dgvStudents.TabIndex = 2
        '
        'pnlTransactions
        '
        Me.pnlTransactions.Controls.Add(Me.lblTransactionsTitle)
        Me.pnlTransactions.Controls.Add(Me.pnlTransactionsForm)
        Me.pnlTransactions.Controls.Add(Me.lblTransGridHeader)
        Me.pnlTransactions.Controls.Add(Me.dgvTransactions)
        Me.pnlTransactions.Location = New System.Drawing.Point(6, 6)
        Me.pnlTransactions.Name = "pnlTransactions"
        Me.pnlTransactions.Size = New System.Drawing.Size(968, 628)
        Me.pnlTransactions.TabIndex = 3
        '
        'lblTransactionsTitle
        '
        Me.lblTransactionsTitle.AutoSize = True
        Me.lblTransactionsTitle.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblTransactionsTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.lblTransactionsTitle.Location = New System.Drawing.Point(24, 20)
        Me.lblTransactionsTitle.Name = "lblTransactionsTitle"
        Me.lblTransactionsTitle.Size = New System.Drawing.Size(320, 32)
        Me.lblTransactionsTitle.TabIndex = 0
        Me.lblTransactionsTitle.Text = "Borrow & Return Processing"
        '
        'pnlTransactionsForm
        '
        Me.pnlTransactionsForm.BackColor = System.Drawing.Color.White
        Me.pnlTransactionsForm.Controls.Add(Me.lblSelectStudent)
        Me.pnlTransactionsForm.Controls.Add(Me.cmbSelectStudent)
        Me.pnlTransactionsForm.Controls.Add(Me.lblSelectBookCopy)
        Me.pnlTransactionsForm.Controls.Add(Me.cmbSelectBookCopy)
        Me.pnlTransactionsForm.Controls.Add(Me.lblDueDate)
        Me.pnlTransactionsForm.Controls.Add(Me.dtpDueDate)
        Me.pnlTransactionsForm.Controls.Add(Me.btnIssueBook)
        Me.pnlTransactionsForm.Controls.Add(Me.btnReturnBook)
        Me.pnlTransactionsForm.Location = New System.Drawing.Point(30, 70)
        Me.pnlTransactionsForm.Name = "pnlTransactionsForm"
        Me.pnlTransactionsForm.Size = New System.Drawing.Size(320, 530)
        Me.pnlTransactionsForm.TabIndex = 1
        '
        'lblSelectStudent
        '
        Me.lblSelectStudent.AutoSize = True
        Me.lblSelectStudent.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblSelectStudent.Location = New System.Drawing.Point(15, 20)
        Me.lblSelectStudent.Name = "lblSelectStudent"
        Me.lblSelectStudent.Size = New System.Drawing.Size(95, 17)
        Me.lblSelectStudent.TabIndex = 0
        Me.lblSelectStudent.Text = "Select Student"
        '
        'cmbSelectStudent
        '
        Me.cmbSelectStudent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSelectStudent.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbSelectStudent.Location = New System.Drawing.Point(15, 45)
        Me.cmbSelectStudent.Name = "cmbSelectStudent"
        Me.cmbSelectStudent.Size = New System.Drawing.Size(290, 25)
        Me.cmbSelectStudent.TabIndex = 1
        '
        'lblSelectBookCopy
        '
        Me.lblSelectBookCopy.AutoSize = True
        Me.lblSelectBookCopy.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblSelectBookCopy.Location = New System.Drawing.Point(15, 100)
        Me.lblSelectBookCopy.Name = "lblSelectBookCopy"
        Me.lblSelectBookCopy.Size = New System.Drawing.Size(171, 17)
        Me.lblSelectBookCopy.TabIndex = 2
        Me.lblSelectBookCopy.Text = "Select Available Book Copy"
        '
        'cmbSelectBookCopy
        '
        Me.cmbSelectBookCopy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSelectBookCopy.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.cmbSelectBookCopy.Location = New System.Drawing.Point(15, 125)
        Me.cmbSelectBookCopy.Name = "cmbSelectBookCopy"
        Me.cmbSelectBookCopy.Size = New System.Drawing.Size(290, 25)
        Me.cmbSelectBookCopy.TabIndex = 3
        '
        'lblDueDate
        '
        Me.lblDueDate.AutoSize = True
        Me.lblDueDate.Font = New System.Drawing.Font("Segoe UI Semibold", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblDueDate.Location = New System.Drawing.Point(15, 180)
        Me.lblDueDate.Name = "lblDueDate"
        Me.lblDueDate.Size = New System.Drawing.Size(64, 17)
        Me.lblDueDate.TabIndex = 4
        Me.lblDueDate.Text = "Due Date"
        '
        'dtpDueDate
        '
        Me.dtpDueDate.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.dtpDueDate.Location = New System.Drawing.Point(15, 205)
        Me.dtpDueDate.Name = "dtpDueDate"
        Me.dtpDueDate.Size = New System.Drawing.Size(290, 24)
        Me.dtpDueDate.TabIndex = 5
        '
        'btnIssueBook
        '
        Me.btnIssueBook.BorderRadius = 5
        Me.btnIssueBook.CheckedState.Parent = Me.btnIssueBook
        Me.btnIssueBook.CustomImages.Parent = Me.btnIssueBook
        Me.btnIssueBook.FillColor = System.Drawing.Color.FromArgb(CType(CType(8, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnIssueBook.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnIssueBook.ForeColor = System.Drawing.Color.White
        Me.btnIssueBook.HoverState.Parent = Me.btnIssueBook
        Me.btnIssueBook.Location = New System.Drawing.Point(15, 260)
        Me.btnIssueBook.Name = "btnIssueBook"
        Me.btnIssueBook.ShadowDecoration.Parent = Me.btnIssueBook
        Me.btnIssueBook.Size = New System.Drawing.Size(290, 40)
        Me.btnIssueBook.TabIndex = 6
        Me.btnIssueBook.Text = "Issue / Borrow Book"
        '
        'btnReturnBook
        '
        Me.btnReturnBook.BorderRadius = 5
        Me.btnReturnBook.CheckedState.Parent = Me.btnReturnBook
        Me.btnReturnBook.CustomImages.Parent = Me.btnReturnBook
        Me.btnReturnBook.FillColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(8, Byte), Integer))
        Me.btnReturnBook.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnReturnBook.ForeColor = System.Drawing.Color.White
        Me.btnReturnBook.HoverState.Parent = Me.btnReturnBook
        Me.btnReturnBook.Location = New System.Drawing.Point(15, 450)
        Me.btnReturnBook.Name = "btnReturnBook"
        Me.btnReturnBook.ShadowDecoration.Parent = Me.btnReturnBook
        Me.btnReturnBook.Size = New System.Drawing.Size(290, 40)
        Me.btnReturnBook.TabIndex = 7
        Me.btnReturnBook.Text = "Return Selected Book"
        '
        'lblTransGridHeader
        '
        Me.lblTransGridHeader.AutoSize = True
        Me.lblTransGridHeader.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblTransGridHeader.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(100, Byte), Integer))
        Me.lblTransGridHeader.Location = New System.Drawing.Point(370, 48)
        Me.lblTransGridHeader.Name = "lblTransGridHeader"
        Me.lblTransGridHeader.Size = New System.Drawing.Size(235, 19)
        Me.lblTransGridHeader.TabIndex = 3
        Me.lblTransGridHeader.Text = "Current Borrow/Return Transactions"
        '
        'dgvTransactions
        '
        Me.dgvTransactions.AllowUserToAddRows = False
        Me.dgvTransactions.AllowUserToDeleteRows = False
        Me.dgvTransactions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvTransactions.BackgroundColor = System.Drawing.Color.White
        Me.dgvTransactions.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.dgvTransactions.GridColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.dgvTransactions.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvTransactions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvTransactions.Location = New System.Drawing.Point(370, 70)
        Me.dgvTransactions.Name = "dgvTransactions"
        Me.dgvTransactions.ReadOnly = True
        Me.dgvTransactions.RowHeadersVisible = False
        Me.dgvTransactions.EnableHeadersVisualStyles = False
        Me.dgvTransactions.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.dgvTransactions.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(160, Byte), Integer))
        Me.dgvTransactions.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White
        Me.dgvTransactions.ColumnHeadersDefaultCellStyle.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.dgvTransactions.ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.dgvTransactions.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(8, Byte), Integer), CType(CType(102, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvTransactions.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White
        Me.dgvTransactions.DefaultCellStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dgvTransactions.DefaultCellStyle.Padding = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.dgvTransactions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvTransactions.Size = New System.Drawing.Size(570, 530)
        Me.dgvTransactions.TabIndex = 2
        '
        'Guna2DragControl1
        '
        Me.Guna2DragControl1.TargetControl = Me.pnlHeader
        '
        'frmDashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1200, 700)
        Me.Controls.Add(Me.pnlMainContent)
        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.pnlSidebar)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmDashboard"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmDashboard"
        Me.pnlSidebar.ResumeLayout(False)
        Me.pnlSidebar.PerformLayout()
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.pnlMainContent.ResumeLayout(False)
        Me.pnlOverview.ResumeLayout(False)
        Me.pnlOverview.PerformLayout()
        Me.cardBooks.ResumeLayout(False)
        Me.cardBooks.PerformLayout()
        Me.cardStudents.ResumeLayout(False)
        Me.cardStudents.PerformLayout()
        Me.cardBorrows.ResumeLayout(False)
        Me.cardBorrows.PerformLayout()
        Me.pnlBooks.ResumeLayout(False)
        Me.pnlBooks.PerformLayout()
        Me.pnlBooksForm.ResumeLayout(False)
        Me.pnlBooksForm.PerformLayout()
        CType(Me.dgvBooks, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlStudents.ResumeLayout(False)
        Me.pnlStudents.PerformLayout()
        Me.pnlStudentsForm.ResumeLayout(False)
        Me.pnlStudentsForm.PerformLayout()
        CType(Me.dgvStudents, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlTransactions.ResumeLayout(False)
        Me.pnlTransactions.PerformLayout()
        Me.pnlTransactionsForm.ResumeLayout(False)
        Me.pnlTransactionsForm.PerformLayout()
        CType(Me.dgvTransactions, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Guna2Elipse1 As Guna.UI2.WinForms.Guna2Elipse
    Friend WithEvents pnlSidebar As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblAppTitle As System.Windows.Forms.Label
    Friend WithEvents btnMenuOverview As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnMenuBooks As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnMenuStudents As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnMenuTransactions As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnLogout As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents pnlHeader As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblWelcome As System.Windows.Forms.Label
    Friend WithEvents ctrlClose As Guna.UI2.WinForms.Guna2ControlBox
    Friend WithEvents ctrlMinimize As Guna.UI2.WinForms.Guna2ControlBox
    Friend WithEvents pnlMainContent As System.Windows.Forms.Panel

    ' Overview Panels
    Friend WithEvents pnlOverview As System.Windows.Forms.Panel
    Friend WithEvents lblOverviewTitle As System.Windows.Forms.Label
    Friend WithEvents cardBooks As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblCardBooksTitle As System.Windows.Forms.Label
    Friend WithEvents lblTotalBooksCount As System.Windows.Forms.Label
    Friend WithEvents cardStudents As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblCardStudentsTitle As System.Windows.Forms.Label
    Friend WithEvents lblTotalStudentsCount As System.Windows.Forms.Label
    Friend WithEvents cardBorrows As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblCardBorrowsTitle As System.Windows.Forms.Label
    Friend WithEvents lblActiveBorrowsCount As System.Windows.Forms.Label

    ' Books Panels
    Friend WithEvents pnlBooks As System.Windows.Forms.Panel
    Friend WithEvents lblBooksTitle As System.Windows.Forms.Label
    Friend WithEvents pnlBooksForm As System.Windows.Forms.Panel
    Friend WithEvents lblBookISBN As System.Windows.Forms.Label
    Friend WithEvents txtBookISBN As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblBookTitle As System.Windows.Forms.Label
    Friend WithEvents txtBookTitle As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblBookAuthor As System.Windows.Forms.Label
    Friend WithEvents txtBookAuthor As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblBookCategory As System.Windows.Forms.Label
    Friend WithEvents cmbBookCategory As System.Windows.Forms.ComboBox
    Friend WithEvents lblBookPublisher As System.Windows.Forms.Label
    Friend WithEvents txtBookPublisher As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblBookYear As System.Windows.Forms.Label
    Friend WithEvents txtBookYear As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnAddBook As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents dgvBooks As System.Windows.Forms.DataGridView

    ' Students Panels
    Friend WithEvents pnlStudents As System.Windows.Forms.Panel
    Friend WithEvents lblStudentsTitle As System.Windows.Forms.Label
    Friend WithEvents pnlStudentsForm As System.Windows.Forms.Panel
    Friend WithEvents lblStudentNo As System.Windows.Forms.Label
    Friend WithEvents txtStudentNo As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblStudentFirstName As System.Windows.Forms.Label
    Friend WithEvents txtStudentFirstName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblStudentLastName As System.Windows.Forms.Label
    Friend WithEvents txtStudentLastName As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblStudentEmail As System.Windows.Forms.Label
    Friend WithEvents txtStudentEmail As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblStudentContact As System.Windows.Forms.Label
    Friend WithEvents txtStudentContact As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents lblStudentCourse As System.Windows.Forms.Label
    Friend WithEvents txtStudentCourse As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnAddStudent As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents dgvStudents As System.Windows.Forms.DataGridView

    ' Transactions Panels
    Friend WithEvents pnlTransactions As System.Windows.Forms.Panel
    Friend WithEvents lblTransactionsTitle As System.Windows.Forms.Label
    Friend WithEvents pnlTransactionsForm As System.Windows.Forms.Panel
    Friend WithEvents lblSelectStudent As System.Windows.Forms.Label
    Friend WithEvents cmbSelectStudent As System.Windows.Forms.ComboBox
    Friend WithEvents lblSelectBookCopy As System.Windows.Forms.Label
    Friend WithEvents cmbSelectBookCopy As System.Windows.Forms.ComboBox
    Friend WithEvents lblDueDate As System.Windows.Forms.Label
    Friend WithEvents dtpDueDate As Guna.UI2.WinForms.Guna2DateTimePicker
    Friend WithEvents btnIssueBook As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnReturnBook As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents lblTransGridHeader As System.Windows.Forms.Label
    Friend WithEvents dgvTransactions As System.Windows.Forms.DataGridView
    Friend WithEvents Guna2AnimateWindow1 As Guna.UI2.WinForms.Guna2AnimateWindow
    Friend WithEvents Guna2DragControl1 As Guna.UI2.WinForms.Guna2DragControl
End Class
