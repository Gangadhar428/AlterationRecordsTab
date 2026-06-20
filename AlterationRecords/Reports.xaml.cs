using AlterationRecords.DataAccess;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace AlterationRecords
{
    /// <summary>
    /// Interaction logic for Reports.xaml
    /// </summary>
    public partial class Reports : Window, IComponentConnector
    {
        private const uint SC_CLOSE = 61536u;

        private bool IsBusy = false;

        private int AccelRTR = 0;

        private string schoolName = "RTR";

        private int startIndex = 0;

        private const int WM_SYSCOMMAND = 274;

        private const int SC_MOVE = 61456;

        [DllImport("user32.dll")]
        private static extern IntPtr GetSystemMenu(IntPtr hwnd, bool revert);

        [DllImport("user32.dll")]
        private static extern bool DeleteMenu(IntPtr hMenu, uint position, uint flags);

        public Reports()
        {
            InitializeComponent();
            try
            {
                base.SourceInitialized += Window1_SourceInitialized;
                AccelRTR = SBDataAccess.GetAccelforRTROnAccCount(Login.connectionString);
                LoadReportData();
                GetVerified();
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadReportData()
        {
            try
            {
                grdBC.Children.Clear();
                DataTable measurementReportData = SBDataAccess.GetMeasurementReportData(Login.connectionString, 0);
                DataView defaultView = measurementReportData.DefaultView;
                Schools schools = Schools.RTR;
                try
                {
                    schools = (Schools)Convert.ToInt32(measurementReportData.Rows[0]["SchoolID"]);
                }
                catch
                {
                }
                schoolName = schools.ToString();
                if (schools == Schools.RTR || schools == Schools.DI || schools == Schools.BRC || schools == Schools.CareerRecruiters || schools == Schools.CareerPlanners)
                {
                    TabItem dress = Dress11;
                    Visibility visibility2 = (Dress12.Visibility = Visibility.Collapsed);
                    dress.Visibility = visibility2;
                    TabItem dress2 = Dress13;
                    visibility2 = (Dress14.Visibility = Visibility.Collapsed);
                    dress2.Visibility = visibility2;
                    TabItem dress3 = Dress15;
                    visibility2 = (Dress16.Visibility = Visibility.Collapsed);
                    dress3.Visibility = visibility2;
                    TabItem dress4 = Dress3;
                    visibility2 = (Dress6.Visibility = Visibility.Collapsed);
                    dress4.Visibility = visibility2;
                    TabItem dress5 = Dress7;
                    visibility2 = (Dress8.Visibility = Visibility.Collapsed);
                    dress5.Visibility = visibility2;
                    if (schools != Schools.DI)
                    {
                        defaultView.RowFilter = "DressId = " + 1;
                        int recruitCount = SBDataAccess.GetRecruitCount(Login.connectionString, 1);
                        LoadTabReportData(defaultView, 1, grdBC, "Coat, Men's Dress Blue", recruitCount, isFirst: true);
                    }
                    else
                    {
                        Dress1.Visibility = Visibility.Collapsed;
                    }
                    if (schools == Schools.RTR)
                    {
                        defaultView.RowFilter = "DressId = " + 2;
                        int recruitCount2 = SBDataAccess.GetRecruitCount(Login.connectionString, 2);
                        LoadTabReportData(defaultView, 2, grdGC, "Coat, Men's Service Green", recruitCount2, isFirst: true);
                    }
                    else
                    {
                        Dress2.Visibility = Visibility.Collapsed;
                    }
                    defaultView.RowFilter = "DressId = " + 9;
                    int recruitCount3 = SBDataAccess.GetRecruitCount(Login.connectionString, 9);
                    LoadTabReportData(defaultView, 9, grdBT, "Trousers, Men's Dress Blue", recruitCount3, isFirst: true);
                    if (schools == Schools.DI)
                    {
                        Dress9.Focus();
                    }
                    if (schools == Schools.RTR || schools == Schools.DI)
                    {
                        defaultView.RowFilter = "DressId = " + 10;
                        int recruitCount4 = SBDataAccess.GetRecruitCount(Login.connectionString, 10);
                        LoadTabReportData(defaultView, 10, grdGT, "Trousers, Men's Dress Green", recruitCount4, isFirst: true);
                    }
                    else
                    {
                        Dress10.Visibility = Visibility.Collapsed;
                    }
                }
                else
                {
                    TabItem dress6 = Dress1;
                    Visibility visibility2 = (Dress2.Visibility = Visibility.Collapsed);
                    dress6.Visibility = visibility2;
                    TabItem dress7 = Dress9;
                    visibility2 = (Dress10.Visibility = Visibility.Collapsed);
                    dress7.Visibility = visibility2;
                    if (schools == Schools.RTRWomen || schools == Schools.BRCWomen || schools == Schools.CareerPlannersWomen)
                    {
                        defaultView.RowFilter = "DressId = " + 11;
                        int recruitCount5 = SBDataAccess.GetRecruitCount(Login.connectionString, 11);
                        LoadTabReportData(defaultView, 11, grd11, "Coat, Women's Dress Blue", recruitCount5, isFirst: true);
                    }
                    else
                    {
                        Dress11.Visibility = Visibility.Collapsed;
                    }
                    if (schools == Schools.RTRWomen)
                    {
                        defaultView.RowFilter = "DressId = " + 12;
                        int recruitCount6 = SBDataAccess.GetRecruitCount(Login.connectionString, 12);
                        LoadTabReportData(defaultView, 12, grd12, "Coat Green, Women's", recruitCount6, isFirst: true);
                    }
                    else
                    {
                        Dress12.Visibility = Visibility.Collapsed;
                    }
                    if (schools == Schools.RTRWomen || schools == Schools.DIWomen || schools == Schools.BRCWomen || schools == Schools.CareerPlannersWomen)
                    {
                        defaultView.RowFilter = "DressId = " + 13;
                        int recruitCount7 = SBDataAccess.GetRecruitCount(Login.connectionString, 13);
                        LoadTabReportData(defaultView, 13, grd13, "Trousers, Women's Dress Blue", recruitCount7, isFirst: true);
                    }
                    else
                    {
                        Dress13.Visibility = Visibility.Collapsed;
                    }
                    if (schools == Schools.RTRWomen || schools == Schools.DIWomen)
                    {
                        defaultView.RowFilter = "DressId = " + 14;
                        int recruitCount8 = SBDataAccess.GetRecruitCount(Login.connectionString, 14);
                        LoadTabReportData(defaultView, 14, grd14, "Trousers, Women's Dress Green", recruitCount8, isFirst: true);
                    }
                    else
                    {
                        Dress14.Visibility = Visibility.Collapsed;
                    }
                    if (schools == Schools.RTRWomen || schools == Schools.BRCWomen || schools == Schools.CareerPlannersWomen)
                    {
                        defaultView.RowFilter = "DressId = " + 15;
                        int recruitCount9 = SBDataAccess.GetRecruitCount(Login.connectionString, 15);
                        LoadTabReportData(defaultView, 15, grd15, "Skirt, Women's Dress Blue", recruitCount9, isFirst: true);
                    }
                    else
                    {
                        Dress15.Visibility = Visibility.Collapsed;
                    }
                    if (schools == Schools.RTRWomen)
                    {
                        defaultView.RowFilter = "DressId = " + 16;
                        int recruitCount10 = SBDataAccess.GetRecruitCount(Login.connectionString, 16);
                        LoadTabReportData(defaultView, 16, grd16, "Skirt, Women's Dress Green", recruitCount10, isFirst: true);
                    }
                    else
                    {
                        Dress16.Visibility = Visibility.Collapsed;
                    }
                    if (schools == Schools.RTRWomen || schools == Schools.DIWomen || schools == Schools.BRCWomen || schools == Schools.CareerRecruitersWomen)
                    {
                        defaultView.RowFilter = "DressId = " + 6;
                        int recruitCount11 = SBDataAccess.GetRecruitCount(Login.connectionString, 6);
                        LoadTabReportData(defaultView, 6, grd6, "Shirts, Women's (Khaki Long Sleeve)", recruitCount11, isFirst: true);
                    }
                    else
                    {
                        Dress6.Visibility = Visibility.Collapsed;
                    }
                    if (schools == Schools.CareerRecruitersWomen)
                    {
                        defaultView.RowFilter = "DressId = " + 3;
                        int recruitCount12 = SBDataAccess.GetRecruitCount(Login.connectionString, 3);
                        LoadTabReportData(defaultView, 3, grd3, "Coat, Women's (Green & Dress Blue)", recruitCount12, isFirst: true);
                    }
                    else
                    {
                        Dress3.Visibility = Visibility.Collapsed;
                    }
                    if (schools == Schools.CareerRecruitersWomen)
                    {
                        defaultView.RowFilter = "DressId = " + 7;
                        int recruitCount13 = SBDataAccess.GetRecruitCount(Login.connectionString, 7);
                        LoadTabReportData(defaultView, 7, grd7, "Skirt, Women's (Green & Dress Blue)", recruitCount13, isFirst: true);
                    }
                    else
                    {
                        Dress7.Visibility = Visibility.Collapsed;
                    }
                    if (schools == Schools.CareerRecruitersWomen)
                    {
                        defaultView.RowFilter = "DressId = " + 8;
                        int recruitCount14 = SBDataAccess.GetRecruitCount(Login.connectionString, 8);
                        LoadTabReportData(defaultView, 8, grd8, "Slacks, (Women's Green & Dress Blue)", recruitCount14, isFirst: true);
                    }
                    else
                    {
                        Dress8.Visibility = Visibility.Collapsed;
                    }
                    if (schools == Schools.RTRWomen || schools == Schools.BRCWomen || schools == Schools.CareerPlannersWomen)
                    {
                        Dress11.Focus();
                    }
                    else
                    {
                        switch (schools)
                        {
                            case Schools.DIWomen:
                                Dress13.Focus();
                                break;
                            case Schools.CareerRecruitersWomen:
                                Dress3.Focus();
                                break;
                        }
                    }
                }
                int recruitCount15 = SBDataAccess.GetRecruitCount(Login.connectionString, 4);
                int recruitCount16 = SBDataAccess.GetRecruitCount(Login.connectionString, 5);
                defaultView.RowFilter = "DressId = " + 5;
                LoadTabReportData(defaultView, 5, grdMore, "More tab", recruitCount16, isFirst: true);
                defaultView.RowFilter = "DressId = " + 4;
                LoadTabReportData(defaultView, 4, grdCam, "MCCUU Cammies", recruitCount15, isFirst: true);
                try
                {
                    int recruitCountPFC = SBDataAccess.GetRecruitCountPFC(Login.connectionString, 0);
                    DataTable measurementReportDataPFC = SBDataAccess.GetMeasurementReportDataPFC(Login.connectionString, 0);
                    DataView defaultView2 = measurementReportDataPFC.DefaultView;
                    LoadTabReportData(defaultView2, 18, grdPFC, "Chevrons", recruitCountPFC, isFirst: true);
                }
                catch (Exception ex)
                {
                    FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                }
            }
            catch (Exception ex2)
            {
                throw ex2;
            }
        }

        private void LoadTabReportData(DataView dt, int dressId, Grid grdBC, string title, int recruitCount, bool isFirst)
        {
            startIndex = 0;
            RowDefinition rowDefinition = new RowDefinition();
            rowDefinition.Height = new GridLength(24.0);
            grdBC.RowDefinitions.Add(rowDefinition);
            Label label = new Label();
            label.Name = "lbl_" + dressId;
            label.SetValue(Grid.ColumnSpanProperty, 3);
            label.SetValue(Grid.RowProperty, startIndex);
            label.Style = (Style)FindResource("ReportsLabel");
            label.Content = title;
            grdBC.Children.Add(label);
            Label label2 = new Label();
            label2.Name = "lblTotal_" + dressId;
            label2.SetValue(Grid.ColumnProperty, 2);
            label2.SetValue(Grid.RowProperty, startIndex);
            label2.Style = (Style)FindResource("ReportsLabel70");
            label2.Content = recruitCount;
            grdBC.Children.Add(label2);
            startIndex++;
            for (int i = 1; i <= dt.Count; i++)
            {
                RowDefinition rowDefinition2 = new RowDefinition();
                rowDefinition2.Height = new GridLength(24.0);
                grdBC.RowDefinitions.Add(rowDefinition2);
                Label label3 = new Label();
                label3.Name = "lbl_SN_" + Dress.BlueCoat;
                label3.SetValue(Grid.ColumnProperty, 0);
                label3.SetValue(Grid.RowProperty, startIndex);
                label3.Style = (Style)FindResource((i % 2 == 0) ? "RowAltLabel70" : "RowLabel70");
                label3.Content = i;
                grdBC.Children.Add(label3);
                Label label4 = new Label();
                label4.Name = "lbl_MV_" + Dress.BlueCoat;
                label4.SetValue(Grid.RowProperty, startIndex);
                label4.SetValue(Grid.ColumnProperty, 1);
                label4.Style = (Style)FindResource((i % 2 == 0) ? "RowAltLabel360" : "RowLabel360");
                label4.Content = dt[i - 1]["Abbrivation"].ToString();
                grdBC.Children.Add(label4);
                Label label5 = new Label();
                label5.Name = "lbl_V_" + Dress.BlueCoat;
                label5.SetValue(Grid.RowProperty, startIndex);
                label5.SetValue(Grid.ColumnProperty, 2);
                label5.Style = (Style)FindResource((i % 2 == 0) ? "RowAltLabel70" : "RowLabel70");
                label5.Content = dt[i - 1]["RecordCOunt"].ToString();
                grdBC.Children.Add(label5);
                startIndex++;
            }
        }

        private void GetVerified()
        {
            try
            {
                DataTable measurementReportValue = SBDataAccess.GetMeasurementReportValue(Login.connectionString, 1);
                foreach (DataRow row in measurementReportValue.Rows)
                {
                    if (!Convert.ToBoolean(row["Verified"]))
                    {
                        btnGreenCheck.Visibility = Visibility.Hidden;
                        break;
                    }
                    btnGreenCheck.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
            }
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            DragMove();
        }

        private void TabItem_MouseUp(object sender, MouseButtonEventArgs e)
        {
            MainMenu mainMenu = new MainMenu();
            mainMenu.Show();
            base.Closing -= Window_Closing;
            Close();
        }

        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            ApproveWarnings approveWarnings = new ApproveWarnings();
            approveWarnings.Show();
            base.Closing -= Window_Closing;
            Close();
        }

        private void btnNotes_Click(object sender, RoutedEventArgs e)
        {
            btnNotes_PreviewKeyDown(this, e);
            AlertDetails.isAlertDetail = true;
            Verify verify = new Verify();
            verify.Show();
            base.Closing -= Window_Closing;
            Close();
        }

        private void btnNotes_PreviewKeyDown(object sender, RoutedEventArgs e)
        {
        }

        private void Window_Closing(object sender, CancelEventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to exit?", "Close Form", MessageBoxButton.YesNo) == MessageBoxResult.No)
            {
                e.Cancel = true;
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            WindowInteropHelper windowInteropHelper = new WindowInteropHelper(this);
            IntPtr systemMenu = GetSystemMenu(windowInteropHelper.Handle, revert: false);
            DeleteMenu(systemMenu, 61536u, 0u);
        }

        private void btnPlatoon_Click(object sender, EventArgs e)
        {
            try
            {
                PlatoonList platoonList = new PlatoonList();
                platoonList.Show();
                base.Closing -= Window_Closing;
                Close();
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
            }
        }

        private void Window1_SourceInitialized(object sender, EventArgs e)
        {
            WindowInteropHelper windowInteropHelper = new WindowInteropHelper(this);
            HwndSource hwndSource = HwndSource.FromHwnd(windowInteropHelper.Handle);
            hwndSource.AddHook(WndProc);
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == 274)
            {
                switch (wParam.ToInt32() & 0xFFF0)
                {
                    case 61456:
                        handled = true;
                        break;
                    case 61728:
                        handled = true;
                        break;
                }
            }
            return IntPtr.Zero;
        }
    }
}
