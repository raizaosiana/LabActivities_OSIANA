Imports System.Net.Sockets

Public Class Form1
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtStudentID.Clear()
        txtLastName.Clear()
        txtFirstName.Clear()
        txtMiddleName.Clear()
        txtCourse.Clear()
        txtContactNumber.Clear()
        txtAge.Clear()
        txtAddress.Clear()
        cboGender.SelectedIndex = -1
        cboYearLevel.SelectedIndex = -1
        txtContactNo.Clear()
        txtLastNme.Clear()
        txtRelationship.Clear()

        ErrorProvider1.Clear()

        txtStudentID.BackColor = Color.White
        txtLastName.BackColor = Color.White
        txtFirstName.BackColor = Color.White
        txtMiddleName.BackColor = Color.White
        txtCourse.BackColor = Color.White
        txtAge.BackColor = Color.White
        txtAddress.BackColor = Color.White
        txtContactNumber.BackColor = Color.White

        txtStudentID.Focus()

    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click


        If txtStudentID.Text = "" Then
            MsgBox("Please Enter Student ID", MsgBoxStyle.Information)
            txtStudentID.BackColor = Color.Red
            'The error provider is when the user didnt put any and it becomes color red'
            ErrorProvider1.SetError(txtStudentID, "")
            txtStudentID.Focus()
            Exit Sub
        Else

            txtStudentID.BackColor = Color.White
            ErrorProvider1.SetError(txtStudentID, "")
        End If

        If txtLastName.Text = "" Then
            MsgBox("Please Enter Last Name", MsgBoxStyle.Information)
            txtLastName.BackColor = Color.Red
            ErrorProvider1.SetError(txtLastName, "")
            txtLastName.Focus()
            Exit Sub
        Else

            txtLastName.BackColor = Color.White
            ErrorProvider1.SetError(txtLastName, "")
        End If

        If txtFirstName.Text = "" Then
            MsgBox("Please Enter First Name", MsgBoxStyle.Information)
            txtFirstName.BackColor = Color.Red
            ErrorProvider1.SetError(txtFirstName, "")
            txtFirstName.Focus()
            Exit Sub
        Else

            txtFirstName.BackColor = Color.White
            ErrorProvider1.SetError(txtFirstName, "")
        End If

        If txtMiddleName.Text = "" Then
            MsgBox("Please Enter Middle Name", MsgBoxStyle.Information)
            txtMiddleName.BackColor = Color.Red
            ErrorProvider1.SetError(txtMiddleName, "")
            txtMiddleName.Focus()
            Exit Sub
        Else

            txtMiddleName.BackColor = Color.White
            ErrorProvider1.SetError(txtMiddleName, "")
        End If

        If txtCourse.Text = "" Then
            MsgBox("Please Enter Course", MsgBoxStyle.Information)
            txtCourse.BackColor = Color.Red
            ErrorProvider1.SetError(txtCourse, "")
            txtCourse.Focus()
            Exit Sub
        Else

            txtCourse.BackColor = Color.White
            ErrorProvider1.SetError(txtCourse, "")
        End If

        If cboYearLevel.Text = "" Then
            MsgBox("Please Enter Year level", MsgBoxStyle.Information)
            cboYearLevel.BackColor = Color.Red
            ErrorProvider1.SetError(cboYearLevel, "")
            cboYearLevel.Focus()
            Exit Sub
        Else

            cboYearLevel.BackColor = Color.White
            ErrorProvider1.SetError(cboYearLevel, "")
        End If

        If cboGender.Text = "" Then
            MsgBox("Please Enter Gender", MsgBoxStyle.Information)
            cboGender.BackColor = Color.Red
            ErrorProvider1.SetError(cboGender, "")
            cboGender.Focus()
            Exit Sub
        Else

            cboGender.BackColor = Color.White
            ErrorProvider1.SetError(cboGender, "")
        End If

        If txtAge.Text.Trim = "" Then

            MsgBox("Please Enter Age", MsgBoxStyle.Information)
            txtAge.BackColor = Color.Red
            ErrorProvider1.SetError(txtAge, "")
            txtAge.Focus()
            Exit Sub

        ElseIf Not IsNumeric(txtAge.Text) Then

            MsgBox("Age must be numbers only", MsgBoxStyle.Information)
            txtAge.BackColor = Color.Red
            ErrorProvider1.SetError(txtAge, "")
            txtAge.Focus()
            Exit Sub

        Else

            txtAge.BackColor = Color.White
            ErrorProvider1.SetError(txtAge, "")

        End If

        If txtContactNumber.Text.Trim = "" Then

            MsgBox("Please Enter Contact Number", MsgBoxStyle.Information)
            txtContactNumber.BackColor = Color.Red
            txtContactNumber.Focus()
            Exit Sub

        ElseIf Not IsNumeric(txtContactNumber.Text) Then

            MsgBox("Contact Number must contain numbers only", MsgBoxStyle.Information)
            txtContactNumber.BackColor = Color.Red
            txtContactNumber.Focus()
            Exit Sub

        ElseIf txtContactNumber.Text.Length <> 11 Then

            MsgBox("Contact Number must be exactly 11 digits", MsgBoxStyle.Information)
            txtContactNumber.BackColor = Color.Red
            txtContactNumber.Focus()
            Exit Sub

        Else

            txtContactNumber.BackColor = Color.White
            ErrorProvider1.SetError(txtContactNumber, "")

        End If

        If txtAddress.Text = "" Then
            MsgBox("Please Enter Address", MsgBoxStyle.Information)
            txtAddress.BackColor = Color.Red
            ErrorProvider1.SetError(txtAddress, "")
            txtAddress.Focus()
            Exit Sub
        Else

            txtAddress.BackColor = Color.White
            ErrorProvider1.SetError(txtAddress, "")
        End If

        '--------------Guardian Information----------------'


        If txtLastNme.Text = "" Then
            MsgBox("Please Enter Full Name of Your guardian", MsgBoxStyle.Information)
            txtLastNme.BackColor = Color.Red
            ErrorProvider1.SetError(txtLastNme, "")
            txtLastNme.Focus()
            Exit Sub
        Else

            txtLastNme.BackColor = Color.White
            ErrorProvider1.SetError(txtLastNme, "")

        End If

        If txtRelationship.Text = "" Then
            MsgBox("This Is required", MsgBoxStyle.Information)
            txtRelationship.BackColor = Color.Red
            ErrorProvider1.SetError(txtRelationship, "")
            txtRelationship.Focus()
            Exit Sub
        Else

            txtRelationship.BackColor = Color.White
            ErrorProvider1.SetError(txtRelationship, "")
        End If

        If txtContactNo.Text.Trim = "" Then

            MsgBox("Please Enter Contact Number", MsgBoxStyle.Information)
            txtContactNo.BackColor = Color.Red
            txtContactNo.Focus()
            Exit Sub

        ElseIf Not IsNumeric(txtContactNo.Text) Then

            MsgBox("Contact Number must contain numbers only", MsgBoxStyle.Information)
            txtContactNo.BackColor = Color.Red
            txtContactNo.Focus()
            Exit Sub

        ElseIf txtContactNo.Text.Length <> 11 Then

            MsgBox("Contact Number must be exactly 11 digits", MsgBoxStyle.Information)
            txtContactNo.BackColor = Color.Red
            txtContactNo.Focus()
            Exit Sub
        End If


        frmDisplay.dgvStudents.Rows.Add(
            txtStudentID.Text,
            txtLastName.Text,
            txtFirstName.Text,
            txtMiddleName.Text,
            txtCourse.Text,
            cboYearLevel.Text,
            txtAge.Text,
            cboGender.Text,
            txtAddress.Text,
            txtContactNumber.Text,
            txtLastNme.Text,
            txtContactNo.Text,
            txtRelationship.Text
            )

        frmDisplay.Show()

        MessageBox.Show("Student Registered Successfully!")
    End Sub
End Class
