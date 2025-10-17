Imports System.Collections

Public Class Form1

    ' Liste principale contenant les personnes
    Private personnes As New ArrayList()
    Private indexEdition As Integer = -1 ' Pour suivre la ligne en cours de modification

    ' Classe représentant une personne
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

    ' Chargement du formulaire
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Configuration des colonnes du DataGridView
        DataGridView1.ColumnCount = 5
        DataGridView1.Columns(0).Name = "Nom"
        DataGridView1.Columns(1).Name = "Prénom"
        DataGridView1.Columns(2).Name = "Sexe"
        DataGridView1.Columns(3).Name = "Téléphone"
        DataGridView1.Columns(4).Name = "Email"

        ' Ajout des boutons Éditer et Supprimer
        Dim colEdit As New DataGridViewButtonColumn()
        colEdit.HeaderText = "Éditer"
        colEdit.Text = "✏"
        colEdit.UseColumnTextForButtonValue = True
        DataGridView1.Columns.Add(colEdit)

        Dim colDelete As New DataGridViewButtonColumn()
        colDelete.HeaderText = "Supprimer"
        colDelete.Text = "🗑"
        colDelete.UseColumnTextForButtonValue = True
        DataGridView1.Columns.Add(colDelete)

        ' Configuration du ComboBox
        cmbSexe.Items.Add("Homme")
        cmbSexe.Items.Add("Femme")
    End Sub

    ' Bouton Ajouter ou Modifier
    Private Sub btnAjouter_Click(sender As Object, e As EventArgs) Handles btnAjouter.Click
        ' Validation des champs
        If txtNom.Text.Trim() = "" Or txtPrenom.Text.Trim() = "" Or cmbSexe.Text = "" Or txtTel.Text.Trim() = "" Or txtEmail.Text.Trim() = "" Then
            MessageBox.Show("Veuillez remplir tous les champs.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Vérification simple du numéro
        If Not IsNumeric(txtTel.Text) Then
            MessageBox.Show("Le numéro de téléphone doit être numérique.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' Vérification de l’email
        If Not txtEmail.Text.Contains("@") OrElse Not txtEmail.Text.Contains(".") Then
            MessageBox.Show("Veuillez saisir une adresse email valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' Mode édition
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
            ' Création et ajout d’une nouvelle personne
            Dim p As New Personne(txtNom.Text, txtPrenom.Text, cmbSexe.Text, txtTel.Text, txtEmail.Text)
            personnes.Add(p)
        End If

        ' Rafraîchir le tableau
        RafraichirTableau()

        ' Réinitialiser les champs
        txtNom.Clear()
        txtPrenom.Clear()
        txtTel.Clear()
        txtEmail.Clear()
        cmbSexe.SelectedIndex = -1
    End Sub

    ' Mise à jour de l'affichage du DataGridView
    Private Sub RafraichirTableau()
        DataGridView1.Rows.Clear()
        For Each p As Personne In personnes
            DataGridView1.Rows.Add(p.Nom, p.Prenom, p.Sexe, p.Telephone, p.Email)
        Next
    End Sub

    ' Clic sur une cellule du DataGridView
    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        If e.RowIndex < 0 OrElse e.RowIndex >= personnes.Count Then Exit Sub

        ' Bouton Éditer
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

        ' Bouton Supprimer
        If e.ColumnIndex = 6 Then
            Dim result = MessageBox.Show("Voulez-vous vraiment supprimer cette ligne ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = DialogResult.Yes Then
                personnes.RemoveAt(e.RowIndex)
                RafraichirTableau()
            End If
        End If
    End Sub

End Class