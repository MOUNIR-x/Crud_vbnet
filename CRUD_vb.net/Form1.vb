Imports System.Collections
Imports System.Drawing

Public Class Form1

    ' Liste principale
    Private personnes As New ArrayList()
    Private indexEdition As Integer = -1

    ' Classe Personne
    Private Class Personne
        Public Property Nom As String
        Public Property Prenom As String
        Public Property Sexe As String
        Public Property Telephone As String
        Public Property Email As String

        Public Sub New(nom As String, prenom As String, sexe As String, telephone As String, email As String)
            Me.Nom = nom
            Me.Prenom = prenom
            Me.Sexe = sexe
            Me.Telephone = telephone
            Me.Email = email
        End Sub
    End Class

    ' --- Chargement du formulaire ---
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Style du formulaire
        Me.BackColor = Color.White
        Me.Text = "Gestion des personnes"
        Me.Font = New Font("Segoe UI", 10)
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.StartPosition = FormStartPosition.CenterScreen

        ' Labels stylés
        Dim labels As Label() = {lblNom, lblPrenom, lblSexe, lblTel, lblEmail}
        For Each lbl As Label In labels
            lbl.ForeColor = Color.FromArgb(13, 71, 161)
            lbl.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        Next

        ' TextBoxes et ComboBox stylés
        Dim inputs As Control() = {txtNom, txtPrenom, txtTel, txtEmail, cmbSexe}
        For Each ctl As Control In inputs
            ctl.BackColor = Color.White
            ctl.ForeColor = Color.Black
            ctl.Font = New Font("Segoe UI", 10)
            ctl.Margin = New Padding(5)
            If TypeOf ctl Is TextBox Then CType(ctl, TextBox).BorderStyle = BorderStyle.FixedSingle
            If TypeOf ctl Is ComboBox Then CType(ctl, ComboBox).FlatStyle = FlatStyle.Flat
        Next

        ' Bouton Ajouter stylé
        btnAjouter.BackColor = Color.FromArgb(30, 144, 255)
        btnAjouter.ForeColor = Color.White
        btnAjouter.FlatStyle = FlatStyle.Flat
        btnAjouter.FlatAppearance.BorderSize = 0
        btnAjouter.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        btnAjouter.Height = 40
        btnAjouter.Width = 120

        ' --- Configuration DataGridView ---
        DataGridView1.ColumnCount = 5
        DataGridView1.Columns(0).Name = "Nom"
        DataGridView1.Columns(1).Name = "Prénom"
        DataGridView1.Columns(2).Name = "Sexe"
        DataGridView1.Columns(3).Name = "Téléphone"
        DataGridView1.Columns(4).Name = "Email"

        ' Bouton Éditer
        Dim colEdit As New DataGridViewButtonColumn()
        colEdit.HeaderText = "Edit"
        colEdit.Text = "✏"
        colEdit.UseColumnTextForButtonValue = True
        colEdit.FlatStyle = FlatStyle.Flat
        colEdit.DefaultCellStyle.BackColor = Color.FromArgb(255, 152, 0) ' Orange
        colEdit.DefaultCellStyle.ForeColor = Color.White
        DataGridView1.Columns.Add(colEdit)

        ' Bouton Supprimer
        Dim colDelete As New DataGridViewButtonColumn()
        colDelete.HeaderText = "Delete"
        colDelete.Text = "🗑"
        colDelete.UseColumnTextForButtonValue = True
        colDelete.FlatStyle = FlatStyle.Flat
        colDelete.DefaultCellStyle.BackColor = Color.FromArgb(244, 67, 54) ' Rouge
        colDelete.DefaultCellStyle.ForeColor = Color.White
        DataGridView1.Columns.Add(colDelete)

        ' Style général du DataGridView
        With DataGridView1
            .EnableHeadersVisualStyles = False
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 144, 255)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            .ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
            .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            .DefaultCellStyle.Font = New Font("Segoe UI", 10)
            .DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            .AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(230, 240, 255)
            .RowsDefaultCellStyle.BackColor = Color.White
            .GridColor = Color.LightGray
            .RowTemplate.Height = 35
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            .AllowUserToAddRows = False
        End With

        ' ComboBox Sexe
        cmbSexe.Items.Add("Homme")
        cmbSexe.Items.Add("Femme")
    End Sub

    ' --- Ajouter ou modifier une personne ---
    Private Sub btnAjouter_Click(sender As Object, e As EventArgs) Handles btnAjouter.Click
        If txtNom.Text.Trim() = "" Or txtPrenom.Text.Trim() = "" Or cmbSexe.Text = "" Or txtTel.Text.Trim() = "" Or txtEmail.Text.Trim() = "" Then
            MessageBox.Show("Veuillez remplir tous les champs.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If Not IsNumeric(txtTel.Text) Then
            MessageBox.Show("Le numéro de téléphone doit être numérique.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        If Not txtEmail.Text.Contains("@") OrElse Not txtEmail.Text.Contains(".") Then
            MessageBox.Show("Veuillez saisir une adresse email valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        If indexEdition >= 0 Then
            Dim p As Personne = CType(personnes(indexEdition), Personne)
            p.Nom = txtNom.Text
            p.Prenom = txtPrenom.Text
            p.Sexe = cmbSexe.Text
            p.Telephone = txtTel.Text
            p.Email = txtEmail.Text
            MessageBox.Show("Ligne modifiée avec succès.", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Information)
            indexEdition = -1
            btnAjouter.Text = "Ajouter"
        Else
            personnes.Add(New Personne(txtNom.Text, txtPrenom.Text, cmbSexe.Text, txtTel.Text, txtEmail.Text))
        End If

        RafraichirTableau()
        ResetForm()
    End Sub

    ' --- Rafraîchir DataGridView ---
    Private Sub RafraichirTableau()
        DataGridView1.Rows.Clear()
        For Each p As Personne In personnes
            DataGridView1.Rows.Add(p.Nom, p.Prenom, p.Sexe, p.Telephone, p.Email)
        Next
    End Sub

    ' --- Réinitialiser le formulaire ---
    Private Sub ResetForm()
        txtNom.Clear()
        txtPrenom.Clear()
        txtTel.Clear()
        txtEmail.Clear()
        cmbSexe.SelectedIndex = -1
    End Sub

    ' --- Gestion des boutons Éditer et Supprimer ---
    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        If e.RowIndex < 0 OrElse e.RowIndex >= personnes.Count Then Exit Sub

        ' Éditer
        If e.ColumnIndex = 5 Then
            Dim p As Personne = CType(personnes(e.RowIndex), Personne)
            txtNom.Text = p.Nom
            txtPrenom.Text = p.Prenom
            cmbSexe.Text = p.Sexe
            txtTel.Text = p.Telephone
            txtEmail.Text = p.Email
            indexEdition = e.RowIndex
            btnAjouter.Text = "Modifier"
        End If

        ' Supprimer
        If e.ColumnIndex = 6 Then
            Dim result = MessageBox.Show("Voulez-vous vraiment supprimer cette ligne ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = DialogResult.Yes Then
                personnes.RemoveAt(e.RowIndex)
                RafraichirTableau()
            End If
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub
End Class