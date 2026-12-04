using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace Controles
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pnlEncabezado_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = pnlEncabezado.ClientRectangle;
            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                Color.FromArgb(18, 43, 73),
                Color.FromArgb(24, 108, 138),
                LinearGradientMode.Horizontal))
            {
                e.Graphics.FillRectangle(brush, rect);
            }
        }

        private void Plan_CheckedChanged(object sender, EventArgs e)
        {
            grpServicios.Enabled = rbBasico.Checked || rbEstandar.Checked || rbPremium.Checked;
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
                MessageBox.Show("Por favor, seleccione un plan de membresía.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!rbEfectivo.Checked && !rbTarjeta.Checked && !rbTransferencia.Checked)
            {
                MessageBox.Show("Por favor, seleccione una forma de pago.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal montoPlan = 0m;
            if (rbBasico.Checked) montoPlan = 1200m;
            else if (rbEstandar.Checked) montoPlan = 1800m;
            else if (rbPremium.Checked) montoPlan = 2500m;

            decimal montoServicios = 0m;
            if (chkEntrenador.Checked) montoServicios += 1000m;
            if (chkCasillero.Checked) montoServicios += 300m;
            if (chkSpinning.Checked) montoServicios += 500m;

            decimal subtotal = montoPlan + montoServicios;

            decimal descuento = 0m;
            decimal recargo = 0m;

            if (rbEfectivo.Checked)
            {
                descuento = subtotal * 0.05m;
            }
            else if (rbTarjeta.Checked)
            {
                recargo = subtotal * 0.03m;
            }

            decimal total = subtotal - descuento + recargo;

            CultureInfo formatoMoneda = CultureInfo.InvariantCulture;
            lblSubtotal.Text = $"RD$ {subtotal.ToString("N2", formatoMoneda)}";
            lblDescuento.Text = $"RD$ {descuento.ToString("N2", formatoMoneda)}";
            lblRecargo.Text = $"RD$ {recargo.ToString("N2", formatoMoneda)}";
            lblTotal.Text = $"RD$ {total.ToString("N2", formatoMoneda)}";

            pnlResumen.Visible = true;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            nudEdad.Value = 18;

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

            pnlResumen.Visible = false;
            lblSubtotal.Text = "RD$ 0.00";
            lblDescuento.Text = "RD$ 0.00";
            lblRecargo.Text = "RD$ 0.00";
            lblTotal.Text = "RD$ 0.00";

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