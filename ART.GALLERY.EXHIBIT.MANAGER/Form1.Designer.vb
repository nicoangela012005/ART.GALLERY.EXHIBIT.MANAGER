<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.tbt1 = New System.Windows.Forms.TextBox()
        Me.cmb = New System.Windows.Forms.ComboBox()
        Me.anex = New System.Windows.Forms.Button()
        Me.ListBox1 = New System.Windows.Forms.ListBox()
        Me.tbt2 = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.addart = New System.Windows.Forms.Button()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.btnclear = New System.Windows.Forms.Button()
        Me.dgv = New System.Windows.Forms.DataGridView()
        Me.nud = New System.Windows.Forms.NumericUpDown()
        CType(Me.dgv, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nud, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'tbt1
        '
        Me.tbt1.Location = New System.Drawing.Point(12, 121)
        Me.tbt1.Name = "tbt1"
        Me.tbt1.Size = New System.Drawing.Size(139, 20)
        Me.tbt1.TabIndex = 0
        '
        'cmb
        '
        Me.cmb.FormattingEnabled = True
        Me.cmb.Location = New System.Drawing.Point(12, 252)
        Me.cmb.Name = "cmb"
        Me.cmb.Size = New System.Drawing.Size(121, 21)
        Me.cmb.TabIndex = 3
        '
        'anex
        '
        Me.anex.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.anex.Font = New System.Drawing.Font("Microsoft Uighur", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.anex.Location = New System.Drawing.Point(686, 284)
        Me.anex.Name = "anex"
        Me.anex.Size = New System.Drawing.Size(108, 26)
        Me.anex.TabIndex = 4
        Me.anex.Text = "Analyze Exhibit"
        Me.anex.UseVisualStyleBackColor = False
        '
        'ListBox1
        '
        Me.ListBox1.BackColor = System.Drawing.SystemColors.Control
        Me.ListBox1.Font = New System.Drawing.Font("Microsoft Uighur", 15.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ListBox1.FormattingEnabled = True
        Me.ListBox1.ItemHeight = 27
        Me.ListBox1.Items.AddRange(New Object() {"Artwork Details"})
        Me.ListBox1.Location = New System.Drawing.Point(895, 66)
        Me.ListBox1.Name = "ListBox1"
        Me.ListBox1.Size = New System.Drawing.Size(502, 328)
        Me.ListBox1.TabIndex = 5
        '
        'tbt2
        '
        Me.tbt2.Location = New System.Drawing.Point(12, 186)
        Me.tbt2.Name = "tbt2"
        Me.tbt2.Size = New System.Drawing.Size(122, 20)
        Me.tbt2.TabIndex = 9
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.Label1.Font = New System.Drawing.Font("Microsoft Uighur", 15.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(12, 90)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(139, 27)
        Me.Label1.TabIndex = 10
        Me.Label1.Text = "Enter Artwork Title"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.Label2.Font = New System.Drawing.Font("Microsoft Uighur", 15.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(12, 156)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(88, 27)
        Me.Label2.TabIndex = 11
        Me.Label2.Text = "Enter Artist"
        '
        'addart
        '
        Me.addart.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.addart.Font = New System.Drawing.Font("Microsoft Uighur", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.addart.Location = New System.Drawing.Point(686, 252)
        Me.addart.Name = "addart"
        Me.addart.Size = New System.Drawing.Size(100, 26)
        Me.addart.TabIndex = 12
        Me.addart.Text = "Add Artwork"
        Me.addart.UseVisualStyleBackColor = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.Label3.Font = New System.Drawing.Font("Microsoft Uighur", 15.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(512, 209)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(44, 27)
        Me.Label3.TabIndex = 13
        Me.Label3.Text = "Price"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.Label4.Font = New System.Drawing.Font("Microsoft Uighur", 15.75!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(13, 222)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(71, 27)
        Me.Label4.TabIndex = 14
        Me.Label4.Text = "Category"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.SystemColors.Highlight
        Me.Label5.Font = New System.Drawing.Font("Palatino Linotype", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(601, 32)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(219, 27)
        Me.Label5.TabIndex = 15
        Me.Label5.Text = "Artesia Digital Gallery"
        '
        'btnclear
        '
        Me.btnclear.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.btnclear.Font = New System.Drawing.Font("Microsoft Uighur", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnclear.Location = New System.Drawing.Point(686, 316)
        Me.btnclear.Name = "btnclear"
        Me.btnclear.Size = New System.Drawing.Size(46, 26)
        Me.btnclear.TabIndex = 16
        Me.btnclear.Text = "Clear"
        Me.btnclear.UseVisualStyleBackColor = False
        '
        'dgv
        '
        Me.dgv.BackgroundColor = System.Drawing.SystemColors.Info
        Me.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgv.Location = New System.Drawing.Point(228, 123)
        Me.dgv.Name = "dgv"
        Me.dgv.Size = New System.Drawing.Size(240, 150)
        Me.dgv.TabIndex = 17
        '
        'nud
        '
        Me.nud.Location = New System.Drawing.Point(13, 295)
        Me.nud.Name = "nud"
        Me.nud.Size = New System.Drawing.Size(120, 20)
        Me.nud.TabIndex = 18
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.ClientSize = New System.Drawing.Size(1504, 450)
        Me.Controls.Add(Me.nud)
        Me.Controls.Add(Me.dgv)
        Me.Controls.Add(Me.btnclear)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.addart)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.tbt2)
        Me.Controls.Add(Me.ListBox1)
        Me.Controls.Add(Me.anex)
        Me.Controls.Add(Me.cmb)
        Me.Controls.Add(Me.tbt1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.dgv, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nud, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents tbt1 As TextBox
    Friend WithEvents cmb As ComboBox
    Friend WithEvents anex As Button
    Friend WithEvents ListBox1 As ListBox
    Friend WithEvents tbt2 As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents addart As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents btnclear As Button
    Friend WithEvents dgv As DataGridView
    Friend WithEvents nud As NumericUpDown
End Class
