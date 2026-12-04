using System;
using System.Drawing;
using System.Windows.Forms;

namespace Controles
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlEncabezado;
        private GroupBox grpCliente;
        private GroupBox grpPlan;
        private GroupBox grpServicios;
        private GroupBox grpPago;
        private Panel pnlResumen;
        private Panel pnlBotones;

        private Label lblTitulo;
        private Label lblSubtitulo;

        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblTelefono;
        private TextBox txtTelefono;
        private Label lblEdad;
        private NumericUpDown nudEdad;

        private RadioButton rbBasico;
        private RadioButton rbEstandar;
        private RadioButton rbPremium;

        private CheckBox chkEntrenador;
        private CheckBox chkCasillero;
        private CheckBox chkSpinning;

        private RadioButton rbEfectivo;
        private RadioButton rbTarjeta;
        private RadioButton rbTransferencia;

        private Label lblTituloSubtotal;
        private Label lblSubtotal;
        private Label lblTituloDescuento;
        private Label lblDescuento;
        private Label lblTituloRecargo;
        private Label lblRecargo;
        private Label lblTituloTotal;
        private Label lblTotal;

        private Button btnCalcular;
        private Button btnLimpiar;
        private Button btnSalir;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlEncabezado = new Panel();
            this.lblSubtitulo = new Label();
            this.lblTitulo = new Label();
            this.grpCliente = new GroupBox();
            this.nudEdad = new NumericUpDown();
            this.lblEdad = new Label();
            this.txtTelefono = new TextBox();
            this.lblTelefono = new Label();
            this.txtNombre = new TextBox();
            this.lblNombre = new Label();
            this.grpPlan = new GroupBox();
            this.rbPremium = new RadioButton();
            this.rbEstandar = new RadioButton();
            this.rbBasico = new RadioButton();
            this.grpServicios = new GroupBox();
            this.chkSpinning = new CheckBox();
            this.chkCasillero = new CheckBox();
            this.chkEntrenador = new CheckBox();
            this.grpPago = new GroupBox();
            this.rbTransferencia = new RadioButton();
            this.rbTarjeta = new RadioButton();
            this.rbEfectivo = new RadioButton();
            this.pnlResumen = new Panel();
            this.lblTotal = new Label();
            this.lblTituloTotal = new Label();
            this.lblRecargo = new Label();
            this.lblTituloRecargo = new Label();
            this.lblDescuento = new Label();
            this.lblTituloDescuento = new Label();
            this.lblSubtotal = new Label();
            this.lblTituloSubtotal = new Label();
            this.pnlBotones = new Panel();
            this.btnSalir = new Button();
            this.btnLimpiar = new Button();
            this.btnCalcular = new Button();

            this.pnlEncabezado.SuspendLayout();
            this.grpCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudEdad)).BeginInit();
            this.grpPlan.SuspendLayout();
            this.grpServicios.SuspendLayout();
            this.grpPago.SuspendLayout();
            this.pnlResumen.SuspendLayout();
            this.pnlBotones.SuspendLayout();
            this.SuspendLayout();

            // pnlEncabezado
            this.pnlEncabezado.Controls.Add(this.lblSubtitulo);
            this.pnlEncabezado.Controls.Add(this.lblTitulo);
            this.pnlEncabezado.Location = new Point(15, 12);
            this.pnlEncabezado.Name = "pnlEncabezado";
            this.pnlEncabezado.Size = new Size(650, 75);
            this.pnlEncabezado.TabIndex = 0;
            this.pnlEncabezado.Paint += new PaintEventHandler(this.pnlEncabezado_Paint);

            // lblTitulo
            this.lblTitulo.AutoSize = false;
            this.lblTitulo.BackColor = Color.Transparent;
            this.lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTitulo.ForeColor = Color.White;
            this.lblTitulo.Location = new Point(0, 10);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new Size(650, 32);
            this.lblTitulo.Text = "GIMNASIO FITZONA";
            this.lblTitulo.TextAlign = ContentAlignment.MiddleCenter;

            // lblSubtitulo
            this.lblSubtitulo.AutoSize = false;
            this.lblSubtitulo.BackColor = Color.Transparent;
            this.lblSubtitulo.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.lblSubtitulo.ForeColor = Color.WhiteSmoke;
            this.lblSubtitulo.Location = new Point(0, 42);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new Size(650, 22);
            this.lblSubtitulo.Text = "Formulario de inscripción mensual";
            this.lblSubtitulo.TextAlign = ContentAlignment.MiddleCenter;

            // grpCliente
            this.grpCliente.Controls.Add(this.nudEdad);
            this.grpCliente.Controls.Add(this.lblEdad);
            this.grpCliente.Controls.Add(this.txtTelefono);
            this.grpCliente.Controls.Add(this.lblTelefono);
            this.grpCliente.Controls.Add(this.txtNombre);
            this.grpCliente.Controls.Add(this.lblNombre);
            this.grpCliente.Font = new Font("Segoe UI", 9.5F);
            this.grpCliente.ForeColor = Color.FromArgb(20, 50, 80);
            this.grpCliente.Location = new Point(15, 96);
            this.grpCliente.Name = "grpCliente";
            this.grpCliente.Size = new Size(650, 100);
            this.grpCliente.TabIndex = 1;
            this.grpCliente.TabStop = false;
            this.grpCliente.Text = "Datos del cliente";

            this.lblNombre.AutoSize = true;
            this.lblNombre.ForeColor = Color.Black;
            this.lblNombre.Location = new Point(18, 28);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new Size(115, 17);
            this.lblNombre.Text = "Nombre completo:";

            this.txtNombre.ForeColor = Color.Black;
            this.txtNombre.Location = new Point(140, 25);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new Size(490, 24);
            this.txtNombre.TabIndex = 0;

            this.lblTelefono.AutoSize = true;
            this.lblTelefono.ForeColor = Color.Black;
            this.lblTelefono.Location = new Point(18, 64);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new Size(60, 17);
            this.lblTelefono.Text = "Teléfono:";

            this.txtTelefono.ForeColor = Color.Black;
            this.txtTelefono.Location = new Point(140, 61);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new Size(215, 24);
            this.txtTelefono.TabIndex = 1;

            this.lblEdad.AutoSize = true;
            this.lblEdad.ForeColor = Color.Black;
            this.lblEdad.Location = new Point(395, 64);
            this.lblEdad.Name = "lblEdad";
            this.lblEdad.Size = new Size(41, 17);
            this.lblEdad.Text = "Edad:";

            this.nudEdad.ForeColor = Color.Black;
            this.nudEdad.Location = new Point(445, 61);
            this.nudEdad.Maximum = new decimal(new int[] { 80, 0, 0, 0 });
            this.nudEdad.Minimum = new decimal(new int[] { 14, 0, 0, 0 });
            this.nudEdad.Name = "nudEdad";
            this.nudEdad.Size = new Size(90, 24);
            this.nudEdad.TabIndex = 2;
            this.nudEdad.Value = new decimal(new int[] { 18, 0, 0, 0 });

            // grpPlan
            this.grpPlan.Controls.Add(this.rbPremium);
            this.grpPlan.Controls.Add(this.rbEstandar);
            this.grpPlan.Controls.Add(this.rbBasico);
            this.grpPlan.Font = new Font("Segoe UI", 9.5F);
            this.grpPlan.ForeColor = Color.FromArgb(20, 50, 80);
            this.grpPlan.Location = new Point(15, 206);
            this.grpPlan.Name = "grpPlan";
            this.grpPlan.Size = new Size(205, 135);
            this.grpPlan.TabIndex = 2;
            this.grpPlan.TabStop = false;
            this.grpPlan.Text = "Plan";

            this.rbBasico.AutoSize = true;
            this.rbBasico.ForeColor = Color.Black;
            this.rbBasico.Location = new Point(18, 30);
            this.rbBasico.Name = "rbBasico";
            this.rbBasico.Size = new Size(64, 21);
            this.rbBasico.TabIndex = 0;
            this.rbBasico.Text = "Básico";
            this.rbBasico.UseVisualStyleBackColor = true;
            this.rbBasico.CheckedChanged += new EventHandler(this.Plan_CheckedChanged);

            this.rbEstandar.AutoSize = true;
            this.rbEstandar.ForeColor = Color.Black;
            this.rbEstandar.Location = new Point(18, 62);
            this.rbEstandar.Name = "rbEstandar";
            this.rbEstandar.Size = new Size(78, 21);
            this.rbEstandar.TabIndex = 1;
            this.rbEstandar.Text = "Estándar";
            this.rbEstandar.UseVisualStyleBackColor = true;
            this.rbEstandar.CheckedChanged += new EventHandler(this.Plan_CheckedChanged);

            this.rbPremium.AutoSize = true;
            this.rbPremium.ForeColor = Color.Black;
            this.rbPremium.Location = new Point(18, 94);
            this.rbPremium.Name = "rbPremium";
            this.rbPremium.Size = new Size(79, 21);
            this.rbPremium.TabIndex = 2;
            this.rbPremium.Text = "Premium";
            this.rbPremium.UseVisualStyleBackColor = true;
            this.rbPremium.CheckedChanged += new EventHandler(this.Plan_CheckedChanged);

            // grpServicios
            this.grpServicios.Controls.Add(this.chkSpinning);
            this.grpServicios.Controls.Add(this.chkCasillero);
            this.grpServicios.Controls.Add(this.chkEntrenador);
            this.grpServicios.Enabled = false;
            this.grpServicios.Font = new Font("Segoe UI", 9.5F);
            this.grpServicios.ForeColor = Color.FromArgb(20, 50, 80);
            this.grpServicios.Location = new Point(232, 206);
            this.grpServicios.Name = "grpServicios";
            this.grpServicios.Size = new Size(216, 135);
            this.grpServicios.TabIndex = 3;
            this.grpServicios.TabStop = false;
            this.grpServicios.Text = "Servicios";

            this.chkEntrenador.AutoSize = true;
            this.chkEntrenador.ForeColor = Color.Black;
            this.chkEntrenador.Location = new Point(18, 30);
            this.chkEntrenador.Name = "chkEntrenador";
            this.chkEntrenador.Size = new Size(146, 21);
            this.chkEntrenador.TabIndex = 0;
            this.chkEntrenador.Text = "Entrenador personal";
            this.chkEntrenador.UseVisualStyleBackColor = true;

            this.chkCasillero.AutoSize = true;
            this.chkCasillero.ForeColor = Color.Black;
            this.chkCasillero.Location = new Point(18, 62);
            this.chkCasillero.Name = "chkCasillero";
            this.chkCasillero.Size = new Size(78, 21);
            this.chkCasillero.TabIndex = 1;
            this.chkCasillero.Text = "Casillero";
            this.chkCasillero.UseVisualStyleBackColor = true;

            this.chkSpinning.AutoSize = true;
            this.chkSpinning.ForeColor = Color.Black;
            this.chkSpinning.Location = new Point(18, 94);
            this.chkSpinning.Name = "chkSpinning";
            this.chkSpinning.Size = new Size(135, 21);
            this.chkSpinning.TabIndex = 2;
            this.chkSpinning.Text = "Clases de spinning";
            this.chkSpinning.UseVisualStyleBackColor = true;

            // grpPago
            this.grpPago.Controls.Add(this.rbTransferencia);
            this.grpPago.Controls.Add(this.rbTarjeta);
            this.grpPago.Controls.Add(this.rbEfectivo);
            this.grpPago.Font = new Font("Segoe UI", 9.5F);
            this.grpPago.ForeColor = Color.FromArgb(20, 50, 80);
            this.grpPago.Location = new Point(460, 206);
            this.grpPago.Name = "grpPago";
            this.grpPago.Size = new Size(205, 135);
            this.grpPago.TabIndex = 4;
            this.grpPago.TabStop = false;
            this.grpPago.Text = "Forma de pago";

            this.rbEfectivo.AutoSize = true;
            this.rbEfectivo.ForeColor = Color.Black;
            this.rbEfectivo.Location = new Point(18, 30);
            this.rbEfectivo.Name = "rbEfectivo";
            this.rbEfectivo.Size = new Size(71, 21);
            this.rbEfectivo.TabIndex = 0;
            this.rbEfectivo.Text = "Efectivo";
            this.rbEfectivo.UseVisualStyleBackColor = true;

            this.rbTarjeta.AutoSize = true;
            this.rbTarjeta.ForeColor = Color.Black;
            this.rbTarjeta.Location = new Point(18, 62);
            this.rbTarjeta.Name = "rbTarjeta";
            this.rbTarjeta.Size = new Size(65, 21);
            this.rbTarjeta.TabIndex = 1;
            this.rbTarjeta.Text = "Tarjeta";
            this.rbTarjeta.UseVisualStyleBackColor = true;

            this.rbTransferencia.AutoSize = true;
            this.rbTransferencia.ForeColor = Color.Black;
            this.rbTransferencia.Location = new Point(18, 94);
            this.rbTransferencia.Name = "rbTransferencia";
            this.rbTransferencia.Size = new Size(103, 21);
            this.rbTransferencia.TabIndex = 2;
            this.rbTransferencia.Text = "Transferencia";
            this.rbTransferencia.UseVisualStyleBackColor = true;

            // pnlResumen
            this.pnlResumen.BackColor = Color.FromArgb(232, 243, 248);
            this.pnlResumen.BorderStyle = BorderStyle.FixedSingle;
            this.pnlResumen.Controls.Add(this.lblTotal);
            this.pnlResumen.Controls.Add(this.lblTituloTotal);
            this.pnlResumen.Controls.Add(this.lblRecargo);
            this.pnlResumen.Controls.Add(this.lblTituloRecargo);
            this.pnlResumen.Controls.Add(this.lblDescuento);
            this.pnlResumen.Controls.Add(this.lblTituloDescuento);
            this.pnlResumen.Controls.Add(this.lblSubtotal);
            this.pnlResumen.Controls.Add(this.lblTituloSubtotal);
            this.pnlResumen.Location = new Point(15, 355);
            this.pnlResumen.Name = "pnlResumen";
            this.pnlResumen.Size = new Size(650, 120);
            this.pnlResumen.TabIndex = 5;
            this.pnlResumen.Visible = false;

            this.lblTituloSubtotal.AutoSize = true;
            this.lblTituloSubtotal.Font = new Font("Segoe UI", 9.5F);
            this.lblTituloSubtotal.Location = new Point(18, 12);
            this.lblTituloSubtotal.Name = "lblTituloSubtotal";
            this.lblTituloSubtotal.Text = "Subtotal:";

            this.lblSubtotal.AutoSize = true;
            this.lblSubtotal.Font = new Font("Segoe UI", 9.5F);
            this.lblSubtotal.Location = new Point(140, 12);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Text = "RD$ 0.00";

            this.lblTituloDescuento.AutoSize = true;
            this.lblTituloDescuento.Font = new Font("Segoe UI", 9.5F);
            this.lblTituloDescuento.Location = new Point(18, 36);
            this.lblTituloDescuento.Name = "lblTituloDescuento";
            this.lblTituloDescuento.Text = "Descuento:";

            this.lblDescuento.AutoSize = true;
            this.lblDescuento.Font = new Font("Segoe UI", 9.5F);
            this.lblDescuento.Location = new Point(140, 36);
            this.lblDescuento.Name = "lblDescuento";
            this.lblDescuento.Text = "RD$ 0.00";

            this.lblTituloRecargo.AutoSize = true;
            this.lblTituloRecargo.Font = new Font("Segoe UI", 9.5F);
            this.lblTituloRecargo.Location = new Point(18, 60);
            this.lblTituloRecargo.Name = "lblTituloRecargo";
            this.lblTituloRecargo.Text = "Recargo:";

            this.lblRecargo.AutoSize = true;
            this.lblRecargo.Font = new Font("Segoe UI", 9.5F);
            this.lblRecargo.Location = new Point(140, 60);
            this.lblRecargo.Name = "lblRecargo";
            this.lblRecargo.Text = "RD$ 0.00";

            this.lblTituloTotal.AutoSize = true;
            this.lblTituloTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblTituloTotal.ForeColor = Color.FromArgb(16, 48, 78);
            this.lblTituloTotal.Location = new Point(18, 86);
            this.lblTituloTotal.Name = "lblTituloTotal";
            this.lblTituloTotal.Text = "TOTAL A PAGAR:";

            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblTotal.ForeColor = Color.FromArgb(16, 48, 78);
            this.lblTotal.Location = new Point(165, 86);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Text = "RD$ 0.00";

            // pnlBotones
            this.pnlBotones.Controls.Add(this.btnSalir);
            this.pnlBotones.Controls.Add(this.btnLimpiar);
            this.pnlBotones.Controls.Add(this.btnCalcular);
            this.pnlBotones.Location = new Point(15, 485);
            this.pnlBotones.Name = "pnlBotones";
            this.pnlBotones.Size = new Size(650, 50);
            this.pnlBotones.TabIndex = 6;

            this.btnCalcular.Font = new Font("Segoe UI", 9.5F);
            this.btnCalcular.Location = new Point(60, 8);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new Size(145, 34);
            this.btnCalcular.TabIndex = 0;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new EventHandler(this.btnCalcular_Click);

            this.btnLimpiar.Font = new Font("Segoe UI", 9.5F);
            this.btnLimpiar.Location = new Point(252, 8);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new Size(145, 34);
            this.btnLimpiar.TabIndex = 1;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new EventHandler(this.btnLimpiar_Click);

            this.btnSalir.Font = new Font("Segoe UI", 9.5F);
            this.btnSalir.Location = new Point(445, 8);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new Size(145, 34);
            this.btnSalir.TabIndex = 2;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new EventHandler(this.btnSalir_Click);

            // Form1
            this.ClientSize = new Size(680, 548);
            this.Controls.Add(this.pnlBotones);
            this.Controls.Add(this.pnlResumen);
            this.Controls.Add(this.grpPago);
            this.Controls.Add(this.grpServicios);
            this.Controls.Add(this.grpPlan);
            this.Controls.Add(this.grpCliente);
            this.Controls.Add(this.pnlEncabezado);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "FitZona - Inscripción";

            this.pnlEncabezado.ResumeLayout(false);
            this.grpCliente.ResumeLayout(false);
            this.grpCliente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudEdad)).EndInit();
            this.grpPlan.ResumeLayout(false);
            this.grpPlan.PerformLayout();
            this.grpServicios.ResumeLayout(false);
            this.grpServicios.PerformLayout();
            this.grpPago.ResumeLayout(false);
            this.grpPago.PerformLayout();
            this.pnlResumen.ResumeLayout(false);
            this.pnlResumen.PerformLayout();
            this.pnlBotones.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
