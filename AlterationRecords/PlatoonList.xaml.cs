using AlterationRecords.DataAccess;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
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
    /// Interaction logic for PlatoonList.xaml
    /// </summary>
    public partial class PlatoonList : Window, IComponentConnector
    {
        private const uint SC_CLOSE = 61536u;

        public static string Platoon;

        private bool IsBusy = false;

        private const int WM_SYSCOMMAND = 274;

        private const int SC_MOVE = 61456;

        [DllImport("user32.dll")]
        private static extern IntPtr GetSystemMenu(IntPtr hwnd, bool revert);

        [DllImport("user32.dll")]
        private static extern bool DeleteMenu(IntPtr hMenu, uint position, uint flags);

        public PlatoonList()
        {
            InitializeComponent();
            VerifyPlatoonList();
        }

        public static string RemoveSpecialCharacters(string s)
        {
            return Regex.Replace(s, "[^a-zA-Z0-9]", "", RegexOptions.Compiled);
        }

        private void VerifyPlatoonList()
        {
            int num = 1;
            try
            {
                Dictionary<string, string> platoonListInSession = SBDataAccess.GetPlatoonListInSession(Login.connectionString);
                if (platoonListInSession.Count <= 0)
                {
                    lblMsg.Content = "No Platoons avaliable in current Session";
                    lblMsg.Visibility = Visibility.Visible;
                    lblMessage.Text = "";
                }
                else
                {
                    lblMsg.Visibility = Visibility.Hidden;
                    lblMessage.Text = "List Of Platoons In Session : ";
                }
                foreach (KeyValuePair<string, string> item in platoonListInSession)
                {
                    RowDefinition value = new RowDefinition();
                    grdMenu.RowDefinitions.Add(value);
                    for (int i = 0; i < grdMenu.ColumnDefinitions.Count; i++)
                    {
                        if (i == 0)
                        {
                            string[] array = item.Key.Split('_');
                            Button button = new Button();
                            button.Name = "btnPlatoon";
                            button.Style = (Style)FindResource("PopUpButtonStyle");
                            button.PreviewMouseDown += btn_PreviewMouseButton;
                            button.Click += btn_Click;
                            button.CommandParameter = item.Key.ToString();
                            TextBlock textBlock = new TextBlock();
                            textBlock.Name = "txtPlatoon";
                            textBlock.HorizontalAlignment = HorizontalAlignment.Left;
                            textBlock.Text = item.Value;
                            textBlock.Style = (Style)FindResource("LinkButton");
                            button.Content = textBlock;
                            Grid.SetRow(button, num);
                            Grid.SetColumn(button, i);
                            grdMenu.Children.Add(button);
                        }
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

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            DragMove();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            WindowInteropHelper windowInteropHelper = new WindowInteropHelper(this);
            IntPtr systemMenu = GetSystemMenu(windowInteropHelper.Handle, revert: false);
            DeleteMenu(systemMenu, 61536u, 0u);
        }

        private void btnSubmit_Click(object sender, RoutedEventArgs e)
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

        private void btnNotes_Click(object sender, RoutedEventArgs e)
        {
            try
            {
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

        private void btn_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            loading.Visibility = Visibility.Visible;
        }

        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            IsBusy = true;
            loading.Visibility = Visibility.Visible;
            BackgroundWorker backgroundWorker = new BackgroundWorker();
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

        private void btn_PreviewMouseButton(object sender, MouseButtonEventArgs e)
        {
        }

        private void btn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button button = sender as Button;
                TextBlock textBlock = (TextBlock)button.Content;
                Platoon = textBlock.Text;
                IsBusy = true;
                loading.Visibility = Visibility.Visible;
                BackgroundWorker backgroundWorker = new BackgroundWorker();
                RecruitsInPlatoon recruitsInPlatoon = new RecruitsInPlatoon();
                recruitsInPlatoon.Show();
                Close();
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
            }
        }

        private void btnHome_Click(object sender, RoutedEventArgs e)
        {
            MainMenu mainMenu = new MainMenu();
            mainMenu.Show();
            Close();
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
