Imports Microsoft.Data.SqlClient

Public Class SalesForm
    Private currentStock As Integer = 0
    Private selectedSaleId As Integer = -1
    Private oldQuantitySold As Integer = 0

    Private Sub SalesForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadProducts()
        LoadSales()
    End Sub

    Private Sub LoadProducts()
        Dim dt As DataTable = DatabaseHelper.ExecuteQuery("SELECT ProdID, ProdName FROM Products", Nothing)
        cmbProduct.DataSource = dt
        cmbProduct.DisplayMember = "ProdName"
        cmbProduct.ValueMember = "ProdID"
        cmbProduct.SelectedIndex = -1
    End Sub

    Private Sub LoadSales()
        Dim query As String = "
            SELECT s.SalID, p.ProdID, p.ProdName, s.QuantitySold, s.SaleDate 
            FROM Sales s 
            JOIN Products p ON s.ProdID = p.ProdID
            ORDER BY s.SaleDate DESC"
        dgvSales.DataSource = DatabaseHelper.ExecuteQuery(query, Nothing)
        If dgvSales.Columns.Contains("ProdID") Then dgvSales.Columns("ProdID").Visible = False
    End Sub

    Private Sub cmbProduct_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbProduct.SelectedIndexChanged
        If cmbProduct.SelectedValue IsNot Nothing AndAlso IsNumeric(cmbProduct.SelectedValue) Then
            UpdateStockDisplay()
        End If
    End Sub

    Private Sub UpdateStockDisplay()
        Dim query As String = "SELECT Quantity FROM Products WHERE ProdID = @ID"
        Dim params As SqlParameter() = {New SqlParameter("@ID", cmbProduct.SelectedValue)}
        Dim dt As DataTable = DatabaseHelper.ExecuteQuery(query, params)
        
        If dt.Rows.Count > 0 Then
            currentStock = Convert.ToInt32(dt.Rows(0)("Quantity"))
            lblStock.Text = "In Stock: " & currentStock
            
            If currentStock <= 5 Then
                lblStock.ForeColor = Color.Red
            Else
                lblStock.ForeColor = Color.Blue
            End If
        End If
    End Sub

    Private Sub btnSell_Click(sender As Object, e As EventArgs) Handles btnSell.Click
        If cmbProduct.SelectedValue Is Nothing Then
            MessageBox.Show("Please select a product.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim qtyToSell As Integer = Convert.ToInt32(numQuantitySold.Value)

        If qtyToSell <= 0 Then
            MessageBox.Show("Quantity must be greater than 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If qtyToSell > currentStock Then
            MessageBox.Show("Not enough stock available! Current stock: " & currentStock, "Stock Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If


        Dim saleQuery As String = "INSERT INTO Sales (ProdID, QuantitySold) VALUES (@ProdID, @Qty)"
        Dim saleParams As SqlParameter() = {
            New SqlParameter("@ProdID", cmbProduct.SelectedValue),
            New SqlParameter("@Qty", qtyToSell)
        }
        DatabaseHelper.ExecuteNonQuery(saleQuery, saleParams)


        Dim updateQuery As String = "UPDATE Products SET Quantity = Quantity - @Qty WHERE ProdID = @ID"
        Dim updateParams As SqlParameter() = {
            New SqlParameter("@Qty", qtyToSell),
            New SqlParameter("@ID", cmbProduct.SelectedValue)
        }
        DatabaseHelper.ExecuteNonQuery(updateQuery, updateParams)

        MessageBox.Show("Sale recorded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)


        Dim newStock As Integer = currentStock - qtyToSell
        If newStock <= 5 Then
            MessageBox.Show("Warning: Product '" & cmbProduct.Text & "' is running low on stock (" & newStock & " left)!", "Low Stock Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If

        PostTransactionReset()
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If selectedSaleId = -1 Then
            MessageBox.Show("Please select a sale from the list to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim newQty As Integer = Convert.ToInt32(numQuantitySold.Value)
        If newQty <= 0 Then
            MessageBox.Show("Quantity must be greater than 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If


        Dim stockAdjust As Integer = newQty - oldQuantitySold
        If stockAdjust > currentStock Then
            MessageBox.Show("Not enough stock available for this update! Additional stock needed: " & stockAdjust - currentStock, "Stock Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim updateSaleQuery As String = "UPDATE Sales SET QuantitySold = @Qty WHERE SalID = @SalID"
        Dim updateSaleParams As SqlParameter() = {
            New SqlParameter("@Qty", newQty),
            New SqlParameter("@SalID", selectedSaleId)
        }
        DatabaseHelper.ExecuteNonQuery(updateSaleQuery, updateSaleParams)


        Dim updateProductQuery As String = "UPDATE Products SET Quantity = Quantity - @Adjust WHERE ProdID = @ProdID"
        Dim updateProductParams As SqlParameter() = {
            New SqlParameter("@Adjust", stockAdjust),
            New SqlParameter("@ProdID", cmbProduct.SelectedValue)
        }
        DatabaseHelper.ExecuteNonQuery(updateProductQuery, updateProductParams)

        MessageBox.Show("Sale updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        PostTransactionReset()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If selectedSaleId = -1 Then
            MessageBox.Show("Please select a sale to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("Are you sure you want to delete this sale record? Stock will be returned to inventory.", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then

            Dim returnStockQuery As String = "UPDATE Products SET Quantity = Quantity + @Qty WHERE ProdID = @ProdID"
            Dim returnStockParams As SqlParameter() = {
                New SqlParameter("@Qty", oldQuantitySold),
                New SqlParameter("@ProdID", cmbProduct.SelectedValue)
            }
            DatabaseHelper.ExecuteNonQuery(returnStockQuery, returnStockParams)

            Dim deleteSaleQuery As String = "DELETE FROM Sales WHERE SalID = @SalID"
            Dim deleteSaleParams As SqlParameter() = {New SqlParameter("@SalID", selectedSaleId)}
            DatabaseHelper.ExecuteNonQuery(deleteSaleQuery, deleteSaleParams)

            MessageBox.Show("Sale record deleted and stock returned!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information)
            PostTransactionReset()
        End If
    End Sub

    Private Sub dgvSales_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvSales.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvSales.Rows(e.RowIndex)
            selectedSaleId = Convert.ToInt32(row.Cells("SalID").Value)
            oldQuantitySold = Convert.ToInt32(row.Cells("QuantitySold").Value)
            
            cmbProduct.SelectedValue = row.Cells("ProdID").Value
            numQuantitySold.Value = oldQuantitySold
            
            UpdateStockDisplay()
            btnSell.Enabled = False
        End If
    End Sub

    Private Sub PostTransactionReset()
        numQuantitySold.Value = 0
        selectedSaleId = -1
        oldQuantitySold = 0
        btnSell.Enabled = True
        LoadSales()
        UpdateStockDisplay()
    End Sub
End Class
