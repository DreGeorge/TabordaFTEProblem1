Imports System.Windows.Forms.AxHost
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel

Public Class lblSubTotal
    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Try
            Dim CustomerName As String = txtCustomerName.Text
            Dim Quantity As Integer = txtQuantity.Text
            Dim SubTotal As Integer
            Dim Total As Integer


            If ComboBox1.SelectedItem = "Espresso" Then

                SubTotal = 120 * Quantity



            ElseIf ComboBox1.SelectedItem = "Latte" Then




                SubTotal = 150 * Quantity

            ElseIf ComboBox1.SelectedItem = "Cappucino" Then

                SubTotal = 160 * Quantity

            ElseIf ComboBox1.SelectedItem = "Americano" Then

                SubTotal = 130 * Quantity

            ElseIf ComboBox1.SelectedItem = "Mocha" Then

                SubTotal = 170 * Quantity
            End If


            If cbLoyalty.Checked Then

                Total = SubTotal - (SubTotal * 0.1)


            Else
                Total = SubTotal

            End If




            lblTotal.Text = Total
            lblSub.Text = SubTotal
            lblName.Text = CustomerName

        Catch ex As FormatException

            lblTotal.Text = "Invalid input. Please enter a valid number."





        End Try



    End Sub


End Class
