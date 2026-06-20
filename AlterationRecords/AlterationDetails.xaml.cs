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
    /// Interaction logic for AlterationDetails.xaml
    /// </summary>
    public partial class AlterationDetails : Window, IComponentConnector
    {
        private const uint SC_CLOSE = 61536u;

        public static int RecruitID = 0;

        private const int WM_SYSCOMMAND = 274;

        private const int SC_MOVE = 61456;

        private bool IsBusy = false;

        private DataTable dtRecruit = new DataTable();

        private Button btnPopup = new Button();

        [DllImport("user32.dll")]
        private static extern IntPtr GetSystemMenu(IntPtr hwnd, bool revert);

        [DllImport("user32.dll")]
        private static extern bool DeleteMenu(IntPtr hMenu, uint position, uint flags);

        public AlterationDetails()
        {
            DateTime now = DateTime.Now;
            InitializeComponent();
            base.SourceInitialized += Window1_SourceInitialized;
            if (Login.roleID == 3)
            {
                btnADD.IsEnabled = true;
            }
            else
            {
                btnADD.IsEnabled = false;
            }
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

        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
        }

        private void btnNotes_Click(object sender, RoutedEventArgs e)
        {
        }

        private void btnOne_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button button = (Button)sender;
                if (txtnum.Text.Length < 4)
                {
                    txtnum.Text += button.Name.Replace("btn", "");
                }
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                btnDone.IsEnabled = false;
                NumpadPopup.IsOpen = false;
                NumpadPopup.StaysOpen = false;
                MessageBox.Show(ex.Message);
                NumpadPopup.StaysOpen = true;
                NumpadPopup.IsOpen = true;
                btnDone.IsEnabled = true;
            }
        }

        private void btnDel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txtnum.Text != "")
                {
                    if (txtnum.SelectionLength > 0)
                    {
                        txtnum.Text = "";
                        txtnum.Focus();
                    }
                    else
                    {
                        txtnum.Text = txtnum.Text.Remove(txtnum.Text.Length - 1);
                    }
                }
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                btnDone.IsEnabled = false;
                NumpadPopup.IsOpen = false;
                NumpadPopup.StaysOpen = false;
                MessageBox.Show(ex.Message);
                NumpadPopup.StaysOpen = true;
                NumpadPopup.IsOpen = true;
                btnDone.IsEnabled = true;
            }
        }

        private void btnADD_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                AddRecruit addRecruit = new AddRecruit();
                addRecruit.Show();
                base.Closing -= Window_Closing;
                Close();
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                btnDone.IsEnabled = false;
                NumpadPopup.IsOpen = false;
                NumpadPopup.StaysOpen = false;
                MessageBox.Show(ex.Message);
                NumpadPopup.StaysOpen = true;
                NumpadPopup.IsOpen = true;
                btnDone.IsEnabled = true;
            }
        }

        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {
            BackgroundWorker backgroundWorker = new BackgroundWorker();
            try
            {
                IsBusy = true;
                string connectionString = Login.connectionString;
                if (txtnum.Text.Trim() == "" || txtnum.Text.Length < 4)
                {
                    btnDone.IsEnabled = false;
                    NumpadPopup.IsOpen = false;
                    NumpadPopup.StaysOpen = false;
                    MessageBox.Show("Please Enter last four digits of SSN number");
                    NumpadPopup.StaysOpen = true;
                    NumpadPopup.IsOpen = true;
                    btnDone.IsEnabled = true;
                    txtnum.Focus();
                    return;
                }
                for (int i = 0; i < txtnum.Text.Length; i++)
                {
                    if (!char.IsNumber(txtnum.Text[i]))
                    {
                        btnDone.IsEnabled = false;
                        NumpadPopup.IsOpen = false;
                        NumpadPopup.StaysOpen = false;
                        MessageBox.Show("Please enter a valid number");
                        NumpadPopup.StaysOpen = true;
                        NumpadPopup.IsOpen = true;
                        btnDone.IsEnabled = true;
                        txtnum.SelectAll();
                        txtnum.Focus();
                        return;
                    }
                }
                dtRecruit = SBDataAccess.GetRecruit(connectionString, txtnum.Text, MainMenu.schoolID);
                if (dtRecruit.Rows.Count == 0)
                {
                    btnDone.IsEnabled = false;
                    NumpadPopup.IsOpen = false;
                    NumpadPopup.StaysOpen = false;
                    MessageBox.Show(this, "No recruit found with this ssn number in this school");
                    NumpadPopup.StaysOpen = true;
                    NumpadPopup.IsOpen = true;
                    btnDone.IsEnabled = true;
                    txtnum.SelectAll();
                    txtnum.Focus();
                    return;
                }
                if (grdPopup.Children.Count > 0)
                {
                    grdPopup.Children.Clear();
                    grdPopup.RowDefinitions.Clear();
                }
                if (dtRecruit.Rows.Count <= 0)
                {
                    return;
                }
                int num = 0;
                int num2 = 0;
                decimal num3 = Convert.ToDecimal(dtRecruit.Rows.Count);
                decimal num4 = Convert.ToDecimal(grdPopup.ColumnDefinitions.Count);
                decimal num5 = num3;
                int num6 = Convert.ToInt32(dtRecruit.Rows.Count);
                for (int j = 0; j < num6; j++)
                {
                    for (int k = 0; k < 3; k++)
                    {
                        RowDefinition rowDefinition = new RowDefinition();
                        grdPopup.RowDefinitions.Add(rowDefinition);
                        rowDefinition.Height = new GridLength(35.0);
                        for (int l = 0; l < grdPopup.ColumnDefinitions.Count; l++)
                        {
                            switch (l)
                            {
                                case 0:
                                    if (k == 0)
                                    {
                                        Label label3 = new Label();
                                        label3.Name = "lbl" + dtRecruit.Rows[j]["RecruitID"].ToString();
                                        label3.HorizontalAlignment = HorizontalAlignment.Left;
                                        label3.Content = j + 1;
                                        label3.Style = (Style)FindResource("LabelStyle");
                                        Grid.SetColumn(label3, k);
                                        Grid.SetRow(label3, num);
                                        grdPopup.Children.Add(label3);
                                    }
                                    continue;
                                case 1:
                                    switch (k)
                                    {
                                        case 0:
                                            {
                                                LoadingAnimation loadingAnimation = new LoadingAnimation();
                                                loadingAnimation.Name = "loading" + dtRecruit.Rows[j]["RecruitID"].ToString();
                                                loadingAnimation.Visibility = Visibility.Hidden;
                                                loadingAnimation.HorizontalAlignment = HorizontalAlignment.Right;
                                                loadingAnimation.HorizontalContentAlignment = HorizontalAlignment.Right;
                                                loadingAnimation.VerticalAlignment = VerticalAlignment.Center;
                                                loadingAnimation.VerticalContentAlignment = VerticalAlignment.Center;
                                                loadingAnimation.Width = 10.0;
                                                loadingAnimation.Height = 10.0;
                                                loadingAnimation.Margin = new Thickness(0.0, 0.0, 0.0, 0.0);
                                                Button button = new Button();
                                                button.Name = "btn" + dtRecruit.Rows[j]["SchoolID"].ToString();
                                                button.Style = (Style)FindResource("PopUpButtonStyle");
                                                button.HorizontalAlignment = HorizontalAlignment.Left;
                                                button.HorizontalContentAlignment = HorizontalAlignment.Left;
                                                button.PreviewMouseDown += btn_PreviewMouseDown;
                                                button.Click += btn_Click;
                                                button.Height = 35.0;
                                                TextBlock textBlock = new TextBlock();
                                                textBlock.Name = "lbl" + dtRecruit.Rows[j]["RecruitID"].ToString();
                                                textBlock.HorizontalAlignment = HorizontalAlignment.Left;
                                                textBlock.Text = dtRecruit.Rows[j][k + 2].ToString();
                                                textBlock.TextDecorations = TextDecorations.Underline;
                                                textBlock.Style = (Style)FindResource("TextBlockStyle");
                                                textBlock.Height = 35.0;
                                                button.Content = textBlock;
                                                button.CommandParameter = loadingAnimation;
                                                Grid.SetColumn(button, l);
                                                Grid.SetRow(button, num);
                                                grdPopup.Children.Add(button);
                                                Grid.SetColumn(loadingAnimation, l);
                                                Grid.SetRow(loadingAnimation, num);
                                                num++;
                                                grdPopup.Children.Add(loadingAnimation);
                                                continue;
                                            }
                                        case 1:
                                            {
                                                Label label = new Label();
                                                label.Name = "lbl" + dtRecruit.Rows[j]["RecruitID"].ToString();
                                                label.HorizontalAlignment = HorizontalAlignment.Left;
                                                label.Content = dtRecruit.Rows[j]["SSN"].ToString();
                                                label.Style = (Style)FindResource("LabelStyle");
                                                Grid.SetColumn(label, l);
                                                Grid.SetRow(label, num);
                                                num++;
                                                grdPopup.Children.Add(label);
                                                break;
                                            }
                                    }
                                    if (k == 2)
                                    {
                                        Label label2 = new Label();
                                        label2.Name = "lbl" + dtRecruit.Rows[j]["RecruitID"].ToString();
                                        label2.HorizontalAlignment = HorizontalAlignment.Left;
                                        string text = dtRecruit.Rows[j]["Component"].ToString();
                                        if (text == "False")
                                        {
                                            label2.Content = "Reserve";
                                        }
                                        else
                                        {
                                            label2.Content = "Active";
                                        }
                                        label2.Style = (Style)FindResource("LabelStyle");
                                        Grid.SetColumn(label2, l);
                                        Grid.SetRow(label2, num);
                                        num++;
                                        grdPopup.Children.Add(label2);
                                    }
                                    break;
                            }
                            if (l == 3)
                            {
                                if (k == 0)
                                {
                                }
                                if (k == 1)
                                {
                                    string text2 = "";
                                    text2 = dtRecruit.Rows[j]["PlatoonNumber"].ToString();
                                    Label label4 = new Label();
                                    label4.Name = "lbl" + dtRecruit.Rows[j]["RecruitID"].ToString();
                                    label4.HorizontalAlignment = HorizontalAlignment.Right;
                                    label4.Content = text2;
                                    label4.Style = (Style)FindResource("LabelStyle");
                                    Grid.SetColumn(label4, l);
                                    Grid.SetRow(label4, num2);
                                    num2++;
                                    grdPopup.Children.Add(label4);
                                }
                                if (k == 2)
                                {
                                    Label label5 = new Label();
                                    label5.Name = "lbl" + dtRecruit.Rows[j]["RecruitID"].ToString();
                                    label5.HorizontalAlignment = HorizontalAlignment.Right;
                                    string[] array = dtRecruit.Rows[j]["LastmodifiedDate"].ToString().Split(' ');
                                    if (dtRecruit.Rows[j]["IsFirstFit"] != null && Convert.ToBoolean(dtRecruit.Rows[j]["IsFirstFit"]))
                                    {
                                        if (Convert.ToBoolean(dtRecruit.Rows[j]["IsSyncedUp"]))
                                        {
                                            label5.Background = Brushes.Yellow;
                                            label5.Content = array[0].ToString();
                                        }
                                    }
                                    else if (dtRecruit.Rows[j]["IsSecondFit"] != null && Convert.ToBoolean(dtRecruit.Rows[j]["IsSecondFit"]))
                                    {
                                        if (Convert.ToBoolean(dtRecruit.Rows[j]["IsSyncedUp"]))
                                        {
                                            label5.Background = Brushes.DeepSkyBlue;
                                            label5.Content = array[0].ToString();
                                        }
                                        else
                                        {
                                            label5.Background = Brushes.Yellow;
                                            label5.Content = array[0].ToString();
                                        }
                                    }
                                    else if (dtRecruit.Rows[j]["IsThirdFit"] != null && Convert.ToBoolean(dtRecruit.Rows[j]["IsThirdFit"]))
                                    {
                                        if (Convert.ToBoolean(dtRecruit.Rows[j]["IsSyncedUp"]))
                                        {
                                            label5.Background = Brushes.Red;
                                            label5.Content = array[0].ToString();
                                        }
                                        else
                                        {
                                            label5.Background = Brushes.DeepSkyBlue;
                                            label5.Content = array[0].ToString();
                                        }
                                    }
                                    else if (dtRecruit.Rows[j]["IsFourthFit"] != null && Convert.ToBoolean(dtRecruit.Rows[j]["IsFourthFit"]))
                                    {
                                        label5.Background = Brushes.Red;
                                        label5.Content = array[0].ToString();
                                    }
                                    else if (dtRecruit.Rows[j]["IsSubsequentFit"] != null && Convert.ToBoolean(dtRecruit.Rows[j]["IsSubsequentFit"]))
                                    {
                                        label5.Background = Brushes.Red;
                                        label5.Content = array[0].ToString();
                                    }
                                    else
                                    {
                                        label5.Content = "----";
                                        label5.VerticalAlignment = VerticalAlignment.Center;
                                    }
                                    label5.Style = (Style)FindResource("LabelStyle");
                                    Grid.SetColumn(label5, l);
                                    Grid.SetRow(label5, num2);
                                    num2++;
                                    grdPopup.Children.Add(label5);
                                }
                                if (k == 0)
                                {
                                    num2++;
                                }
                            }
                            if ((decimal)j == num3)
                            {
                                return;
                            }
                        }
                    }
                }
                AlterationDetailPopup.IsOpen = true;
                AlterationDetailPopup.StaysOpen = false;
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                btnDone.IsEnabled = false;
                NumpadPopup.IsOpen = false;
                NumpadPopup.StaysOpen = false;
                MessageBox.Show(ex.Message);
                NumpadPopup.StaysOpen = true;
                NumpadPopup.IsOpen = true;
                btnDone.IsEnabled = true;
            }
        }

        private void btn_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            LoadingAnimation loadingAnimation = (LoadingAnimation)(btnPopup = sender as Button).CommandParameter;
            loadingAnimation.Visibility = Visibility.Visible;
        }

        private void txtnum_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            NumpadPopup.IsOpen = true;
        }

        private void TabItem_MouseUp(object sender, MouseButtonEventArgs e)
        {
            MainMenu mainMenu = new MainMenu();
            mainMenu.Show();
            base.Closing -= Window_Closing;
            Close();
        }

        protected void btn_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            LoadingAnimation loadingAnimation = (LoadingAnimation)button.CommandParameter;
            loadingAnimation.Visibility = Visibility.Visible;
            Verify.Dressid = 0;
            try
            {
                IsBusy = true;
                AlterationDetailPopup.IsOpen = false;
                AlterationDetailPopup.StaysOpen = false;
                NumpadPopup.IsOpen = false;
                Button button2 = sender as Button;
                TextBlock textBlock = new TextBlock();
                textBlock = (TextBlock)button2.Content;
                RecruitID = Convert.ToInt32(textBlock.Name.Replace("lbl", ""));
                DataTable dataTable = new DataTable();
                dataTable = dtRecruit;
                DataView dataView = new DataView();
                dataTable.DefaultView.RowFilter = "RecruitID =" + RecruitID;
                dataView = dataTable.DefaultView;
                if (dataView != null && dataView.Count > 0 && Convert.ToBoolean(dataView[0]["SessionApproved"]) && !Convert.ToBoolean(dataView[0]["IsSyncedUp"]))
                {
                    btnDone.IsEnabled = false;
                    NumpadPopup.IsOpen = false;
                    NumpadPopup.StaysOpen = false;
                    MessageBox.Show("Recruit session is approved and ready to sync with server");
                    NumpadPopup.StaysOpen = true;
                    NumpadPopup.IsOpen = true;
                    btnDone.IsEnabled = true;
                    txtnum.SelectAll();
                    txtnum.Focus();
                    return;
                }
                try
                {
                    switch (button2.Name.Replace("btn", ""))
                    {
                        case "1":
                            {
                                Measurements measurements = new Measurements();
                                measurements.Show();
                                break;
                            }
                        case "2":
                            {
                                BRCMeasurements bRCMeasurements = new BRCMeasurements();
                                bRCMeasurements.Show();
                                break;
                            }
                        case "3":
                            {
                                BRCWomen bRCWomen = new BRCWomen();
                                bRCWomen.Show();
                                break;
                            }
                        case "4":
                            {
                                DI dI = new DI();
                                dI.Show();
                                break;
                            }
                        case "5":
                            {
                                CareerRecruiters careerRecruiters = new CareerRecruiters();
                                careerRecruiters.Show();
                                break;
                            }
                        case "6":
                            {
                                CareerPlanners careerPlanners = new CareerPlanners();
                                careerPlanners.Show();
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
                    try
                    {
                        base.Closing -= Window_Closing;
                        Close();
                    }
                    catch (Exception ex)
                    {
                        FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                        btnDone.IsEnabled = false;
                        NumpadPopup.IsOpen = false;
                        NumpadPopup.StaysOpen = false;
                        MessageBox.Show(ex.Message);
                        NumpadPopup.StaysOpen = true;
                        NumpadPopup.IsOpen = true;
                        btnDone.IsEnabled = true;
                    }
                }
                catch (Exception ex2)
                {
                    FileLogger.WriteEntry(ex2.Message + " " + ex2.StackTrace);
                    btnDone.IsEnabled = false;
                    NumpadPopup.IsOpen = false;
                    NumpadPopup.StaysOpen = false;
                    MessageBox.Show(ex2.Message);
                    NumpadPopup.StaysOpen = true;
                    NumpadPopup.IsOpen = true;
                    btnDone.IsEnabled = true;
                }
            }
            catch (Exception ex3)
            {
                FileLogger.WriteEntry(ex3.Message + " " + ex3.StackTrace);
                btnDone.IsEnabled = false;
                NumpadPopup.IsOpen = false;
                NumpadPopup.StaysOpen = false;
                MessageBox.Show(ex3.Message);
                NumpadPopup.StaysOpen = true;
                NumpadPopup.IsOpen = true;
                btnDone.IsEnabled = true;
            }
        }

        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            txtnum.Text = "";
        }

        private void Window_Closing(object sender, CancelEventArgs e)
        {
            btnDone.IsEnabled = false;
            NumpadPopup.IsOpen = false;
            NumpadPopup.StaysOpen = false;
            if (MessageBox.Show("Are you sure you want to exit?", "Close Form", MessageBoxButton.YesNo) == MessageBoxResult.No)
            {
                e.Cancel = true;
            }
            NumpadPopup.StaysOpen = true;
            NumpadPopup.IsOpen = true;
            btnDone.IsEnabled = true;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            WindowInteropHelper windowInteropHelper = new WindowInteropHelper(this);
            IntPtr systemMenu = GetSystemMenu(windowInteropHelper.Handle, revert: false);
            DeleteMenu(systemMenu, 61536u, 0u);
        }

        private void btnDone_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            loading.Visibility = Visibility.Visible;
        }

        private void TabItem_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            MainMenu mainMenu = new MainMenu();
            mainMenu.Show();
            base.Closing -= Window_Closing;
            Close();
        }

        private void mainWindow_GotFocus(object sender, RoutedEventArgs e)
        {
            AutomationElement rootElement = AutomationElement.RootElement;
            System.Windows.Automation.Condition condition = new PropertyCondition(AutomationElement.NameProperty, "Doesn't matter");
            AutomationElement automationElement = rootElement.FindFirst(TreeScope.Children, condition);
            ((Window)sender).GotFocus -= mainWindow_GotFocus;
        }

        private void Window1_SourceInitialized(object sender, EventArgs e)
        {
            WindowInteropHelper windowInteropHelper = new WindowInteropHelper(this);
            HwndSource hwndSource = HwndSource.FromHwnd(windowInteropHelper.Handle);
            hwndSource.AddHook(WndProc);
        }
    }
}