using System;
using System.Windows.Forms;

namespace Gimnacio_FitZona

{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ConfigurarInicio();
        }

        private void ConfigurarInicio()
        {
            nudEdad.Minimum = 14;
            nudEdad.Maximum = 80;
            nudEdad.Value = 14;

            grpServicios.Enabled = false;
            pnlResumen.Visible = false;
        }

        private void CambiarPlan_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton opcion = sender as RadioButton;
            if (opcion != null && opcion.Checked)
            {
                grpServicios.Enabled = true;
            }
        }

        private bool CamposValidos()
        {
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("Escribe el nombre del cliente para continuar.", "Dato faltante", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtNombre.Focus();
                return false;
            }

            if (txtTelefono.Text.Trim() == "")
            {
                MessageBox.Show("Escribe un número de teléfono.", "Dato faltante", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtTelefono.Focus();
                return false;
            }

            if (!rbBasico.Checked && !rbEstandar.Checked && !rbPremium.Checked)
            {
                MessageBox.Show("Selecciona uno de los planes disponibles.", "Dato faltante", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }

            if (!rbEfectivo.Checked && !rbTarjeta.Checked && !rbTransferencia.Checked)
            {
                MessageBox.Show("Selecciona una forma de pago.", "Dato faltante", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }

            return true;
        }

        private double CalcularPrecioPlan()
        {
            if (rbBasico.Checked) return 1200.0;
            if (rbEstandar.Checked) return 1800.0;
            if (rbPremium.Checked) return 2500.0;
            return 0.0;
        }

        private double CalcularPrecioServicios()
        {
            double extras = 0.0;
            if (chkEntrenador.Checked) extras += 1000.0;
            if (chkCasillero.Checked) extras += 300.0;
            if (chkSpinning.Checked) extras += 500.0;
            return extras;
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (!CamposValidos()) return;

            double subtotal = CalcularPrecioPlan() + CalcularPrecioServicios();
            double descuento = rbEfectivo.Checked ? subtotal * 0.05 : 0.0;
            double recargo = rbTarjeta.Checked ? subtotal * 0.03 : 0.0;
            double totalPagar = subtotal - descuento + recargo;

            lblSubtotal.Text = "RD$ " + subtotal.ToString("N2");
            lblDescuento.Text = "RD$ " + descuento.ToString("N2");
            lblRecargo.Text = "RD$ " + recargo.ToString("N2");
            lblTotal.Text = "RD$ " + totalPagar.ToString("N2");

            pnlResumen.Visible = true;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Text = string.Empty;
            txtTelefono.Text = string.Empty;

            foreach (Control ctrl in grpPlan.Controls)
            {
                if (ctrl is RadioButton rb) rb.Checked = false;
            }

            foreach (Control ctrl in grpServicios.Controls)
            {
                if (ctrl is CheckBox chk) chk.Checked = false;
            }

            foreach (Control ctrl in grpPago.Controls)
            {
                if (ctrl is RadioButton rb) rb.Checked = false;
            }

            ConfigurarInicio();
            txtNombre.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            var confirmar = MessageBox.Show(
                "¿Deseas cerrar el formulario de inscripción?",
                "Salir del sistema",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmar == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}