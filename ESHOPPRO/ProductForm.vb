Imports Microsoft.Data.SqlClient

Public Class ProductForm
    Private selectedProductId As Integer = -1

    Private Sub ProductForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadSuppliers()
        LoadProducts()
    End Sub

    Private Sub LoadSuppliers()
        Dim dt As DataTable = DatabaseHelper.ExecuteQuery("SELECT SuppID, SuppName FROM Suppliers", Nothing)
        cmbSupplier.DataSource = dt
        cmbSupplier.DisplayMember = "SuppName"
        cmbSupplier.ValueMember = "SuppID"
    End Sub

    Private Sub LoadProducts()
        Dim query As String = "
            SELECT p.ProdID, p.ProdName, s.SuppName, p.Quantity, p.Price, p.RegisteredDate 
            FROM Products p 
            JOIN Suppliers s ON p.SuppID = s.SuppID"
        dgvProducts.DataSource = DatabaseHelper.ExecuteQuery(query, Nothing)
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If String.IsNullOrWhiteSpace(txtProdName.Text) Or cmbSupplier.SelectedValue Is Nothing Then
            MessageBox.Show("Please fill in all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim query As String = "INSERT INTO Products (ProdName, SuppID, Quantity, Price) VALUES (@Name, @SuppID, @Qty, @Price)"
        Dim params As SqlParameter() = {
            New SqlParameter("@Name", txtProdName.Text),
            New SqlParameter("@SuppID", cmbSupplier.SelectedValue),
            New SqlParameter("@Qty", numQuantity.Value),
            New SqlParameter("@Price", If(String.IsNullOrWhiteSpace(txtPrice.Text), 0, Decimal.Parse(txtPrice.Text)))
        }

        DatabaseHelper.ExecuteNonQuery(query, params)
        MessageBox.Show("Product added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        ClearFields()
        LoadProducts()
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        if selectedProductId = -1 Then
            MessageBox.Show("Please select a product to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim query As String = "UPDATE Products SET ProdName = @Name, SuppID = @SuppID, Quantity = @Qty, Price = @Price WHERE ProdID = @ID"
        Dim params As SqlParameter() = {
            New SqlParameter("@Name", txtProdName.Text),
            New SqlParameter("@SuppID", cmbSupplier.SelectedValue),
            New SqlParameter("@Qty", numQuantity.Value),
            New SqlParameter("@Price", If(String.IsNullOrWhiteSpace(txtPrice.Text), 0, Decimal.Parse(txtPrice.Text))),
            New SqlParameter("@ID", selectedProductId)
        }

        DatabaseHelper.ExecuteNonQuery(query, params)
        MessageBox.Show("Product updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        ClearFields()
        LoadProducts()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If selectedProductId = -1 Then
            MessageBox.Show("Please select a product to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("Are you sure you want to delete this product?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Try
                Dim query As String = "DELETE FROM Products WHERE ProdID = @ID"
                Dim params As SqlParameter() = {New SqlParameter("@ID", selectedProductId)}
                DatabaseHelper.ExecuteNonQuery(query, params)
                MessageBox.Show("Product deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ClearFields()
                LoadProducts()
            Catch ex As Exception
                MessageBox.Show("Cannot delete product. It might have sales records.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub dgvProducts_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvProducts.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvProducts.Rows(e.RowIndex)
            selectedProductId = Convert.ToInt32(row.Cells("ProdID").Value)
            txtProdName.Text = row.Cells("ProdName").Value.ToString()
            cmbSupplier.Text = row.Cells("SuppName").Value.ToString()
            numQuantity.Value = Convert.ToDecimal(row.Cells("Quantity").Value)
            txtPrice.Text = row.Cells("Price").Value.ToString()
        End If
    End Sub

    Private Sub ClearFields()
        txtProdName.Clear()
        txtPrice.Clear()
        numQuantity.Value = 0
        selectedProductId = -1
    End Sub

    Private Sub txtPrice_TextChanged(sender As Object, e As EventArgs) Handles txtPrice.TextChanged

    End Sub

    Private Sub numQuantity_ValueChanged(sender As Object, e As EventArgs) Handles numQuantity.ValueChanged

    End Sub
End Class
