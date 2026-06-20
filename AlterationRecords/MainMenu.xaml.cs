using AlterationRecords.DataAccess;
using AlterationRecords.LoadingControl.Control;
using AlterationRecords.SonaBendService;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Net.NetworkInformation;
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
    /// Interaction logic for MainMenu.xaml
    /// </summary>
    public partial class MainMenu : Window, IComponentConnector
    {
        private delegate void UpdateProgressBarDelegate(DependencyProperty dp, object value);

        public static int schoolID = 0;

        private string path = Environment.CurrentDirectory;

        private const uint SC_CLOSE = 61536u;

        private bool isExplicitLogout = false;

        private bool IsBusy = false;

        private bool isSyncedUp = false;

        private const int WM_SYSCOMMAND = 274;

        private const int SC_MOVE = 61456;

        private const int SC_RESTORE = 61728;

        public static bool isCompleted = false;

        [DllImport("user32.dll")]
        private static extern IntPtr GetSystemMenu(IntPtr hwnd, bool revert);

        [DllImport("user32.dll")]
        private static extern bool DeleteMenu(IntPtr hMenu, uint position, uint flags);

        public MainMenu()
        {
            InitializeComponent();
            base.SourceInitialized += Window1_SourceInitialized;
            btnHome.Click += btnLogout_Click;
            BindButtons();
            BindMenuButtons();
        }

        public string GetMACAddress()
        {
            NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
            string text = string.Empty;
            try
            {
                NetworkInterface[] array = allNetworkInterfaces;
                foreach (NetworkInterface networkInterface in array)
                {
                    IPInterfaceProperties iPProperties = networkInterface.GetIPProperties();
                    text = networkInterface.GetPhysicalAddress().ToString();
                    if (text != string.Empty)
                    {
                        return text;
                    }
                }
                return text;
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
            }
            return text;
        }

        private void BindButtons()
        {
            try
            {
                DataTable schools = SBDataAccess.GetSchools(Login.connectionString);
                DataTable filesByStatusID = SBDataAccess.GetFilesByStatusID(Login.connectionString, 3);
                int num = 0;
                int result = 0;
                int count = grdMenu.ColumnDefinitions.Count;
                int count2 = schools.Rows.Count;
                int num2 = Math.DivRem(count2, count, out result);
                if (result > 0)
                {
                    num2++;
                }
                for (int i = 0; i < num2; i++)
                {
                    RowDefinition value = new RowDefinition();
                    grdMenu.RowDefinitions.Add(value);
                    for (int j = 0; j < count; j++)
                    {
                        if (num >= count2)
                        {
                            continue;
                        }
                        string text = schools.Rows[num]["SchoolID"].ToString();
                        Button button = new Button();
                        button.Content = schools.Rows[num]["SchoolName"].ToString();
                        button.Name = "btn" + schools.Rows[num]["SchoolID"].ToString();
                        button.HorizontalAlignment = HorizontalAlignment.Left;
                        button.Click += btn_Click;
                        button.FontSize = 18.0;
                        button.Style = (Style)FindResource("ImageMenuMainButtonStyle");
                        ImageBrush imageBrush = new ImageBrush();
                        BitmapImage bitmapImage = new BitmapImage();
                        bitmapImage.BeginInit();
                        bitmapImage.UriSource = new Uri(path + "/Images/5Rows_Button_White.png", UriKind.Absolute);
                        bitmapImage.EndInit();
                        imageBrush.ImageSource = bitmapImage;
                        button.Background = imageBrush;
                        foreach (DataRow row in filesByStatusID.Rows)
                        {
                            if (Convert.ToInt32(schools.Rows[num]["SchoolID"]) == Convert.ToInt32(row["SchoolID"]))
                            {
                                button.IsEnabled = true;
                            }
                        }
                        if (Login.roleID == 1)
                        {
                            button.Visibility = Visibility.Hidden;
                        }
                        else if (Login.roleID == 2)
                        {
                            button.IsEnabled = false;
                        }
                        num++;
                        if (button.Content.ToString().ToLower() == "rtr")
                        {
                            Grid.SetRow(button, 0);
                            Grid.SetColumn(button, 0);
                        }
                        if (button.Content.ToString().ToLower() == "rtr women")
                        {
                            Grid.SetRow(button, 0);
                            Grid.SetColumn(button, 1);
                        }
                        if (button.Content.ToString().ToLower() == "di")
                        {
                            Grid.SetRow(button, 1);
                            Grid.SetColumn(button, 0);
                        }
                        if (button.Content.ToString().ToLower() == "di women")
                        {
                            Grid.SetRow(button, 1);
                            Grid.SetColumn(button, 1);
                        }
                        if (button.Content.ToString().ToLower() == "brc")
                        {
                            Grid.SetRow(button, 2);
                            Grid.SetColumn(button, 0);
                        }
                        if (button.Content.ToString().ToLower() == "brc women")
                        {
                            Grid.SetRow(button, 2);
                            Grid.SetColumn(button, 1);
                        }
                        if (button.Content.ToString().ToLower() == "career recruiters")
                        {
                            Grid.SetRow(button, 3);
                            Grid.SetColumn(button, 0);
                        }
                        if (button.Content.ToString().ToLower() == "career recruiters women")
                        {
                            Grid.SetRow(button, 3);
                            Grid.SetColumn(button, 1);
                        }
                        if (button.Content.ToString().ToLower() == "career planners")
                        {
                            Grid.SetRow(button, 4);
                            Grid.SetColumn(button, 0);
                        }
                        if (button.Content.ToString().ToLower() == "career planners women")
                        {
                            Grid.SetRow(button, 4);
                            Grid.SetColumn(button, 1);
                        }
                        grdMenu.Children.Add(button);
                    }
                }
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                HandleError(ex);
            }
        }

        private void BindMenuButtons()
        {
            try
            {
                LoadingAnimation loadingAnimation = new LoadingAnimation();
                loadingAnimation.HorizontalAlignment = HorizontalAlignment.Center;
                loadingAnimation.VerticalAlignment = VerticalAlignment.Center;
                loadingAnimation.Margin = new Thickness(0.0, 0.0, 0.0, 0.0);
                loadingAnimation.Visibility = Visibility.Hidden;
                Button button = new Button();
                button.Content = "VERIFY";
                button.Name = "btnVerify";
                button.PreviewMouseDown += btnVerify_MouseUp;
                button.Click += btnVerify_Click;
                button.Style = (Style)FindResource("ImageMenuButtonStyle");
                button.Foreground = Brushes.Red;
                button.FontSize = 20.0;
                button.HorizontalContentAlignment = HorizontalAlignment.Center;
                button.CommandParameter = loadingAnimation;
                ImageBrush imageBrush = new ImageBrush();
                BitmapImage bitmapImage = new BitmapImage();
                bitmapImage.BeginInit();
                bitmapImage.UriSource = new Uri(path + "/Images/5Rows_Button_White.png", UriKind.Absolute);
                bitmapImage.EndInit();
                imageBrush.ImageSource = bitmapImage;
                button.Background = imageBrush;
                Button button2 = new Button();
                button2.Content = "Sync To Tablet";
                button2.Name = "btnSync";
                button2.ClickMode = ClickMode.Press;
                button2.Click += btnSync_Click;
                button2.Style = (Style)FindResource("ImageMenuButtonStyle");
                button2.FontSize = 20.0;
                button2.Foreground = Brushes.Red;
                button2.HorizontalContentAlignment = HorizontalAlignment.Center;
                button2.CommandParameter = loadingAnimation;
                button2.Background = imageBrush;
                Button button3 = new Button();
                button3.Content = "Sync To Server";
                button3.Name = "btnSyncDown";
                button3.Click += btnSyncUp_Click;
                button3.Style = (Style)FindResource("ImageMenuButtonStyle");
                button3.FontSize = 20.0;
                button3.Foreground = Brushes.Gray;
                button3.IsEnabled = false;
                button3.HorizontalContentAlignment = HorizontalAlignment.Center;
                button3.CommandParameter = loadingAnimation;
                button3.Background = imageBrush;
                DataTable recruitByIsMeasured = SBDataAccess.GetRecruitByIsMeasured(Login.connectionString);
                if (recruitByIsMeasured.Rows.Count > 0)
                {
                    button3.IsEnabled = true;
                    button3.Foreground = Brushes.Red;
                }
                if (Login.roleID == 2)
                {
                    button2.Visibility = Visibility.Hidden;
                    button3.Visibility = Visibility.Hidden;
                }
                else if (Login.roleID == 3)
                {
                    button2.Visibility = Visibility.Hidden;
                    button3.Visibility = Visibility.Hidden;
                }
                else if (Login.roleID == 1)
                {
                    button.Visibility = Visibility.Collapsed;
                }
                for (int i = 0; i < 2; i++)
                {
                    RowDefinition value = new RowDefinition();
                    grdsync.RowDefinitions.Add(value);
                    for (int j = 0; j < 1; j++)
                    {
                        if (i == 0)
                        {
                            Grid.SetRow(button, i);
                            Grid.SetColumn(button, j);
                            grdsync.Children.Add(button);
                            Grid.SetRow(button2, i);
                            Grid.SetColumn(button2, j);
                            grdsync.Children.Add(button2);
                            grdsync.Children.Add(loadingAnimation);
                        }
                        else
                        {
                            Grid.SetRow(button3, i);
                            Grid.SetColumn(button3, j);
                            grdsync.Children.Add(button3);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                HandleError(ex);
            }
        }

        private DataSet StreamRecruits()
        {
            try
            {
                FileLogger.WriteEntry("StreamDataFromServer Started:" + DateTime.Now.ToString("F"));
            }
            catch
            {
            }
            DataSet dataSet = new DataSet();
            try
            {
                string lastSyncDate = "";
                string mACAddress = GetMACAddress();
                object[] array = new object[2];
                DataTable lastSyncDownDate = SBDataAccess.GetLastSyncDownDate(Login.connectionString);
                if (lastSyncDownDate != null && lastSyncDownDate.Rows.Count > 0)
                {
                    lastSyncDate = lastSyncDownDate.Rows[0]["LastSyncedDownDate"].ToString();
                }
                string offsetTicks = TimeZone.CurrentTimeZone.GetUtcOffset(DateTime.Now).Ticks.ToString();
                SonaBendServiceClient sonaBendServiceClient = new SonaBendServiceClient();
                FileLogger.WriteEntry("Invoking GetRecruits:" + DateTime.Now.ToString("F"));
                dataSet = sonaBendServiceClient.GetRecruitsData(lastSyncDate, offsetTicks);
                int num = 50;
                long lastMeasurementID = 0L;
                try
                {
                    num = Convert.ToInt32(ConfigurationManager.AppSettings["ChunkSize"]);
                }
                catch
                {
                }
                DataTable dataTable = null;
                int num2 = 1;
                while (true)
                {
                    FileLogger.WriteEntry("Invoking GetRecruits:" + num2);
                    num2++;
                    DataSet recruitsMeasurementData = sonaBendServiceClient.GetRecruitsMeasurementData(lastSyncDate, offsetTicks, lastMeasurementID, num);
                    if (recruitsMeasurementData == null || recruitsMeasurementData.Tables.Count == 0)
                    {
                        break;
                    }
                    DataTable dataTable2 = recruitsMeasurementData.Tables[0];
                    if (dataTable2 == null || dataTable2.Rows.Count == 0)
                    {
                        break;
                    }
                    if (dataTable == null)
                    {
                        dataTable = dataTable2.Clone();
                    }
                    AppendTableData(dataTable, dataTable2);
                    if (dataTable2.Rows.Count < num)
                    {
                        break;
                    }
                    lastMeasurementID = Convert.ToInt64(dataTable2.Rows[dataTable2.Rows.Count - 1]["RecruitDressMeasureID"]);
                }
                dataSet.Tables.Add((dataTable == null) ? new DataTable() : dataTable);
                DataSet recruitsMeasurementDataDM = sonaBendServiceClient.GetRecruitsMeasurementDataDM(lastSyncDate);
                DataSet recruitsMeasurementDataPFC = sonaBendServiceClient.GetRecruitsMeasurementDataPFC(lastSyncDate);
                try
                {
                    FileLogger.WriteEntry("Data downloading completed - " + DateTime.Now.ToString("F"));
                    int num3 = 0;
                    int num4 = 0;
                    num3 = dataSet.Tables[0].Rows.Count;
                    num4 = dataSet.Tables[1].Rows.Count;
                    FileLogger.WriteEntry(string.Format("Recruit records - {0}, Measurement Records - {1}, Date - {2}", num3, num4, DateTime.Now.ToString("F")));
                }
                catch
                {
                }
                CopyRecruitDataToTablet(dataSet);
                CopyRecruitDataToTabletDM(recruitsMeasurementDataDM);
                CopyRecruitDataToTabletPFC(recruitsMeasurementDataPFC);
                string syncDate = sonaBendServiceClient.InsertMacLog(mACAddress, syncDownDate: true, syncUpDate: false);
                SBDataAccess.UpdateSyncDownDetails(Login.connectionString, syncDate, 1);
                FileLogger.WriteEntry("StreamRecruits Completed:" + DateTime.Now.ToString("F"));
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
            return dataSet;
        }

        private void AppendTableData(DataTable mTable, DataTable sTable)
        {
            if (sTable == null || sTable.Rows.Count <= 0)
            {
                return;
            }
            foreach (DataRow row in sTable.Rows)
            {
                mTable.ImportRow(row);
            }
        }

        private int StreamDataToServer()
        {
            int num = 0;
            try
            {
                SonaBendServiceClient sonaBendServiceClient = new SonaBendServiceClient();
                string mACAddress = GetMACAddress();
                DataTable recruitByIsVerified = SBDataAccess.GetRecruitByIsVerified(Login.connectionString);
                DataTable recruitByIsVerifiedDM = SBDataAccess.GetRecruitByIsVerifiedDM(Login.connectionString);
                DataTable recruitByIsVerifiedPFC = SBDataAccess.GetRecruitByIsVerifiedPFC(Login.connectionString);
                FileLogger.WriteEntry("Invoking Check And Upload:" + DateTime.Now.ToString("F"));
                num = sonaBendServiceClient.CheckAndUploadWithDMData(recruitByIsVerified, recruitByIsVerifiedDM, recruitByIsVerifiedPFC);
                try
                {
                    UpdateSyncUpStatus(recruitByIsVerified, num, mACAddress, sonaBendServiceClient);
                }
                catch (Exception)
                {
                    UpdateSyncUpStatus(recruitByIsVerified, num, mACAddress, sonaBendServiceClient);
                }
            }
            catch (Exception ex2)
            {
                SBDataAccess.UpdateSyncUpDetails(Login.connectionString, DateTime.Now.ToString(), 1);
                FileLogger.WriteEntry(ex2.Message + " " + ex2.StackTrace);
                throw ex2;
            }
            return num;
        }

        private void UpdateSyncUpStatus(DataTable Sfile, int recordsAffected, string macID, SonaBendServiceClient sc)
        {
            SBDataAccess.UpdateLastModifiedDate(Login.connectionString);
            FileLogger.WriteEntry("Invoking UpdateSyncedUpStatus:" + DateTime.Now.ToString("F"));
            List<string> list = new List<string>();
            foreach (DataRow row in Sfile.Rows)
            {
                string item = row["RecruitID"].ToString();
                if (!list.Contains(item))
                {
                    list.Add(item);
                }
            }
            SBDataAccess.UpdateSyncedUpStatus(Login.connectionString, list);
            SBDataAccess.UpdateSyncupStatus(Login.connectionString, list);
            string syncdate = sc.InsertMacLog(macID, syncDownDate: false, syncUpDate: true);
            recordsAffected = SBDataAccess.UpdateSyncUpDetails(Login.connectionString, syncdate, 1);
            FileLogger.WriteEntry("StreamDataToServer completed:" + DateTime.Now.ToString("F"));
        }

        private void CopyRecruitDataToTablet(DataSet ds)
        {
            try
            {
                DataTable dataTable = ds.Tables[0];
                DataTable dataTable2 = ds.Tables[1];
                if (dataTable != null && dataTable.Rows.Count > 0)
                {
                    SBDataAccess.CopyRecruitData(Login.connectionString, dataTable);
                }
                if (dataTable2 != null && dataTable2.Rows.Count > 0)
                {
                    SBDataAccess.CopyMeasurementData(Login.connectionString, dataTable2);
                }
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        private void CopyRecruitDataToTabletDM(DataSet ds)
        {
            try
            {
                DataTable dataTable = ds.Tables[0];
                if (dataTable != null && dataTable.Rows.Count > 0)
                {
                    SBDataAccess.CopyMeasurementDataDM(Login.connectionString, dataTable);
                }
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        private void CopyRecruitDataToTabletPFC(DataSet ds)
        {
            try
            {
                DataTable dataTable = ds.Tables[0];
                if (dataTable != null && dataTable.Rows.Count > 0)
                {
                    SBDataAccess.CopyMeasurementDataPFC(Login.connectionString, dataTable);
                }
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        private void StreamUsers()
        {
            try
            {
                DataTable lastSyncDownDate = SBDataAccess.GetLastSyncDownDate(Login.connectionString);
                SonaBendServiceClient sonaBendServiceClient = new SonaBendServiceClient();
                DataSet dataSet = sonaBendServiceClient.StreamUsers("");
                DataTable dataTable = SBDataAccess.SelUser(Login.connectionString);
                List<int> list = new List<int>();
                foreach (DataRow row in dataTable.Rows)
                {
                    list.Add(Convert.ToInt32(row["UserID"]));
                }
                if (dataSet.Tables.Count <= 0)
                {
                    return;
                }
                foreach (DataRow row2 in dataSet.Tables[0].Rows)
                {
                    SBDataAccess.InsertUpdateUser(Login.connectionString, row2, list.Contains(Convert.ToInt32(row2["UserID"])));
                }
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        private void StreamFiles()
        {
            try
            {
                SonaBendServiceClient sonaBendServiceClient = new SonaBendServiceClient();
                DataSet sFile = sonaBendServiceClient.GetSFile("");
                int num = 0;
                if (sFile.Tables.Count <= 0)
                {
                    return;
                }
                foreach (DataRow row in sFile.Tables[0].Rows)
                {
                    num = SBDataAccess.updateSFile(Login.connectionString, row);
                }
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
            }
        }

        private void HandleError(Exception ex)
        {
            if (ex.Message.ToLower().Contains("there was no endpoint listening") || ex.Message.ToLower().Contains("an error occurred while receiving the http response"))
            {
                MessageBox.Show("Please check the network connection");
            }
            else
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
            }
            MessageBox.Show(ex.Message);
        }

        private void btnNotes_PreviewKeyDown(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            LoadingAnimation loadingAnimation = (LoadingAnimation)button.CommandParameter;
            loadingAnimation.Visibility = Visibility.Visible;
            button.Visibility = Visibility.Hidden;
        }

        private void btnVerify_MouseUp(object sender, MouseButtonEventArgs e)
        {
            Button button = sender as Button;
            base.Cursor = Cursors.Arrow;
            button.Cursor = Cursors.Arrow;
            LoadingAnimation loadingAnimation = (LoadingAnimation)button.CommandParameter;
            try
            {
                loadingAnimation.Visibility = Visibility.Visible;
                button.Background = Brushes.Transparent;
                button.Content = "";
                if (button.Name == "btnVerify")
                {
                    button.MouseLeave += btnVerify_Click;
                }
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
                ImageBrush imageBrush = new ImageBrush();
                BitmapImage bitmapImage = new BitmapImage();
                bitmapImage.BeginInit();
                bitmapImage.UriSource = new Uri(path + "/Images/5Rows_Button_White.png", UriKind.Absolute);
                bitmapImage.EndInit();
                imageBrush.ImageSource = bitmapImage;
                button.Background = imageBrush;
                button.Content = "VERIFY";
                button.Cursor = Cursors.Hand;
            }
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            DragMove();
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (MessageBox.Show("Do you want to logout?", "Confirm", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    LogOut(fromButton: true);
                }
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
            }
        }

        private void LogOut(bool fromButton)
        {
            Login login = new Login();
            login.Show();
            if (fromButton)
            {
                base.Closing -= Window_Closing;
            }
            Close();
        }

        private void btnNote_PreviewKeyDown(object sender, RoutedEventArgs e)
        {
            base.Style = (Style)FindResource("RedButtonCursorStyle1");
        }

        private void btnSync_Click(object sender, RoutedEventArgs e)
        {
            Button btn2 = sender as Button;
            BackgroundWorker backgroundWorker = new BackgroundWorker();
            try
            {
                Loading.Visibility = Visibility.Visible;
                btn2.Foreground = Brushes.Gray;
                btn2.IsEnabled = false;
                IsBusy = true;
                backgroundWorker.DoWork += delegate
                {
                    try
                    {
                        DataTable recruitByMeasured = SBDataAccess.GetRecruitByMeasured(Login.connectionString);
                        if (recruitByMeasured.Rows.Count > 0)
                        {
                            MessageBox.Show("Sync to tablet operation cannot be performed before the Verify and Sync to server is invoked");
                        }
                        else
                        {
                            StreamUsers();
                            StreamFiles();
                            StreamRecruits();
                            SBDataAccess.InsUpdSyncDownHistory(Login.connectionString, 0L, DateTime.Now, 1);
                            MessageBox.Show("Data synced successfully to tablet");
                        }
                    }
                    catch (Exception ex2)
                    {
                        SBDataAccess.InsUpdSyncDownHistory(Login.connectionString, 0L, DateTime.Now, 2);
                        HandleError(ex2);
                    }
                };
            }
            catch (Exception ex)
            {
                throw ex;
            }
            backgroundWorker.RunWorkerCompleted += delegate
            {
                IsBusy = false;
                btn2.IsEnabled = true;
                btn2.Foreground = Brushes.Red;
                btn2.Cursor = Cursors.Hand;
                Loading.Visibility = Visibility.Hidden;
            };
            backgroundWorker.RunWorkerAsync();
        }

        private void btnSyncUp_Click(object sender, RoutedEventArgs e)
        {
            int i = 0;
            Button btn2 = sender as Button;
            btn2.IsEnabled = false;
            LoadingAnimation loadingAnimation = (LoadingAnimation)btn2.CommandParameter;
            BackgroundWorker backgroundWorker = new BackgroundWorker();
            try
            {
                IsBusy = true;
                Loading.Visibility = Visibility.Visible;
                backgroundWorker.DoWork += delegate
                {
                    try
                    {
                        DataTable recruitByIsMeasured = SBDataAccess.GetRecruitByIsMeasured(Login.connectionString);
                        try
                        {
                            FileLogger.WriteEntry("Invoking Measured Recruits:" + DateTime.Now.ToString("F"));
                        }
                        catch
                        {
                        }
                        if (recruitByIsMeasured.Rows.Count <= 0)
                        {
                            MessageBox.Show("Approved session not available to sync to server");
                            ImageBrush imageBrush3 = new ImageBrush();
                            BitmapImage bitmapImage3 = new BitmapImage();
                            bitmapImage3.BeginInit();
                            bitmapImage3.UriSource = new Uri(path + "/Images/5Rows_Button_Pink.png", UriKind.Absolute);
                            bitmapImage3.EndInit();
                            imageBrush3.ImageSource = bitmapImage3;
                            btn2.Background = imageBrush3;
                            btn2.Content = "Sync To Server";
                            Loading.Visibility = Visibility.Hidden;
                        }
                        else
                        {
                            i = StreamDataToServer();
                        }
                    }
                    catch (Exception ex2)
                    {
                        FileLogger.WriteEntry(ex2.Message + " " + ex2.StackTrace);
                        HandleError(ex2);
                    }
                };
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                HandleError(ex);
            }
            backgroundWorker.RunWorkerCompleted += delegate
            {
                if (i > 0)
                {
                    MessageBox.Show("Data synced successfully to server");
                    IsBusy = false;
                    ImageBrush imageBrush = new ImageBrush();
                    BitmapImage bitmapImage = new BitmapImage();
                    bitmapImage.BeginInit();
                    bitmapImage.UriSource = new Uri(path + "/Images/5Rows_Button_White.png", UriKind.Absolute);
                    bitmapImage.EndInit();
                    imageBrush.ImageSource = bitmapImage;
                    btn2.Background = imageBrush;
                    btn2.Content = "Sync To Server";
                    btn2.Foreground = Brushes.Gray;
                    btn2.IsEnabled = false;
                    btn2.Cursor = Cursors.Hand;
                    Loading.Visibility = Visibility.Hidden;
                }
                else
                {
                    IsBusy = false;
                    ImageBrush imageBrush2 = new ImageBrush();
                    BitmapImage bitmapImage2 = new BitmapImage();
                    bitmapImage2.BeginInit();
                    bitmapImage2.UriSource = new Uri(path + "/Images/5Rows_Button_White.png", UriKind.Absolute);
                    bitmapImage2.EndInit();
                    imageBrush2.ImageSource = bitmapImage2;
                    btn2.Background = imageBrush2;
                    btn2.Content = "Sync To Server";
                    btn2.Foreground = Brushes.Red;
                    btn2.IsEnabled = true;
                    btn2.Cursor = Cursors.Hand;
                    Loading.Visibility = Visibility.Hidden;
                }
            };
            backgroundWorker.RunWorkerAsync();
        }

        private void btn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button button = (Button)sender;
                schoolID = Convert.ToInt32(button.Name.ToString().Trim().Replace("btn", ""));
                AlterationDetails alterationDetails = new AlterationDetails();
                alterationDetails.Show();
                base.Closing -= Window_Closing;
                Close();
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
            }
        }

        private void btnVerify_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            LoadingAnimation loadingAnimation = (LoadingAnimation)button.CommandParameter;
            IsBusy = true;
            button.Background = Brushes.Transparent;
            button.Content = "";
            loadingAnimation.Visibility = Visibility.Visible;
            if (!isSyncedUp)
            {
                isSyncedUp = true;
                try
                {
                    Verify verify = new Verify();
                    verify.Show();
                    Close();
                    IsBusy = false;
                    ImageBrush imageBrush = new ImageBrush();
                    BitmapImage bitmapImage = new BitmapImage();
                    bitmapImage.BeginInit();
                    bitmapImage.UriSource = new Uri(path + "/Images/5Rows_Button_White.png", UriKind.Absolute);
                    bitmapImage.EndInit();
                    imageBrush.ImageSource = bitmapImage;
                    button.Background = imageBrush;
                    button.Content = "VERIFY";
                    loadingAnimation.Visibility = Visibility.Hidden;
                }
                catch (Exception ex)
                {
                    FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                    MessageBox.Show(ex.Message);
                    ImageBrush imageBrush2 = new ImageBrush();
                    BitmapImage bitmapImage2 = new BitmapImage();
                    bitmapImage2.BeginInit();
                    bitmapImage2.UriSource = new Uri(path + "/Images/5Rows_Button_White.png", UriKind.Absolute);
                    bitmapImage2.EndInit();
                    imageBrush2.ImageSource = bitmapImage2;
                    button.Background = imageBrush2;
                    button.Content = "VERIFY";
                    loadingAnimation.Visibility = Visibility.Hidden;
                }
                isCompleted = true;
            }
        }

        private void Window_Closing(object sender, CancelEventArgs e)
        {
            if (isExplicitLogout)
            {
                e.Cancel = true;
            }
            else if (MessageBox.Show("Are you sure you want to exit?", "Close Form", MessageBoxButton.YesNo) == MessageBoxResult.No)
            {
                e.Cancel = true;
            }
        }

        private void MainMenuWindow_Loaded(object sender, RoutedEventArgs e)
        {
            WindowInteropHelper windowInteropHelper = new WindowInteropHelper(this);
            IntPtr systemMenu = GetSystemMenu(windowInteropHelper.Handle, revert: false);
            DeleteMenu(systemMenu, 61536u, 0u);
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
