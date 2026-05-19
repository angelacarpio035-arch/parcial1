Imports System.Security.Policy

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Button3 = New Button()
        Button1 = New Button()
        Button9 = New Button()
        TabPage3 = New TabPage()
        GroupBox7 = New GroupBox()
        ListBox3 = New ListBox()
        ListBox2 = New ListBox()
        DateTimePicker1 = New DateTimePicker()
        ListBox1 = New ListBox()
        TextBox14 = New TextBox()
        TextBox13 = New TextBox()
        TextBox12 = New TextBox()
        TextBox11 = New TextBox()
        TextBox10 = New TextBox()
        TextBox9 = New TextBox()
        Label22 = New Label()
        Label17 = New Label()
        Label16 = New Label()
        Label15 = New Label()
        Label14 = New Label()
        Label13 = New Label()
        Label12 = New Label()
        Label11 = New Label()
        Label10 = New Label()
        TabPage2 = New TabPage()
        GroupBox3 = New GroupBox()
        DateTimePicker2 = New DateTimePicker()
        PictureBox2 = New PictureBox()
        CheckBox2 = New CheckBox()
        Label8 = New Label()
        GroupBox4 = New GroupBox()
        ListBox4 = New ListBox()
        RadioButton2 = New RadioButton()
        RadioButton1 = New RadioButton()
        Label35 = New Label()
        TextBox4 = New TextBox()
        Label36 = New Label()
        TextBox5 = New TextBox()
        TextBox6 = New TextBox()
        Label18 = New Label()
        Label37 = New Label()
        Label38 = New Label()
        Label39 = New Label()
        TabPage1 = New TabPage()
        GroupBox6 = New GroupBox()
        Label21 = New Label()
        Label20 = New Label()
        TextBox21 = New TextBox()
        TextBox20 = New TextBox()
        TextBox19 = New TextBox()
        TextBox18 = New TextBox()
        Label19 = New Label()
        Label2 = New Label()
        GroupBox2 = New GroupBox()
        TextBox17 = New TextBox()
        TextBox8 = New TextBox()
        TextBox7 = New TextBox()
        Label7 = New Label()
        Label6 = New Label()
        Label5 = New Label()
        GroupBox1 = New GroupBox()
        Label3 = New Label()
        TextBox3 = New TextBox()
        TextBox2 = New TextBox()
        TextBox1 = New TextBox()
        Label9 = New Label()
        Label1 = New Label()
        Label4 = New Label()
        TabControl1 = New TabControl()
        TabPage3.SuspendLayout()
        GroupBox7.SuspendLayout()
        TabPage2.SuspendLayout()
        GroupBox3.SuspendLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox4.SuspendLayout()
        TabPage1.SuspendLayout()
        GroupBox6.SuspendLayout()
        GroupBox2.SuspendLayout()
        GroupBox1.SuspendLayout()
        TabControl1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Button3
        ' 
        Button3.Location = New Point(523, 375)
        Button3.Name = "Button3"
        Button3.Size = New Size(104, 24)
        Button3.TabIndex = 18
        Button3.Text = "cerrar"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(388, 371)
        Button1.Name = "Button1"
        Button1.Size = New Size(126, 27)
        Button1.TabIndex = 17
        Button1.Text = "almacenar info"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Button9
        ' 
        Button9.Location = New Point(274, 370)
        Button9.Name = "Button9"
        Button9.Size = New Size(94, 29)
        Button9.TabIndex = 35
        Button9.Text = "actualizar"
        Button9.UseVisualStyleBackColor = True
        ' 
        ' TabPage3
        ' 
        TabPage3.BackColor = Color.White
        TabPage3.Controls.Add(GroupBox7)
        TabPage3.Location = New Point(4, 24)
        TabPage3.Name = "TabPage3"
        TabPage3.Padding = New Padding(3)
        TabPage3.Size = New Size(583, 278)
        TabPage3.TabIndex = 2
        TabPage3.Text = "mantenimiento"
        ' 
        ' GroupBox7
        ' 
        GroupBox7.Controls.Add(ListBox3)
        GroupBox7.Controls.Add(ListBox2)
        GroupBox7.Controls.Add(DateTimePicker1)
        GroupBox7.Controls.Add(ListBox1)
        GroupBox7.Controls.Add(TextBox14)
        GroupBox7.Controls.Add(TextBox13)
        GroupBox7.Controls.Add(TextBox12)
        GroupBox7.Controls.Add(TextBox11)
        GroupBox7.Controls.Add(TextBox10)
        GroupBox7.Controls.Add(TextBox9)
        GroupBox7.Controls.Add(Label22)
        GroupBox7.Controls.Add(Label17)
        GroupBox7.Controls.Add(Label16)
        GroupBox7.Controls.Add(Label15)
        GroupBox7.Controls.Add(Label14)
        GroupBox7.Controls.Add(Label13)
        GroupBox7.Controls.Add(Label12)
        GroupBox7.Controls.Add(Label11)
        GroupBox7.Controls.Add(Label10)
        GroupBox7.Location = New Point(21, 21)
        GroupBox7.Name = "GroupBox7"
        GroupBox7.Size = New Size(537, 237)
        GroupBox7.TabIndex = 0
        GroupBox7.TabStop = False
        GroupBox7.Text = "clientes"
        ' 
        ' ListBox3
        ' 
        ListBox3.FormattingEnabled = True
        ListBox3.ItemHeight = 15
        ListBox3.Items.AddRange(New Object() {"ZONA 7", "ZONA 0", "TULAM"})
        ListBox3.Location = New Point(93, 163)
        ListBox3.Name = "ListBox3"
        ListBox3.Size = New Size(157, 19)
        ListBox3.TabIndex = 18
        ' 
        ' ListBox2
        ' 
        ListBox2.FormattingEnabled = True
        ListBox2.ItemHeight = 15
        ListBox2.Items.AddRange(New Object() {"DPI", "DNI", "CUI"})
        ListBox2.Location = New Point(142, 137)
        ListBox2.Name = "ListBox2"
        ListBox2.Size = New Size(152, 19)
        ListBox2.TabIndex = 17
        ' 
        ' DateTimePicker1
        ' 
        DateTimePicker1.Location = New Point(314, 93)
        DateTimePicker1.Name = "DateTimePicker1"
        DateTimePicker1.Size = New Size(169, 23)
        DateTimePicker1.TabIndex = 16
        ' 
        ' ListBox1
        ' 
        ListBox1.FormattingEnabled = True
        ListBox1.ItemHeight = 15
        ListBox1.Items.AddRange(New Object() {"femenino", "masculino"})
        ListBox1.Location = New Point(67, 105)
        ListBox1.Name = "ListBox1"
        ListBox1.Size = New Size(155, 19)
        ListBox1.TabIndex = 15
        ' 
        ' TextBox14
        ' 
        TextBox14.BackColor = Color.MistyRose
        TextBox14.Location = New Point(345, 197)
        TextBox14.Name = "TextBox14"
        TextBox14.Size = New Size(141, 23)
        TextBox14.TabIndex = 14
        ' 
        ' TextBox13
        ' 
        TextBox13.BackColor = Color.MistyRose
        TextBox13.Location = New Point(111, 200)
        TextBox13.Name = "TextBox13"
        TextBox13.Size = New Size(130, 23)
        TextBox13.TabIndex = 13
        ' 
        ' TextBox12
        ' 
        TextBox12.BackColor = Color.MistyRose
        TextBox12.Location = New Point(314, 137)
        TextBox12.Name = "TextBox12"
        TextBox12.Size = New Size(169, 23)
        TextBox12.TabIndex = 12
        ' 
        ' TextBox11
        ' 
        TextBox11.BackColor = Color.MistyRose
        TextBox11.Location = New Point(333, 57)
        TextBox11.Name = "TextBox11"
        TextBox11.Size = New Size(169, 23)
        TextBox11.TabIndex = 11
        ' 
        ' TextBox10
        ' 
        TextBox10.BackColor = Color.MistyRose
        TextBox10.Location = New Point(92, 57)
        TextBox10.Name = "TextBox10"
        TextBox10.Size = New Size(149, 23)
        TextBox10.TabIndex = 10
        ' 
        ' TextBox9
        ' 
        TextBox9.BackColor = Color.MistyRose
        TextBox9.Location = New Point(84, 28)
        TextBox9.Name = "TextBox9"
        TextBox9.Size = New Size(157, 23)
        TextBox9.TabIndex = 9
        ' 
        ' Label22
        ' 
        Label22.AutoSize = True
        Label22.Location = New Point(303, 200)
        Label22.Name = "Label22"
        Label22.Size = New Size(36, 15)
        Label22.TabIndex = 8
        Label22.Text = "email"
        ' 
        ' Label17
        ' 
        Label17.AutoSize = True
        Label17.Location = New Point(42, 203)
        Label17.Name = "Label17"
        Label17.Size = New Size(51, 15)
        Label17.TabIndex = 7
        Label17.Text = "telefono"
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Location = New Point(31, 166)
        Label16.Name = "Label16"
        Label16.Size = New Size(56, 15)
        Label16.TabIndex = 6
        Label16.Text = "direccion"
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Location = New Point(31, 137)
        Label15.Name = "Label15"
        Label15.Size = New Size(91, 15)
        Label15.TabIndex = 5
        Label15.Text = "documentacion"
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Location = New Point(269, 93)
        Label14.Name = "Label14"
        Label14.Size = New Size(36, 15)
        Label14.TabIndex = 4
        Label14.Text = "fecha"
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Location = New Point(31, 105)
        Label13.Name = "Label13"
        Label13.Size = New Size(30, 15)
        Label13.TabIndex = 3
        Label13.Text = "sexo"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Location = New Point(269, 64)
        Label12.Name = "Label12"
        Label12.Size = New Size(54, 15)
        Label12.TabIndex = 2
        Label12.Text = "apellidos"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Location = New Point(31, 64)
        Label11.Name = "Label11"
        Label11.Size = New Size(49, 15)
        Label11.TabIndex = 1
        Label11.Text = "nombre"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(31, 30)
        Label10.Name = "Label10"
        Label10.Size = New Size(44, 15)
        Label10.TabIndex = 0
        Label10.Text = "codigo"
        ' 
        ' TabPage2
        ' 
        TabPage2.BackColor = Color.White
        TabPage2.Controls.Add(GroupBox3)
        TabPage2.Controls.Add(GroupBox4)
        TabPage2.Location = New Point(4, 24)
        TabPage2.Name = "TabPage2"
        TabPage2.Padding = New Padding(3)
        TabPage2.Size = New Size(583, 278)
        TabPage2.TabIndex = 1
        TabPage2.Text = "datos generales"
        ' 
        ' GroupBox3
        ' 
        GroupBox3.Controls.Add(DateTimePicker2)
        GroupBox3.Controls.Add(PictureBox2)
        GroupBox3.Controls.Add(CheckBox2)
        GroupBox3.Controls.Add(Label8)
        GroupBox3.Location = New Point(302, 17)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Size = New Size(230, 245)
        GroupBox3.TabIndex = 20
        GroupBox3.TabStop = False
        GroupBox3.Text = "datos del perfil"
        ' 
        ' DateTimePicker2
        ' 
        DateTimePicker2.Location = New Point(23, 181)
        DateTimePicker2.Name = "DateTimePicker2"
        DateTimePicker2.Size = New Size(184, 23)
        DateTimePicker2.TabIndex = 8
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackgroundImage = CType(resources.GetObject("PictureBox2.BackgroundImage"), Image)
        PictureBox2.BackgroundImageLayout = ImageLayout.Zoom
        PictureBox2.ErrorImage = CType(resources.GetObject("PictureBox2.ErrorImage"), Image)
        PictureBox2.Location = New Point(38, 25)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(147, 121)
        PictureBox2.TabIndex = 7
        PictureBox2.TabStop = False
        ' 
        ' CheckBox2
        ' 
        CheckBox2.AutoSize = True
        CheckBox2.Location = New Point(23, 213)
        CheckBox2.Name = "CheckBox2"
        CheckBox2.Size = New Size(162, 19)
        CheckBox2.TabIndex = 6
        CheckBox2.Text = "desea mostrar estos datos"
        CheckBox2.UseVisualStyleBackColor = True
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(23, 159)
        Label8.Name = "Label8"
        Label8.Size = New Size(36, 15)
        Label8.TabIndex = 5
        Label8.Text = "fecha"
        ' 
        ' GroupBox4
        ' 
        GroupBox4.Controls.Add(ListBox4)
        GroupBox4.Controls.Add(RadioButton2)
        GroupBox4.Controls.Add(RadioButton1)
        GroupBox4.Controls.Add(Label35)
        GroupBox4.Controls.Add(TextBox4)
        GroupBox4.Controls.Add(Label36)
        GroupBox4.Controls.Add(TextBox5)
        GroupBox4.Controls.Add(TextBox6)
        GroupBox4.Controls.Add(Label18)
        GroupBox4.Controls.Add(Label37)
        GroupBox4.Controls.Add(Label38)
        GroupBox4.Controls.Add(Label39)
        GroupBox4.Location = New Point(38, 17)
        GroupBox4.Name = "GroupBox4"
        GroupBox4.Size = New Size(232, 245)
        GroupBox4.TabIndex = 19
        GroupBox4.TabStop = False
        GroupBox4.Text = "datos del usuario"
        ' 
        ' ListBox4
        ' 
        ListBox4.FormattingEnabled = True
        ListBox4.ItemHeight = 15
        ListBox4.Items.AddRange(New Object() {"guatemala", "perú", "argentina"})
        ListBox4.Location = New Point(32, 218)
        ListBox4.Name = "ListBox4"
        ListBox4.Size = New Size(175, 19)
        ListBox4.TabIndex = 14
        ' 
        ' RadioButton2
        ' 
        RadioButton2.AutoSize = True
        RadioButton2.Location = New Point(68, 167)
        RadioButton2.Name = "RadioButton2"
        RadioButton2.Size = New Size(80, 19)
        RadioButton2.TabIndex = 13
        RadioButton2.TabStop = True
        RadioButton2.Text = "masculino"
        RadioButton2.UseVisualStyleBackColor = True
        ' 
        ' RadioButton1
        ' 
        RadioButton1.AutoSize = True
        RadioButton1.Location = New Point(68, 142)
        RadioButton1.Name = "RadioButton1"
        RadioButton1.Size = New Size(73, 19)
        RadioButton1.TabIndex = 12
        RadioButton1.TabStop = True
        RadioButton1.Text = "femenno"
        RadioButton1.UseVisualStyleBackColor = True
        ' 
        ' Label35
        ' 
        Label35.AutoSize = True
        Label35.Location = New Point(29, 199)
        Label35.Name = "Label35"
        Label35.Size = New Size(75, 15)
        Label35.TabIndex = 6
        Label35.Text = "nacionalidad"
        ' 
        ' TextBox4
        ' 
        TextBox4.Location = New Point(98, 87)
        TextBox4.Name = "TextBox4"
        TextBox4.Size = New Size(115, 23)
        TextBox4.TabIndex = 11
        ' 
        ' Label36
        ' 
        Label36.AutoSize = True
        Label36.Font = New Font("Bodoni MT", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label36.Location = New Point(29, 129)
        Label36.Name = "Label36"
        Label36.Size = New Size(31, 17)
        Label36.TabIndex = 4
        Label36.Text = "sexo"
        ' 
        ' TextBox5
        ' 
        TextBox5.Location = New Point(98, 56)
        TextBox5.Name = "TextBox5"
        TextBox5.Size = New Size(115, 23)
        TextBox5.TabIndex = 10
        ' 
        ' TextBox6
        ' 
        TextBox6.Location = New Point(98, 29)
        TextBox6.Name = "TextBox6"
        TextBox6.Size = New Size(115, 23)
        TextBox6.TabIndex = 9
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.Location = New Point(41, 166)
        Label18.Name = "Label18"
        Label18.Size = New Size(0, 15)
        Label18.TabIndex = 8
        ' 
        ' Label37
        ' 
        Label37.AutoSize = True
        Label37.Font = New Font("Bodoni MT", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label37.Location = New Point(29, 87)
        Label37.Name = "Label37"
        Label37.Size = New Size(60, 17)
        Label37.TabIndex = 3
        Label37.Text = "apellidom"
        ' 
        ' Label38
        ' 
        Label38.AutoSize = True
        Label38.Font = New Font("Bodoni MT", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label38.Location = New Point(29, 58)
        Label38.Name = "Label38"
        Label38.Size = New Size(56, 17)
        Label38.TabIndex = 2
        Label38.Text = "apellidop"
        ' 
        ' Label39
        ' 
        Label39.AutoSize = True
        Label39.Font = New Font("Bodoni MT", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label39.Location = New Point(29, 29)
        Label39.Name = "Label39"
        Label39.Size = New Size(50, 17)
        Label39.TabIndex = 1
        Label39.Text = "nombre"
        ' 
        ' TabPage1
        ' 
        TabPage1.BackColor = Color.White
        TabPage1.Controls.Add(GroupBox6)
        TabPage1.Controls.Add(GroupBox2)
        TabPage1.Controls.Add(GroupBox1)
        TabPage1.Location = New Point(4, 24)
        TabPage1.Name = "TabPage1"
        TabPage1.Padding = New Padding(3)
        TabPage1.Size = New Size(583, 278)
        TabPage1.TabIndex = 0
        TabPage1.Text = "nuevo cliente"
        ' 
        ' GroupBox6
        ' 
        GroupBox6.Controls.Add(Label21)
        GroupBox6.Controls.Add(Label20)
        GroupBox6.Controls.Add(TextBox21)
        GroupBox6.Controls.Add(TextBox20)
        GroupBox6.Controls.Add(TextBox19)
        GroupBox6.Controls.Add(TextBox18)
        GroupBox6.Controls.Add(Label19)
        GroupBox6.Controls.Add(Label2)
        GroupBox6.Location = New Point(36, 164)
        GroupBox6.Name = "GroupBox6"
        GroupBox6.Size = New Size(505, 98)
        GroupBox6.TabIndex = 23
        GroupBox6.TabStop = False
        GroupBox6.Text = "direccion postal"
        ' 
        ' Label21
        ' 
        Label21.AutoSize = True
        Label21.Location = New Point(293, 54)
        Label21.Name = "Label21"
        Label21.Size = New Size(39, 15)
        Label21.TabIndex = 14
        Label21.Text = "postal"
        ' 
        ' Label20
        ' 
        Label20.AutoSize = True
        Label20.Location = New Point(283, 26)
        Label20.Name = "Label20"
        Label20.Size = New Size(49, 15)
        Label20.TabIndex = 13
        Label20.Text = "numero"
        ' 
        ' TextBox21
        ' 
        TextBox21.Location = New Point(347, 51)
        TextBox21.Name = "TextBox21"
        TextBox21.Size = New Size(135, 23)
        TextBox21.TabIndex = 12
        ' 
        ' TextBox20
        ' 
        TextBox20.Location = New Point(347, 21)
        TextBox20.Name = "TextBox20"
        TextBox20.Size = New Size(132, 23)
        TextBox20.TabIndex = 11
        ' 
        ' TextBox19
        ' 
        TextBox19.Location = New Point(92, 60)
        TextBox19.Name = "TextBox19"
        TextBox19.Size = New Size(119, 23)
        TextBox19.TabIndex = 10
        ' 
        ' TextBox18
        ' 
        TextBox18.Location = New Point(92, 26)
        TextBox18.Name = "TextBox18"
        TextBox18.Size = New Size(119, 23)
        TextBox18.TabIndex = 9
        ' 
        ' Label19
        ' 
        Label19.AutoSize = True
        Label19.Location = New Point(43, 60)
        Label19.Name = "Label19"
        Label19.Size = New Size(31, 15)
        Label19.TabIndex = 8
        Label19.Text = "calle"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(43, 34)
        Label2.Name = "Label2"
        Label2.Size = New Size(43, 15)
        Label2.TabIndex = 7
        Label2.Text = "ciudad"
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(TextBox17)
        GroupBox2.Controls.Add(TextBox8)
        GroupBox2.Controls.Add(TextBox7)
        GroupBox2.Controls.Add(Label7)
        GroupBox2.Controls.Add(Label6)
        GroupBox2.Controls.Add(Label5)
        GroupBox2.Location = New Point(302, 17)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(230, 127)
        GroupBox2.TabIndex = 20
        GroupBox2.TabStop = False
        GroupBox2.Text = "forma de contacto"
        ' 
        ' TextBox17
        ' 
        TextBox17.Location = New Point(81, 89)
        TextBox17.Name = "TextBox17"
        TextBox17.Size = New Size(101, 23)
        TextBox17.TabIndex = 9
        ' 
        ' TextBox8
        ' 
        TextBox8.Location = New Point(81, 60)
        TextBox8.Name = "TextBox8"
        TextBox8.Size = New Size(101, 23)
        TextBox8.TabIndex = 8
        ' 
        ' TextBox7
        ' 
        TextBox7.Location = New Point(81, 31)
        TextBox7.Name = "TextBox7"
        TextBox7.Size = New Size(101, 23)
        TextBox7.TabIndex = 7
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(30, 95)
        Label7.Name = "Label7"
        Label7.Size = New Size(30, 15)
        Label7.TabIndex = 6
        Label7.Text = "mail"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Bodoni MT", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(22, 62)
        Label6.Name = "Label6"
        Label6.Size = New Size(44, 17)
        Label6.TabIndex = 3
        Label6.Text = "celular"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Bodoni MT", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(15, 35)
        Label5.Name = "Label5"
        Label5.Size = New Size(51, 17)
        Label5.TabIndex = 2
        Label5.Text = "telefono"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(TextBox3)
        GroupBox1.Controls.Add(TextBox2)
        GroupBox1.Controls.Add(TextBox1)
        GroupBox1.Controls.Add(Label9)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Location = New Point(50, 17)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(232, 127)
        GroupBox1.TabIndex = 19
        GroupBox1.TabStop = False
        GroupBox1.Text = "datos personales"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(23, 59)
        Label3.Name = "Label3"
        Label3.Size = New Size(49, 15)
        Label3.TabIndex = 5
        Label3.Text = "apellido"
        ' 
        ' TextBox3
        ' 
        TextBox3.Location = New Point(98, 87)
        TextBox3.Name = "TextBox3"
        TextBox3.Size = New Size(115, 23)
        TextBox3.TabIndex = 11
        ' 
        ' TextBox2
        ' 
        TextBox2.Location = New Point(98, 56)
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(115, 23)
        TextBox2.TabIndex = 10
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(98, 29)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(115, 23)
        TextBox1.TabIndex = 9
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(41, 166)
        Label9.Name = "Label9"
        Label9.Size = New Size(0, 15)
        Label9.TabIndex = 8
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Bodoni MT", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(29, 31)
        Label1.Name = "Label1"
        Label1.Size = New Size(50, 17)
        Label1.TabIndex = 4
        Label1.Text = "nombre"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Bodoni MT", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(29, 87)
        Label4.Name = "Label4"
        Label4.Size = New Size(40, 17)
        Label4.TabIndex = 1
        Label4.Text = "CUIT"
        ' 
        ' TabControl1
        ' 
        TabControl1.Controls.Add(TabPage1)
        TabControl1.Controls.Add(TabPage2)
        TabControl1.Controls.Add(TabPage3)
        TabControl1.Location = New Point(82, 58)
        TabControl1.Name = "TabControl1"
        TabControl1.SelectedIndex = 0
        TabControl1.Size = New Size(591, 306)
        TabControl1.TabIndex = 0
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Button3)
        Controls.Add(TabControl1)
        Controls.Add(Button1)
        Controls.Add(Button9)
        Name = "Form1"
        Text = "Form1"
        TabPage3.ResumeLayout(False)
        GroupBox7.ResumeLayout(False)
        GroupBox7.PerformLayout()
        TabPage2.ResumeLayout(False)
        GroupBox3.ResumeLayout(False)
        GroupBox3.PerformLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        GroupBox4.ResumeLayout(False)
        GroupBox4.PerformLayout()
        TabPage1.ResumeLayout(False)
        GroupBox6.ResumeLayout(False)
        GroupBox6.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        TabControl1.ResumeLayout(False)
        ResumeLayout(False)
    End Sub
    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        Dim nombre As Integer
        Dim apellido As Integer
        Dim CUIT As Integer
        Dim telefono As Integer
        Dim celular As Integer
        Dim mail As Integer
        Dim ciudad As Integer
        Dim calle As Integer
        Dim numero As Integer
        Dim postal As Integer
        Dim consulActualiza = "UPDATE clientes SET nombre='" & nombre & "',apellido='" & apellido & "', CUIT='" & CUIT & "',telefono='" & telefono & "',celular='" & celular & "',mail='" & mail & "',ciudad='" & ciudad & "'where postal='" & postal & "'"
        conect.Connection = conectar
        conect.CommandType = CommandType.Text
        conect.CommandText = consulActualiza
        Try
            conect.ExecuteNonQuery()
            MsgBox("datos actualizados con exito")

        Catch ex As Exception
            MsgBox("los dato no fueron actualizados con exito")
            MsgBox(ex.ToString)
        End Try

    End Sub

    Private Sub Label35_Click(sender As Object, e As EventArgs) Handles Label35.Click

    End Sub

    Private Sub Label16_Click(sender As Object, e As EventArgs) Handles Label16.Click

    End Sub
End Class
