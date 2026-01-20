using AdoNetPracticaMartes.Models;
using AdoNetPracticaMartes.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdoNetPracticaMartes
{
    public partial class Form01Practica : Form
    {
        RepositoryDatosHospital repo;
        public Form01Practica()
        {
            InitializeComponent();
            this.repo = new RepositoryDatosHospital();
            this.LoadHospitales();
        }

        private async void cmbHospitales_SelectedIndexChanged(object sender, EventArgs e)
        {
            string hospital = this.cmbHospitales.SelectedItem.ToString();
            DatosHospital datosHospital = await this.repo.GetDatosHospitalByNombreAsync(hospital);
            this.lstEmpleadosHospital.Items.Clear();

            foreach(string empleado in datosHospital.DatosEmpleadoHospital)
            {
                this.lstEmpleadosHospital.Items.Add(empleado);
            }

            this.txtSumaSalarial.Text = datosHospital.SumaSalarial.ToString();
            this.txtMediaSalarial.Text = datosHospital.MediaSalarial.ToString();
            this.txtNumeroPersonas.Text = datosHospital.NumeroPersonas.ToString();
        }

        private async Task LoadHospitales()
        {
            List<string> hospitales = await this.repo.GetHospitalesAsync();

            foreach(string hospital in hospitales)
            {
                this.cmbHospitales.Items.Add(hospital);
            }
        }
    }
}
