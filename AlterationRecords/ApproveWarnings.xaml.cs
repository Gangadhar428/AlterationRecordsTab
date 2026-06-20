using AlterationRecords.DataAccess;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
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
    /// Interaction logic for ApproveWarnings.xaml
    /// </summary>
    public partial class ApproveWarnings : Window, IComponentConnector
    {
        private const uint SC_CLOSE = 61536u;

        public static bool isAccelerated = false;

        private const int WM_SYSCOMMAND = 274;

        private const int SC_MOVE = 61456;

        private int AccelRTR = 0;

        [DllImport("user32.dll")]
        private static extern IntPtr GetSystemMenu(IntPtr hwnd, bool revert);

        [DllImport("user32.dll")]
        private static extern bool DeleteMenu(IntPtr hMenu, uint position, uint flags);

        public ApproveWarnings()
        {
            InitializeComponent();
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

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            DragMove();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            DataTable dataTable = new DataTable();
            try
            {
                DataTable userDetails = SBDataAccess.GetUserDetails(Login.connectionString, txtUserName.Text.ToLower().Trim());
                DataTable recruitInSession = SBDataAccess.GetRecruitInSession(Login.connectionString);
                AccelRTR = SBDataAccess.GetAccelforRTR(Login.connectionString);
                if (userDetails.Rows.Count > 0 && userDetails != null)
                {
                    DataRow dataRow = userDetails.Rows[0];
                    int userID = Convert.ToInt32(dataRow["UserID"]);
                    if (pswdbox.Password != AlterationRecords.Encryption.Encryption.Decrypt(dataRow["Password"].ToString()))
                    {
                        MessageBox.Show("Please enter valid login credentials", "Login Information", MessageBoxButton.OK, MessageBoxImage.Asterisk);
                        loading.Visibility = Visibility.Hidden;
                    }
                    else if (dataRow["RoleID"].ToString() == "1" || dataRow["RoleID"].ToString() == "5")
                    {
                        dataTable = SBDataAccess.GetApprovedSession(Login.connectionString);
                        int num = SBDataAccess.UpdateRecruitVerified(Login.connectionString, recruitInSession);
                        int num2 = SBDataAccess.UpdateRecruitSession(Login.connectionString, 1, recruitInSession);
                        SBDataAccess.UpdateSonabendUserID(Login.connectionString, userID, recruitInSession);
                        if (num2 > 0)
                        {
                            if (AccelRTR > 0)
                            {
                                if (MessageBox.Show("Do you want to set Accelerted Delivery for current Session?", "Confirm", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                                {
                                    int num3 = SBDataAccess.UpdateAccelratedDelivery(Login.connectionString, 1);
                                    SBDataAccess.UpdateAccelratedDeliveryFlag(Login.connectionString, 1, recruitInSession);
                                    isAccelerated = true;
                                }
                                else
                                {
                                    int num4 = SBDataAccess.UpdateAccelratedDelivery(Login.connectionString, 0);
                                    isAccelerated = false;
                                }
                            }
                            MessageBox.Show("Session Approved Successfully");
                            loading.Visibility = Visibility.Hidden;
                            Reports reports = new Reports();
                            reports.Show();
                            base.Closing -= Window_Closing;
                            Close();
                        }
                        else
                        {
                            loading.Visibility = Visibility.Hidden;
                            MessageBox.Show("No Session Avaliable for Approval");
                        }
                    }
                    else if (dataRow["RoleID"].ToString() == "2")
                    {
                        dataTable = SBDataAccess.GetApprovedSession(Login.connectionString);
                        isAccelerated = SBDataAccess.GetAcceleratedDelivery(Login.connectionString);
                        if (dataTable.Rows.Count > 0)
                        {
                            foreach (DataRow row in dataTable.Rows)
                            {
                                if (!Convert.ToBoolean(row["SonabendApproved"]))
                                {
                                    loading.Visibility = Visibility.Hidden;
                                    MessageBox.Show("Session not approved by Sonabend role");
                                    return;
                                }
                            }
                        }
                        if (AccelRTR > 0 && isAccelerated)
                        {
                            if (MessageBox.Show("Accelerted Delivery set for current session," + Environment.NewLine + "Do you want to continue ?", "Confirm", MessageBoxButton.YesNo) == MessageBoxResult.No)
                            {
                                int num5 = SBDataAccess.UpdateAccelratedDelivery(Login.connectionString, 0);
                                int num6 = SBDataAccess.UpdateSupSession(Login.connectionString, 0, recruitInSession, Login.tailorID);
                                int num7 = SBDataAccess.UpdateRecruitSession(Login.connectionString, 0, recruitInSession);
                                isAccelerated = false;
                                loading.Visibility = Visibility.Hidden;
                                Reports reports2 = new Reports();
                                reports2.Show();
                                base.Closing -= Window_Closing;
                                Close();
                                return;
                            }
                            DataSet acceleratedDeliveryRecruit = SBDataAccess.GetAcceleratedDeliveryRecruit(Login.connectionString);
                            int num8 = SBDataAccess.UpdateAccelratedDeliveryFlag(Login.connectionString, 1, acceleratedDeliveryRecruit.Tables[0]);
                        }
                        int num9 = SBDataAccess.UpdateRecruitVerified(Login.connectionString, recruitInSession);
                        int num10 = SBDataAccess.UpdateSupSession(Login.connectionString, 1, recruitInSession, Login.tailorID);
                        int num11 = SBDataAccess.UpdateRecruitSession(Login.connectionString, 1, recruitInSession);
                        SBDataAccess.UpdateSupervisorUserID(Login.connectionString, userID, recruitInSession);
                        DataTable fileIDBySession = SBDataAccess.GetFileIDBySession(Login.connectionString, 0);
                        if (num10 > 0)
                        {
                            loading.Visibility = Visibility.Hidden;
                            MessageBox.Show("Session Approved Successfully");
                            isAccelerated = false;
                            int num12 = SBDataAccess.UpdateAccelratedDelivery(Login.connectionString, 0);
                            AlertDetails.isAlertDetail = false;
                            Login login = new Login();
                            login.Show();
                            base.Closing -= Window_Closing;
                            Close();
                        }
                        else
                        {
                            MessageBox.Show("No Session Avaliable for Approval");
                            loading.Visibility = Visibility.Hidden;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Please Check Credentials");
                        loading.Visibility = Visibility.Hidden;
                    }
                }
                else
                {
                    MessageBox.Show("Please enter valid login credentials", "Login Information", MessageBoxButton.OK, MessageBoxImage.Asterisk);
                    loading.Visibility = Visibility.Hidden;
                }
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
                loading.Visibility = Visibility.Hidden;
            }
        }

        private void btnLogin_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            loading.Visibility = Visibility.Visible;
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
        }

        private void btnHome_Click(object sender, RoutedEventArgs e)
        {
            MainMenu mainMenu = new MainMenu();
            mainMenu.Show();
            base.Closing -= Window_Closing;
            Close();
        }

        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
        }

        private void btnNotes_Click(object sender, RoutedEventArgs e)
        {
            Verify verify = new Verify();
            verify.Show();
            base.Closing -= Window_Closing;
            Close();
        }

        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Reports reports = new Reports();
                reports.Show();
                base.Closing -= Window_Closing;
                Close();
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

        private void btnReset_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            loading.Visibility = Visibility.Visible;
        }

        private void Window1_SourceInitialized(object sender, EventArgs e)
        {
            WindowInteropHelper windowInteropHelper = new WindowInteropHelper(this);
            HwndSource hwndSource = HwndSource.FromHwnd(windowInteropHelper.Handle);
            hwndSource.AddHook(WndProc);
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

        private void txtpswdbox_GotFocus(object sender, RoutedEventArgs e)
        {
            try
            {
                txtpswdbox.Visibility = Visibility.Hidden;
                pswdbox.Visibility = Visibility.Visible;
                pswdbox.Focus();
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
            }
        }

        private void txtpswdbox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (pswdbox.Password == "")
            {
                txtpswdbox.Visibility = Visibility.Visible;
                pswdbox.Visibility = Visibility.Hidden;
            }
        }
    }
}
