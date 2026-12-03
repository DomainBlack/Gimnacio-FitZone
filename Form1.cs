using System;
using System.Windows.Forms;

namespace Gimnacio
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Plan_CheckedChanged(object sender, EventArgs e)
        {
            if (rbBasico.Checked || rbEstandar.Checked || rbPremium.Checked)
            {
                grpServicios.Enabled = true;
            }
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Por favor, ingrese el nombre completo del cliente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("Por favor, ingrese el teléfono del cliente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefono.Focus();
                return;
            }

            if (!rbBasico.Checked && !rbEstandar.Checked && !rbPremium.Checked)
            {
                MessageBox.Show("Debe seleccionar un plan de inscripción.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!rbEfectivo.Checked && !rbTarjeta.Checked && !rbTransferencia.Checked)
            {
                MessageBox.Show("Debe seleccionar una forma de pago.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double costoPlan = 0;
            if (rbBasico.Checked)
            {
                costoPlan = 1200;
            }
            else if (rbEstandar.Checked)
            {
                costoPlan = 1800;
            }
            else if (rbPremium.Checked)
            {
                costoPlan = 2500;
            }

            double costoServicios = 0;
            if (chkEntrenador.Checked)
            {
                costoServicios += 1000;
            }
            if (chkCasillero.Checked)
            {
                costoServicios += 300;
            }
            if (chkSpinning.Checked)
            {
                costoServicios += 500;
            }

            double subtotal = costoPlan + costoServicios;
            double descuento = 0;
            double recargo = 0;

            if (rbEfectivo.Checked)
            {
                descuento = subtotal * 0.05;
            }
            else if (rbTarjeta.Checked)
            {
                recargo = subtotal * 0.03;
            }

            double total = subtotal - descuento + recargo;

            lblSubtotal.Text = "RD$ " + subtotal.ToString("N2");
            lblDescuento.Text = "RD$ " + descuento.ToString("N2");
            lblRecargo.Text = "RD$ " + recargo.ToString("N2");
            lblTotal.Text = "TOTAL A PAGAR: RD$ " + total.ToString("N2");

            pnlResumen.Visible = true;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            nudEdad.Value = 14;

            rbBasico.Checked = false;
            rbEstandar.Checked = false;
            rbPremium.Checked = false;

            chkEntrenador.Checked = false;
            chkCasillero.Checked = false;
            chkSpinning.Checked = false;
            grpServicios.Enabled = false;

            rbEfectivo.Checked = false;
            rbTarjeta.Checked = false;
            rbTransferencia.Checked = false;

            lblSubtotal.Text = "RD$ 0.00";
            lblDescuento.Text = "RD$ 0.00";
            lblRecargo.Text = "RD$ 0.00";
            lblTotal.Text = "TOTAL A PAGAR: RD$ 0.00";
            pnlResumen.Visible = false;

            txtNombre.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea salir de la aplicación?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
