namespace Gimnacio
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;

        private System.Windows.Forms.GroupBox grpCliente;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.Label lblEdad;
        private System.Windows.Forms.NumericUpDown nudEdad;

        private System.Windows.Forms.GroupBox grpPlan;
        private System.Windows.Forms.RadioButton rbBasico;
        private System.Windows.Forms.RadioButton rbEstandar;
        private System.Windows.Forms.RadioButton rbPremium;

        private System.Windows.Forms.GroupBox grpServicios;
        private System.Windows.Forms.CheckBox chkEntrenador;
        private System.Windows.Forms.CheckBox chkCasillero;
        private System.Windows.Forms.CheckBox chkSpinning;

        private System.Windows.Forms.GroupBox grpPago;
        private System.Windows.Forms.RadioButton rbEfectivo;
        private System.Windows.Forms.RadioButton rbTarjeta;
        private System.Windows.Forms.RadioButton rbTransferencia;

        private System.Windows.Forms.Panel pnlResumen;
        private System.Windows.Forms.Label lblTituloSubtotal;
        private System.Windows.Forms.Label lblTituloDescuento;
        private System.Windows.Forms.Label lblTituloRecargo;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Label lblDescuento;
        private System.Windows.Forms.Label lblRecargo;
        private System.Windows.Forms.Label lblTotal;

        private System.Windows.Forms.Panel pnlBotones;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnSalir;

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
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.grpCliente = new System.Windows.Forms.GroupBox();
            this.nudEdad = new System.Windows.Forms.NumericUpDown();
            this.lblEdad = new System.Windows.Forms.Label();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblNombre = new System.Windows.Forms.Label();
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
            this.lblRecargo = new System.Windows.Forms.Label();
            this.lblDescuento = new System.Windows.Forms.Label();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.lblTituloRecargo = new System.Windows.Forms.Label();
            this.lblTituloDescuento = new System.Windows.Forms.Label();
            this.lblTituloSubtotal = new System.Windows.Forms.Label();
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
            this.pnlEncabezado.BackColor = System.Drawing.Color.FromArgb(18, 63, 94);
            this.pnlEncabezado.Controls.Add(this.lblSubtitulo);
            this.pnlEncabezado.Controls.Add(this.lblTitulo);
            this.pnlEncabezado.Location = new System.Drawing.Point(16, 12);
            this.pnlEncabezado.Name = "pnlEncabezado";
            this.pnlEncabezado.Size = new System.Drawing.Size(720, 68);
            this.pnlEncabezado.TabIndex = 0;

            // lblTitulo
            this.lblTitulo.AutoSize = false;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(0, 10);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(720, 28);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "GIMNASIO FITZONA";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblSubtitulo
            this.lblSubtitulo.AutoSize = false;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(215, 232, 244);
            this.lblSubtitulo.Location = new System.Drawing.Point(0, 38);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(720, 22);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Formulario de inscripción mensual";
            this.lblSubtitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // grpCliente
            this.grpCliente.Controls.Add(this.nudEdad);
            this.grpCliente.Controls.Add(this.lblEdad);
            this.grpCliente.Controls.Add(this.txtTelefono);
            this.grpCliente.Controls.Add(this.lblTelefono);
            this.grpCliente.Controls.Add(this.txtNombre);
            this.grpCliente.Controls.Add(this.lblNombre);
            this.grpCliente.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpCliente.ForeColor = System.Drawing.Color.FromArgb(18, 63, 94);
            this.grpCliente.Location = new System.Drawing.Point(16, 92);
            this.grpCliente.Name = "grpCliente";
            this.grpCliente.Size = new System.Drawing.Size(720, 105);
            this.grpCliente.TabIndex = 1;
            this.grpCliente.TabStop = false;
            this.grpCliente.Text = "Datos del cliente";

            // lblNombre
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNombre.ForeColor = System.Drawing.Color.Black;
            this.lblNombre.Location = new System.Drawing.Point(16, 30);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(116, 17);
            this.lblNombre.TabIndex = 0;
            this.lblNombre.Text = "Nombre completo:";

            // txtNombre
            this.txtNombre.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtNombre.Location = new System.Drawing.Point(145, 27);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(550, 24);
            this.txtNombre.TabIndex = 1;

            // lblTelefono
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTelefono.ForeColor = System.Drawing.Color.Black;
            this.lblTelefono.Location = new System.Drawing.Point(16, 66);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new System.Drawing.Size(60, 17);
            this.lblTelefono.TabIndex = 2;
            this.lblTelefono.Text = "Teléfono:";

            // txtTelefono
            this.txtTelefono.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTelefono.Location = new System.Drawing.Point(145, 63);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(220, 24);
            this.txtTelefono.TabIndex = 3;

            // lblEdad
            this.lblEdad.AutoSize = true;
            this.lblEdad.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblEdad.ForeColor = System.Drawing.Color.Black;
            this.lblEdad.Location = new System.Drawing.Point(415, 66);
            this.lblEdad.Name = "lblEdad";
            this.lblEdad.Size = new System.Drawing.Size(40, 17);
            this.lblEdad.TabIndex = 4;
            this.lblEdad.Text = "Edad:";

            // nudEdad
            this.nudEdad.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.nudEdad.Location = new System.Drawing.Point(468, 63);
            this.nudEdad.Maximum = new decimal(new int[] { 80, 0, 0, 0 });
            this.nudEdad.Minimum = new decimal(new int[] { 14, 0, 0, 0 });
            this.nudEdad.Name = "nudEdad";
            this.nudEdad.Size = new System.Drawing.Size(110, 24);
            this.nudEdad.TabIndex = 5;
            this.nudEdad.Value = new decimal(new int[] { 14, 0, 0, 0 });

            // grpPlan
            this.grpPlan.Controls.Add(this.rbPremium);
            this.grpPlan.Controls.Add(this.rbEstandar);
            this.grpPlan.Controls.Add(this.rbBasico);
            this.grpPlan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpPlan.ForeColor = System.Drawing.Color.FromArgb(18, 63, 94);
            this.grpPlan.Location = new System.Drawing.Point(16, 208);
            this.grpPlan.Name = "grpPlan";
            this.grpPlan.Size = new System.Drawing.Size(215, 132);
            this.grpPlan.TabIndex = 2;
            this.grpPlan.TabStop = false;
            this.grpPlan.Text = "Plan";

            // rbBasico
            this.rbBasico.AutoSize = true;
            this.rbBasico.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rbBasico.ForeColor = System.Drawing.Color.Black;
            this.rbBasico.Location = new System.Drawing.Point(16, 30);
            this.rbBasico.Name = "rbBasico";
            this.rbBasico.Size = new System.Drawing.Size(65, 21);
            this.rbBasico.TabIndex = 0;
            this.rbBasico.Text = "Básico";
            this.rbBasico.UseVisualStyleBackColor = true;
            this.rbBasico.CheckedChanged += new System.EventHandler(this.Plan_CheckedChanged);

            // rbEstandar
            this.rbEstandar.AutoSize = true;
            this.rbEstandar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rbEstandar.ForeColor = System.Drawing.Color.Black;
            this.rbEstandar.Location = new System.Drawing.Point(16, 62);
            this.rbEstandar.Name = "rbEstandar";
            this.rbEstandar.Size = new System.Drawing.Size(78, 21);
            this.rbEstandar.TabIndex = 1;
            this.rbEstandar.Text = "Estándar";
            this.rbEstandar.UseVisualStyleBackColor = true;
            this.rbEstandar.CheckedChanged += new System.EventHandler(this.Plan_CheckedChanged);

            // rbPremium
            this.rbPremium.AutoSize = true;
            this.rbPremium.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rbPremium.ForeColor = System.Drawing.Color.Black;
            this.rbPremium.Location = new System.Drawing.Point(16, 94);
            this.rbPremium.Name = "rbPremium";
            this.rbPremium.Size = new System.Drawing.Size(80, 21);
            this.rbPremium.TabIndex = 2;
            this.rbPremium.Text = "Premium";
            this.rbPremium.UseVisualStyleBackColor = true;
            this.rbPremium.CheckedChanged += new System.EventHandler(this.Plan_CheckedChanged);

            // grpServicios
            this.grpServicios.Controls.Add(this.chkSpinning);
            this.grpServicios.Controls.Add(this.chkCasillero);
            this.grpServicios.Controls.Add(this.chkEntrenador);
            this.grpServicios.Enabled = false;
            this.grpServicios.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpServicios.ForeColor = System.Drawing.Color.FromArgb(18, 63, 94);
            this.grpServicios.Location = new System.Drawing.Point(246, 208);
            this.grpServicios.Name = "grpServicios";
            this.grpServicios.Size = new System.Drawing.Size(255, 132);
            this.grpServicios.TabIndex = 3;
            this.grpServicios.TabStop = false;
            this.grpServicios.Text = "Servicios";

            // chkEntrenador
            this.chkEntrenador.AutoSize = true;
            this.chkEntrenador.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkEntrenador.ForeColor = System.Drawing.Color.Black;
            this.chkEntrenador.Location = new System.Drawing.Point(16, 30);
            this.chkEntrenador.Name = "chkEntrenador";
            this.chkEntrenador.Size = new System.Drawing.Size(147, 21);
            this.chkEntrenador.TabIndex = 0;
            this.chkEntrenador.Text = "Entrenador personal";
            this.chkEntrenador.UseVisualStyleBackColor = true;

            // chkCasillero
            this.chkCasillero.AutoSize = true;
            this.chkCasillero.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkCasillero.ForeColor = System.Drawing.Color.Black;
            this.chkCasillero.Location = new System.Drawing.Point(16, 62);
            this.chkCasillero.Name = "chkCasillero";
            this.chkCasillero.Size = new System.Drawing.Size(78, 21);
            this.chkCasillero.TabIndex = 1;
            this.chkCasillero.Text = "Casillero";
            this.chkCasillero.UseVisualStyleBackColor = true;

            // chkSpinning
            this.chkSpinning.AutoSize = true;
            this.chkSpinning.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkSpinning.ForeColor = System.Drawing.Color.Black;
            this.chkSpinning.Location = new System.Drawing.Point(16, 94);
            this.chkSpinning.Name = "chkSpinning";
            this.chkSpinning.Size = new System.Drawing.Size(134, 21);
            this.chkSpinning.TabIndex = 2;
            this.chkSpinning.Text = "Clases de spinning";
            this.chkSpinning.UseVisualStyleBackColor = true;

            // grpPago
            this.grpPago.Controls.Add(this.rbTransferencia);
            this.grpPago.Controls.Add(this.rbTarjeta);
            this.grpPago.Controls.Add(this.rbEfectivo);
            this.grpPago.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpPago.ForeColor = System.Drawing.Color.FromArgb(18, 63, 94);
            this.grpPago.Location = new System.Drawing.Point(516, 208);
            this.grpPago.Name = "grpPago";
            this.grpPago.Size = new System.Drawing.Size(220, 132);
            this.grpPago.TabIndex = 4;
            this.grpPago.TabStop = false;
            this.grpPago.Text = "Forma de pago";

            // rbEfectivo
            this.rbEfectivo.AutoSize = true;
            this.rbEfectivo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rbEfectivo.ForeColor = System.Drawing.Color.Black;
            this.rbEfectivo.Location = new System.Drawing.Point(16, 30);
            this.rbEfectivo.Name = "rbEfectivo";
            this.rbEfectivo.Size = new System.Drawing.Size(73, 21);
            this.rbEfectivo.TabIndex = 0;
            this.rbEfectivo.Text = "Efectivo";
            this.rbEfectivo.UseVisualStyleBackColor = true;

            // rbTarjeta
            this.rbTarjeta.AutoSize = true;
            this.rbTarjeta.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rbTarjeta.ForeColor = System.Drawing.Color.Black;
            this.rbTarjeta.Location = new System.Drawing.Point(16, 62);
            this.rbTarjeta.Name = "rbTarjeta";
            this.rbTarjeta.Size = new System.Drawing.Size(67, 21);
            this.rbTarjeta.TabIndex = 1;
            this.rbTarjeta.Text = "Tarjeta";
            this.rbTarjeta.UseVisualStyleBackColor = true;

            // rbTransferencia
            this.rbTransferencia.AutoSize = true;
            this.rbTransferencia.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rbTransferencia.ForeColor = System.Drawing.Color.Black;
            this.rbTransferencia.Location = new System.Drawing.Point(16, 94);
            this.rbTransferencia.Name = "rbTransferencia";
            this.rbTransferencia.Size = new System.Drawing.Size(104, 21);
            this.rbTransferencia.TabIndex = 2;
            this.rbTransferencia.Text = "Transferencia";
            this.rbTransferencia.UseVisualStyleBackColor = true;

            // pnlResumen
            this.pnlResumen.BackColor = System.Drawing.Color.FromArgb(232, 243, 248);
            this.pnlResumen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlResumen.Controls.Add(this.lblTotal);
            this.pnlResumen.Controls.Add(this.lblRecargo);
            this.pnlResumen.Controls.Add(this.lblDescuento);
            this.pnlResumen.Controls.Add(this.lblSubtotal);
            this.pnlResumen.Controls.Add(this.lblTituloRecargo);
            this.pnlResumen.Controls.Add(this.lblTituloDescuento);
            this.pnlResumen.Controls.Add(this.lblTituloSubtotal);
            this.pnlResumen.Location = new System.Drawing.Point(16, 354);
            this.pnlResumen.Name = "pnlResumen";
            this.pnlResumen.Size = new System.Drawing.Size(720, 128);
            this.pnlResumen.TabIndex = 5;
            this.pnlResumen.Visible = false;

            // lblTituloSubtotal
            this.lblTituloSubtotal.AutoSize = true;
            this.lblTituloSubtotal.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTituloSubtotal.Location = new System.Drawing.Point(16, 12);
            this.lblTituloSubtotal.Name = "lblTituloSubtotal";
            this.lblTituloSubtotal.Size = new System.Drawing.Size(58, 17);
            this.lblTituloSubtotal.TabIndex = 0;
            this.lblTituloSubtotal.Text = "Subtotal:";

            // lblTituloDescuento
            this.lblTituloDescuento.AutoSize = true;
            this.lblTituloDescuento.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTituloDescuento.Location = new System.Drawing.Point(16, 37);
            this.lblTituloDescuento.Name = "lblTituloDescuento";
            this.lblTituloDescuento.Size = new System.Drawing.Size(71, 17);
            this.lblTituloDescuento.TabIndex = 1;
            this.lblTituloDescuento.Text = "Descuento:";

            // lblTituloRecargo
            this.lblTituloRecargo.AutoSize = true;
            this.lblTituloRecargo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTituloRecargo.Location = new System.Drawing.Point(16, 62);
            this.lblTituloRecargo.Name = "lblTituloRecargo";
            this.lblTituloRecargo.Size = new System.Drawing.Size(56, 17);
            this.lblTituloRecargo.TabIndex = 2;
            this.lblTituloRecargo.Text = "Recargo:";

            // lblSubtotal
            this.lblSubtotal.AutoSize = true;
            this.lblSubtotal.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtotal.Location = new System.Drawing.Point(130, 12);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(64, 17);
            this.lblSubtotal.TabIndex = 3;
            this.lblSubtotal.Text = "RD$ 0.00";

            // lblDescuento
            this.lblDescuento.AutoSize = true;
            this.lblDescuento.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDescuento.Location = new System.Drawing.Point(130, 37);
            this.lblDescuento.Name = "lblDescuento";
            this.lblDescuento.Size = new System.Drawing.Size(64, 17);
            this.lblDescuento.TabIndex = 4;
            this.lblDescuento.Text = "RD$ 0.00";

            // lblRecargo
            this.lblRecargo.AutoSize = true;
            this.lblRecargo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblRecargo.Location = new System.Drawing.Point(130, 62);
            this.lblRecargo.Name = "lblRecargo";
            this.lblRecargo.Size = new System.Drawing.Size(64, 17);
            this.lblRecargo.TabIndex = 5;
            this.lblRecargo.Text = "RD$ 0.00";

            // lblTotal
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(18, 63, 94);
            this.lblTotal.Location = new System.Drawing.Point(16, 88);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(222, 25);
            this.lblTotal.TabIndex = 6;
            this.lblTotal.Text = "TOTAL A PAGAR: RD$ 0.00";

            // pnlBotones
            this.pnlBotones.Controls.Add(this.btnSalir);
            this.pnlBotones.Controls.Add(this.btnLimpiar);
            this.pnlBotones.Controls.Add(this.btnCalcular);
            this.pnlBotones.Location = new System.Drawing.Point(16, 494);
            this.pnlBotones.Name = "pnlBotones";
            this.pnlBotones.Size = new System.Drawing.Size(720, 48);
            this.pnlBotones.TabIndex = 6;

            // btnCalcular
            this.btnCalcular.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnCalcular.Location = new System.Drawing.Point(75, 8);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(160, 32);
            this.btnCalcular.TabIndex = 0;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);

            // btnLimpiar
            this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnLimpiar.Location = new System.Drawing.Point(280, 8);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(160, 32);
            this.btnLimpiar.TabIndex = 1;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);

            // btnSalir
            this.btnSalir.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnSalir.Location = new System.Drawing.Point(485, 8);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(160, 32);
            this.btnSalir.TabIndex = 2;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 246, 248);
            this.ClientSize = new System.Drawing.Size(752, 556);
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
