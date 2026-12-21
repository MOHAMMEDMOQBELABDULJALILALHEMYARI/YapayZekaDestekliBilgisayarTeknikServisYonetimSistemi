namespace BilgisayarTeknikServis
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            ribbonControl1 = new DevExpress.XtraBars.Ribbon.RibbonControl();
            ribbonPage1 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            ribbonPageGroup1 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            btnCustomers = new DevExpress.XtraBars.BarButtonItem();
            btnDevices = new DevExpress.XtraBars.BarButtonItem();
            btnSpareParts = new DevExpress.XtraBars.BarButtonItem();
            btnTickets = new DevExpress.XtraBars.BarButtonItem();
            ((System.ComponentModel.ISupportInitialize)ribbonControl1).BeginInit();
            SuspendLayout();
            // 
            // ribbonControl1
            // 
            ribbonControl1.EmptyAreaImageOptions.ImagePadding = new Padding(26, 24, 26, 24);
            ribbonControl1.ExpandCollapseItem.Id = 0;
            ribbonControl1.Items.AddRange(new DevExpress.XtraBars.BarItem[] { ribbonControl1.ExpandCollapseItem, btnCustomers, btnDevices, btnSpareParts, btnTickets });
            ribbonControl1.Location = new Point(0, 0);
            ribbonControl1.Margin = new Padding(3, 2, 3, 2);
            ribbonControl1.MaxItemId = 5;
            ribbonControl1.Name = "ribbonControl1";
            ribbonControl1.OptionsMenuMinWidth = 289;
            ribbonControl1.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] { ribbonPage1 });
            ribbonControl1.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonControlStyle.Office365;
            ribbonControl1.Size = new Size(700, 193);
            // 
            // ribbonPage1
            // 
            ribbonPage1.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { ribbonPageGroup1 });
            ribbonPage1.Name = "ribbonPage1";
            ribbonPage1.Text = "Genel";
            // 
            // ribbonPageGroup1
            // 
            ribbonPageGroup1.ItemLinks.Add(btnCustomers);
            ribbonPageGroup1.ItemLinks.Add(btnDevices);
            ribbonPageGroup1.ItemLinks.Add(btnSpareParts);
            ribbonPageGroup1.ItemLinks.Add(btnTickets);
            ribbonPageGroup1.Name = "ribbonPageGroup1";
            ribbonPageGroup1.Text = "Yönetim";
            // 
            // btnCustomers
            // 
            btnCustomers.Caption = "Müşteriler";
            btnCustomers.Id = 1;
            btnCustomers.Name = "btnCustomers";
            btnCustomers.ItemClick += btnCustomers_ItemClick;
            // 
            // btnDevices
            // 
            btnDevices.Caption = "Cihazlar";
            btnDevices.Id = 2;
            btnDevices.Name = "btnDevices";
            btnDevices.ItemClick += btnDevices_ItemClick;
            // 
            // btnSpareParts
            // 
            btnSpareParts.Caption = "Yedek Parçalar";
            btnSpareParts.Id = 3;
            btnSpareParts.Name = "btnSpareParts";
            btnSpareParts.ItemClick += btnSpareParts_ItemClick;
            // 
            // btnTickets
            // 
            btnTickets.Caption = "Servis Kayıtları";
            btnTickets.Id = 4;
            btnTickets.Name = "btnTickets";
            btnTickets.ItemClick += btnTickets_ItemClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 360);
            Controls.Add(ribbonControl1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            Ribbon = ribbonControl1;
            Text = "Bilgisayar Teknik Servis Yönetim Sistemi";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)ribbonControl1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl1;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage1;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup1;
        private DevExpress.XtraBars.BarButtonItem btnCustomers;
        private DevExpress.XtraBars.BarButtonItem btnDevices;
        private DevExpress.XtraBars.BarButtonItem btnSpareParts;
        private DevExpress.XtraBars.BarButtonItem btnTickets;
    }
}
