Imports Microsoft.Data.SqlClient

Public Class SupplierForm
    Private selectedSupplierId As Integer = -1

    Private Sub SupplierForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadSuppliers()
    End Sub

    Private Sub LoadSuppliers()
        dgvSuppliers.DataSource = DatabaseHelper.ExecuteQuery("SELECT * FROM Suppliers", Nothing)
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If String.IsNullOrWhiteSpace(txtName.Text) Then
            MessageBox.Show("Please enter a supplier name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim query As String = "INSERT INTO Suppliers (SuppName, Country, SuppEmail) VALUES (@Name, @Country, @Email)"
        Dim params As SqlParameter() = {
            New SqlParameter("@Name", txtName.Text),
            New SqlParameter("@Country", txtCountry.Text),
            New SqlParameter("@Email", txtEmail.Text)
        }

        DatabaseHelper.ExecuteNonQuery(query, params)
        MessageBox.Show("Supplier added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        ClearFields()
        LoadSuppliers()
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If selectedSupplierId = -1 Then
            MessageBox.Show("Please select a supplier to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim query As String = "UPDATE Suppliers SET SuppName = @Name, Country = @Country, SuppEmail = @Email WHERE SuppID = @ID"
        Dim params As SqlParameter() = {
            New SqlParameter("@Name", txtName.Text),
            New SqlParameter("@Country", txtCountry.Text),
            New SqlParameter("@Email", txtEmail.Text),
            New SqlParameter("@ID", selectedSupplierId)
        }

        DatabaseHelper.ExecuteNonQuery(query, params)
        MessageBox.Show("Supplier updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        ClearFields()
        LoadSuppliers()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If selectedSupplierId = -1 Then
            MessageBox.Show("Please select a supplier to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("Are you sure you want to delete this supplier?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Try
                Dim query As String = "DELETE FROM Suppliers WHERE SuppID = @ID"
                Dim params As SqlParameter() = {New SqlParameter("@ID", selectedSupplierId)}
                DatabaseHelper.ExecuteNonQuery(query, params)
                MessageBox.Show("Supplier deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ClearFields()
                LoadSuppliers()
            Catch ex As Exception
                MessageBox.Show("Cannot delete supplier. It might be linked to products.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub dgvSuppliers_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvSuppliers.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvSuppliers.Rows(e.RowIndex)
            selectedSupplierId = Convert.ToInt32(row.Cells("SuppID").Value)
            txtName.Text = row.Cells("SuppName").Value.ToString()
            txtCountry.Text = row.Cells("Country").Value.ToString()
            txtEmail.Text = row.Cells("SuppEmail").Value.ToString()
        End If
    End Sub

    Private Sub ClearFields()
        txtName.Clear()
        txtCountry.Clear()
        txtEmail.Clear()
        selectedSupplierId = -1
    End Sub
End Class
