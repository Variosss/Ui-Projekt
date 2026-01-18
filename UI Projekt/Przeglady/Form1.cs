using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Przeglady
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();

            LoadReport();
        }

        private void LoadReport()
        {
            var table = new DataTable();
            table.Columns.Add("Rejestracja", typeof(string));
            table.Columns.Add("Marka", typeof(string));
            table.Columns.Add("Wlasciciel", typeof(string));
            table.Columns.Add("DataPrzegladu", typeof(DateTime));
            table.Rows.Add("SMI A5FS", "BMW", "Jan Kowalski", DateTime.Now);
            table.Rows.Add("ST G8SV", "Opel", "Piotr Nowak", DateTime.Now.AddDays(-40));

            var filteredRows = table.AsEnumerable()
                .Where(row => {
                    DateTime dataPrzegladu = row.Field<DateTime>("DataPrzegladu");
                    return dataPrzegladu.Year == DateTime.Now.Year &&
                           dataPrzegladu.Month == DateTime.Now.Month;
                });

            var filteredTable = filteredRows.Any()
                ? filteredRows.CopyToDataTable()
                : table.Clone();

            var rds = new ReportDataSource("CarDataSet", filteredTable);
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(rds);
            reportViewer1.RefreshReport();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            this.reportViewer1.RefreshReport();
        }
    }
}
