<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainForm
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
        PanelSidebar = New Panel()
        btnSales = New Button()
        btnProducts = New Button()
        btnSuppliers = New Button()
        PanelLogo = New Panel()
        lblLogo = New Label()
        PanelMain = New Panel()
        lblWelcome = New Label()
        PanelSidebar.SuspendLayout()
        PanelLogo.SuspendLayout()
        PanelMain.SuspendLayout()
        SuspendLayout()
        ' 
        ' PanelSidebar
        ' 
        PanelSidebar.BackColor = Color.FromArgb(CByte(33), CByte(37), CByte(41))
        PanelSidebar.Controls.Add(btnSales)
        PanelSidebar.Controls.Add(btnProducts)
        PanelSidebar.Controls.Add(btnSuppliers)
        PanelSidebar.Controls.Add(PanelLogo)
        PanelSidebar.Dock = DockStyle.Left
        PanelSidebar.Location = New Point(0, 0)
        PanelSidebar.Name = "PanelSidebar"
        PanelSidebar.Size = New Size(200, 600)
        PanelSidebar.TabIndex = 0
        ' 
        ' btnSales
        ' 
        btnSales.Dock = DockStyle.Top
        btnSales.FlatAppearance.BorderSize = 0
        btnSales.FlatStyle = FlatStyle.Flat
        btnSales.Font = New Font("Segoe UI", 11.0F)
        btnSales.ForeColor = Color.White
        btnSales.Location = New Point(0, 200)
        btnSales.Name = "btnSales"
        btnSales.Size = New Size(200, 60)
        btnSales.TabIndex = 3
        btnSales.Text = "Sales"
        btnSales.UseVisualStyleBackColor = True
        ' 
        ' btnProducts
        ' 
        btnProducts.Dock = DockStyle.Top
        btnProducts.FlatAppearance.BorderSize = 0
        btnProducts.FlatStyle = FlatStyle.Flat
        btnProducts.Font = New Font("Segoe UI", 11.0F)
        btnProducts.ForeColor = Color.White
        btnProducts.Location = New Point(0, 140)
        btnProducts.Name = "btnProducts"
        btnProducts.Size = New Size(200, 60)
        btnProducts.TabIndex = 2
        btnProducts.Text = "Products"
        btnProducts.UseVisualStyleBackColor = True
        ' 
        ' btnSuppliers
        ' 
        btnSuppliers.Dock = DockStyle.Top
        btnSuppliers.FlatAppearance.BorderSize = 0
        btnSuppliers.FlatStyle = FlatStyle.Flat
        btnSuppliers.Font = New Font("Segoe UI", 11.0F)
        btnSuppliers.ForeColor = Color.White
        btnSuppliers.Location = New Point(0, 80)
        btnSuppliers.Name = "btnSuppliers"
        btnSuppliers.Size = New Size(200, 60)
        btnSuppliers.TabIndex = 1
        btnSuppliers.Text = "Suppliers"
        btnSuppliers.UseVisualStyleBackColor = True
        ' 
        ' PanelLogo
        ' 
        PanelLogo.BackColor = Color.FromArgb(CByte(0), CByte(123), CByte(255))
        PanelLogo.Controls.Add(lblLogo)
        PanelLogo.Dock = DockStyle.Top
        PanelLogo.Location = New Point(0, 0)
        PanelLogo.Name = "PanelLogo"
        PanelLogo.Size = New Size(200, 80)
        PanelLogo.TabIndex = 0
        ' 
        ' lblLogo
        ' 
        lblLogo.AutoSize = True
        lblLogo.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold)
        lblLogo.ForeColor = Color.White
        lblLogo.Location = New Point(40, 25)
        lblLogo.Name = "lblLogo"
        lblLogo.Size = New Size(121, 30)
        lblLogo.TabIndex = 0
        lblLogo.Text = "ESHOP Pro"
        ' 
        ' PanelMain
        ' 
        PanelMain.Controls.Add(lblWelcome)
        PanelMain.Dock = DockStyle.Fill
        PanelMain.Location = New Point(200, 0)
        PanelMain.Name = "PanelMain"
        PanelMain.Size = New Size(800, 600)
        PanelMain.TabIndex = 1
        ' 
        ' lblWelcome
        ' 
        lblWelcome.AutoSize = True
        lblWelcome.Font = New Font("Segoe UI", 24.0F)
        lblWelcome.Location = New Point(180, 240)
        lblWelcome.Name = "lblWelcome"
        lblWelcome.Size = New Size(428, 45)
        lblWelcome.TabIndex = 0
        lblWelcome.Text = "GoDigital Shop Management System"
        ' 
        ' MainForm
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1000, 600)
        Controls.Add(PanelMain)
        Controls.Add(PanelSidebar)
        Name = "MainForm"
        Text = "ESHOP Pro - Dashboard"
        PanelSidebar.ResumeLayout(False)
        PanelLogo.ResumeLayout(False)
        PanelLogo.PerformLayout()
        PanelMain.ResumeLayout(False)
        PanelMain.PerformLayout()
        ResumeLayout(False)

    End Sub

    Friend WithEvents PanelSidebar As Panel
    Friend WithEvents PanelLogo As Panel
    Friend WithEvents lblLogo As Label
    Friend WithEvents btnSuppliers As Button
    Friend WithEvents btnProducts As Button
    Friend WithEvents btnSales As Button
    Friend WithEvents PanelMain As Panel
    Friend WithEvents lblWelcome As Label
End Class
