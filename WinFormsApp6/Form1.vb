Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' --- Get Course from ComboBox1 ---
        Dim course As String = If(ComboBox1.SelectedItem, "None selected").ToString()

        ' --- Get Hobbies from CheckBoxes ---
        Dim hobbies As New List(Of String)
        If CheckBox1.Checked Then hobbies.Add("Reading")
        If CheckBox2.Checked Then hobbies.Add("Sports")
        If CheckBox3.Checked Then hobbies.Add("Music")
        Dim hobbiesText As String = If(hobbies.Count > 0, String.Join(", ", hobbies), "None")

        ' --- Get Gender from RadioButtons ---
        Dim gender As String
        If RadioButton1.Checked Then
            gender = "Male"
        ElseIf RadioButton2.Checked Then
            gender = "Female"
        Else
            gender = "Not selected"
        End If

        ' --- Display results in Labels ---
        Label1.Text = "Course: " & course
        Label2.Text = "Hobbies: " & hobbiesText
        Label3.Text = "Gender: " & gender
    End Sub
End Class

