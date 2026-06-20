using AlterationRecords.DataAccess;
using AlterationRecords.Properties;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Linq;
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
    /// Interaction logic for Login.xaml
    /// </summary>
    public partial class Login : Window, IComponentConnector
    {
        public static string connectionString = Settings.Default.ClientSonabendConnectionString;

        public static int roleID = 0;

        public static int tailorID = 0;

        public static int UserID = 0;

        public static bool isDeleted = false;

        private RegistryKey rkApp = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", writable: true);

        private const int WM_SYSCOMMAND = 274;

        private const int SC_MOVE = 61456;

        public Login()
        {
            InitializeComponent();
            base.Closing += Window_Closing;
            base.SourceInitialized += Window1_SourceInitialized;
            BindTailors();
            txtUserName.Focus();
            if (!isDeleted)
            {
                DeleteOldRecords();
            }
        }

        private void BindTailors()
        {
            try
            {
                DataTable tailors = SBDataAccess.GetTailors(connectionString);
                if (tailors == null)
                {
                    return;
                }
                cmbxTailor.DataContext = tailors;
                foreach (DataRow row in tailors.Rows)
                {
                    ComboBoxItem comboBoxItem = new ComboBoxItem();
                    comboBoxItem.Height = 25.0;
                    comboBoxItem.Content = row["Name"];
                    comboBoxItem.Tag = row["UserID"].ToString();
                    cmbxTailor.Items.Add(comboBoxItem);
                }
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
            }
        }

        private void DeleteOldRecords()
        {
            try
            {
                SBDataAccess.DeleteOldRecords(connectionString);
                isDeleted = true;
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
            }
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string text = ConfigurationManager.AppSettings["UserName"];
                string text2 = ConfigurationManager.AppSettings["Password"];
                ComboBoxItem comboBoxItem = (ComboBoxItem)cmbxRole.SelectedItem;
                ComboBoxItem comboBoxItem2 = (ComboBoxItem)cmbxTailor.SelectedItem;
                tailorID = Convert.ToInt32(comboBoxItem2.Tag);
                DataTable userDetails = SBDataAccess.GetUserDetails(connectionString, txtUserName.Text.ToLower().Trim().Replace("'", "''"));
                if (userDetails.Rows.Count > 0)
                {
                    DataRow dataRow = userDetails.Rows[0];
                    if (pswdbox.Password != AlterationRecords.Encryption.Encryption.Decrypt(dataRow["Password"].ToString()))
                    {
                        MessageBox.Show("Please enter valid login credentials", "Login Information", MessageBoxButton.OK, MessageBoxImage.Asterisk);
                        return;
                    }
                    Application.Current.Resources["userID"] = dataRow["UserID"];
                    UserID = Convert.ToInt32(dataRow["UserID"]);
                    comboBoxItem.Tag = dataRow["RoleID"];
                    if (!Convert.ToBoolean(dataRow["IsActive"]))
                    {
                        MessageBox.Show("Please enter valid login credentials", "Login Information", MessageBoxButton.OK, MessageBoxImage.Asterisk);
                    }
                    else if (dataRow["RoleID"].ToString() == comboBoxItem.Tag.ToString())
                    {
                        roleID = Convert.ToInt32(comboBoxItem.Tag);
                        if (roleID == 1 || roleID == 3)
                        {
                            if (roleID == 3 && comboBoxItem2.Tag.ToString() == "0")
                            {
                                MessageBox.Show("Please Select Tailor");
                            }
                            else if (CheckSyncProcess())
                            {
                                MainMenu mainMenu = new MainMenu();
                                mainMenu.Show();
                                base.Closing -= Window_Closing;
                                Close();
                            }
                        }
                        else
                        {
                            MessageBox.Show("NoAccess to tablet for this user");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Please select your role");
                    }
                }
                else if (txtUserName.Text == text && pswdbox.Password == text2)
                {
                    roleID = 1;
                    UserID = 1;
                    CheckSyncProcess();
                    MainMenu mainMenu2 = new MainMenu();
                    mainMenu2.Show();
                    base.Closing -= Window_Closing;
                    Close();
                }
                else
                {
                    MessageBox.Show("Please enter valid login credentials", "Login Information", MessageBoxButton.OK, MessageBoxImage.Asterisk);
                }
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
            }
        }

        private bool CheckSyncProcess()
        {
            try
            {
                DataTable syncDownHistory = SBDataAccess.GetSyncDownHistory(connectionString);
                if (syncDownHistory != null && syncDownHistory.Rows.Count > 0)
                {
                    int num = 0;
                    try
                    {
                        num = Convert.ToInt32(syncDownHistory.Rows[0]["status"]);
                    }
                    catch
                    {
                    }
                    if (num == 2)
                    {
                        if (roleID != 1)
                        {
                            string messageBoxText = "Last SYNC DOWN has FAILED and the measurements records might not have been accurate on this machine.You have to run the SYNCDOWN Process.Please ask your administrator to run the Sync down process/ Wait for the SYNCDOWN Process to complete";
                            MessageBox.Show(messageBoxText);
                            txtUserName.Text = "";
                            txtpswdbox.Text = "";
                            pswdbox.Password = "";
                            txtUserName.Focus();
                            return false;
                        }
                        string messageBoxText2 = "Last SYNC DOWN has FAILED and the measurements records might not have been accurate on this machine.You have to run the SYNCDOWN Process.";
                        if (MessageBox.Show(messageBoxText2, "Confirm", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                        {
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry("Sync process validation failed:" + ex.Message + ex.StackTrace);
            }
            return true;
        }

        private void Window_Closing(object sender, CancelEventArgs e)
        {
            Process[] processes = Process.GetProcesses();
            for (int i = 0; i < processes.Count(); i++)
            {
                if (processes[i].ProcessName.ToLower().Contains("sonabend") || processes[i].ProcessName.ToLower().Contains("vshost"))
                {
                    processes[i].Kill();
                }
            }
            Process.GetCurrentProcess().Kill();
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            DragMove();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
            Process[] processes = Process.GetProcesses();
            for (int i = 0; i < processes.Count(); i++)
            {
                if (processes[i].ProcessName.ToLower().Contains("sonabend") || processes[i].ProcessName.ToLower().Contains("vshost"))
                {
                    processes[i].Kill();
                }
            }
            Process.GetCurrentProcess().Kill();
        }

        private void txtpswdbox_GotFocus(object sender, RoutedEventArgs e)
        {
            txtpswdbox.Visibility = Visibility.Hidden;
            pswdbox.Visibility = Visibility.Visible;
            pswdbox.Focus();
        }

        private void txtpswdbox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (pswdbox.Password == "")
            {
                txtpswdbox.Visibility = Visibility.Visible;
                pswdbox.Visibility = Visibility.Hidden;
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
