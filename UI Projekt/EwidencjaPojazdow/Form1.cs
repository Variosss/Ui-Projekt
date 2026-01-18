namespace EwidencjaPojazdow;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        InicjalizujTabele();
    }

    private void InicjalizujTabele()
    {
        dgvPojazdy.Columns.Add("Rejestracja", "Nr rejestracyjny");
        dgvPojazdy.Columns.Add("Marka", "Marka");
        dgvPojazdy.Columns.Add("Model", "Model");
        dgvPojazdy.Columns.Add("Rok", "Rok produkcji");
        dgvPojazdy.Columns.Add("Przeglad", "Data przeglądu");
        dgvPojazdy.Columns.Add("Wlasciciel", "Wlasciciel");
    }

    private void btnDodaj_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtRejestracja.Text) ||
            string.IsNullOrWhiteSpace(txtMarka.Text) ||
            string.IsNullOrWhiteSpace(txtModel.Text))
        {
            MessageBox.Show("Uzupelnij wymagane pola!");
            return;
        }

        dgvPojazdy.Rows.Add(
            txtRejestracja.Text,
            txtMarka.Text,
            txtModel.Text,
            txtRok.Text,
            dtpPrzeglad.Value.ToShortDateString(),
            txtWlasciciel.Text
        );

        txtRejestracja.Clear();
        txtMarka.Clear();
        txtModel.Clear();
        txtRok.Clear();
        txtWlasciciel.Clear();
    }
}
