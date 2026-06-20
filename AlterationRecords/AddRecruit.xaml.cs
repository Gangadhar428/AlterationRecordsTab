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
    /// Interaction logic for AddRecruit.xaml
    /// </summary>
    public partial class AddRecruit : Window, IComponentConnector
    {
        private const uint SC_CLOSE = 61536u;

        private const int WM_SYSCOMMAND = 274;

        private const int SC_MOVE = 61456;

        [DllImport("user32.dll")]
        private static extern IntPtr GetSystemMenu(IntPtr hwnd, bool revert);

        [DllImport("user32.dll")]
        private static extern bool DeleteMenu(IntPtr hMenu, uint position, uint flags);

        public AddRecruit()
        {
            InitializeComponent();
            BindPlatoons();
            switch (MainMenu.schoolID)
            {
                case 1:
                    lblSchoolText.Content = "RTR";
                    break;
                case 2:
                    lblSchoolText.Content = "BRC";
                    break;
                case 3:
                    lblSchoolText.Content = "BRC Women";
                    break;
                case 4:
                    lblSchoolText.Content = "DI";
                    break;
                case 5:
                    lblSchoolText.Content = "Career Recruiters";
                    break;
                case 6:
                    lblSchoolText.Content = "Career Planners";
                    break;
                case 7:
                    lblSchoolText.Content = "RTR Women";
                    break;
                case 8:
                    lblSchoolText.Content = "DI Women";
                    break;
                case 9:
                    lblSchoolText.Content = "Career Recruiters Women";
                    break;
                case 10:
                    lblSchoolText.Content = "Career Planners Women";
                    break;
            }
            if (MainMenu.schoolID > 1)
            {
                txtblckActive.Visibility = Visibility.Hidden;
                txtblckReserve.Visibility = Visibility.Hidden;
            }
            base.SourceInitialized += Window1_SourceInitialized;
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

        private void BindPlatoons()
        {
            try
            {
                DataTable platoons = SBDataAccess.GetPlatoons(Login.connectionString, MainMenu.schoolID);
                if (platoons == null)
                {
                    return;
                }
                cmbxplatoon.DataContext = platoons;
                foreach (DataRow row in platoons.Rows)
                {
                    ComboBoxItem comboBoxItem = new ComboBoxItem();
                    comboBoxItem.Height = 25.0;
                    comboBoxItem.Content = row["PlatoonNumber"];
                    comboBoxItem.Tag = row["PlatoonNumber"].ToString();
                    cmbxplatoon.Items.Add(comboBoxItem);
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
            base.AllowDrop = false;
        }

        private void txtblckClose_Click(object sender, RoutedEventArgs e)
        {
            AlterationDetailPopup.IsOpen = false;
        }

        private void TabItem_MouseUp(object sender, MouseButtonEventArgs e)
        {
            try
            {
                TiBlueCoat.IsSelected = true;
                if (txtFirstName.Text != "" || txtLastName.Text != "" || txtLastFour.Text != "")
                {
                    if (MessageBox.Show("Recruit is not saved, Do you want to continue?", "Confirm", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                    {
                        MainMenu mainMenu = new MainMenu();
                        mainMenu.Show();
                        base.Closing -= Window_Closing;
                        Close();
                    }
                    else
                    {
                        TiBlueCoat.IsSelected = true;
                        AlterationDetailPopup.IsOpen = true;
                    }
                }
                else
                {
                    MainMenu mainMenu2 = new MainMenu();
                    mainMenu2.Show();
                    base.Closing -= Window_Closing;
                    Close();
                }
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txtFirstName.Text.Trim() == "")
                {
                    btnSave.IsEnabled = false;
                    MessageBox.Show("Please Enter First Name");
                    btnSave.IsEnabled = true;
                    return;
                }
                if (txtLastName.Text.Trim() == "")
                {
                    btnSave.IsEnabled = false;
                    MessageBox.Show("Please Enter Last Name");
                    btnSave.IsEnabled = true;
                    return;
                }
                if (txtLastFour.Text.Trim() == "" || txtLastFour.Text.Length < 4)
                {
                    btnSave.IsEnabled = false;
                    MessageBox.Show("Please Enter Last Four of SSN Number");
                    btnSave.IsEnabled = true;
                    return;
                }
                ComboBoxItem comboBoxItem = (ComboBoxItem)cmbxplatoon.SelectedItem;
                if (comboBoxItem.Tag.ToString() == "0")
                {
                    btnSave.IsEnabled = false;
                    MessageBox.Show("Please Select Platoon");
                    btnSave.IsEnabled = true;
                    return;
                }
                for (int i = 0; i < txtLastFour.Text.Length; i++)
                {
                    if (!char.IsNumber(txtLastFour.Text[i]))
                    {
                        btnSave.IsEnabled = false;
                        MessageBox.Show("Please enter a valid last four numbers");
                        btnSave.IsEnabled = true;
                        return;
                    }
                }
                int num = SBDataAccess.InsertRecruitByAdmin(Login.connectionString, Convert.ToInt32(MainMenu.schoolID), txtFirstName.Text.Replace("'", "''") + " " + txtLastName.Text.Replace("'", "''"), txtLastFour.Text, cmbxplatoon.SelectionBoxItem.ToString(), (rbtnActive.IsChecked == true) ? 1 : 0);
                if (num > 0)
                {
                    AlterationDetailPopup.IsOpen = false;
                    MessageBox.Show("Recruit Inserted Successfully");
                    DataTable recruit = SBDataAccess.GetRecruit(Login.connectionString, txtLastFour.Text, Convert.ToInt32(MainMenu.schoolID));
                    AlterationDetails.RecruitID = Convert.ToInt32(recruit.Rows[0]["RecruitID"]);
                    Verify.Dressid = 0;
                    switch (MainMenu.schoolID.ToString())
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
                    base.Closing -= Window_Closing;
                }
                else if (num == 0)
                {
                    MessageBox.Show("Recruit Already Exists");
                }
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
            }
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

        private void txtFirstName_PreviewGotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            TextBox textBox = e.NewFocus as TextBox;
            TextBox textBox2 = e.OldFocus as TextBox;
        }

        private void txtFirstName_GotFocus(object sender, RoutedEventArgs e)
        {
        }

        private void Window1_SourceInitialized(object sender, EventArgs e)
        {
            WindowInteropHelper windowInteropHelper = new WindowInteropHelper(this);
            HwndSource hwndSource = HwndSource.FromHwnd(windowInteropHelper.Handle);
            hwndSource.AddHook(WndProc);
        }
    }
}