using AlterationRecords.DataAccess;
using AlterationRecords.LoadingControl.Control;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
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
    /// Interaction logic for AlertDetails.xaml
    /// </summary>
    public partial class AlertDetails : Window, IComponentConnector
    {
        private const uint SC_CLOSE = 61536u;

        public static bool isAlertDetail = false;

        private const int WM_SYSCOMMAND = 274;

        private const int SC_MOVE = 61456;

        [DllImport("user32.dll")]
        private static extern IntPtr GetSystemMenu(IntPtr hwnd, bool revert);

        [DllImport("user32.dll")]
        private static extern bool DeleteMenu(IntPtr hMenu, uint position, uint flags);

        public AlertDetails()
        {
            InitializeComponent();
            base.SourceInitialized += Window1_SourceInitialized;
            GetAlertDetails();
        }

        private void GetAlertDetails()
        {
            try
            {
                lblMessage.Text = Verify.message;
                string text = "";
                foreach (KeyValuePair<string, string> dicRecruitDetail in Verify.dicRecruitDetails)
                {
                    if (dicRecruitDetail.Key == Verify.message)
                    {
                        text = dicRecruitDetail.Value;
                        break;
                    }
                }
                string[] array = text.Split(',');
                Dictionary<int, string> recruitDetailsByID = SBDataAccess.GetRecruitDetailsByID(Login.connectionString, text);
                int num = 1;
                foreach (KeyValuePair<int, string> item in recruitDetailsByID)
                {
                    RowDefinition value = new RowDefinition();
                    grdMenu.RowDefinitions.Add(value);
                    for (int i = 0; i < grdMenu.ColumnDefinitions.Count; i++)
                    {
                        Button button = new Button();
                        button.Name = "btn_" + item.Key;
                        button.Style = (Style)FindResource("PopUpButtonStyle");
                        button.PreviewMouseDown += btn_PreviewMouseDown;
                        button.Click += btn_Click;
                        button.Margin = new Thickness(70.0, 0.0, 0.0, 0.0);
                        TextBlock textBlock = new TextBlock();
                        textBlock.Name = RemoveSpecialCharacters(item.Value).Split(',')[0].Replace(" ", "");
                        textBlock.HorizontalAlignment = HorizontalAlignment.Left;
                        textBlock.Text = item.Value.Replace(",", "");
                        textBlock.Style = (Style)FindResource("LinkButtonBlue");
                        button.Content = textBlock;
                        Grid.SetRow(button, num);
                        Grid.SetColumn(button, i);
                        grdMenu.Children.Add(button);
                    }
                    num++;
                }
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
            }
        }

        public static string RemoveSpecialCharacters(string s)
        {
            return Regex.Replace(s, "[^a-zA-Z0-9]", "", RegexOptions.Compiled);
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

        private void btn_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            loading.Visibility = Visibility.Visible;
        }

        private void btn_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;
            try
            {
                int num = (AlterationDetails.RecruitID = Convert.ToInt32(button.Name.Split('_')[1]));
                DataTable recruitByID = SBDataAccess.GetRecruitByID(Login.connectionString, num);
                int roleID = Login.roleID;
                int num2 = SBDataAccess.UpdateRecruit(Login.connectionString, num, roleID);
                string text = Verify.message.ToString().ToLower();
                if (text.Contains("blue coat"))
                {
                    Verify.Dressid = 1;
                }
                else if (text.Contains("green coat"))
                {
                    Verify.Dressid = 2;
                }
                else if (text.Contains("blue trou"))
                {
                    Verify.Dressid = 9;
                }
                else if (text.Contains("green trou"))
                {
                    Verify.Dressid = 10;
                }
                else if (text.Contains("cam"))
                {
                    Verify.Dressid = 4;
                }
                else if (text.Contains("more"))
                {
                    Verify.Dressid = 5;
                }
                else if (text.Contains("womens shirts"))
                {
                    Verify.Dressid = 6;
                }
                else if (text.Contains("womens skirt"))
                {
                    Verify.Dressid = 7;
                }
                else if (text.Contains("womens slacks"))
                {
                    Verify.Dressid = 8;
                }
                else if (text.Contains("womens blue coat"))
                {
                    Verify.Dressid = 3;
                }
                switch (recruitByID.Rows[0]["SchoolID"].ToString())
                {
                    case "1":
                        {
                            Measurements measurements = new Measurements();
                            measurements.Show();
                            Close();
                            break;
                        }
                    case "2":
                        {
                            BRCMeasurements bRCMeasurements = new BRCMeasurements();
                            bRCMeasurements.Show();
                            Close();
                            break;
                        }
                    case "3":
                        {
                            BRCWomen bRCWomen = new BRCWomen();
                            bRCWomen.Show();
                            Close();
                            break;
                        }
                    case "4":
                        {
                            DI dI = new DI();
                            dI.Show();
                            Close();
                            break;
                        }
                    case "5":
                        {
                            CareerRecruiters careerRecruiters = new CareerRecruiters();
                            careerRecruiters.Show();
                            Close();
                            break;
                        }
                    case "6":
                        {
                            CareerPlanners careerPlanners = new CareerPlanners();
                            careerPlanners.Show();
                            Close();
                            break;
                        }
                    case "7":
                        {
                            RTRWomen rTRWomen = new RTRWomen();
                            rTRWomen.Show();
                            break;
                        }
                    case "8":
                        {
                            DIWomen dIWomen = new DIWomen();
                            dIWomen.Show();
                            break;
                        }
                    case "9":
                        {
                            CareerRecruitersWomen careerRecruitersWomen = new CareerRecruitersWomen();
                            careerRecruitersWomen.Show();
                            break;
                        }
                    case "10":
                        {
                            CareerPlannersWomen careerPlannersWomen = new CareerPlannersWomen();
                            careerPlannersWomen.Show();
                            break;
                        }
                }
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
            }
        }

        private void btnHome_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                tiHome.IsSelected = false;
                MainMenu mainMenu = new MainMenu();
                mainMenu.Show();
                Close();
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                ApproveWarnings approveWarnings = new ApproveWarnings();
                approveWarnings.Show();
                Close();
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            WindowInteropHelper windowInteropHelper = new WindowInteropHelper(this);
            IntPtr systemMenu = GetSystemMenu(windowInteropHelper.Handle, revert: false);
            DeleteMenu(systemMenu, 61536u, 0u);
        }

        private void btnNotes_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                isAlertDetail = true;
                Verify verify = new Verify();
                verify.Show();
                Close();
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
            }
        }

        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Reports reports = new Reports();
                reports.Show();
                Close();
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
            }
        }

        private void btnPlatoon_Click(object sender, EventArgs e)
        {
            try
            {
                PlatoonList platoonList = new PlatoonList();
                platoonList.Show();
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
    }
}
