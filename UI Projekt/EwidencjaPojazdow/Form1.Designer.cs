namespace EwidencjaPojazdow;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        txtRejestracja = new TextBox();
        txtMarka = new TextBox();
        txtModel = new TextBox();
        txtRok = new TextBox();
        dtpPrzeglad = new DateTimePicker();
        txtWlasciciel = new TextBox();
        btnDodaj = new Button();
        dgvPojazdy = new DataGridView();

        ((System.ComponentModel.ISupportInitialize)dgvPojazdy).BeginInit();
        SuspendLayout();

        // txtRejestracja
        txtRejestracja.Location = new Point(30, 30);
        txtRejestracja.Size = new Size(200, 27);
        txtRejestracja.PlaceholderText = "Nr rejestracyjny";

        // txtMarka
        txtMarka.Location = new Point(30, 70);
        txtMarka.Size = new Size(200, 27);
        txtMarka.PlaceholderText = "Marka";

        // txtModel
        txtModel.Location = new Point(30, 110);
        txtModel.Size = new Size(200, 27);
        txtModel.PlaceholderText = "Model";

        // txtRok
        txtRok.Location = new Point(30, 150);
        txtRok.Size = new Size(200, 27);
        txtRok.PlaceholderText = "Rok produkcji";

        // dtpPrzeglad
        dtpPrzeglad.Location = new Point(30, 190);
        dtpPrzeglad.Size = new Size(200, 27);

        // txtWlasciciel
        txtWlasciciel.Location = new Point(30, 230);
        txtWlasciciel.Size = new Size(200, 27);
        txtWlasciciel.PlaceholderText = "Właściciel";

        // btnDodaj
        btnDodaj.Location = new Point(30, 270);
        btnDodaj.Size = new Size(200, 30);
        btnDodaj.Text = "Dodaj pojazd";
        btnDodaj.Click += btnDodaj_Click;

        // dgvPojazdy
        dgvPojazdy.Location = new Point(260, 30);
        dgvPojazdy.Size = new Size(700, 300);
        dgvPojazdy.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        // Form1
        ClientSize = new Size(1000, 380);
        Controls.Add(txtRejestracja);
        Controls.Add(txtMarka);
        Controls.Add(txtModel);
        Controls.Add(txtRok);
        Controls.Add(dtpPrzeglad);
        Controls.Add(txtWlasciciel);
        Controls.Add(btnDodaj);
        Controls.Add(dgvPojazdy);
        Text = "Ewidencja Pojazdów";

        ((System.ComponentModel.ISupportInitialize)dgvPojazdy).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TextBox txtRejestracja;
    private TextBox txtMarka;
    private TextBox txtModel;
    private TextBox txtRok;
    private DateTimePicker dtpPrzeglad;
    private TextBox txtWlasciciel;
    private Button btnDodaj;
    private DataGridView dgvPojazdy;
}
