<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmDisplay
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
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.lblStudentDisplay = New System.Windows.Forms.Label()
        Me.dgvStudents = New System.Windows.Forms.DataGridView()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.colStudentID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colLastName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colFirstName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colMiddleName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colCourse = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colYearLevel = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colAge = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colGender = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colAddress = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colContactNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colLastNme = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colRelationship = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colContactNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.dgvStudents, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblStudentDisplay
        '
        Me.lblStudentDisplay.AutoSize = True
        Me.lblStudentDisplay.Font = New System.Drawing.Font("Goudy Old Style", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStudentDisplay.Location = New System.Drawing.Point(590, 9)
        Me.lblStudentDisplay.Name = "lblStudentDisplay"
        Me.lblStudentDisplay.Size = New System.Drawing.Size(465, 32)
        Me.lblStudentDisplay.TabIndex = 41
        Me.lblStudentDisplay.Text = "STUDENT INFORMATION DISPLAY"
        '
        'dgvStudents
        '
        Me.dgvStudents.AllowUserToDeleteRows = False
        Me.dgvStudents.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvStudents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvStudents.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colStudentID, Me.colLastName, Me.colFirstName, Me.colMiddleName, Me.colCourse, Me.colYearLevel, Me.colAge, Me.colGender, Me.colAddress, Me.colContactNumber, Me.colLastNme, Me.colRelationship, Me.colContactNo})
        Me.dgvStudents.Location = New System.Drawing.Point(25, 44)
        Me.dgvStudents.Name = "dgvStudents"
        Me.dgvStudents.ReadOnly = True
        Me.dgvStudents.Size = New System.Drawing.Size(1664, 876)
        Me.dgvStudents.TabIndex = 42
        '
        'btnExit
        '
        Me.btnExit.BackColor = System.Drawing.Color.MediumSlateBlue
        Me.btnExit.Font = New System.Drawing.Font("Goudy Old Style", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.Location = New System.Drawing.Point(1476, 937)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(213, 51)
        Me.btnExit.TabIndex = 43
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = False
        '
        'colStudentID
        '
        DataGridViewCellStyle7.Font = New System.Drawing.Font("Goudy Old Style", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.colStudentID.DefaultCellStyle = DataGridViewCellStyle7
        Me.colStudentID.HeaderText = "Student ID"
        Me.colStudentID.Name = "colStudentID"
        Me.colStudentID.ReadOnly = True
        Me.colStudentID.Width = 150
        '
        'colLastName
        '
        Me.colLastName.HeaderText = "Last Name"
        Me.colLastName.Name = "colLastName"
        Me.colLastName.ReadOnly = True
        Me.colLastName.Width = 150
        '
        'colFirstName
        '
        Me.colFirstName.HeaderText = "First Name"
        Me.colFirstName.Name = "colFirstName"
        Me.colFirstName.ReadOnly = True
        Me.colFirstName.Width = 150
        '
        'colMiddleName
        '
        Me.colMiddleName.HeaderText = "Middle Name"
        Me.colMiddleName.Name = "colMiddleName"
        Me.colMiddleName.ReadOnly = True
        Me.colMiddleName.Width = 150
        '
        'colCourse
        '
        Me.colCourse.HeaderText = "Course"
        Me.colCourse.Name = "colCourse"
        Me.colCourse.ReadOnly = True
        '
        'colYearLevel
        '
        Me.colYearLevel.HeaderText = "Year Level"
        Me.colYearLevel.Name = "colYearLevel"
        Me.colYearLevel.ReadOnly = True
        '
        'colAge
        '
        Me.colAge.HeaderText = "Age"
        Me.colAge.Name = "colAge"
        Me.colAge.ReadOnly = True
        '
        'colGender
        '
        Me.colGender.HeaderText = "Gender"
        Me.colGender.Name = "colGender"
        Me.colGender.ReadOnly = True
        '
        'colAddress
        '
        Me.colAddress.HeaderText = "Address"
        Me.colAddress.Name = "colAddress"
        Me.colAddress.ReadOnly = True
        Me.colAddress.Width = 200
        '
        'colContactNumber
        '
        Me.colContactNumber.HeaderText = "Contact Number"
        Me.colContactNumber.Name = "colContactNumber"
        Me.colContactNumber.ReadOnly = True
        Me.colContactNumber.Width = 200
        '
        'colLastNme
        '
        Me.colLastNme.HeaderText = "Guardian FullName"
        Me.colLastNme.Name = "colLastNme"
        Me.colLastNme.ReadOnly = True
        Me.colLastNme.Width = 200
        '
        'colRelationship
        '
        Me.colRelationship.HeaderText = "Relationship"
        Me.colRelationship.Name = "colRelationship"
        Me.colRelationship.ReadOnly = True
        '
        'colContactNo
        '
        Me.colContactNo.HeaderText = "Guardian Contact No."
        Me.colContactNo.Name = "colContactNo"
        Me.colContactNo.ReadOnly = True
        Me.colContactNo.Width = 150
        '
        'frmDisplay
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Thistle
        Me.ClientSize = New System.Drawing.Size(1730, 1000)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.dgvStudents)
        Me.Controls.Add(Me.lblStudentDisplay)
        Me.Name = "frmDisplay"
        Me.Text = "frmDisplay"
        CType(Me.dgvStudents, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblStudentDisplay As Label
    Friend WithEvents btnExit As Button

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Application.Exit()
    End Sub

    Friend WithEvents colStudentID As DataGridViewTextBoxColumn
    Friend WithEvents colLastName As DataGridViewTextBoxColumn
    Friend WithEvents colFirstName As DataGridViewTextBoxColumn
    Friend WithEvents colMiddleName As DataGridViewTextBoxColumn
    Friend WithEvents colCourse As DataGridViewTextBoxColumn
    Friend WithEvents colYearLevel As DataGridViewTextBoxColumn
    Friend WithEvents colAge As DataGridViewTextBoxColumn
    Friend WithEvents colGender As DataGridViewTextBoxColumn
    Friend WithEvents colAddress As DataGridViewTextBoxColumn
    Friend WithEvents colContactNumber As DataGridViewTextBoxColumn
    Friend WithEvents colLastNme As DataGridViewTextBoxColumn
    Friend WithEvents colRelationship As DataGridViewTextBoxColumn
    Friend WithEvents colContactNo As DataGridViewTextBoxColumn

    Private Sub frmDisplay_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Public WithEvents dgvStudents As DataGridView
End Class
