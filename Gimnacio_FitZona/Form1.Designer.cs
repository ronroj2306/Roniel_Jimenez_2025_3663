namespace Gimnacio_FitZona

{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lblEncabezadoSub;
        private System.Windows.Forms.Label lblEncabezadoTitulo;
        private System.Windows.Forms.GroupBox grpCliente;
        private System.Windows.Forms.NumericUpDown nudEdad;
        private System.Windows.Forms.Label lblEtiquetaEdad;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.Label lblEtiquetaTel;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblEtiquetaNom;
        private System.Windows.Forms.GroupBox grpPlan;
        private System.Windows.Forms.RadioButton rbPremium;
        private System.Windows.Forms.RadioButton rbEstandar;
        private System.Windows.Forms.RadioButton rbBasico;
        private System.Windows.Forms.GroupBox grpServicios;
        private System.Windows.Forms.CheckBox chkSpinning;
        private System.Windows.Forms.CheckBox chkCasillero;
        private System.Windows.Forms.CheckBox chkEntrenador;
        private System.Windows.Forms.GroupBox grpPago;
        private System.Windows.Forms.RadioButton rbTransferencia;
        private System.Windows.Forms.RadioButton rbTarjeta;
        private System.Windows.Forms.RadioButton rbEfectivo;
        private System.Windows.Forms.Panel pnlResumen;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblDescTotal;
        private System.Windows.Forms.Label lblRecargo;
        private System.Windows.Forms.Label lblDescRecargo;
        private System.Windows.Forms.Label lblDescuento;
        private System.Windows.Forms.Label lblDescDescuento;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Label lblDescSubtotal;
        private System.Windows.Forms.Panel pnlBotones;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnCalcular;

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
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.lblEncabezadoSub = new System.Windows.Forms.Label();
            this.lblEncabezadoTitulo = new System.Windows.Forms.Label();
            this.grpCliente = new System.Windows.Forms.GroupBox();
            this.nudEdad = new System.Windows.Forms.NumericUpDown();
            this.lblEtiquetaEdad = new System.Windows.Forms.Label();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.lblEtiquetaTel = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblEtiquetaNom = new System.Windows.Forms.Label();
            this.grpPlan = new System.Windows.Forms.GroupBox();
            this.rbPremium = new System.Windows.Forms.RadioButton();
            this.rbEstandar = new System.Windows.Forms.RadioButton();
            this.rbBasico = new System.Windows.Forms.RadioButton();
            this.grpServicios = new System.Windows.Forms.GroupBox();
            this.chkSpinning = new System.Windows.Forms.CheckBox();
            this.chkCasillero = new System.Windows.Forms.CheckBox();
            this.chkEntrenador = new System.Windows.Forms.CheckBox();
            this.grpPago = new System.Windows.Forms.GroupBox();
            this.rbTransferencia = new System.Windows.Forms.RadioButton();
            this.rbTarjeta = new System.Windows.Forms.RadioButton();
            this.rbEfectivo = new System.Windows.Forms.RadioButton();
            this.pnlResumen = new System.Windows.Forms.Panel();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblDescTotal = new System.Windows.Forms.Label();
            this.lblRecargo = new System.Windows.Forms.Label();
            this.lblDescRecargo = new System.Windows.Forms.Label();
            this.lblDescuento = new System.Windows.Forms.Label();
            this.lblDescDescuento = new System.Windows.Forms.Label();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.lblDescSubtotal = new System.Windows.Forms.Label();
            this.pnlBotones = new System.Windows.Forms.Panel();
            this.btnSalir = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnCalcular = new System.Windows.Forms.Button();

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
            this.pnlEncabezado.BackColor = System.Drawing.Color.FromArgb(24, 49, 79);
            this.pnlEncabezado.Controls.Add(this.lblEncabezadoSub);
            this.pnlEncabezado.Controls.Add(this.lblEncabezadoTitulo);
            this.pnlEncabezado.Location = new System.Drawing.Point(18, 15);
            this.pnlEncabezado.Name = "pnlEncabezado";
            this.pnlEncabezado.Size = new System.Drawing.Size(640, 72);
            this.pnlEncabezado.TabIndex = 0;

            // lblEncabezadoTitulo
            this.lblEncabezadoTitulo.AutoSize = false;
            this.lblEncabezadoTitulo.Font = new System.Drawing.Font("Segoe UI", 15.5F, System.Drawing.FontStyle.Bold);
            this.lblEncabezadoTitulo.ForeColor = System.Drawing.Color.White;
            this.lblEncabezadoTitulo.Location = new System.Drawing.Point(0, 9);
            this.lblEncabezadoTitulo.Name = "lblEncabezadoTitulo";
            this.lblEncabezadoTitulo.Size = new System.Drawing.Size(640, 30);
            this.lblEncabezadoTitulo.Text = "GIMNASIO FITZONA";
            this.lblEncabezadoTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblEncabezadoSub
            this.lblEncabezadoSub.AutoSize = false;
            this.lblEncabezadoSub.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblEncabezadoSub.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblEncabezadoSub.Location = new System.Drawing.Point(0, 40);
            this.lblEncabezadoSub.Name = "lblEncabezadoSub";
            this.lblEncabezadoSub.Size = new System.Drawing.Size(640, 22);
            this.lblEncabezadoSub.Text = "Formulario de inscripción mensual";
            this.lblEncabezadoSub.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // grpCliente
            this.grpCliente.Controls.Add(this.nudEdad);
            this.grpCliente.Controls.Add(this.lblEtiquetaEdad);
            this.grpCliente.Controls.Add(this.txtTelefono);
            this.grpCliente.Controls.Add(this.lblEtiquetaTel);
            this.grpCliente.Controls.Add(this.txtNombre);
            this.grpCliente.Controls.Add(this.lblEtiquetaNom);
            this.grpCliente.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.grpCliente.ForeColor = System.Drawing.Color.FromArgb(24, 49, 79);
            this.grpCliente.Location = new System.Drawing.Point(18, 98);
            this.grpCliente.Name = "grpCliente";
            this.grpCliente.Size = new System.Drawing.Size(640, 102);
            this.grpCliente.TabIndex = 1;
            this.grpCliente.TabStop = false;
            this.grpCliente.Text = "Datos del cliente";

            // lblEtiquetaNom
            this.lblEtiquetaNom.AutoSize = true;
            this.lblEtiquetaNom.ForeColor = System.Drawing.Color.Black;
            this.lblEtiquetaNom.Location = new System.Drawing.Point(16, 28);
            this.lblEtiquetaNom.Name = "lblEtiquetaNom";
            this.lblEtiquetaNom.Size = new System.Drawing.Size(113, 17);
            this.lblEtiquetaNom.Text = "Nombre completo:";

            // txtNombre
            this.txtNombre.Location = new System.Drawing.Point(140, 25);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(478, 24);
            this.txtNombre.TabIndex = 0;

            // lblEtiquetaTel
            this.lblEtiquetaTel.AutoSize = true;
            this.lblEtiquetaTel.ForeColor = System.Drawing.Color.Black;
            this.lblEtiquetaTel.Location = new System.Drawing.Point(16, 65);
            this.lblEtiquetaTel.Name = "lblEtiquetaTel";
            this.lblEtiquetaTel.Size = new System.Drawing.Size(61, 17);
            this.lblEtiquetaTel.Text = "Teléfono:";

            // txtTelefono
            this.txtTelefono.Location = new System.Drawing.Point(140, 62);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(215, 24);
            this.txtTelefono.TabIndex = 1;

            // lblEtiquetaEdad
            this.lblEtiquetaEdad.AutoSize = true;
            this.lblEtiquetaEdad.ForeColor = System.Drawing.Color.Black;
            this.lblEtiquetaEdad.Location = new System.Drawing.Point(395, 65);
            this.lblEtiquetaEdad.Name = "lblEtiquetaEdad";
            this.lblEtiquetaEdad.Size = new System.Drawing.Size(41, 17);
            this.lblEtiquetaEdad.Text = "Edad:";

            // nudEdad
            this.nudEdad.Location = new System.Drawing.Point(448, 62);
            this.nudEdad.Maximum = new decimal(new int[] { 80, 0, 0, 0 });
            this.nudEdad.Minimum = new decimal(new int[] { 14, 0, 0, 0 });
            this.nudEdad.Name = "nudEdad";
            this.nudEdad.Size = new System.Drawing.Size(85, 24);
            this.nudEdad.TabIndex = 2;
            this.nudEdad.Value = new decimal(new int[] { 14, 0, 0, 0 });

            // grpPlan
            this.grpPlan.Controls.Add(this.rbPremium);
            this.grpPlan.Controls.Add(this.rbEstandar);
            this.grpPlan.Controls.Add(this.rbBasico);
            this.grpPlan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.grpPlan.ForeColor = System.Drawing.Color.FromArgb(24, 49, 79);
            this.grpPlan.Location = new System.Drawing.Point(18, 212);
            this.grpPlan.Name = "grpPlan";
            this.grpPlan.Size = new System.Drawing.Size(196, 138);
            this.grpPlan.TabIndex = 2;
            this.grpPlan.TabStop = false;
            this.grpPlan.Text = "Plan";

            // rbBasico
            this.rbBasico.AutoSize = true;
            this.rbBasico.ForeColor = System.Drawing.Color.Black;
            this.rbBasico.Location = new System.Drawing.Point(16, 30);
            this.rbBasico.Name = "rbBasico";
            this.rbBasico.Size = new System.Drawing.Size(65, 21);
            this.rbBasico.TabIndex = 0;
            this.rbBasico.Text = "Básico";
            this.rbBasico.CheckedChanged += new System.EventHandler(this.CambiarPlan_CheckedChanged);

            // rbEstandar
            this.rbEstandar.AutoSize = true;
            this.rbEstandar.ForeColor = System.Drawing.Color.Black;
            this.rbEstandar.Location = new System.Drawing.Point(16, 64);
            this.rbEstandar.Name = "rbEstandar";
            this.rbEstandar.Size = new System.Drawing.Size(79, 21);
            this.rbEstandar.TabIndex = 1;
            this.rbEstandar.Text = "Estándar";
            this.rbEstandar.CheckedChanged += new System.EventHandler(this.CambiarPlan_CheckedChanged);

            // rbPremium
            this.rbPremium.AutoSize = true;
            this.rbPremium.ForeColor = System.Drawing.Color.Black;
            this.rbPremium.Location = new System.Drawing.Point(16, 98);
            this.rbPremium.Name = "rbPremium";
            this.rbPremium.Size = new System.Drawing.Size(81, 21);
            this.rbPremium.TabIndex = 2;
            this.rbPremium.Text = "Premium";
            this.rbPremium.CheckedChanged += new System.EventHandler(this.CambiarPlan_CheckedChanged);

            // grpServicios
            this.grpServicios.Controls.Add(this.chkSpinning);
            this.grpServicios.Controls.Add(this.chkCasillero);
            this.grpServicios.Controls.Add(this.chkEntrenador);
            this.grpServicios.Enabled = false;
            this.grpServicios.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.grpServicios.ForeColor = System.Drawing.Color.FromArgb(24, 49, 79);
            this.grpServicios.Location = new System.Drawing.Point(226, 212);
            this.grpServicios.Name = "grpServicios";
            this.grpServicios.Size = new System.Drawing.Size(224, 138);
            this.grpServicios.TabIndex = 3;
            this.grpServicios.TabStop = false;
            this.grpServicios.Text = "Servicios";

            // chkEntrenador
            this.chkEntrenador.AutoSize = true;
            this.chkEntrenador.ForeColor = System.Drawing.Color.Black;
            this.chkEntrenador.Location = new System.Drawing.Point(16, 30);
            this.chkEntrenador.Name = "chkEntrenador";
            this.chkEntrenador.Size = new System.Drawing.Size(148, 21);
            this.chkEntrenador.TabIndex = 0;
            this.chkEntrenador.Text = "Entrenador personal";

            // chkCasillero
            this.chkCasillero.AutoSize = true;
            this.chkCasillero.ForeColor = System.Drawing.Color.Black;
            this.chkCasillero.Location = new System.Drawing.Point(16, 64);
            this.chkCasillero.Name = "chkCasillero";
            this.chkCasillero.Size = new System.Drawing.Size(81, 21);
            this.chkCasillero.TabIndex = 1;
            this.chkCasillero.Text = "Casillero";

            // chkSpinning
            this.chkSpinning.AutoSize = true;
            this.chkSpinning.ForeColor = System.Drawing.Color.Black;
            this.chkSpinning.Location = new System.Drawing.Point(16, 98);
            this.chkSpinning.Name = "chkSpinning";
            this.chkSpinning.Size = new System.Drawing.Size(137, 21);
            this.chkSpinning.TabIndex = 2;
            this.chkSpinning.Text = "Clases de spinning";

            // grpPago
            this.grpPago.Controls.Add(this.rbTransferencia);
            this.grpPago.Controls.Add(this.rbTarjeta);
            this.grpPago.Controls.Add(this.rbEfectivo);
            this.grpPago.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.grpPago.ForeColor = System.Drawing.Color.FromArgb(24, 49, 79);
            this.grpPago.Location = new System.Drawing.Point(462, 212);
            this.grpPago.Name = "grpPago";
            this.grpPago.Size = new System.Drawing.Size(196, 138);
            this.grpPago.TabIndex = 4;
            this.grpPago.TabStop = false;
            this.grpPago.Text = "Forma de pago";

            // rbEfectivo
            this.rbEfectivo.AutoSize = true;
            this.rbEfectivo.ForeColor = System.Drawing.Color.Black;
            this.rbEfectivo.Location = new System.Drawing.Point(16, 30);
            this.rbEfectivo.Name = "rbEfectivo";
            this.rbEfectivo.Size = new System.Drawing.Size(73, 21);
            this.rbEfectivo.TabIndex = 0;
            this.rbEfectivo.Text = "Efectivo";

            // rbTarjeta
            this.rbTarjeta.AutoSize = true;
            this.rbTarjeta.ForeColor = System.Drawing.Color.Black;
            this.rbTarjeta.Location = new System.Drawing.Point(16, 64);
            this.rbTarjeta.Name = "rbTarjeta";
            this.rbTarjeta.Size = new System.Drawing.Size(67, 21);
            this.rbTarjeta.TabIndex = 1;
            this.rbTarjeta.Text = "Tarjeta";

            // rbTransferencia
            this.rbTransferencia.AutoSize = true;
            this.rbTransferencia.ForeColor = System.Drawing.Color.Black;
            this.rbTransferencia.Location = new System.Drawing.Point(16, 98);
            this.rbTransferencia.Name = "rbTransferencia";
            this.rbTransferencia.Size = new System.Drawing.Size(107, 21);
            this.rbTransferencia.TabIndex = 2;
            this.rbTransferencia.Text = "Transferencia";

            // pnlResumen
            this.pnlResumen.BackColor = System.Drawing.Color.FromArgb(235, 243, 250);
            this.pnlResumen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlResumen.Controls.Add(this.lblTotal);
            this.pnlResumen.Controls.Add(this.lblDescTotal);
            this.pnlResumen.Controls.Add(this.lblRecargo);
            this.pnlResumen.Controls.Add(this.lblDescRecargo);
            this.pnlResumen.Controls.Add(this.lblDescuento);
            this.pnlResumen.Controls.Add(this.lblDescDescuento);
            this.pnlResumen.Controls.Add(this.lblSubtotal);
            this.pnlResumen.Controls.Add(this.lblDescSubtotal);
            this.pnlResumen.Location = new System.Drawing.Point(18, 362);
            this.pnlResumen.Name = "pnlResumen";
            this.pnlResumen.Size = new System.Drawing.Size(640, 122);
            this.pnlResumen.TabIndex = 5;
            this.pnlResumen.Visible = false;

            // Etiquetas de resumen
            this.lblDescSubtotal.AutoSize = true;
            this.lblDescSubtotal.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDescSubtotal.Location = new System.Drawing.Point(16, 12);
            this.lblDescSubtotal.Name = "lblDescSubtotal";
            this.lblDescSubtotal.Text = "Subtotal:";

            this.lblSubtotal.AutoSize = true;
            this.lblSubtotal.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtotal.Location = new System.Drawing.Point(140, 12);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Text = "RD$ 0.00";

            this.lblDescDescuento.AutoSize = true;
            this.lblDescDescuento.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDescDescuento.Location = new System.Drawing.Point(16, 36);
            this.lblDescDescuento.Name = "lblDescDescuento";
            this.lblDescDescuento.Text = "Descuento:";

            this.lblDescuento.AutoSize = true;
            this.lblDescuento.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDescuento.Location = new System.Drawing.Point(140, 36);
            this.lblDescuento.Name = "lblDescuento";
            this.lblDescuento.Text = "RD$ 0.00";

            this.lblDescRecargo.AutoSize = true;
            this.lblDescRecargo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDescRecargo.Location = new System.Drawing.Point(16, 60);
            this.lblDescRecargo.Name = "lblDescRecargo";
            this.lblDescRecargo.Text = "Recargo:";

            this.lblRecargo.AutoSize = true;
            this.lblRecargo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblRecargo.Location = new System.Drawing.Point(140, 60);
            this.lblRecargo.Name = "lblRecargo";
            this.lblRecargo.Text = "RD$ 0.00";

            this.lblDescTotal.AutoSize = true;
            this.lblDescTotal.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblDescTotal.ForeColor = System.Drawing.Color.FromArgb(24, 49, 79);
            this.lblDescTotal.Location = new System.Drawing.Point(16, 86);
            this.lblDescTotal.Name = "lblDescTotal";
            this.lblDescTotal.Text = "TOTAL A PAGAR:";

            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(24, 49, 79);
            this.lblTotal.Location = new System.Drawing.Point(170, 86);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Text = "RD$ 0.00";

            // pnlBotones
            this.pnlBotones.Controls.Add(this.btnSalir);
            this.pnlBotones.Controls.Add(this.btnLimpiar);
            this.pnlBotones.Controls.Add(this.btnCalcular);
            this.pnlBotones.Location = new System.Drawing.Point(18, 496);
            this.pnlBotones.Name = "pnlBotones";
            this.pnlBotones.Size = new System.Drawing.Size(640, 46);
            this.pnlBotones.TabIndex = 6;

            // btnCalcular
            this.btnCalcular.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnCalcular.Location = new System.Drawing.Point(60, 7);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(148, 32);
            this.btnCalcular.TabIndex = 0;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);

            // btnLimpiar
            this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnLimpiar.Location = new System.Drawing.Point(246, 7);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(148, 32);
            this.btnLimpiar.TabIndex = 1;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);

            // btnSalir
            this.btnSalir.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnSalir.Location = new System.Drawing.Point(432, 7);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(148, 32);
            this.btnSalir.TabIndex = 2;
            this.btnSalir.Text = "Salir";
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(676, 556);
            this.Controls.Add(this.pnlBotones);
            this.Controls.Add(this.pnlResumen);
            this.Controls.Add(this.grpPago);
            this.Controls.Add(this.grpServicios);
            this.Controls.Add(this.grpPlan);
            this.Controls.Add(this.grpCliente);
            this.Controls.Add(this.pnlEncabezado);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FitZona - Inscripción";
            this.Load += new System.EventHandler(this.Form1_Load);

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