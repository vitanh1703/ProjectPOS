namespace BanHang.Views.Forms
{
    partial class AddPromotion
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lstProduct = new System.Windows.Forms.ListBox();
            this.txtDiscountValue = new Guna.UI2.WinForms.Guna2TextBox();
            this.pnDiscountValue = new Guna.UI2.WinForms.Guna2Panel();
            this.txtMinBillAmount = new Guna.UI2.WinForms.Guna2TextBox();
            this.lbCheckMinBill = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lbCheckDiscountValue = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel13 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lbCheckGiftQuantity = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.txtMinQuantity = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtGiftQuantity = new Guna.UI2.WinForms.Guna2TextBox();
            this.lbCheckGiftProduct = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.txtGiftProduct = new Guna.UI2.WinForms.Guna2TextBox();
            this.pnGift = new Guna.UI2.WinForms.Guna2Panel();
            this.lstGiftProduct = new System.Windows.Forms.ListBox();
            this.txtProduct = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2HtmlLabel11 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lbCheckProduct = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel18 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lbCheckMinQuantity = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel16 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lbCheckEndDate = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lbCheckName = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.btnSave = new Guna.UI2.WinForms.Guna2Button();
            this.dtpEndDate = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.guna2HtmlLabel6 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.dtpStartDate = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.guna2HtmlLabel5 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel4 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.cboDiscountType = new Guna.UI2.WinForms.Guna2ComboBox();
            this.txtDescription = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2HtmlLabel3 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.txtName = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.ptbExit = new Guna.UI2.WinForms.Guna2PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pnDiscountValue.SuspendLayout();
            this.pnGift.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ptbExit)).BeginInit();
            this.SuspendLayout();
            // 
            // lstProduct
            // 
            this.lstProduct.ForeColor = System.Drawing.Color.Black;
            this.lstProduct.FormattingEnabled = true;
            this.lstProduct.ItemHeight = 20;
            this.lstProduct.Location = new System.Drawing.Point(0, 94);
            this.lstProduct.Name = "lstProduct";
            this.lstProduct.Size = new System.Drawing.Size(493, 44);
            this.lstProduct.TabIndex = 34;
            this.lstProduct.Click += new System.EventHandler(this.lstProduct_Click);
            // 
            // txtDiscountValue
            // 
            this.txtDiscountValue.BorderRadius = 10;
            this.txtDiscountValue.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDiscountValue.DefaultText = "";
            this.txtDiscountValue.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtDiscountValue.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtDiscountValue.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtDiscountValue.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtDiscountValue.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtDiscountValue.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDiscountValue.ForeColor = System.Drawing.Color.Black;
            this.txtDiscountValue.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtDiscountValue.Location = new System.Drawing.Point(5, 53);
            this.txtDiscountValue.Margin = new System.Windows.Forms.Padding(5);
            this.txtDiscountValue.Name = "txtDiscountValue";
            this.txtDiscountValue.PlaceholderText = "";
            this.txtDiscountValue.SelectedText = "";
            this.txtDiscountValue.Size = new System.Drawing.Size(493, 48);
            this.txtDiscountValue.TabIndex = 12;
            this.txtDiscountValue.TextChanged += new System.EventHandler(this.txtDiscountValue_TextChanged);
            // 
            // pnDiscountValue
            // 
            this.pnDiscountValue.Controls.Add(this.label2);
            this.pnDiscountValue.Controls.Add(this.label1);
            this.pnDiscountValue.Controls.Add(this.txtMinBillAmount);
            this.pnDiscountValue.Controls.Add(this.lbCheckMinBill);
            this.pnDiscountValue.Controls.Add(this.txtDiscountValue);
            this.pnDiscountValue.Controls.Add(this.lbCheckDiscountValue);
            this.pnDiscountValue.Location = new System.Drawing.Point(576, 91);
            this.pnDiscountValue.Name = "pnDiscountValue";
            this.pnDiscountValue.Size = new System.Drawing.Size(505, 245);
            this.pnDiscountValue.TabIndex = 49;
            // 
            // txtMinBillAmount
            // 
            this.txtMinBillAmount.BorderRadius = 10;
            this.txtMinBillAmount.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtMinBillAmount.DefaultText = "";
            this.txtMinBillAmount.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtMinBillAmount.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtMinBillAmount.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtMinBillAmount.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtMinBillAmount.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtMinBillAmount.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMinBillAmount.ForeColor = System.Drawing.Color.Black;
            this.txtMinBillAmount.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtMinBillAmount.Location = new System.Drawing.Point(3, 179);
            this.txtMinBillAmount.Margin = new System.Windows.Forms.Padding(5);
            this.txtMinBillAmount.Name = "txtMinBillAmount";
            this.txtMinBillAmount.PlaceholderText = "";
            this.txtMinBillAmount.SelectedText = "";
            this.txtMinBillAmount.Size = new System.Drawing.Size(493, 48);
            this.txtMinBillAmount.TabIndex = 19;
            this.txtMinBillAmount.TextChanged += new System.EventHandler(this.txtMinBillAmount_TextChanged);
            // 
            // lbCheckMinBill
            // 
            this.lbCheckMinBill.BackColor = System.Drawing.Color.Transparent;
            this.lbCheckMinBill.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCheckMinBill.Location = new System.Drawing.Point(3, 225);
            this.lbCheckMinBill.Name = "lbCheckMinBill";
            this.lbCheckMinBill.Size = new System.Drawing.Size(3, 2);
            this.lbCheckMinBill.TabIndex = 20;
            this.lbCheckMinBill.Text = null;
            // 
            // lbCheckDiscountValue
            // 
            this.lbCheckDiscountValue.BackColor = System.Drawing.Color.Transparent;
            this.lbCheckDiscountValue.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCheckDiscountValue.Location = new System.Drawing.Point(3, 94);
            this.lbCheckDiscountValue.Name = "lbCheckDiscountValue";
            this.lbCheckDiscountValue.Size = new System.Drawing.Size(3, 2);
            this.lbCheckDiscountValue.TabIndex = 18;
            this.lbCheckDiscountValue.Text = null;
            // 
            // guna2HtmlLabel13
            // 
            this.guna2HtmlLabel13.AutoSize = false;
            this.guna2HtmlLabel13.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel13.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel13.Location = new System.Drawing.Point(0, 125);
            this.guna2HtmlLabel13.Name = "guna2HtmlLabel13";
            this.guna2HtmlLabel13.Size = new System.Drawing.Size(185, 42);
            this.guna2HtmlLabel13.TabIndex = 20;
            this.guna2HtmlLabel13.Text = "MinQuantity:";
            // 
            // lbCheckGiftQuantity
            // 
            this.lbCheckGiftQuantity.BackColor = System.Drawing.Color.Transparent;
            this.lbCheckGiftQuantity.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCheckGiftQuantity.Location = new System.Drawing.Point(0, 417);
            this.lbCheckGiftQuantity.Name = "lbCheckGiftQuantity";
            this.lbCheckGiftQuantity.Size = new System.Drawing.Size(3, 2);
            this.lbCheckGiftQuantity.TabIndex = 29;
            this.lbCheckGiftQuantity.Text = null;
            // 
            // txtMinQuantity
            // 
            this.txtMinQuantity.BorderRadius = 10;
            this.txtMinQuantity.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtMinQuantity.DefaultText = "";
            this.txtMinQuantity.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtMinQuantity.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtMinQuantity.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtMinQuantity.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtMinQuantity.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtMinQuantity.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMinQuantity.ForeColor = System.Drawing.Color.Black;
            this.txtMinQuantity.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtMinQuantity.Location = new System.Drawing.Point(0, 168);
            this.txtMinQuantity.Margin = new System.Windows.Forms.Padding(5);
            this.txtMinQuantity.Name = "txtMinQuantity";
            this.txtMinQuantity.PlaceholderText = "Số lượng tối thiểu";
            this.txtMinQuantity.SelectedText = "";
            this.txtMinQuantity.Size = new System.Drawing.Size(493, 48);
            this.txtMinQuantity.TabIndex = 21;
            this.txtMinQuantity.TextChanged += new System.EventHandler(this.txtMinQuantity_TextChanged);
            // 
            // txtGiftQuantity
            // 
            this.txtGiftQuantity.BorderRadius = 10;
            this.txtGiftQuantity.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtGiftQuantity.DefaultText = "";
            this.txtGiftQuantity.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtGiftQuantity.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtGiftQuantity.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtGiftQuantity.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtGiftQuantity.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtGiftQuantity.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGiftQuantity.ForeColor = System.Drawing.Color.Black;
            this.txtGiftQuantity.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtGiftQuantity.Location = new System.Drawing.Point(0, 361);
            this.txtGiftQuantity.Margin = new System.Windows.Forms.Padding(5);
            this.txtGiftQuantity.Name = "txtGiftQuantity";
            this.txtGiftQuantity.PlaceholderText = "Số lượng sản phẩm tặng";
            this.txtGiftQuantity.SelectedText = "";
            this.txtGiftQuantity.Size = new System.Drawing.Size(493, 48);
            this.txtGiftQuantity.TabIndex = 28;
            this.txtGiftQuantity.TextChanged += new System.EventHandler(this.txtGiftQuantity_TextChanged);
            // 
            // lbCheckGiftProduct
            // 
            this.lbCheckGiftProduct.BackColor = System.Drawing.Color.Transparent;
            this.lbCheckGiftProduct.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCheckGiftProduct.Location = new System.Drawing.Point(0, 311);
            this.lbCheckGiftProduct.Name = "lbCheckGiftProduct";
            this.lbCheckGiftProduct.Size = new System.Drawing.Size(157, 25);
            this.lbCheckGiftProduct.TabIndex = 26;
            this.lbCheckGiftProduct.Text = "guna2HtmlLabel17";
            // 
            // txtGiftProduct
            // 
            this.txtGiftProduct.BorderRadius = 10;
            this.txtGiftProduct.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtGiftProduct.DefaultText = "";
            this.txtGiftProduct.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtGiftProduct.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtGiftProduct.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtGiftProduct.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtGiftProduct.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtGiftProduct.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGiftProduct.ForeColor = System.Drawing.Color.Black;
            this.txtGiftProduct.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtGiftProduct.Location = new System.Drawing.Point(3, 264);
            this.txtGiftProduct.Margin = new System.Windows.Forms.Padding(5);
            this.txtGiftProduct.Name = "txtGiftProduct";
            this.txtGiftProduct.PlaceholderText = "Sản phẩm tặng";
            this.txtGiftProduct.SelectedText = "";
            this.txtGiftProduct.Size = new System.Drawing.Size(493, 48);
            this.txtGiftProduct.TabIndex = 25;
            this.txtGiftProduct.TextChanged += new System.EventHandler(this.txtGiftProduct_TextChanged);
            // 
            // pnGift
            // 
            this.pnGift.Controls.Add(this.lstGiftProduct);
            this.pnGift.Controls.Add(this.lstProduct);
            this.pnGift.Controls.Add(this.txtProduct);
            this.pnGift.Controls.Add(this.guna2HtmlLabel11);
            this.pnGift.Controls.Add(this.guna2HtmlLabel13);
            this.pnGift.Controls.Add(this.lbCheckGiftQuantity);
            this.pnGift.Controls.Add(this.txtMinQuantity);
            this.pnGift.Controls.Add(this.txtGiftQuantity);
            this.pnGift.Controls.Add(this.lbCheckProduct);
            this.pnGift.Controls.Add(this.guna2HtmlLabel18);
            this.pnGift.Controls.Add(this.lbCheckMinQuantity);
            this.pnGift.Controls.Add(this.lbCheckGiftProduct);
            this.pnGift.Controls.Add(this.guna2HtmlLabel16);
            this.pnGift.Controls.Add(this.txtGiftProduct);
            this.pnGift.Location = new System.Drawing.Point(573, 342);
            this.pnGift.Name = "pnGift";
            this.pnGift.Size = new System.Drawing.Size(508, 440);
            this.pnGift.TabIndex = 50;
            // 
            // lstGiftProduct
            // 
            this.lstGiftProduct.ForeColor = System.Drawing.Color.Black;
            this.lstGiftProduct.FormattingEnabled = true;
            this.lstGiftProduct.ItemHeight = 20;
            this.lstGiftProduct.Location = new System.Drawing.Point(0, 311);
            this.lstGiftProduct.Name = "lstGiftProduct";
            this.lstGiftProduct.Size = new System.Drawing.Size(493, 44);
            this.lstGiftProduct.TabIndex = 35;
            this.lstGiftProduct.Click += new System.EventHandler(this.lstGiftProduct_Click);
            this.lstGiftProduct.KeyDown += new System.Windows.Forms.KeyEventHandler(this.lstGiftProduct_KeyDown);
            // 
            // txtProduct
            // 
            this.txtProduct.BorderRadius = 10;
            this.txtProduct.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtProduct.DefaultText = "";
            this.txtProduct.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtProduct.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtProduct.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtProduct.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtProduct.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtProduct.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProduct.ForeColor = System.Drawing.Color.Black;
            this.txtProduct.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtProduct.Location = new System.Drawing.Point(0, 53);
            this.txtProduct.Margin = new System.Windows.Forms.Padding(5);
            this.txtProduct.Name = "txtProduct";
            this.txtProduct.PlaceholderText = "Sản phẩm cần mua";
            this.txtProduct.SelectedText = "";
            this.txtProduct.Size = new System.Drawing.Size(493, 48);
            this.txtProduct.TabIndex = 19;
            this.txtProduct.TextChanged += new System.EventHandler(this.txtProduct_TextChanged);
            this.txtProduct.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtProduct_KeyDown);
            // 
            // guna2HtmlLabel11
            // 
            this.guna2HtmlLabel11.AutoSize = false;
            this.guna2HtmlLabel11.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel11.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel11.Location = new System.Drawing.Point(0, 3);
            this.guna2HtmlLabel11.Name = "guna2HtmlLabel11";
            this.guna2HtmlLabel11.Size = new System.Drawing.Size(120, 42);
            this.guna2HtmlLabel11.TabIndex = 17;
            this.guna2HtmlLabel11.Text = "Product:";
            // 
            // lbCheckProduct
            // 
            this.lbCheckProduct.BackColor = System.Drawing.Color.Transparent;
            this.lbCheckProduct.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCheckProduct.Location = new System.Drawing.Point(0, 94);
            this.lbCheckProduct.Name = "lbCheckProduct";
            this.lbCheckProduct.Size = new System.Drawing.Size(157, 25);
            this.lbCheckProduct.TabIndex = 22;
            this.lbCheckProduct.Text = "guna2HtmlLabel14";
            // 
            // guna2HtmlLabel18
            // 
            this.guna2HtmlLabel18.AutoSize = false;
            this.guna2HtmlLabel18.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel18.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel18.Location = new System.Drawing.Point(0, 332);
            this.guna2HtmlLabel18.Name = "guna2HtmlLabel18";
            this.guna2HtmlLabel18.Size = new System.Drawing.Size(182, 42);
            this.guna2HtmlLabel18.TabIndex = 27;
            this.guna2HtmlLabel18.Text = "GiftQuantity:";
            // 
            // lbCheckMinQuantity
            // 
            this.lbCheckMinQuantity.BackColor = System.Drawing.Color.Transparent;
            this.lbCheckMinQuantity.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCheckMinQuantity.Location = new System.Drawing.Point(0, 203);
            this.lbCheckMinQuantity.Name = "lbCheckMinQuantity";
            this.lbCheckMinQuantity.Size = new System.Drawing.Size(3, 2);
            this.lbCheckMinQuantity.TabIndex = 23;
            this.lbCheckMinQuantity.Text = null;
            // 
            // guna2HtmlLabel16
            // 
            this.guna2HtmlLabel16.AutoSize = false;
            this.guna2HtmlLabel16.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel16.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel16.Location = new System.Drawing.Point(0, 224);
            this.guna2HtmlLabel16.Name = "guna2HtmlLabel16";
            this.guna2HtmlLabel16.Size = new System.Drawing.Size(171, 42);
            this.guna2HtmlLabel16.TabIndex = 24;
            this.guna2HtmlLabel16.Text = "GiftProduct:";
            // 
            // lbCheckEndDate
            // 
            this.lbCheckEndDate.BackColor = System.Drawing.Color.Transparent;
            this.lbCheckEndDate.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCheckEndDate.Location = new System.Drawing.Point(29, 652);
            this.lbCheckEndDate.Name = "lbCheckEndDate";
            this.lbCheckEndDate.Size = new System.Drawing.Size(3, 2);
            this.lbCheckEndDate.TabIndex = 47;
            this.lbCheckEndDate.Text = null;
            // 
            // lbCheckName
            // 
            this.lbCheckName.BackColor = System.Drawing.Color.Transparent;
            this.lbCheckName.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCheckName.Location = new System.Drawing.Point(26, 188);
            this.lbCheckName.Name = "lbCheckName";
            this.lbCheckName.Size = new System.Drawing.Size(3, 2);
            this.lbCheckName.TabIndex = 46;
            this.lbCheckName.Text = null;
            // 
            // btnSave
            // 
            this.btnSave.BorderRadius = 10;
            this.btnSave.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSave.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSave.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSave.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(29, 800);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(1043, 45);
            this.btnSave.TabIndex = 45;
            this.btnSave.Text = "Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.BorderRadius = 10;
            this.dtpEndDate.Checked = true;
            this.dtpEndDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dtpEndDate.Location = new System.Drawing.Point(26, 632);
            this.dtpEndDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpEndDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new System.Drawing.Size(493, 46);
            this.dtpEndDate.TabIndex = 44;
            this.dtpEndDate.Value = new System.DateTime(2025, 3, 19, 7, 13, 31, 184);
            this.dtpEndDate.ValueChanged += new System.EventHandler(this.dtpEndDate_ValueChanged);
            // 
            // guna2HtmlLabel6
            // 
            this.guna2HtmlLabel6.AutoSize = false;
            this.guna2HtmlLabel6.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel6.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel6.Location = new System.Drawing.Point(26, 584);
            this.guna2HtmlLabel6.Name = "guna2HtmlLabel6";
            this.guna2HtmlLabel6.Size = new System.Drawing.Size(126, 42);
            this.guna2HtmlLabel6.TabIndex = 43;
            this.guna2HtmlLabel6.Text = "EndDate:";
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.BorderRadius = 10;
            this.dtpStartDate.Checked = true;
            this.dtpStartDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dtpStartDate.Location = new System.Drawing.Point(26, 524);
            this.dtpStartDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpStartDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(493, 46);
            this.dtpStartDate.TabIndex = 42;
            this.dtpStartDate.Value = new System.DateTime(2025, 3, 19, 7, 13, 31, 184);
            // 
            // guna2HtmlLabel5
            // 
            this.guna2HtmlLabel5.AutoSize = false;
            this.guna2HtmlLabel5.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel5.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel5.Location = new System.Drawing.Point(29, 476);
            this.guna2HtmlLabel5.Name = "guna2HtmlLabel5";
            this.guna2HtmlLabel5.Size = new System.Drawing.Size(165, 42);
            this.guna2HtmlLabel5.TabIndex = 41;
            this.guna2HtmlLabel5.Text = "StartDate:";
            // 
            // guna2HtmlLabel4
            // 
            this.guna2HtmlLabel4.AutoSize = false;
            this.guna2HtmlLabel4.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel4.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel4.Location = new System.Drawing.Point(29, 380);
            this.guna2HtmlLabel4.Name = "guna2HtmlLabel4";
            this.guna2HtmlLabel4.Size = new System.Drawing.Size(199, 42);
            this.guna2HtmlLabel4.TabIndex = 40;
            this.guna2HtmlLabel4.Text = "DiscountType:";
            // 
            // cboDiscountType
            // 
            this.cboDiscountType.BackColor = System.Drawing.Color.Transparent;
            this.cboDiscountType.BorderRadius = 10;
            this.cboDiscountType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboDiscountType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDiscountType.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cboDiscountType.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cboDiscountType.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold);
            this.cboDiscountType.ForeColor = System.Drawing.Color.Black;
            this.cboDiscountType.ItemHeight = 42;
            this.cboDiscountType.Items.AddRange(new object[] {
            "Percentage",
            "Amount",
            "GiftProduct"});
            this.cboDiscountType.Location = new System.Drawing.Point(26, 422);
            this.cboDiscountType.Name = "cboDiscountType";
            this.cboDiscountType.Size = new System.Drawing.Size(493, 48);
            this.cboDiscountType.StartIndex = 0;
            this.cboDiscountType.TabIndex = 39;
            this.cboDiscountType.SelectedIndexChanged += new System.EventHandler(this.cboDiscountType_SelectedIndexChanged);
            // 
            // txtDescription
            // 
            this.txtDescription.BorderRadius = 10;
            this.txtDescription.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDescription.DefaultText = "";
            this.txtDescription.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtDescription.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtDescription.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtDescription.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtDescription.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtDescription.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDescription.ForeColor = System.Drawing.Color.Black;
            this.txtDescription.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtDescription.Location = new System.Drawing.Point(26, 244);
            this.txtDescription.Margin = new System.Windows.Forms.Padding(5);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.PlaceholderText = "";
            this.txtDescription.SelectedText = "";
            this.txtDescription.Size = new System.Drawing.Size(493, 122);
            this.txtDescription.TabIndex = 38;
            // 
            // guna2HtmlLabel3
            // 
            this.guna2HtmlLabel3.AutoSize = false;
            this.guna2HtmlLabel3.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel3.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel3.Location = new System.Drawing.Point(26, 196);
            this.guna2HtmlLabel3.Name = "guna2HtmlLabel3";
            this.guna2HtmlLabel3.Size = new System.Drawing.Size(168, 42);
            this.guna2HtmlLabel3.TabIndex = 37;
            this.guna2HtmlLabel3.Text = "Description:";
            // 
            // txtName
            // 
            this.txtName.BorderRadius = 10;
            this.txtName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtName.DefaultText = "";
            this.txtName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtName.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtName.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtName.ForeColor = System.Drawing.Color.Black;
            this.txtName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtName.Location = new System.Drawing.Point(26, 134);
            this.txtName.Margin = new System.Windows.Forms.Padding(5);
            this.txtName.Name = "txtName";
            this.txtName.PlaceholderText = "";
            this.txtName.SelectedText = "";
            this.txtName.Size = new System.Drawing.Size(493, 48);
            this.txtName.TabIndex = 36;
            this.txtName.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            // 
            // guna2HtmlLabel2
            // 
            this.guna2HtmlLabel2.AutoSize = false;
            this.guna2HtmlLabel2.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel2.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel2.Location = new System.Drawing.Point(29, 91);
            this.guna2HtmlLabel2.Name = "guna2HtmlLabel2";
            this.guna2HtmlLabel2.Size = new System.Drawing.Size(93, 42);
            this.guna2HtmlLabel2.TabIndex = 35;
            this.guna2HtmlLabel2.Text = "Name:";
            // 
            // guna2HtmlLabel1
            // 
            this.guna2HtmlLabel1.AutoSize = false;
            this.guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel1.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel1.Location = new System.Drawing.Point(464, 12);
            this.guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            this.guna2HtmlLabel1.Size = new System.Drawing.Size(202, 67);
            this.guna2HtmlLabel1.TabIndex = 34;
            this.guna2HtmlLabel1.Text = "Discount";
            // 
            // guna2Elipse1
            // 
            this.guna2Elipse1.BorderRadius = 15;
            this.guna2Elipse1.TargetControl = this;
            // 
            // ptbExit
            // 
            this.ptbExit.BorderRadius = 10;
            this.ptbExit.Image = global::BanHang.Properties.Resources.cancellation;
            this.ptbExit.ImageRotate = 0F;
            this.ptbExit.Location = new System.Drawing.Point(1032, 12);
            this.ptbExit.Name = "ptbExit";
            this.ptbExit.Size = new System.Drawing.Size(40, 40);
            this.ptbExit.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.ptbExit.TabIndex = 48;
            this.ptbExit.TabStop = false;
            this.ptbExit.Click += new System.EventHandler(this.ptbExit_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(3, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(221, 40);
            this.label1.TabIndex = 51;
            this.label1.Text = "DiscountValue:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(3, 134);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(234, 40);
            this.label2.TabIndex = 52;
            this.label2.Text = "MinBillAmount:";
            // 
            // AddPromotion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1110, 875);
            this.Controls.Add(this.pnDiscountValue);
            this.Controls.Add(this.ptbExit);
            this.Controls.Add(this.pnGift);
            this.Controls.Add(this.lbCheckEndDate);
            this.Controls.Add(this.lbCheckName);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.dtpEndDate);
            this.Controls.Add(this.guna2HtmlLabel6);
            this.Controls.Add(this.dtpStartDate);
            this.Controls.Add(this.guna2HtmlLabel5);
            this.Controls.Add(this.guna2HtmlLabel4);
            this.Controls.Add(this.cboDiscountType);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.guna2HtmlLabel3);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.guna2HtmlLabel2);
            this.Controls.Add(this.guna2HtmlLabel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "AddPromotion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AddPromotion";
            this.pnDiscountValue.ResumeLayout(false);
            this.pnDiscountValue.PerformLayout();
            this.pnGift.ResumeLayout(false);
            this.pnGift.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ptbExit)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lstProduct;
        private Guna.UI2.WinForms.Guna2TextBox txtDiscountValue;
        private Guna.UI2.WinForms.Guna2Panel pnDiscountValue;
        private Guna.UI2.WinForms.Guna2TextBox txtMinBillAmount;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbCheckMinBill;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbCheckDiscountValue;
        private Guna.UI2.WinForms.Guna2PictureBox ptbExit;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel13;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbCheckGiftQuantity;
        private Guna.UI2.WinForms.Guna2TextBox txtMinQuantity;
        private Guna.UI2.WinForms.Guna2TextBox txtGiftQuantity;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbCheckGiftProduct;
        private Guna.UI2.WinForms.Guna2TextBox txtGiftProduct;
        private Guna.UI2.WinForms.Guna2Panel pnGift;
        private System.Windows.Forms.ListBox lstGiftProduct;
        private Guna.UI2.WinForms.Guna2TextBox txtProduct;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel11;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbCheckProduct;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel18;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbCheckMinQuantity;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel16;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbCheckEndDate;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbCheckName;
        private Guna.UI2.WinForms.Guna2Button btnSave;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpEndDate;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel6;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpStartDate;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel5;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel4;
        private Guna.UI2.WinForms.Guna2ComboBox cboDiscountType;
        private Guna.UI2.WinForms.Guna2TextBox txtDescription;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel3;
        private Guna.UI2.WinForms.Guna2TextBox txtName;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}