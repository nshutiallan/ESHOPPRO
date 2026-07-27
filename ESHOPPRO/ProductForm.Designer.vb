<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ProductForm
    Inherits System.Windows.Forms.Form


    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub


    Private components As System.ComponentModel.IContainer


    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        dgvProducts = New DataGridView()
        txtProdName = New TextBox()
        cmbSupplier = New ComboBox()
        numQuantity = New NumericUpDown()
        txtPrice = New TextBox()
        btnAdd = New Button()
        btnUpdate = New Button()
        btnDelete = New Button()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        PanelHeader = New Panel()
        lblTitle = New Label()
        CType(dgvProducts, ComponentModel.ISupportInitialize).BeginInit()
        CType(numQuantity, ComponentModel.ISupportInitialize).BeginInit()
        PanelHeader.SuspendLayout()
        SuspendLayout()
        ' 
        ' dgvProducts
        ' 
        dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvProducts.Location = New Point(300, 80)
        dgvProducts.Name = "dgvProducts"
        dgvProducts.Size = New Size(580, 350)
        dgvProducts.TabIndex = 0
        ' 
        ' txtProdName
        ' 
        txtProdName.Location = New Point(30, 100)
        txtProdName.Name = "txtProdName"
        txtProdName.Size = New Size(240, 23)
        txtProdName.TabIndex = 1
        ' 
        ' cmbSupplier
        ' 
        cmbSupplier.DropDownStyle = ComboBoxStyle.DropDownList
        cmbSupplier.FormattingEnabled = True
        cmbSupplier.Location = New Point(30, 160)
        cmbSupplier.Name = "cmbSupplier"
        cmbSupplier.Size = New Size(240, 23)
        cmbSupplier.TabIndex = 2
        ' 
        ' numQuantity
        ' 
        numQuantity.Location = New Point(30, 220)
        numQuantity.Maximum = New Decimal(New Integer() {10000, 0, 0, 0})
        numQuantity.Name = "numQuantity"
        numQuantity.Size = New Size(240, 23)
        numQuantity.TabIndex = 3
        ' 
        ' txtPrice
        ' 
        txtPrice.Location = New Point(30, 280)
        txtPrice.Name = "txtPrice"
        txtPrice.Size = New Size(240, 23)
        txtPrice.TabIndex = 4
        ' 
        ' btnAdd
        ' 
        btnAdd.BackColor = Color.FromArgb(CByte(0), CByte(123), CByte(255))
        btnAdd.FlatStyle = FlatStyle.Flat
        btnAdd.ForeColor = Color.White
        btnAdd.Location = New Point(30, 330)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(75, 30)
        btnAdd.TabIndex = 5
        btnAdd.Text = "Add"
        btnAdd.UseVisualStyleBackColor = False
        ' 
        ' btnUpdate
        ' 
        btnUpdate.BackColor = Color.FromArgb(CByte(40), CByte(167), CByte(69))
        btnUpdate.FlatStyle = FlatStyle.Flat
        btnUpdate.ForeColor = Color.White
        btnUpdate.Location = New Point(112, 330)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(75, 30)
        btnUpdate.TabIndex = 6
        btnUpdate.Text = "Update"
        btnUpdate.UseVisualStyleBackColor = False
        ' 
        ' btnDelete
        ' 
        btnDelete.BackColor = Color.FromArgb(CByte(220), CByte(53), CByte(69))
        btnDelete.FlatStyle = FlatStyle.Flat
        btnDelete.ForeColor = Color.White
        btnDelete.Location = New Point(195, 330)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(75, 30)
        btnDelete.TabIndex = 7
        btnDelete.Text = "Delete"
        btnDelete.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(30, 80)
        Label1.Name = "Label1"
        Label1.Size = New Size(84, 15)
        Label1.TabIndex = 8
        Label1.Text = "Product Name"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(30, 140)
        Label2.Name = "Label2"
        Label2.Size = New Size(50, 15)
        Label2.TabIndex = 9
        Label2.Text = "Supplier"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(30, 200)
        Label3.Name = "Label3"
        Label3.Size = New Size(53, 15)
        Label3.TabIndex = 10
        Label3.Text = "Quantity"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(30, 260)
        Label4.Name = "Label4"
        Label4.Size = New Size(33, 15)
        Label4.TabIndex = 11
        Label4.Text = "Price"
        ' 
        ' PanelHeader
        ' 
        PanelHeader.BackColor = Color.FromArgb(CByte(52), CByte(58), CByte(64))
        PanelHeader.Controls.Add(lblTitle)
        PanelHeader.Dock = DockStyle.Top
        PanelHeader.Location = New Point(0, 0)
        PanelHeader.Name = "PanelHeader"
        PanelHeader.Size = New Size(900, 60)
        PanelHeader.TabIndex = 12
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold)
        lblTitle.ForeColor = Color.White
        lblTitle.Location = New Point(12, 14)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(263, 32)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Product Management"
        ' 
        ' ProductForm
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(900, 450)
        Controls.Add(PanelHeader)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(btnDelete)
        Controls.Add(btnUpdate)
        Controls.Add(btnAdd)
        Controls.Add(txtPrice)
        Controls.Add(numQuantity)
        Controls.Add(cmbSupplier)
        Controls.Add(txtProdName)
        Controls.Add(dgvProducts)
        Name = "ProductForm"
        Text = "Products"
        CType(dgvProducts, ComponentModel.ISupportInitialize).EndInit()
        CType(numQuantity, ComponentModel.ISupportInitialize).EndInit()
        PanelHeader.ResumeLayout(False)
        PanelHeader.PerformLayout()
        ResumeLayout(False)
        PerformLayout()

    End Sub

    Friend WithEvents dgvProducts As DataGridView
    Friend WithEvents txtProdName As TextBox
    Friend WithEvents cmbSupplier As ComboBox
    Friend WithEvents numQuantity As NumericUpDown
    Friend WithEvents txtPrice As TextBox
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents PanelHeader As Panel
    Friend WithEvents lblTitle As Label
End Class
