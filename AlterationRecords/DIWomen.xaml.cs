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
    /// Interaction logic for DIWomen.xaml
    /// </summary>
    public partial class DIWomen : Window, IComponentConnector
    {
        private const uint SC_CLOSE = 61536u;

        public static Dictionary<string, int> maxvalue = new Dictionary<string, int>();

        private int SleeveValue = 0;

        private Label lbl = new Label();

        private Button btn = new Button();

        private int recruitID = ((AlterationDetails.RecruitID > 0) ? AlterationDetails.RecruitID : Verify.recruitID);

        private string path = Environment.CurrentDirectory;

        public static Dictionary<string, int> dicButtonCount = new Dictionary<string, int>();

        private DataTable dtSchools = null;

        private DataTable dtAttributes = null;

        private Dictionary<int, int> dicRecruitValues = null;

        private Dictionary<int, string> dicDMMeasurements = null;

        private Dictionary<int, string> dicPFCMeasurements = null;

        private bool isReset = false;

        private int DMCount = 0;

        private bool inTabProcess = false;

        private Button previousButton = new Button();

        private Label previousLabel = new Label();

        private bool IsBusy = false;

        private const int WM_SYSCOMMAND = 274;

        private const int SC_MOVE = 61456;

        [DllImport("user32.dll")]
        private static extern IntPtr GetSystemMenu(IntPtr hwnd, bool revert);

        [DllImport("user32.dll")]
        private static extern bool DeleteMenu(IntPtr hMenu, uint position, uint flags);

        public DIWomen()
        {
            InitializeComponent();
            base.SourceInitialized += Window1_SourceInitialized;
            int dressid = Verify.Dressid;
            inTabProcess = true;
            try
            {
                dtSchools = SBDataAccess.GetMeasurements(Login.connectionString, 0, 8);
                dtAttributes = SBDataAccess.GetRecruitByID(Login.connectionString, recruitID);
                dicRecruitValues = SBDataAccess.GetRecruitDetails1(Login.connectionString, recruitID);
                dicDMMeasurements = SBDataAccess.GetDMMeasurements(Login.connectionString, recruitID, 8);
                dicPFCMeasurements = SBDataAccess.GetPFCMeasurements(Login.connectionString, recruitID, 8);
                BindRecruitDetails();
                GetPlusMinus();
                TabItem tiGreencoat = TiGreencoat;
                bool isEnabled = (TiBlueCoat.IsEnabled = false);
                tiGreencoat.IsEnabled = isEnabled;
                TabItem tiGreencoat2 = TiGreencoat;
                Visibility visibility2 = (TiBlueCoat.Visibility = Visibility.Collapsed);
                tiGreencoat2.Visibility = visibility2;
                GetBCItems(13, grdBTMeasurementItems, tiBlueTrou);
                GetBCItems(14, grdGTMeasurementItems, tiGreenTrou);
                GetBCItems(6, grdshirtsMeasurementItems, tiShirts);
                TabItem tabItem = tiBlackSkirt;
                TabItem tabItem2 = tiGreenskirts;
                Visibility visibility4 = (tiBlackShirt.Visibility = Visibility.Collapsed);
                visibility2 = (tabItem2.Visibility = visibility4);
                tabItem.Visibility = visibility2;
                GetBCItems(4, grdCamMeasurementItems, tiCam);
                GetBCItems(5, grdMoreMeasurementItems, tiMore);
                GetDMPFCItems(Dress.DM, grdDMMeasurementItems, tiDM);
                GetDMPFCItems(Dress.PFC, grdPFCMeasurementItems, tiPFC);
                CheckAndEnableDMOptions();
                TabItem tabItem3 = tiBlueTrou;
                TabItem tabItem4 = tiGreenTrou;
                TabItem tabItem5 = tiBlackSkirt;
                TabItem tabItem6 = tiGreenskirts;
                TabItem tabItem7 = tiBlackShirt;
                TabItem tabItem8 = tiMore;
                bool flag3 = (tiCam.IsEnabled = true);
                bool flag5 = (tabItem8.IsEnabled = flag3);
                bool flag7 = (tabItem7.IsEnabled = flag5);
                bool flag9 = (tabItem6.IsEnabled = flag7);
                bool flag11 = (tabItem5.IsEnabled = flag9);
                isEnabled = (tabItem4.IsEnabled = flag11);
                tabItem3.IsEnabled = isEnabled;
                tiBlueTrou.IsSelected = true;
                if (dressid > 0)
                {
                    switch (dressid)
                    {
                        case 6:
                            tiShirts.IsSelected = true;
                            break;
                        case 13:
                            tiBlueTrou.IsSelected = true;
                            break;
                        case 14:
                            tiGreenTrou.IsSelected = true;
                            break;
                        case 15:
                            tiBlackSkirt.IsSelected = true;
                            break;
                        case 16:
                            tiGreenskirts.IsSelected = true;
                            break;
                        case 17:
                            tiDM.IsSelected = true;
                            break;
                        case 18:
                            tiPFC.IsSelected = true;
                            break;
                    }
                }
                else
                {
                    tiBlueTrou.IsSelected = true;
                }
                inTabProcess = false;
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
            }
        }

        private void GetPlusMinus()
        {
            try
            {
                ImageBrush imageBrush = new ImageBrush();
                BitmapImage bitmapImage = new BitmapImage();
                bitmapImage.BeginInit();
                bitmapImage.UriSource = new Uri(path + "/Images/+.png", UriKind.Absolute);
                bitmapImage.EndInit();
                imageBrush.ImageSource = bitmapImage;
                btnPlus.Background = imageBrush;
                ImageBrush imageBrush2 = new ImageBrush();
                BitmapImage bitmapImage2 = new BitmapImage();
                bitmapImage2.BeginInit();
                bitmapImage2.UriSource = new Uri(path + "/Images/-W.png", UriKind.Absolute);
                bitmapImage2.EndInit();
                imageBrush2.ImageSource = bitmapImage2;
                btnMinus.Background = imageBrush2;
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
            }
        }

        private void CheckBUttonStyle()
        {
            try
            {
                if (Util.CInt(lbl.Content) != 0)
                {
                    ImageBrush imageBrush = new ImageBrush();
                    BitmapImage bitmapImage = new BitmapImage();
                    bitmapImage.BeginInit();
                    bitmapImage.UriSource = new Uri(path + "/Images/5Rows_Button_Pink_" + GetColor(btn, "B") + ".png", UriKind.Absolute);
                    bitmapImage.EndInit();
                    imageBrush.ImageSource = bitmapImage;
                    btn.Background = imageBrush;
                }
                else
                {
                    ImageBrush imageBrush2 = new ImageBrush();
                    BitmapImage bitmapImage2 = new BitmapImage();
                    bitmapImage2.BeginInit();
                    bitmapImage2.UriSource = new Uri(path + "/Images/5Rows_Button_Pink_" + GetColor(btn, "B") + ".png", UriKind.Absolute);
                    bitmapImage2.EndInit();
                    imageBrush2.ImageSource = bitmapImage2;
                    btn.Background = imageBrush2;
                }
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
            }
        }

        private string GetColor(Button btn2, string colorCode)
        {
            try
            {
                Grid grid = (Grid)btn2.Content;
                Label label = (Label)grid.Children[0];
                if (colorCode == "W")
                {
                    label.Style = (Style)FindResource("NameLabel");
                }
                else
                {
                    label.Style = (Style)FindResource("NameLabel_W");
                }
            }
            catch
            {
            }
            string text = btn2.Name.ToLower();
            if (text.IndexOf("wskg_") >= 0 || text.IndexOf("wslg_") >= 0 || text.IndexOf("wcg_") >= 0)
            {
                return "G";
            }
            if (text.IndexOf("dm_") >= 0)
            {
                try
                {
                    Dress dress = (Dress)Convert.ToInt32(text.Replace("dm_btn", ""));
                    if (dress == Dress.GreenCoat || dress == Dress.GreenTrousers || dress == Dress.WomenDressGreenCoat || dress == Dress.WomensGreenSkirt || dress == Dress.WomensGreenSlacks)
                    {
                        return "G";
                    }
                }
                catch
                {
                }
            }
            return "B";
        }

        private void Add(Label lbl, Button btn)
        {
            try
            {
                int num = 0;
                SleeveValue = Util.CInt(lbl.Content);
                if (maxvalue.ContainsKey(btn.Name))
                {
                    num = maxvalue[btn.Name];
                }
                int num2 = 0;
                foreach (KeyValuePair<string, int> item in dicButtonCount)
                {
                    if (item.Key.ToLower().Contains("pfc_btn") && item.Value != 0)
                    {
                        num2 += item.Value;
                    }
                }
                if (num < 0)
                {
                    ImageBrush imageBrush = new ImageBrush();
                    BitmapImage bitmapImage = new BitmapImage();
                    bitmapImage.BeginInit();
                    bitmapImage.UriSource = new Uri(path + "/Images/5Rows_Button_White_" + GetColor(btn, "W") + ".png", UriKind.Absolute);
                    bitmapImage.EndInit();
                    imageBrush.ImageSource = bitmapImage;
                    btn.Background = imageBrush;
                    return;
                }
                if (SleeveValue > 0)
                {
                    if (SleeveValue < num && num > 0)
                    {
                        SleeveValue++;
                    }
                    else
                    {
                        if (num != 0)
                        {
                            return;
                        }
                        SleeveValue++;
                    }
                }
                else
                {
                    SleeveValue = ((Util.CInt(btn.CommandParameter) == 0) ? 1 : Util.CInt(btn.CommandParameter));
                    lbl.Visibility = Visibility.Visible;
                    ImageBrush imageBrush2 = new ImageBrush();
                    BitmapImage bitmapImage2 = new BitmapImage();
                    bitmapImage2.BeginInit();
                    bitmapImage2.UriSource = new Uri(path + "/Images/5Rows_Button_Pink_" + GetColor(btn, "B") + ".png", UriKind.Absolute);
                    bitmapImage2.EndInit();
                    imageBrush2.ImageSource = bitmapImage2;
                    btn.Background = imageBrush2;
                    if (btn.Name.ToLower().IndexOf("bc_btnpfcbutton") <= -1 && btn.Name.ToLower().IndexOf("gc_btnpfcbutton") <= -1)
                    {
                    }
                }
                if (SleeveValue == 0)
                {
                    lbl.Visibility = Visibility.Hidden;
                }
                if (!dicButtonCount.Keys.Contains(btn.Name))
                {
                    dicButtonCount.Add(btn.Name, SleeveValue);
                }
                else
                {
                    dicButtonCount[btn.Name] = SleeveValue;
                }
                lbl.Content = SleeveValue;
                CheckButtonAddLogicForDM(btn);
                //Added By Gangadhar on 07/05/2025 Start
                if (btn.Name.ToLower().IndexOf("wslb_btnwaist") > -1 && SleeveValue > 0)
                {
                    GetButton(grdBTMeasurementItems, SleeveValue, "wslb_btnhips");
                }
                else if (btn.Name.ToLower().IndexOf("wslg_btnwaist") > -1 && SleeveValue > 0)
                {
                    GetButton(grdGTMeasurementItems, SleeveValue, "wslg_btnhips");
                }
                //Added By Gangadhar on 07/05/2025 End
                else if (btn.Name.ToLower().IndexOf("pfc_btn") <= -1 || SleeveValue <= 0)
                {
                    return;
                }
                try
                {
                    if (num2 != 0)
                    {
                        return;
                    }
                    foreach (KeyValuePair<string, int> item2 in maxvalue)
                    {
                        if (item2.Key.ToLower().IndexOf("pfc_btn") >= 0)
                        {
                            GetButton(grdPFCMeasurementItems, item2.Value, item2.Key.ToLower());
                        }
                    }
                }
                catch
                {
                }
                
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
            }
        }

        private void CheckButtonAddLogicForDM(Button btn)
        {
            if (tiDM.Visibility == Visibility.Hidden)
            {
                return;
            }
            string text = btn.Name.ToLower();
            if (text.IndexOf("wcb_btn") > -1 || text.IndexOf("wcg_btn") > -1 || text.IndexOf("wslb_btn") > -1 || text.IndexOf("wslg_btn") > -1 || text.IndexOf("wskb_btn") > -1 || text.IndexOf("wskg_btn") > -1 || text.IndexOf("ws_btn") > -1)
            {
                string text2 = "dm_btn" + GetDressId(text);
                if (text2 != "dm_btn0")
                {
                    if (text2 != "dm_btn6")
                    {
                        ClearDMData(text2);
                    }
                    else
                    {
                        ClearDMData("dm_btn73");
                        ClearDMData("dm_btn74");
                    }
                    int num = 0;
                    foreach (KeyValuePair<string, int> item in dicButtonCount)
                    {
                        if (item.Key.ToLower().Contains("dm_") && item.Value != 0)
                        {
                            num += item.Value;
                        }
                    }
                    if (num == 0)
                    {
                        tiDM.Style = (Style)FindResource("DMTabItemStyle");
                        if (btn.Name.ToLower().IndexOf("dm_") < 0)
                        {
                            tiDM.IsSelected = false;
                        }
                    }
                }
                CheckMenuTick("dm");
            }
            else
            {
                if (btn.Name.ToLower().IndexOf("dm_") < 0)
                {
                    return;
                }
                if (btn.Name.ToLower().IndexOf("73") > 0 || btn.Name.ToLower().IndexOf("74") > 0)
                {
                    string text3 = "WS_btnAllSeams";
                    if (dicButtonCount.Keys.Contains(text3))
                    {
                        int num2 = dicButtonCount[text3];
                        if (num2 > 0)
                        {
                            num2--;
                            dicButtonCount[text3] = num2;
                            GetButton(grdshirtsMeasurementItems, num2, text3.ToLower());
                        }
                    }
                    if (btn.Name.ToLower().IndexOf("73") > 0)
                    {
                        text3 = "WS_btnSleeveLength";
                        if (dicButtonCount.Keys.Contains(text3))
                        {
                            int num3 = dicButtonCount[text3];
                            if (num3 > 0)
                            {
                                num3--;
                                dicButtonCount[text3] = num3;
                                GetButton(grdshirtsMeasurementItems, num3, text3.ToLower());
                            }
                        }
                    }
                    int num4 = 0;
                    foreach (KeyValuePair<string, int> item2 in dicButtonCount)
                    {
                        if (item2.Key.ToLower().Contains("ws_") && item2.Value != 0)
                        {
                            num4 += item2.Value;
                        }
                    }
                    if (num4 == 0)
                    {
                        tiShirts.Style = (Style)FindResource("BlueShirtsTabItemStyle");
                    }
                    return;
                }
                Grid grid = GetGrid(btn.Name);
                if (grid == null)
                {
                    return;
                }
                int num5 = 0;
                string tabUncheck = "";
                foreach (Button child in grid.Children)
                {
                    Button button2 = child;
                    tabUncheck = button2.Name;
                    Grid grid2 = new Grid();
                    grid2 = (Grid)button2.Content;
                    Label label = new Label();
                    label = (Label)grid2.Children[1];
                    int num6 = 0;
                    try
                    {
                        num6 = Util.CInt(label.Content);
                    }
                    catch
                    {
                    }
                    if (num6 > 0)
                    {
                        num6--;
                    }
                    num5 += num6;
                    label.Content = num6.ToString();
                    int num7 = Util.CInt(label.Content);
                    if (dicButtonCount.ContainsKey(button2.Name))
                    {
                        dicButtonCount[button2.Name] = num7;
                    }
                    else
                    {
                        dicButtonCount.Add(button2.Name, num7);
                    }
                    if (num7 > 0)
                    {
                        label.Visibility = Visibility.Visible;
                        ImageBrush imageBrush = new ImageBrush();
                        BitmapImage bitmapImage = new BitmapImage();
                        bitmapImage.BeginInit();
                        bitmapImage.UriSource = new Uri(path + "/Images/5Rows_Button_Pink_" + GetColor(button2, "B") + ".png", UriKind.Absolute);
                        bitmapImage.EndInit();
                        imageBrush.ImageSource = bitmapImage;
                        button2.Background = imageBrush;
                    }
                    else
                    {
                        label.Visibility = Visibility.Hidden;
                        ImageBrush imageBrush2 = new ImageBrush();
                        BitmapImage bitmapImage2 = new BitmapImage();
                        bitmapImage2.BeginInit();
                        bitmapImage2.UriSource = new Uri(path + "/Images/5Rows_Button_White_" + GetColor(button2, "W") + ".png", UriKind.Absolute);
                        bitmapImage2.EndInit();
                        imageBrush2.ImageSource = bitmapImage2;
                        button2.Background = imageBrush2;
                    }
                }
                if (num5 == 0)
                {
                    SetTabUncheck(tabUncheck);
                }
                tiDM.Focus();
            }
        }

        private void ClearDMData(string dmbtName)
        {
            int sleeveValue = SleeveValue;
            GetButton(grdDMMeasurementItems, 0, dmbtName);
            SleeveValue = sleeveValue;
            int count = grdDMMeasurementItems.Children.Count;
            for (int i = 0; i < count; i++)
            {
                UIElement uIElement = grdDMMeasurementItems.Children[i];
                if (!(uIElement.GetType() != typeof(Button)))
                {
                    Button button = (Button)uIElement;
                    if (button.Name.ToLower().IndexOf(dmbtName) > -1)
                    {
                        ComboBox comboBox = (ComboBox)grdDMMeasurementItems.Children[i + 1];
                        comboBox.SelectedIndex = 0;
                        ComboBox comboBox2 = (ComboBox)grdDMMeasurementItems.Children[i + 2];
                        comboBox2.SelectedIndex = 0;
                        break;
                    }
                }
            }
        }

        private void SetTabUncheck(string name)
        {
            name = name.ToLower();
            if (name.Contains("wcb_"))
            {
                TiBlueCoat.Style = (Style)FindResource("BlueCoatTabItemStyle");
            }
            if (name.Contains("wcg_"))
            {
                TiGreencoat.Style = (Style)FindResource("GreenCoatTabItemStyle");
            }
            else if (name.Contains("ws_"))
            {
                tiShirts.Style = (Style)FindResource("BlueShirtsTabItemStyle");
            }
            else if (name.Contains("wslb_"))
            {
                tiBlueTrou.Style = (Style)FindResource("BlueSlacksTabItemStyle");
            }
            else if (name.Contains("wslg_"))
            {
                tiGreenTrou.Style = (Style)FindResource("SlacksTabItemStyle");
            }
            else if (name.Contains("more_"))
            {
                tiMore.Style = (Style)FindResource("MoreTabItemStyle");
            }
            else if (name.Contains("pfc_"))
            {
                tiPFC.Style = (Style)FindResource("PFCTabItemStyle");
            }
            else if (name.Contains("dm_"))
            {
                tiDM.Style = (Style)FindResource("DMTabItemStyle");
            }
        }

        private Grid GetGrid(string name)
        {
            return (Dress)Convert.ToInt32(name.ToLower().Replace("dm_btn", "")) switch
            {
                Dress.WomenDressBlueCoat => grdMeasurementItems,
                Dress.WomenDressGreenCoat => grdGCMeasurementItems,
                Dress.WomensBlueSlacks => grdBTMeasurementItems,
                Dress.WomensGreenSlacks => grdGTMeasurementItems,
                Dress.Shirts => grdshirtsMeasurementItems,
                _ => null,
            };
        }

        private string GetDressId(string btPrefix)
        {
            int num = 0;
            try
            {
                btPrefix = btPrefix.Substring(0, btPrefix.IndexOf("_") + 1);
                switch (btPrefix.ToUpper())
                {
                    case "WC_":
                        num = 3;
                        break;
                    case "WS_":
                        num = 6;
                        break;
                    case "WSK_":
                        num = 7;
                        break;
                    case "WSL_":
                        num = 8;
                        break;
                    case "MORE_":
                        num = 5;
                        break;
                    case "WCB_":
                        num = 11;
                        break;
                    case "WCG_":
                        num = 12;
                        break;
                    case "WSLB_":
                        num = 13;
                        break;
                    case "WSLG_":
                        num = 14;
                        break;
                    case "WSKB_":
                        num = 15;
                        break;
                    case "WSKG_":
                        num = 16;
                        break;
                    case "CAM_":
                        num = 4;
                        break;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return num.ToString();
        }

        private void CheckMenuTick(string type)
        {
            int num = 0;
            foreach (KeyValuePair<string, int> item in dicButtonCount)
            {
                if (item.Key.ToLower().Contains(type + "_") && item.Value != 0)
                {
                    num += item.Value;
                }
            }
            switch (type)
            {
                case "bc":
                    if (num <= 0)
                    {
                        TiBlueCoat.Style = (Style)FindResource("BlueCoatTabItemStyle");
                    }
                    else
                    {
                        TiBlueCoat.Style = (Style)FindResource("BlueCoatTabItemStyleTick");
                    }
                    break;
                case "gc":
                    if (num <= 0)
                    {
                        TiGreencoat.Style = (Style)FindResource("GreenCoatTabItemStyle");
                    }
                    else
                    {
                        TiGreencoat.Style = (Style)FindResource("GreenCoatTabItemStyleTick");
                    }
                    break;
                case "bt":
                    if (num <= 0)
                    {
                        tiBlueTrou.Style = (Style)FindResource("BlueTrouTabItemStyle");
                    }
                    else
                    {
                        tiBlueTrou.Style = (Style)FindResource("BlueTrouTabItemStyleTick");
                    }
                    break;
                case "gt":
                    if (num <= 0)
                    {
                        tiGreenTrou.Style = (Style)FindResource("GreenTrouTabItemStyle");
                    }
                    else
                    {
                        tiGreenTrou.Style = (Style)FindResource("GreenTrouTabItemStyleTick");
                    }
                    break;
                case "ws":
                    if (num <= 0)
                    {
                        tiShirts.Style = (Style)FindResource("BlueShirtsTabItemStyle");
                    }
                    else
                    {
                        tiShirts.Style = (Style)FindResource("BlueShirtsTabItemStyleTick");
                    }
                    break;
                case "cam":
                    if (num <= 0)
                    {
                        tiCam.Style = (Style)FindResource("CamTabItemStyle");
                    }
                    else
                    {
                        tiCam.Style = (Style)FindResource("CamTabItemStyleTick");
                    }
                    break;
                case "more":
                    if (num <= 0)
                    {
                        tiMore.Style = (Style)FindResource("MoreTabItemStyle");
                    }
                    else
                    {
                        tiMore.Style = (Style)FindResource("MoreTabItemStyleTick");
                    }
                    break;
                case "dm":
                    if (num <= 0)
                    {
                        tiDM.Style = (Style)FindResource("DMTabItemStyle");
                    }
                    else
                    {
                        tiDM.Style = (Style)FindResource("DMTabItemStyleTick");
                    }
                    break;
                case "pfc":
                    if (num <= 0)
                    {
                        tiPFC.Style = (Style)FindResource("PFCTabItemStyle");
                    }
                    else
                    {
                        tiPFC.Style = (Style)FindResource("PFCTabItemStyleTick");
                    }
                    break;
            }
        }

        private void Subtract(Label lbl, Button btn)
        {
            try
            {
                if (lbl.Content == null)
                {
                    lbl.Content = 0;
                }
                SleeveValue = Util.CInt(lbl.Content);
                if (SleeveValue > 0)
                {
                    SleeveValue--;
                    if (!dicButtonCount.Keys.Contains(btn.Name))
                    {
                        dicButtonCount.Add(btn.Name, SleeveValue);
                    }
                    else
                    {
                        dicButtonCount[btn.Name] = SleeveValue;
                    }
                    lbl.Visibility = Visibility.Visible;
                }
                if (SleeveValue == 0)
                {
                    lbl.Visibility = Visibility.Hidden;
                    ImageBrush imageBrush = new ImageBrush();
                    BitmapImage bitmapImage = new BitmapImage();
                    bitmapImage.BeginInit();
                    bitmapImage.UriSource = new Uri(path + "/Images/5Rows_Button_White_" + GetColor(btn, "W") + ".png", UriKind.Absolute);
                    bitmapImage.EndInit();
                    imageBrush.ImageSource = bitmapImage;
                    btn.Background = imageBrush;
                    if (btn.Name.ToLower().IndexOf("bc_btnpfcbutton") > -1)
                    {
                        imgPFC.Visibility = Visibility.Hidden;
                    }
                    else if (btn.Name.ToLower().IndexOf("gc_btnpfcbutton") > -1)
                    {
                        imgGCPFC.Visibility = Visibility.Hidden;
                    }
                }
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
            }
        }

        private void GetBCItems(int Dress, Grid grdName, TabItem Ti)
        {
            try
            {
                DataView defaultView = dtSchools.DefaultView;
                dtSchools.DefaultView.RowFilter = "DressID =" + Dress;
                defaultView = dtSchools.DefaultView;
                if (Dress == 5 && !isReset)
                {
                    try
                    {
                        int num = -1;
                        for (int i = 0; i < defaultView.Count; i++)
                        {
                            if (defaultView[i]["Abbrivation"].ToString().Trim().ToLower() == "accelerated dlvry")
                            {
                                num = i;
                            }
                        }
                        if (num >= 0)
                        {
                            defaultView.Delete(num);
                        }
                    }
                    catch
                    {
                    }
                }
                if (dtSchools == null || dtAttributes == null)
                {
                    return;
                }
                int num2 = 0;
                int count = defaultView.Count;
                if (count > 0)
                {
                    Ti.IsEnabled = true;
                }
                else
                {
                    switch (Ti.Name.ToLower())
                    {
                        case "tibluecoat":
                            Ti.Style = (Style)FindResource("BlueCoatDisabledTabItemStyle");
                            break;
                        case "tigreencoat":
                            Ti.Style = (Style)FindResource("ShirtsDisabledTabItemStyle");
                            break;
                        case "tibluetrou":
                            Ti.Style = (Style)FindResource("SkirtsDisabledTabItemStyle");
                            break;
                        case "tigreentrou":
                            Ti.Style = (Style)FindResource("SlacksDisabledTabItemStyle");
                            break;
                        case "ticam":
                            Ti.Style = (Style)FindResource("CamTabDisabledItemStyle");
                            break;
                        case "tiblackskirt":
                            Ti.Style = (Style)FindResource("SkirtsDisabledTabItemStyle");
                            break;
                        case "tigreenskirts":
                            Ti.Style = (Style)FindResource("SlacksDisabledTabItemStyle");
                            break;
                        case "tiblackshirt":
                            Ti.Style = (Style)FindResource("BlueShirtsDisabledTabItemStyle");
                            break;
                        case "timore":
                            Ti.Style = (Style)FindResource("MoreTabItemStyleTick");
                            Ti.IsSelected = false;
                            break;
                    }
                }
                int count2 = grdName.ColumnDefinitions.Count;
                int num3 = 0;
                int result = 0;
                num3 = Math.DivRem(count, count2, out result);
                int num4 = num3;
                if (result > 0)
                {
                    num4 = num3 + 1;
                }
                grdName.Height = num4 * 110 + num4 * 2;
                grdName.VerticalAlignment = VerticalAlignment.Top;
                for (int j = 0; j < num4; j++)
                {
                    string text = "";
                    RowDefinition value = new RowDefinition();
                    grdName.RowDefinitions.Add(value);
                    for (int k = 0; k < grdName.ColumnDefinitions.Count; k++)
                    {
                        if (count == num2)
                        {
                            return;
                        }
                        switch (Dress)
                        {
                            case 3:
                                text = "WC_";
                                break;
                            case 4:
                                text = "CAM_";
                                break;
                            case 6:
                                text = "WS_";
                                break;
                            case 13:
                                text = "WSLB_";
                                break;
                            case 14:
                                text = "WSLG_";
                                break;
                            case 15:
                                text = "WSKB_";
                                break;
                            case 16:
                                text = "WSKG_";
                                break;
                            case 7:
                                text = "WSK_";
                                break;
                            case 8:
                                text = "WSL_";
                                break;
                            case 5:
                                text = "MORE_";
                                break;
                        }
                        string text2 = text + "btn" + defaultView[num2]["Abbrivation"].ToString().Trim().Replace(" ", "");
                        Button button = new Button();
                        button.Name = text2;
                        button.Click += btn_Click;
                        button.Style = (Style)FindResource("ImageButtonStyle_N");
                        button.CommandParameter = ((defaultView[num2]["FirstPressValue"].ToString() != "") ? defaultView[num2]["FirstPressValue"] : ((object)(-1)));
                        if (!maxvalue.Keys.Contains(text2))
                        {
                            maxvalue.Add(text2, (defaultView[num2]["MaxValue"].ToString() != "") ? Util.CInt(defaultView[num2]["MaxValue"]) : (-1));
                        }
                        ImageBrush imageBrush = new ImageBrush();
                        BitmapImage bitmapImage = new BitmapImage();
                        bitmapImage.BeginInit();
                        bitmapImage.UriSource = new Uri(path + "/Images/5Rows_Button_White_" + GetColor(button, "W") + ".png", UriKind.Absolute);
                        bitmapImage.EndInit();
                        imageBrush.ImageSource = bitmapImage;
                        button.Background = imageBrush;
                        Grid grid = new Grid();
                        Label label = null;
                        for (int l = 0; l < 2; l++)
                        {
                            ColumnDefinition columnDefinition = new ColumnDefinition();
                            grid.ColumnDefinitions.Add(columnDefinition);
                            if (l == 0)
                            {
                                columnDefinition.Width = new GridLength(260.0);
                                label = new Label();
                                label.Name = "lbl" + defaultView[num2]["Abbrivation"].ToString().Trim().Replace(" ", "");
                                label.HorizontalAlignment = HorizontalAlignment.Left;
                                label.VerticalAlignment = VerticalAlignment.Center;
                                label.Style = (Style)FindResource("NameLabel");
                                label.Content = defaultView[num2]["Abbrivation"].ToString();
                                Grid.SetColumn(label, 0);
                                grid.Children.Add(label);
                                continue;
                            }
                            DataColumn dataColumn = new DataColumn(text2);
                            Label label2 = new Label();
                            label2.Name = "lbl" + defaultView[num2]["Abbrivation"].ToString().Trim().Replace(" ", "") + "Value";
                            label2.HorizontalAlignment = HorizontalAlignment.Left;
                            label2.Margin = new Thickness(0.0, 0.0, 0.0, 0.0);
                            label2.Style = (Style)FindResource("IncrementLabel_N");
                            Grid.SetColumn(label2, 1);
                            grid.Children.Add(label2);
                            if (recruitID > 0 && dtAttributes.Rows[0]["IsSyncedUp"].ToString() == "False")
                            {
                                txtNotes.Text = dtAttributes.Rows[0]["Note"].ToString();
                                int recruitValue = getRecruitValue(Util.CInt(defaultView[num2]["MeasurementAttributeID"]));
                                label2.Content = ((recruitValue > 0) ? recruitValue.ToString() : "");
                            }
                            if (dtAttributes.Rows[0]["LastModifiedDate"].ToString() == "" && dtAttributes.Rows[0]["IsMeasured"].ToString() == "False")
                            {
                                int num5 = Util.CInt(defaultView[num2]["DefaultValue"]);
                                if (num5 > 0)
                                {
                                    label2.Content = num5.ToString();
                                    if (!dicButtonCount.Keys.Contains(text2))
                                    {
                                        dicButtonCount.Add(text2, num5);
                                    }
                                }
                            }
                            if (Util.CInt(label2.Content) > 0)
                            {
                                label2.Visibility = Visibility.Visible;
                                button.Style = (Style)FindResource("ImageButtonStyle_N");
                                ImageBrush imageBrush2 = new ImageBrush();
                                BitmapImage bitmapImage2 = new BitmapImage();
                                bitmapImage2.BeginInit();
                                bitmapImage2.UriSource = new Uri(path + "/Images/5Rows_Button_Pink_" + GetColor(button, "B") + ".png", UriKind.Absolute);
                                bitmapImage2.EndInit();
                                imageBrush2.ImageSource = bitmapImage2;
                                button.Background = imageBrush2;
                                switch (Ti.Name.ToLower())
                                {
                                    case "tibluecoat":
                                        Ti.Style = (Style)FindResource("BlueCoatTabItemStyleTick");
                                        Ti.IsSelected = false;
                                        break;
                                    case "tigreencoat":
                                        Ti.Style = (Style)FindResource("ShirtsTabItemStyleTick");
                                        Ti.IsSelected = false;
                                        break;
                                    case "tibluetrou":
                                        Ti.Style = (Style)FindResource("BlueSlacksTabItemStyleTick");
                                        Ti.IsSelected = false;
                                        break;
                                    case "tigreentrou":
                                        Ti.Style = (Style)FindResource("SlacksTabItemStyleTick");
                                        Ti.IsSelected = false;
                                        break;
                                    case "tishirts":
                                        Ti.Style = (Style)FindResource("BlueShirtsTabItemStyleTick");
                                        Ti.IsSelected = false;
                                        break;
                                    case "ticam":
                                        Ti.Style = (Style)FindResource("CamTabItemStyleTick");
                                        Ti.IsSelected = false;
                                        break;
                                    case "timore":
                                        Ti.Style = (Style)FindResource("MoreTabItemStyleTick");
                                        Ti.IsSelected = false;
                                        break;
                                    case "tiblackskirt":
                                        Ti.Style = (Style)FindResource("SkirtsTabItemStyleTick");
                                        break;
                                    case "tigreenskirts":
                                        Ti.Style = (Style)FindResource("GreenSkirtsTabItemStyleTick");
                                        break;
                                    case "tiblackshirt":
                                        Ti.Style = (Style)FindResource("BlueShirtsTabItemStyleTick");
                                        break;
                                }
                                if (label != null)
                                {
                                    label.Style = (Style)FindResource("NameLabel_W");
                                }
                            }
                        }
                        button.Content = grid;
                        num2++;
                        Grid.SetRow(button, j);
                        Grid.SetColumn(button, k);
                        grdName.Children.Add(button);
                    }
                }
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
            }
        }

        private void GetDMPFCItems(Dress dress, Grid grdName, TabItem Ti)
        {
            if (dress == Dress.DM)
            {
                if (tiDM.Visibility == Visibility.Hidden)
                {
                    return;
                }
                Ti.IsEnabled = true;
                int num = Util.CInt(grdName.ColumnDefinitions.Count);
                List<string> list = new List<string>();
                List<int> list2 = new List<int>();
                List<int> list3 = new List<int>();
                List<int> list4 = new List<int>();
                List<int> list5 = new List<int>();
                DataTable dMButtonData = SBDataAccess.GetDMButtonData(Login.connectionString, 8);
                if (dMButtonData == null || dMButtonData.Rows.Count == 0)
                {
                    return;
                }
                DMCount = dMButtonData.Rows.Count;
                foreach (DataRow row in dMButtonData.Rows)
                {
                    list.Add(row["DMDress"].ToString());
                    list2.Add(Convert.ToInt32(row["DressID"]));
                    list3.Add(1);
                    list4.Add(Convert.ToInt32(row["DMMaxValue"]));
                    list5.Add(Convert.ToInt32(row["DressMasterID"]));
                }
                int count = list.Count;
                grdName.Height = count * 96;
                for (int i = 0; i < count; i++)
                {
                    RowDefinition rowDefinition = new RowDefinition();
                    rowDefinition.Height = GridLength.Auto;
                    grdName.RowDefinitions.Add(rowDefinition);
                    string text = "DM_";
                    for (int j = 0; j < grdName.ColumnDefinitions.Count; j++)
                    {
                        if (j == 0)
                        {
                            string text2 = list5[i].ToString();
                            if (list[i].ToLower().IndexOf("khaki") >= 0)
                            {
                                text2 = list2[i].ToString();
                            }
                            string text3 = text + "btn" + text2;
                            Button button = new Button();
                            button.Name = text3;
                            button.Click += btn_Click;
                            button.BorderThickness = new Thickness(0.0);
                            button.Style = (Style)FindResource("DMButtonStyle");
                            button.CommandParameter = list3[i];
                            if (!maxvalue.Keys.Contains(text3))
                            {
                                maxvalue.Add(text3, list4[i]);
                            }
                            ImageBrush imageBrush = new ImageBrush();
                            BitmapImage bitmapImage = new BitmapImage();
                            bitmapImage.BeginInit();
                            bitmapImage.UriSource = new Uri(path + "/Images/5Rows_Button_White_" + GetColor(button, "W") + ".png", UriKind.Absolute);
                            bitmapImage.EndInit();
                            imageBrush.ImageSource = bitmapImage;
                            button.Background = imageBrush;
                            Grid grid = new Grid();
                            Label label = null;
                            for (int k = 0; k < 2; k++)
                            {
                                ColumnDefinition columnDefinition = new ColumnDefinition();
                                grid.ColumnDefinitions.Add(columnDefinition);
                                if (k == 0)
                                {
                                    columnDefinition.Width = new GridLength(260.0);
                                    label = new Label();
                                    label.Name = "lbl" + list[i].ToString().Trim().Replace(" ", "");
                                    label.HorizontalAlignment = HorizontalAlignment.Left;
                                    label.VerticalAlignment = VerticalAlignment.Center;
                                    label.Content = list[i];
                                    label.Style = (Style)FindResource("NameLabel");
                                    Grid.SetColumn(label, 0);
                                    grid.Children.Add(label);
                                    continue;
                                }
                                DataColumn dataColumn = new DataColumn(text3);
                                Label label2 = new Label();
                                label2.Name = "lbl" + list[i].Trim().Replace(" ", "") + "Value";
                                label2.Margin = new Thickness(0.0, 0.0, 0.0, 0.0);
                                label2.Style = (Style)FindResource("IncrementLabel_N");
                                Grid.SetColumn(label2, 1);
                                grid.Children.Add(label2);
                                if (recruitID > 0 && dtAttributes.Rows[0]["IsSyncedUp"].ToString() == "False")
                                {
                                    txtNotes.Text = dtAttributes.Rows[0]["Note"].ToString();
                                    int dMRecruitValue = getDMRecruitValue(Util.CInt(list2[i]), "value");
                                    label2.Content = ((dMRecruitValue > 0) ? dMRecruitValue.ToString() : "");
                                    if (!dicButtonCount.Keys.Contains(text3))
                                    {
                                        dicButtonCount.Add(text3, dMRecruitValue);
                                    }
                                }
                                if (Util.CInt(label2.Content) > 0)
                                {
                                    label2.Visibility = Visibility.Visible;
                                    button.Style = (Style)FindResource("DMButtonStyle");
                                    ImageBrush imageBrush2 = new ImageBrush();
                                    BitmapImage bitmapImage2 = new BitmapImage();
                                    bitmapImage2.BeginInit();
                                    bitmapImage2.UriSource = new Uri(path + "/Images/5Rows_Button_Pink_" + GetColor(button, "B") + ".png", UriKind.Absolute);
                                    bitmapImage2.EndInit();
                                    imageBrush2.ImageSource = bitmapImage2;
                                    button.Background = imageBrush2;
                                    Ti.Style = (Style)FindResource("DMTabItemStyleTick");
                                    Ti.IsSelected = false;
                                    if (label != null)
                                    {
                                        label.Style = (Style)FindResource("NameLabel_W");
                                    }
                                }
                            }
                            button.Content = grid;
                            Grid.SetRow(button, i);
                            Grid.SetColumn(button, j);
                            grdName.Children.Add(button);
                            continue;
                        }
                        ComboBox comboBox = new ComboBox();
                        comboBox.SelectedValuePath = "Tag";
                        comboBox.Style = (Style)FindResource("DMComboStyle");
                        ComboBoxItem comboBoxItem = new ComboBoxItem();
                        comboBoxItem.Content = "SELECT SIZE";
                        comboBoxItem.Tag = "0";
                        if (j == 2)
                        {
                            comboBoxItem.Content = "SELECT LENGTH";
                        }
                        comboBox.Items.Add(comboBoxItem);
                        DataTable dataTable = null;
                        if (j == 1)
                        {
                            comboBox.Name = "DM_COM_SIZE_" + list2[i];
                            dataTable = SBDataAccess.GetSizeList(Login.connectionString, list2[i], 8);
                        }
                        else
                        {
                            comboBox.Name = "DM_COM_LENGTH_" + list2[i];
                            dataTable = SBDataAccess.GetLengthList(Login.connectionString, list2[i], 8);
                        }
                        if (dataTable != null)
                        {
                            foreach (DataRow row2 in dataTable.Rows)
                            {
                                ComboBoxItem comboBoxItem2 = new ComboBoxItem();
                                if (j == 1)
                                {
                                    comboBoxItem2.Content = row2["Size"];
                                    comboBoxItem2.Tag = row2["SizeID"];
                                }
                                else
                                {
                                    comboBoxItem2.Content = row2["LengthSize"];
                                    comboBoxItem2.Tag = row2["LengthID"];
                                }
                                comboBox.Items.Add(comboBoxItem2);
                            }
                        }
                        comboBox.Margin = new Thickness(0.0, 20.0, 0.0, 20.0);
                        if (j == 1)
                        {
                            int dMRecruitValue2 = getDMRecruitValue(Util.CInt(list2[i]), "size");
                            if (dMRecruitValue2 > 0)
                            {
                                comboBox.SelectedValue = dMRecruitValue2;
                            }
                            else
                            {
                                comboBox.SelectedIndex = 0;
                            }
                        }
                        else
                        {
                            int dMRecruitValue3 = getDMRecruitValue(Util.CInt(list2[i]), "length");
                            if (dMRecruitValue3 > 0)
                            {
                                comboBox.SelectedValue = dMRecruitValue3;
                            }
                            else
                            {
                                comboBox.SelectedIndex = 0;
                            }
                        }
                        Grid.SetRow(comboBox, i);
                        Grid.SetColumn(comboBox, j);
                        grdName.Children.Add(comboBox);
                    }
                }
                return;
            }
            int num2 = 0;
            Ti.IsEnabled = true;
            DataTable chevlonData = SBDataAccess.GetChevlonData(Login.connectionString, 8);
            if (chevlonData == null || chevlonData.Rows.Count <= 0)
            {
                return;
            }
            int num3 = Util.CInt(grdName.ColumnDefinitions.Count);
            int num4 = Util.CInt(Math.Ceiling((decimal)chevlonData.Rows.Count / (decimal)num3));
            grdName.Height = num4 * 110 + num4 * 2;
            List<string> list6 = new List<string>();
            List<int> list7 = new List<int>();
            List<int> list8 = new List<int>();
            List<int> list9 = new List<int>();
            foreach (DataRow row3 in chevlonData.Rows)
            {
                list6.Add(row3["ButtonName"].ToString());
                list7.Add(Convert.ToInt32(row3["DressID"]));
                list8.Add(Convert.ToInt32(row3["ChevronValue"]));
                list9.Add(Convert.ToInt32(row3["ChevronValue"]));
            }
            for (int l = 0; l < num4; l++)
            {
                RowDefinition value = new RowDefinition();
                grdName.RowDefinitions.Add(value);
                string text4 = "";
                for (int m = 0; m < grdName.ColumnDefinitions.Count; m++)
                {
                    if (chevlonData.Rows.Count == num2)
                    {
                        return;
                    }
                    text4 = "PFC_";
                    string text5 = text4 + "btn" + list6[num2].ToString().Trim().Replace(" ", "");
                    Button button2 = new Button();
                    button2.Name = text5;
                    button2.Click += btn_Click;
                    button2.BorderThickness = new Thickness(0.0);
                    button2.Style = (Style)FindResource("ImageButtonStyle_N");
                    button2.CommandParameter = ((list8[num2].ToString() != "") ? list8[num2] : (-1));
                    if (!maxvalue.Keys.Contains(text5))
                    {
                        maxvalue.Add(text5, (list9[num2].ToString() != "") ? Util.CInt(list9[num2]) : (-1));
                    }
                    ImageBrush imageBrush3 = new ImageBrush();
                    BitmapImage bitmapImage3 = new BitmapImage();
                    bitmapImage3.BeginInit();
                    bitmapImage3.UriSource = new Uri(path + "/Images/5Rows_Button_White_" + GetColor(button2, "W") + ".png", UriKind.Absolute);
                    bitmapImage3.EndInit();
                    imageBrush3.ImageSource = bitmapImage3;
                    button2.Background = imageBrush3;
                    Grid grid2 = new Grid();
                    imgPFCPFC.Visibility = Visibility.Hidden;
                    Label label3 = null;
                    for (int n = 0; n < 2; n++)
                    {
                        ColumnDefinition columnDefinition2 = new ColumnDefinition();
                        grid2.ColumnDefinitions.Add(columnDefinition2);
                        if (n == 0)
                        {
                            columnDefinition2.Width = new GridLength(260.0);
                            label3 = new Label();
                            label3.Name = "lbl" + list6[num2].ToString().Trim().Replace(" ", "");
                            label3.HorizontalAlignment = HorizontalAlignment.Left;
                            label3.VerticalAlignment = VerticalAlignment.Center;
                            label3.Content = list6[num2].ToString();
                            label3.Style = (Style)FindResource("NameLabel");
                            Grid.SetColumn(label3, 0);
                            grid2.Children.Add(label3);
                            continue;
                        }
                        DataColumn dataColumn2 = new DataColumn(text5);
                        Label label4 = new Label();
                        label4.Name = "lbl" + list6[num2].ToString().Trim().Replace(" ", "") + "Value";
                        label4.Margin = new Thickness(0.0, 0.0, 0.0, 0.0);
                        label4.Style = (Style)FindResource("IncrementLabel_N");
                        Grid.SetColumn(label4, 1);
                        grid2.Children.Add(label4);
                        if (recruitID > 0 && dtAttributes.Rows[0]["IsSyncedUp"].ToString() == "False")
                        {
                            txtNotes.Text = dtAttributes.Rows[0]["Note"].ToString();
                            int pFCRecruitValue = getPFCRecruitValue(list7[num2]);
                            label4.Content = ((pFCRecruitValue > 0) ? pFCRecruitValue.ToString() : "");
                            if (!dicButtonCount.Keys.Contains(text5))
                            {
                                dicButtonCount.Add(text5, pFCRecruitValue);
                            }
                        }
                        try
                        {
                            if (dtAttributes.Rows[0]["LastModifiedDate"].ToString() == "" && dtAttributes.Rows[0]["IsMeasured"].ToString() == "False" && Util.CInt(label4.Content) <= 0)
                            {
                                label4.Content = ((list8[num2] > 0) ? list8[num2].ToString() : "");
                                if (Util.CInt(label4.Content) > 0)
                                {
                                    if (!dicButtonCount.Keys.Contains(text5))
                                    {
                                        dicButtonCount.Add(text5, list8[num2]);
                                    }
                                    else
                                    {
                                        dicButtonCount[text5] = list8[num2];
                                    }
                                }
                            }
                        }
                        catch
                        {
                        }
                        if (Util.CInt(label4.Content) > 0)
                        {
                            label4.Visibility = Visibility.Visible;
                            button2.Style = (Style)FindResource("ImageButtonStyle_N");
                            ImageBrush imageBrush4 = new ImageBrush();
                            BitmapImage bitmapImage4 = new BitmapImage();
                            bitmapImage4.BeginInit();
                            bitmapImage4.UriSource = new Uri(path + "/Images/5Rows_Button_Pink_" + GetColor(button2, "B") + ".png", UriKind.Absolute);
                            bitmapImage4.EndInit();
                            imageBrush4.ImageSource = bitmapImage4;
                            button2.Background = imageBrush4;
                            Ti.Style = (Style)FindResource("PFCTabItemStyleTick");
                            Ti.IsSelected = false;
                        }
                    }
                    button2.Content = grid2;
                    num2++;
                    Grid.SetRow(button2, l);
                    Grid.SetColumn(button2, m);
                    grdName.Children.Add(button2);
                }
            }
        }

        private void GetMeasurementDetails()
        {
            try
            {
                Dictionary<string, int> dictionary = new Dictionary<string, int>();
                DataTable abbrivations = SBDataAccess.GetAbbrivations(Login.connectionString, 8);
                DataView defaultView = abbrivations.DefaultView;
                DataTable dataTable = abbrivations.DefaultView.ToTable(true, "DressID");
                DataTable dataTable2 = new DataTable();
                Grid grid = new Grid();
                Button button = new Button();
                if (!ValidateMeasurement())
                {
                    return;
                }
                DataTable recruitByID = SBDataAccess.GetRecruitByID(Login.connectionString, recruitID);
                foreach (DataRow row in dataTable.Rows)
                {
                    abbrivations.DefaultView.RowFilter = string.Concat("DressID =", row["DressID"], "AND SchoolID =8");
                    defaultView = abbrivations.DefaultView;
                    if (row["DressID"].ToString() == 5.ToString())
                    {
                        defaultView.Delete(8);
                    }
                    grid = null;
                    switch (row["DressID"].ToString())
                    {
                        case "6":
                            grid = grdshirtsMeasurementItems;
                            break;
                        case "4":
                            grid = grdCamMeasurementItems;
                            break;
                        case "5":
                            grid = grdMoreMeasurementItems;
                            break;
                        case "13":
                            grid = grdBTMeasurementItems;
                            break;
                        case "14":
                            grid = grdGTMeasurementItems;
                            break;
                    }
                    if (grid == null)
                    {
                        continue;
                    }
                    for (int i = 0; i < defaultView.Count; i++)
                    {
                        button = (Button)grid.Children[i];
                        Grid grid2 = (Grid)button.Content;
                        Label label = (Label)grid2.Children[1];
                        if (label.Content == null)
                        {
                            label.Content = 0;
                        }
                        string name = button.Name;
                        int num = Util.CInt(label.Content);
                        if (num >= 0 && !dictionary.Keys.Contains(name))
                        {
                            dictionary.Add(name, num);
                        }
                    }
                }
                Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
                Dictionary<string, string> dictionary3 = new Dictionary<string, string>();
                grid = grdDMMeasurementItems;
                List<string> list = new List<string>();
                List<int> list2 = new List<int>();
                DataTable dMButtonData = SBDataAccess.GetDMButtonData(Login.connectionString, 8);
                if (dMButtonData != null && dMButtonData.Rows.Count > 0)
                {
                    foreach (DataRow row2 in dMButtonData.Rows)
                    {
                        list.Add(row2["DMDress"].ToString());
                        list2.Add(Convert.ToInt32(row2["DressID"]));
                    }
                }
                for (int j = 0; j < list.Count; j++)
                {
                    int num2 = j * 3;
                    button = (Button)grid.Children[num2];
                    Grid grid3 = (Grid)button.Content;
                    Label label2 = (Label)grid3.Children[1];
                    string name2 = button.Name;
                    if (label2.Content == null)
                    {
                        label2.Content = 0;
                    }
                    int num3 = Util.CInt(label2.Content);
                    if (num3 >= 0 && !dictionary2.Keys.Contains(name2))
                    {
                        int num4 = 0;
                        int num5 = 0;
                        ComboBox comboBox = (ComboBox)grid.Children[num2 + 1];
                        if (comboBox.Visibility != Visibility.Hidden)
                        {
                            num4 = Util.CInt(comboBox.SelectedValue);
                        }
                        ComboBox comboBox2 = (ComboBox)grid.Children[num2 + 2];
                        if (comboBox2.Visibility != Visibility.Hidden)
                        {
                            num5 = Util.CInt(comboBox2.SelectedValue);
                        }
                        dictionary2.Add(name2, num3.ToString() + "," + list2[j] + "," + num4 + "," + num5);
                    }
                }
                grid = grdPFCMeasurementItems;
                List<string> list3 = new List<string>();
                List<int> list4 = new List<int>();
                DataTable chevlonData = SBDataAccess.GetChevlonData(Login.connectionString, 8);
                if (chevlonData != null && chevlonData.Rows.Count > 0)
                {
                    foreach (DataRow row3 in chevlonData.Rows)
                    {
                        list3.Add(row3["ButtonName"].ToString());
                        list4.Add(Convert.ToInt32(row3["DressID"]));
                    }
                }
                for (int k = 0; k < list3.Count; k++)
                {
                    button = (Button)grid.Children[k];
                    Grid grid4 = (Grid)button.Content;
                    Label label3 = (Label)grid4.Children[1];
                    string name3 = button.Name;
                    if (label3.Content == null)
                    {
                        label3.Content = 0;
                    }
                    int num6 = Util.CInt(label3.Content);
                    if (num6 >= 0 && !dictionary3.Keys.Contains(name3))
                    {
                        dictionary3.Add(name3, num6.ToString() + "," + list4[k]);
                    }
                }
                int num7 = 0;
                if (!dictionary.Keys.Contains("MORE_btnAcceleratedDlvry"))
                {
                    dictionary.Add("MORE_btnAcceleratedDlvry", 0);
                }
                int num8 = dictionary.Sum((KeyValuePair<string, int> v) => v.Value);
                try
                {
                    num8 += dicButtonCount.Sum((KeyValuePair<string, int> v) => v.Value);
                }
                catch
                {
                }
                if (num8 <= 0)
                {
                    MessageBox.Show("You have not recorded any measurements. Submit will not save any information.");
                    return;
                }
                if (dictionary.Count > 0)
                {
                    num7 = SBDataAccess.InsertMeasurements(Login.connectionString, dictionary, recruitID, txtNotes.Text.Replace("'", "''"), Login.tailorID, 8, Login.UserID);
                    int num9 = SBDataAccess.InsertMeasurementsDM(Login.connectionString, dictionary2, recruitID, txtNotes.Text.Replace("'", "''"), Login.tailorID, 8, Login.UserID);
                    int num10 = SBDataAccess.InsertMeasurementsPFC(Login.connectionString, dictionary3, recruitID, txtNotes.Text.Replace("'", "''"), Login.tailorID, 8, Login.UserID);
                    int fileIDByRecruit = SBDataAccess.GetFileIDByRecruit(Login.connectionString, recruitID);
                    Measurements.SessionID = fileIDByRecruit;
                }
                if (num7 > 0)
                {
                    int num11 = SBDataAccess.UpdateRecruitMeasured(Login.connectionString, 1, recruitID);
                    Loading.Visibility = Visibility.Hidden;
                    AlterationDetails alterationDetails = new AlterationDetails();
                    alterationDetails.Show();
                    base.Closing -= Window_Closing;
                    Close();
                }
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
                Loading.Visibility = Visibility.Hidden;
            }
        }

        private int getRecruitValue(int measurementID)
        {
            if (dicRecruitValues.ContainsKey(measurementID))
            {
                return dicRecruitValues[measurementID];
            }
            return 0;
        }

        private int getDMRecruitValue(int dressId, string type)
        {
            try
            {
                if (dicDMMeasurements.ContainsKey(dressId))
                {
                    string[] array = dicDMMeasurements[dressId].Split(',');
                    if (type == "size")
                    {
                        return Util.CInt(array[0]);
                    }
                    if (type == "length")
                    {
                        return Util.CInt(array[1]);
                    }
                    return Util.CInt(array[2]);
                }
            }
            catch
            {
            }
            return 0;
        }

        private int getPFCRecruitValue(int dressId)
        {
            try
            {
                if (dicPFCMeasurements.ContainsKey(dressId))
                {
                    return Util.CInt(dicPFCMeasurements[dressId]);
                }
            }
            catch
            {
            }
            return 0;
        }

        private void BindRecruitDetails()
        {
            try
            {
                if (recruitID <= 0)
                {
                    return;
                }
                string text = "";
                DataTable recruitByID = SBDataAccess.GetRecruitByID(Login.connectionString, recruitID);
                text = recruitByID.Rows[0]["PlatoonNumber"].ToString();
                Label label = lblName;
                Label label2 = lblCamName;
                Label label3 = lblshirtsName;
                Label label4 = lblGCoatName;
                Label label5 = lblBTName;
                Label label6 = lblGTName;
                Label label7 = lblMName;
                Label label8 = lblPFCName;
                object obj2 = (lblDName.Content = recruitByID.Rows[0]["RecruitName"]);
                object obj4 = (label8.Content = obj2);
                object obj6 = (label7.Content = obj4);
                object obj8 = (label6.Content = obj6);
                object obj10 = (label5.Content = obj8);
                object obj12 = (label4.Content = obj10);
                object obj14 = (label3.Content = obj12);
                object content = (label2.Content = obj14);
                label.Content = content;
                Label label9 = lblID;
                Label label10 = lblCamID;
                Label label11 = lblshirtsID;
                Label label12 = lblGCoatID;
                Label label13 = lblBTID;
                Label label14 = lblGTID;
                Label label15 = lblMID;
                Label label16 = lblPFCID;
                obj2 = (lblDID.Content = recruitByID.Rows[0]["SSN"].ToString().Substring(recruitByID.Rows[0]["SSN"].ToString().Trim().Length - 4, 4));
                obj4 = (label16.Content = obj2);
                obj6 = (label15.Content = obj4);
                obj8 = (label14.Content = obj6);
                obj10 = (label13.Content = obj8);
                obj12 = (label12.Content = obj10);
                obj14 = (label11.Content = obj12);
                content = (label10.Content = obj14);
                label9.Content = content;
                Label label17 = lblNum;
                Label label18 = lblCamNum;
                Label label19 = lblshirtsNum;
                Label label20 = lblGCoatNum;
                Label label21 = lblBTNum;
                Label label22 = lblGTNum;
                Label label23 = lblMNum;
                Label label24 = lblPFCNum;
                obj2 = (lblDNum.Content = "PLT " + text);
                obj4 = (label24.Content = obj2);
                obj6 = (label23.Content = obj4);
                obj8 = (label22.Content = obj6);
                obj10 = (label21.Content = obj8);
                obj12 = (label20.Content = obj10);
                obj14 = (label19.Content = obj12);
                content = (label18.Content = obj14);
                label17.Content = content;
                Label label25 = lblDate;
                Label label26 = lblCamDate;
                Label label27 = lblshirtsDate;
                Label label28 = lblGCDate;
                Label label29 = lblBTDate;
                Label label30 = lblGTDate;
                Label label31 = lblMDate;
                Label label32 = lblPFCDate;
                Visibility visibility2 = (lblDDate.Visibility = Visibility.Hidden);
                Visibility visibility4 = (label32.Visibility = visibility2);
                Visibility visibility6 = (label31.Visibility = visibility4);
                Visibility visibility8 = (label30.Visibility = visibility6);
                Visibility visibility10 = (label29.Visibility = visibility8);
                Visibility visibility12 = (label28.Visibility = visibility10);
                Visibility visibility14 = (label27.Visibility = visibility12);
                Visibility visibility16 = (label26.Visibility = visibility14);
                label25.Visibility = visibility16;
                Label label33 = lblSe;
                Label label34 = lblCamSe;
                Label label35 = lblshirtsSe;
                Label label36 = lblGCSe;
                Label label37 = lblBTSe;
                Label label38 = lblGTSe;
                Label label39 = lblMSe;
                Label label40 = lblPFCSe;
                visibility2 = (lblDSe.Visibility = Visibility.Hidden);
                visibility4 = (label40.Visibility = visibility2);
                visibility6 = (label39.Visibility = visibility4);
                visibility8 = (label38.Visibility = visibility6);
                visibility10 = (label37.Visibility = visibility8);
                visibility12 = (label36.Visibility = visibility10);
                visibility14 = (label35.Visibility = visibility12);
                visibility16 = (label34.Visibility = visibility14);
                label33.Visibility = visibility16;
                if (recruitByID.Rows[0]["LastModifiedDate"].ToString() == "" || recruitByID.Rows[0]["LastModifiedDate"] == null)
                {
                    Label label41 = lblDate;
                    Label label42 = lblCamDate;
                    Label label43 = lblshirtsDate;
                    Label label44 = lblGCDate;
                    Label label45 = lblBTDate;
                    Label label46 = lblGTDate;
                    Label label47 = lblMDate;
                    Label label48 = lblPFCDate;
                    visibility2 = (lblDDate.Visibility = Visibility.Hidden);
                    visibility4 = (label48.Visibility = visibility2);
                    visibility6 = (label47.Visibility = visibility4);
                    visibility8 = (label46.Visibility = visibility6);
                    visibility10 = (label45.Visibility = visibility8);
                    visibility12 = (label44.Visibility = visibility10);
                    visibility14 = (label43.Visibility = visibility12);
                    visibility16 = (label42.Visibility = visibility14);
                    label41.Visibility = visibility16;
                    Label label49 = lblSe;
                    Label label50 = lblCamSe;
                    Label label51 = lblshirtsSe;
                    Label label52 = lblGCSe;
                    Label label53 = lblBTSe;
                    Label label54 = lblGTSe;
                    Label label55 = lblMSe;
                    Label label56 = lblPFCSe;
                    visibility2 = (lblDSe.Visibility = Visibility.Hidden);
                    visibility4 = (label56.Visibility = visibility2);
                    visibility6 = (label55.Visibility = visibility4);
                    visibility8 = (label54.Visibility = visibility6);
                    visibility10 = (label53.Visibility = visibility8);
                    visibility12 = (label52.Visibility = visibility10);
                    visibility14 = (label51.Visibility = visibility12);
                    visibility16 = (label50.Visibility = visibility14);
                    label49.Visibility = visibility16;
                }
                else if (recruitByID.Rows[0]["IsSyncedUp"].ToString() == "True")
                {
                    string[] array = recruitByID.Rows[0]["LastModifiedDate"].ToString().Split(' ');
                    Label label57 = lblDate;
                    Label label58 = lblCamDate;
                    Label label59 = lblshirtsDate;
                    Label label60 = lblGCDate;
                    Label label61 = lblBTDate;
                    Label label62 = lblGTDate;
                    Label label63 = lblMDate;
                    Label label64 = lblPFCDate;
                    visibility2 = (lblDDate.Visibility = Visibility.Visible);
                    visibility4 = (label64.Visibility = visibility2);
                    visibility6 = (label63.Visibility = visibility4);
                    visibility8 = (label62.Visibility = visibility6);
                    visibility10 = (label61.Visibility = visibility8);
                    visibility12 = (label60.Visibility = visibility10);
                    visibility14 = (label59.Visibility = visibility12);
                    visibility16 = (label58.Visibility = visibility14);
                    label57.Visibility = visibility16;
                    Label label65 = lblSe;
                    Label label66 = lblCamSe;
                    Label label67 = lblshirtsSe;
                    Label label68 = lblGCSe;
                    Label label69 = lblBTSe;
                    Label label70 = lblGTSe;
                    Label label71 = lblMSe;
                    Label label72 = lblPFCSe;
                    visibility2 = (lblDSe.Visibility = Visibility.Visible);
                    visibility4 = (label72.Visibility = visibility2);
                    visibility6 = (label71.Visibility = visibility4);
                    visibility8 = (label70.Visibility = visibility6);
                    visibility10 = (label69.Visibility = visibility8);
                    visibility12 = (label68.Visibility = visibility10);
                    visibility14 = (label67.Visibility = visibility12);
                    visibility16 = (label66.Visibility = visibility14);
                    label65.Visibility = visibility16;
                    Label label73 = lblCamDate;
                    Label label74 = lblshirtsDate;
                    Label label75 = lblBSDate;
                    Label label76 = lblGSDate;
                    Label label77 = lblBSlDate;
                    Label label78 = lblGCDate;
                    Label label79 = lblMDate;
                    Label label80 = lblGTDate;
                    Label label81 = lblBTDate;
                    Label label82 = lblGCDate;
                    Label label83 = lblDate;
                    Label label84 = lblBTDate;
                    Label label85 = lblGTDate;
                    Label label86 = lblMDate;
                    Label label87 = lblPFCDate;
                    object obj30 = (lblDDate.Content = array[0].Replace("/", "-"));
                    object obj32 = (label87.Content = obj30);
                    object obj34 = (label86.Content = obj32);
                    object obj36 = (label85.Content = obj34);
                    object obj38 = (label84.Content = obj36);
                    object obj40 = (label83.Content = obj38);
                    object obj42 = (label82.Content = obj40);
                    obj2 = (label81.Content = obj42);
                    obj4 = (label80.Content = obj2);
                    obj6 = (label79.Content = obj4);
                    obj8 = (label78.Content = obj6);
                    obj10 = (label77.Content = obj8);
                    obj12 = (label76.Content = obj10);
                    obj14 = (label75.Content = obj12);
                    content = (label74.Content = obj14);
                    label73.Content = content;
                }
                else
                {
                    string[] array2 = recruitByID.Rows[0]["LastModifiedDate"].ToString().Split(' ');
                    Label label88 = lblDate;
                    Label label89 = lblCamDate;
                    Label label90 = lblshirtsDate;
                    Label label91 = lblGCDate;
                    Label label92 = lblBTDate;
                    Label label93 = lblGTDate;
                    visibility6 = (lblMDate.Visibility = Visibility.Visible);
                    visibility8 = (label93.Visibility = visibility6);
                    visibility10 = (label92.Visibility = visibility8);
                    visibility12 = (label91.Visibility = visibility10);
                    visibility14 = (label90.Visibility = visibility12);
                    visibility16 = (label89.Visibility = visibility14);
                    label88.Visibility = visibility16;
                    Label label94 = lblSe;
                    Label label95 = lblCamSe;
                    Label label96 = lblshirtsSe;
                    Label label97 = lblGCSe;
                    Label label98 = lblBTSe;
                    Label label99 = lblGTSe;
                    visibility6 = (lblMSe.Visibility = Visibility.Visible);
                    visibility8 = (label99.Visibility = visibility6);
                    visibility10 = (label98.Visibility = visibility8);
                    visibility12 = (label97.Visibility = visibility10);
                    visibility14 = (label96.Visibility = visibility12);
                    visibility16 = (label95.Visibility = visibility14);
                    label94.Visibility = visibility16;
                    Label label100 = lblCamDate;
                    Label label101 = lblshirtsDate;
                    Label label102 = lblBSDate;
                    Label label103 = lblGSDate;
                    Label label104 = lblBSlDate;
                    Label label105 = lblGCDate;
                    Label label106 = lblMDate;
                    Label label107 = lblGTDate;
                    Label label108 = lblBTDate;
                    Label label109 = lblGCDate;
                    Label label110 = lblDate;
                    Label label111 = lblGCDate;
                    Label label112 = lblBTDate;
                    Label label113 = lblGTDate;
                    Label label114 = lblMDate;
                    Label label115 = lblPFCDate;
                    object obj51 = (lblDDate.Content = array2[0].Replace("/", "-"));
                    object obj30 = (label115.Content = obj51);
                    object obj32 = (label114.Content = obj30);
                    object obj34 = (label113.Content = obj32);
                    object obj36 = (label112.Content = obj34);
                    object obj38 = (label111.Content = obj36);
                    object obj40 = (label110.Content = obj38);
                    object obj42 = (label109.Content = obj40);
                    obj2 = (label108.Content = obj42);
                    obj4 = (label107.Content = obj2);
                    obj6 = (label106.Content = obj4);
                    obj8 = (label105.Content = obj6);
                    obj10 = (label104.Content = obj8);
                    obj12 = (label103.Content = obj10);
                    obj14 = (label102.Content = obj12);
                    content = (label101.Content = obj14);
                    label100.Content = content;
                }
                string[] array3 = recruitByID.Rows[0]["LastModifiedDate"].ToString().Split(' ');
                if (recruitByID.Rows[0]["IsFirstFit"] != null && Convert.ToBoolean(recruitByID.Rows[0]["IsFirstFit"]) && Convert.ToBoolean(recruitByID.Rows[0]["IsSyncedUp"]))
                {
                    if (Convert.ToBoolean(recruitByID.Rows[0]["IsSyncedUp"]))
                    {
                        Label label116 = lblCamDate;
                        Label label117 = lblshirtsDate;
                        Label label118 = lblBSDate;
                        Label label119 = lblGSDate;
                        Label label120 = lblBSlDate;
                        Label label121 = lblGCDate;
                        Label label122 = lblMDate;
                        Label label123 = lblGTDate;
                        Label label124 = lblBTDate;
                        Label label125 = lblGCDate;
                        Brush brush = (lblDate.Background = Brushes.Yellow);
                        Brush brush3 = (label125.Background = brush);
                        Brush brush5 = (label124.Background = brush3);
                        Brush brush7 = (label123.Background = brush5);
                        Brush brush9 = (label122.Background = brush7);
                        Brush brush11 = (label121.Background = brush9);
                        Brush brush13 = (label120.Background = brush11);
                        Brush brush15 = (label119.Background = brush13);
                        Brush brush17 = (label118.Background = brush15);
                        Brush background = (label117.Background = brush17);
                        label116.Background = background;
                        Label label126 = lblCamDate;
                        Label label127 = lblshirtsDate;
                        Label label128 = lblBSDate;
                        Label label129 = lblGSDate;
                        Label label130 = lblBSlDate;
                        Label label131 = lblGCDate;
                        Label label132 = lblMDate;
                        Label label133 = lblGTDate;
                        Label label134 = lblBTDate;
                        Label label135 = lblGCDate;
                        Label label136 = lblCamDate;
                        Label label137 = lblBSDate;
                        Label label138 = lblGSDate;
                        Label label139 = lblBSlDate;
                        Label label140 = lblGCDate;
                        Label label141 = lblMDate;
                        Label label142 = lblGTDate;
                        Label label143 = lblBTDate;
                        Label label144 = lblGCDate;
                        Label label145 = lblDate;
                        Label label146 = lblPFCDate;
                        object obj67 = (lblDDate.Content = array3[0].Replace("/", "-"));
                        object obj69 = (label146.Content = obj67);
                        object obj71 = (label145.Content = obj69);
                        object obj73 = (label144.Content = obj71);
                        object obj75 = (label143.Content = obj73);
                        object obj51 = (label142.Content = obj75);
                        object obj30 = (label141.Content = obj51);
                        object obj32 = (label140.Content = obj30);
                        object obj34 = (label139.Content = obj32);
                        object obj36 = (label138.Content = obj34);
                        object obj38 = (label137.Content = obj36);
                        object obj40 = (label136.Content = obj38);
                        object obj42 = (label135.Content = obj40);
                        obj2 = (label134.Content = obj42);
                        obj4 = (label133.Content = obj2);
                        obj6 = (label132.Content = obj4);
                        obj8 = (label131.Content = obj6);
                        obj10 = (label130.Content = obj8);
                        obj12 = (label129.Content = obj10);
                        obj14 = (label128.Content = obj12);
                        content = (label127.Content = obj14);
                        label126.Content = content;
                    }
                }
                else if (recruitByID.Rows[0]["IsSecondFit"] != null && Convert.ToBoolean(recruitByID.Rows[0]["IsSecondFit"]))
                {
                    if (Convert.ToBoolean(recruitByID.Rows[0]["IsSyncedUp"]))
                    {
                        Label label147 = lblCamDate;
                        Label label148 = lblshirtsDate;
                        Label label149 = lblBSDate;
                        Label label150 = lblGSDate;
                        Label label151 = lblBSlDate;
                        Label label152 = lblGCDate;
                        Label label153 = lblMDate;
                        Label label154 = lblGTDate;
                        Label label155 = lblBTDate;
                        Label label156 = lblGCDate;
                        Brush brush = (lblDate.Background = Brushes.DeepSkyBlue);
                        Brush brush3 = (label156.Background = brush);
                        Brush brush5 = (label155.Background = brush3);
                        Brush brush7 = (label154.Background = brush5);
                        Brush brush9 = (label153.Background = brush7);
                        Brush brush11 = (label152.Background = brush9);
                        Brush brush13 = (label151.Background = brush11);
                        Brush brush15 = (label150.Background = brush13);
                        Brush brush17 = (label149.Background = brush15);
                        Brush background = (label148.Background = brush17);
                        label147.Background = background;
                        Label label157 = lblCamDate;
                        Label label158 = lblshirtsDate;
                        Label label159 = lblBSDate;
                        Label label160 = lblGSDate;
                        Label label161 = lblBSlDate;
                        Label label162 = lblGCDate;
                        Label label163 = lblMDate;
                        Label label164 = lblGTDate;
                        Label label165 = lblBTDate;
                        Label label166 = lblGCDate;
                        Label label167 = lblDate;
                        object obj38 = (lblDate.Content = array3[0].Replace("/", "-"));
                        object obj40 = (label167.Content = obj38);
                        object obj42 = (label166.Content = obj40);
                        obj2 = (label165.Content = obj42);
                        obj4 = (label164.Content = obj2);
                        obj6 = (label163.Content = obj4);
                        obj8 = (label162.Content = obj6);
                        obj10 = (label161.Content = obj8);
                        obj12 = (label160.Content = obj10);
                        obj14 = (label159.Content = obj12);
                        content = (label158.Content = obj14);
                        label157.Content = content;
                    }
                    else
                    {
                        Label label168 = lblCamDate;
                        Label label169 = lblshirtsDate;
                        Label label170 = lblBSDate;
                        Label label171 = lblGSDate;
                        Label label172 = lblBSlDate;
                        Label label173 = lblGCDate;
                        Label label174 = lblMDate;
                        Label label175 = lblGTDate;
                        Label label176 = lblBTDate;
                        Label label177 = lblGCDate;
                        Brush brush = (lblDate.Background = Brushes.Yellow);
                        Brush brush3 = (label177.Background = brush);
                        Brush brush5 = (label176.Background = brush3);
                        Brush brush7 = (label175.Background = brush5);
                        Brush brush9 = (label174.Background = brush7);
                        Brush brush11 = (label173.Background = brush9);
                        Brush brush13 = (label172.Background = brush11);
                        Brush brush15 = (label171.Background = brush13);
                        Brush brush17 = (label170.Background = brush15);
                        Brush background = (label169.Background = brush17);
                        label168.Background = background;
                        Label label178 = lblCamDate;
                        Label label179 = lblshirtsDate;
                        Label label180 = lblBSDate;
                        Label label181 = lblGSDate;
                        Label label182 = lblBSlDate;
                        Label label183 = lblGCDate;
                        Label label184 = lblMDate;
                        Label label185 = lblGTDate;
                        Label label186 = lblBTDate;
                        Label label187 = lblGCDate;
                        Label label188 = lblDate;
                        Label label189 = lblDate;
                        Label label190 = lblCamDate;
                        Label label191 = lblBSDate;
                        Label label192 = lblGSDate;
                        Label label193 = lblBSlDate;
                        Label label194 = lblGCDate;
                        Label label195 = lblMDate;
                        Label label196 = lblGTDate;
                        Label label197 = lblBTDate;
                        Label label198 = lblGCDate;
                        Label label199 = lblDate;
                        Label label200 = lblPFCDate;
                        object obj102 = (lblDDate.Content = array3[0].Replace("/", "-"));
                        object obj104 = (label200.Content = obj102);
                        object obj67 = (label199.Content = obj104);
                        object obj69 = (label198.Content = obj67);
                        object obj71 = (label197.Content = obj69);
                        object obj73 = (label196.Content = obj71);
                        object obj75 = (label195.Content = obj73);
                        object obj51 = (label194.Content = obj75);
                        object obj30 = (label193.Content = obj51);
                        object obj32 = (label192.Content = obj30);
                        object obj34 = (label191.Content = obj32);
                        object obj36 = (label190.Content = obj34);
                        object obj38 = (label189.Content = obj36);
                        object obj40 = (label188.Content = obj38);
                        object obj42 = (label187.Content = obj40);
                        obj2 = (label186.Content = obj42);
                        obj4 = (label185.Content = obj2);
                        obj6 = (label184.Content = obj4);
                        obj8 = (label183.Content = obj6);
                        obj10 = (label182.Content = obj8);
                        obj12 = (label181.Content = obj10);
                        obj14 = (label180.Content = obj12);
                        content = (label179.Content = obj14);
                        label178.Content = content;
                    }
                }
                else if (recruitByID.Rows[0]["IsThirdFit"] != null && Convert.ToBoolean(recruitByID.Rows[0]["IsThirdFit"]))
                {
                    if (Convert.ToBoolean(recruitByID.Rows[0]["IsSyncedUp"]))
                    {
                        Label label201 = lblCamDate;
                        Label label202 = lblshirtsDate;
                        Label label203 = lblBSDate;
                        Label label204 = lblGSDate;
                        Label label205 = lblBSlDate;
                        Label label206 = lblGCDate;
                        Label label207 = lblMDate;
                        Label label208 = lblGTDate;
                        Label label209 = lblBTDate;
                        Label label210 = lblGCDate;
                        Label label211 = lblDate;
                        Label label212 = lblPFCDate;
                        Brush brush37 = (lblDDate.Background = Brushes.Red);
                        Brush brush39 = (label212.Background = brush37);
                        Brush brush = (label211.Background = brush39);
                        Brush brush3 = (label210.Background = brush);
                        Brush brush5 = (label209.Background = brush3);
                        Brush brush7 = (label208.Background = brush5);
                        Brush brush9 = (label207.Background = brush7);
                        Brush brush11 = (label206.Background = brush9);
                        Brush brush13 = (label205.Background = brush11);
                        Brush brush15 = (label204.Background = brush13);
                        Brush brush17 = (label203.Background = brush15);
                        Brush background = (label202.Background = brush17);
                        label201.Background = background;
                        Label label213 = lblCamDate;
                        Label label214 = lblshirtsDate;
                        Label label215 = lblBSDate;
                        Label label216 = lblGSDate;
                        Label label217 = lblBSlDate;
                        Label label218 = lblGCDate;
                        Label label219 = lblMDate;
                        Label label220 = lblGTDate;
                        Label label221 = lblBTDate;
                        Label label222 = lblGCDate;
                        Label label223 = lblDate;
                        Label label224 = lblDate;
                        Label label225 = lblPFCDate;
                        object obj34 = (lblDDate.Content = array3[0].Replace("/", "-"));
                        object obj36 = (label225.Content = obj34);
                        object obj38 = (label224.Content = obj36);
                        object obj40 = (label223.Content = obj38);
                        object obj42 = (label222.Content = obj40);
                        obj2 = (label221.Content = obj42);
                        obj4 = (label220.Content = obj2);
                        obj6 = (label219.Content = obj4);
                        obj8 = (label218.Content = obj6);
                        obj10 = (label217.Content = obj8);
                        obj12 = (label216.Content = obj10);
                        obj14 = (label215.Content = obj12);
                        content = (label214.Content = obj14);
                        label213.Content = content;
                    }
                    else
                    {
                        Label label226 = lblCamDate;
                        Label label227 = lblshirtsDate;
                        Label label228 = lblBSDate;
                        Label label229 = lblGSDate;
                        Label label230 = lblBSlDate;
                        Label label231 = lblGCDate;
                        Label label232 = lblMDate;
                        Label label233 = lblGTDate;
                        Label label234 = lblBTDate;
                        Label label235 = lblGCDate;
                        Label label236 = lblDate;
                        Label label237 = lblPFCDate;
                        Brush brush37 = (lblDDate.Background = Brushes.DeepSkyBlue);
                        Brush brush39 = (label237.Background = brush37);
                        Brush brush = (label236.Background = brush39);
                        Brush brush3 = (label235.Background = brush);
                        Brush brush5 = (label234.Background = brush3);
                        Brush brush7 = (label233.Background = brush5);
                        Brush brush9 = (label232.Background = brush7);
                        Brush brush11 = (label231.Background = brush9);
                        Brush brush13 = (label230.Background = brush11);
                        Brush brush15 = (label229.Background = brush13);
                        Brush brush17 = (label228.Background = brush15);
                        Brush background = (label227.Background = brush17);
                        label226.Background = background;
                        Label label238 = lblCamDate;
                        Label label239 = lblshirtsDate;
                        Label label240 = lblBSDate;
                        Label label241 = lblGSDate;
                        Label label242 = lblBSlDate;
                        Label label243 = lblGCDate;
                        Label label244 = lblMDate;
                        Label label245 = lblGTDate;
                        Label label246 = lblBTDate;
                        Label label247 = lblGCDate;
                        Label label248 = lblDate;
                        Label label249 = lblDate;
                        Label label250 = lblPFCDate;
                        object obj34 = (lblDDate.Content = array3[0].Replace("/", "-"));
                        object obj36 = (label250.Content = obj34);
                        object obj38 = (label249.Content = obj36);
                        object obj40 = (label248.Content = obj38);
                        object obj42 = (label247.Content = obj40);
                        obj2 = (label246.Content = obj42);
                        obj4 = (label245.Content = obj2);
                        obj6 = (label244.Content = obj4);
                        obj8 = (label243.Content = obj6);
                        obj10 = (label242.Content = obj8);
                        obj12 = (label241.Content = obj10);
                        obj14 = (label240.Content = obj12);
                        content = (label239.Content = obj14);
                        label238.Content = content;
                    }
                }
                else if (recruitByID.Rows[0]["IsFourthFit"] != null && Convert.ToBoolean(recruitByID.Rows[0]["IsFourthFit"]))
                {
                    Label label251 = lblCamDate;
                    Label label252 = lblshirtsDate;
                    Label label253 = lblBSDate;
                    Label label254 = lblGSDate;
                    Label label255 = lblBSlDate;
                    Label label256 = lblGCDate;
                    Label label257 = lblMDate;
                    Label label258 = lblGTDate;
                    Label label259 = lblBTDate;
                    Label label260 = lblGCDate;
                    Label label261 = lblDate;
                    Label label262 = lblPFCDate;
                    Brush brush37 = (lblDDate.Background = Brushes.Red);
                    Brush brush39 = (label262.Background = brush37);
                    Brush brush = (label261.Background = brush39);
                    Brush brush3 = (label260.Background = brush);
                    Brush brush5 = (label259.Background = brush3);
                    Brush brush7 = (label258.Background = brush5);
                    Brush brush9 = (label257.Background = brush7);
                    Brush brush11 = (label256.Background = brush9);
                    Brush brush13 = (label255.Background = brush11);
                    Brush brush15 = (label254.Background = brush13);
                    Brush brush17 = (label253.Background = brush15);
                    Brush background = (label252.Background = brush17);
                    label251.Background = background;
                    Label label263 = lblCamDate;
                    Label label264 = lblshirtsDate;
                    Label label265 = lblBSDate;
                    Label label266 = lblGSDate;
                    Label label267 = lblBSlDate;
                    Label label268 = lblGCDate;
                    Label label269 = lblMDate;
                    Label label270 = lblGTDate;
                    Label label271 = lblBTDate;
                    Label label272 = lblGCDate;
                    Label label273 = lblDate;
                    Label label274 = lblDate;
                    Label label275 = lblPFCDate;
                    object obj34 = (lblDDate.Content = array3[0].Replace("/", "-"));
                    object obj36 = (label275.Content = obj34);
                    object obj38 = (label274.Content = obj36);
                    object obj40 = (label273.Content = obj38);
                    object obj42 = (label272.Content = obj40);
                    obj2 = (label271.Content = obj42);
                    obj4 = (label270.Content = obj2);
                    obj6 = (label269.Content = obj4);
                    obj8 = (label268.Content = obj6);
                    obj10 = (label267.Content = obj8);
                    obj12 = (label266.Content = obj10);
                    obj14 = (label265.Content = obj12);
                    content = (label264.Content = obj14);
                    label263.Content = content;
                }
                else if (recruitByID.Rows[0]["IsSubsequentFit"] != null && Convert.ToBoolean(recruitByID.Rows[0]["IsSubsequentFit"]))
                {
                    Label label276 = lblDate;
                    Label label277 = lblCamDate;
                    Label label278 = lblshirtsDate;
                    Label label279 = lblBSDate;
                    Label label280 = lblGSDate;
                    Label label281 = lblBSlDate;
                    Label label282 = lblGCDate;
                    Label label283 = lblMDate;
                    Label label284 = lblGTDate;
                    Label label285 = lblBTDate;
                    Label label286 = lblGCDate;
                    Label label287 = lblDate;
                    Label label288 = lblPFCDate;
                    Brush brush72 = (lblDDate.Background = Brushes.Red);
                    Brush brush37 = (label288.Background = brush72);
                    Brush brush39 = (label287.Background = brush37);
                    Brush brush = (label286.Background = brush39);
                    Brush brush3 = (label285.Background = brush);
                    Brush brush5 = (label284.Background = brush3);
                    Brush brush7 = (label283.Background = brush5);
                    Brush brush9 = (label282.Background = brush7);
                    Brush brush11 = (label281.Background = brush9);
                    Brush brush13 = (label280.Background = brush11);
                    Brush brush15 = (label279.Background = brush13);
                    Brush brush17 = (label278.Background = brush15);
                    Brush background = (label277.Background = brush17);
                    label276.Background = background;
                    Label label289 = lblDate;
                    Label label290 = lblCamDate;
                    Label label291 = lblshirtsDate;
                    Label label292 = lblBSDate;
                    Label label293 = lblGSDate;
                    Label label294 = lblBSlDate;
                    Label label295 = lblGCDate;
                    Label label296 = lblMDate;
                    Label label297 = lblGTDate;
                    Label label298 = lblBTDate;
                    Label label299 = lblGCDate;
                    Label label300 = lblDate;
                    Label label301 = lblDate;
                    Label label302 = lblPFCDate;
                    object obj32 = (lblDDate.Content = array3[0].Replace("/", "-"));
                    object obj34 = (label302.Content = obj32);
                    object obj36 = (label301.Content = obj34);
                    object obj38 = (label300.Content = obj36);
                    object obj40 = (label299.Content = obj38);
                    object obj42 = (label298.Content = obj40);
                    obj2 = (label297.Content = obj42);
                    obj4 = (label296.Content = obj2);
                    obj6 = (label295.Content = obj4);
                    obj8 = (label294.Content = obj6);
                    obj10 = (label293.Content = obj8);
                    obj12 = (label292.Content = obj10);
                    obj14 = (label291.Content = obj12);
                    content = (label290.Content = obj14);
                    label289.Content = content;
                }
                else
                {
                    Label label303 = lblDate;
                    Label label304 = lblCamDate;
                    Label label305 = lblshirtsDate;
                    Label label306 = lblBSDate;
                    Label label307 = lblGSDate;
                    Label label308 = lblBSlDate;
                    Label label309 = lblGCDate;
                    Label label310 = lblMDate;
                    Label label311 = lblGTDate;
                    Label label312 = lblBTDate;
                    Label label313 = lblGCDate;
                    Label label314 = lblDate;
                    Label label315 = lblPFCDate;
                    object obj34 = (lblDDate.Content = "----");
                    object obj36 = (label315.Content = obj34);
                    object obj38 = (label314.Content = obj36);
                    object obj40 = (label313.Content = obj38);
                    object obj42 = (label312.Content = obj40);
                    obj2 = (label311.Content = obj42);
                    obj4 = (label310.Content = obj2);
                    obj6 = (label309.Content = obj4);
                    obj8 = (label308.Content = obj6);
                    obj10 = (label307.Content = obj8);
                    obj12 = (label306.Content = obj10);
                    obj14 = (label305.Content = obj12);
                    content = (label304.Content = obj14);
                    label303.Content = content;
                }
                Label label316 = lblAR;
                Label label317 = lblCamAR;
                Label label318 = lblshirtsAR;
                Label label319 = lblGCAR;
                Label label320 = lblBTAR;
                Label label321 = lblGTAR;
                Label label322 = lblMAR;
                Label label323 = lblPFCAR;
                visibility2 = (lblDAR.Visibility = Visibility.Hidden);
                visibility4 = (label323.Visibility = visibility2);
                visibility6 = (label322.Visibility = visibility4);
                visibility8 = (label321.Visibility = visibility6);
                visibility10 = (label320.Visibility = visibility8);
                visibility12 = (label319.Visibility = visibility10);
                visibility14 = (label318.Visibility = visibility12);
                visibility16 = (label317.Visibility = visibility14);
                label316.Visibility = visibility16;
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
            }
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                base.OnMouseLeftButtonDown(e);
                DragMove();
            }
            catch
            {
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                inTabProcess = true;
                if (lbl.Content != null)
                {
                    ImageBrush imageBrush = new ImageBrush();
                    BitmapImage bitmapImage = new BitmapImage();
                    bitmapImage.BeginInit();
                    bitmapImage.UriSource = new Uri(path + "/Images/+W.png", UriKind.Absolute);
                    bitmapImage.EndInit();
                    imageBrush.ImageSource = bitmapImage;
                    btnPlus.Background = imageBrush;
                    ImageBrush imageBrush2 = new ImageBrush();
                    BitmapImage bitmapImage2 = new BitmapImage();
                    bitmapImage2.BeginInit();
                    bitmapImage2.UriSource = new Uri(path + "/Images/-W.png", UriKind.Absolute);
                    bitmapImage2.EndInit();
                    imageBrush2.ImageSource = bitmapImage2;
                    btnMinus.Background = imageBrush2;
                }
                string currentTab = btn.Name.ToLower();
                Add(lbl, btn);
                CheckAndEnableDMOptions();
                SetCurrentTab(currentTab);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
            }
            inTabProcess = false;
        }

        private void SetCurrentTab(string btnNam)
        {
            if (btnNam.Contains("wc_"))
            {
                TiBlueCoat.IsSelected = true;
                TiBlueCoat.Style = (Style)FindResource("BlueCoatTabItemStyleTick");
            }
            else if (btnNam.Contains("ws_"))
            {
                tiShirts.IsSelected = true;
                tiShirts.Style = (Style)FindResource("BlueShirtsTabItemStyleTick");
            }
            else if (btnNam.Contains("more_"))
            {
                tiMore.IsSelected = true;
                tiMore.Style = (Style)FindResource("MoreTabItemStyleTick");
            }
            else if (btnNam.Contains("wslb_"))
            {
                tiBlueTrou.IsSelected = true;
                tiBlueTrou.Style = (Style)FindResource("BlueSlacksTabItemStyleTick");
            }
            else if (btnNam.Contains("wslg_"))
            {
                tiGreenTrou.IsSelected = true;
                tiGreenTrou.Style = (Style)FindResource("SlacksTabItemStyleTick");
            }
            else if (btnNam.Contains("wskb_"))
            {
                tiBlackSkirt.IsSelected = true;
                tiBlackSkirt.Style = (Style)FindResource("SkirtsTabItemStyleTick");
            }
            else if (btnNam.Contains("wskg_"))
            {
                tiGreenskirts.IsSelected = true;
                tiGreenskirts.Style = (Style)FindResource("GreenSkirtsTabItemStyleTick");
            }
            else if (btnNam.Contains("wcb_"))
            {
                TiBlueCoat.IsSelected = true;
                TiBlueCoat.Style = (Style)FindResource("BlueCoatTabItemStyleTick");
            }
            else if (btnNam.Contains("wsk_"))
            {
                tiBlueTrou.IsSelected = true;
                tiBlueTrou.Style = (Style)FindResource("BlueSlacksTabItemStyleTick");
            }
            else if (btnNam.Contains("wcg_"))
            {
                TiGreencoat.IsSelected = true;
                TiGreencoat.Style = (Style)FindResource("GreenCoatTabItemStyleTick");
            }
            else if (btnNam.Contains("more_"))
            {
                tiMore.IsSelected = true;
                tiMore.Style = (Style)FindResource("MoreTabItemStyleTick");
            }
            else if (btnNam.Contains("dm_"))
            {
                tiDM.IsSelected = true;
                tiDM.Style = (Style)FindResource("DMTabItemStyleTick");
            }
            else if (btnNam.Contains("pfc_"))
            {
                tiPFC.IsSelected = true;
                tiPFC.Style = (Style)FindResource("PFCTabItemStyleTick");
            }
        }

        private void btn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button button = (Button)sender;
                btn = button;
                Grid grid = new Grid();
                grid = (Grid)btn.Content;
                Label label = new Label();
                label = (Label)grid.Children[1];
                CheckBUttonStyle();
                lbl = label;
                previousButton = btn;
                ImageBrush imageBrush = new ImageBrush();
                BitmapImage bitmapImage = new BitmapImage();
                bitmapImage.BeginInit();
                bitmapImage.UriSource = new Uri(path + "/Images/5Rows_Button_Pink_" + GetColor(btn, "B") + ".png", UriKind.Absolute);
                bitmapImage.EndInit();
                imageBrush.ImageSource = bitmapImage;
                btn.Background = imageBrush;
                previousLabel = lbl;
                Button_Click(this, e);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            int num = 0;
            inTabProcess = true;
            try
            {
                if (Util.CInt(lbl.Content) > 0)
                {
                    ImageBrush imageBrush = new ImageBrush();
                    BitmapImage bitmapImage = new BitmapImage();
                    bitmapImage.BeginInit();
                    bitmapImage.UriSource = new Uri(path + "/Images/+.png", UriKind.Absolute);
                    bitmapImage.EndInit();
                    imageBrush.ImageSource = bitmapImage;
                    btnPlus.Background = imageBrush;
                    ImageBrush imageBrush2 = new ImageBrush();
                    BitmapImage bitmapImage2 = new BitmapImage();
                    bitmapImage2.BeginInit();
                    bitmapImage2.UriSource = new Uri(path + "/Images/-.png", UriKind.Absolute);
                    bitmapImage2.EndInit();
                    imageBrush2.ImageSource = bitmapImage2;
                    btnMinus.Background = imageBrush2;
                }
                if (btn.Name.ToLower().Contains("cam_"))
                {
                    tiCam.IsSelected = true;
                }
                else if (btn.Name.ToLower().Contains("ws_"))
                {
                    tiShirts.IsSelected = true;
                }
                else if (btn.Name.ToLower().Contains("wslb_"))
                {
                    tiBlueTrou.IsSelected = true;
                }
                else if (btn.Name.ToLower().Contains("wslg_"))
                {
                    tiGreenTrou.IsSelected = true;
                }
                else if (btn.Name.ToLower().Contains("wskb_"))
                {
                    tiBlackSkirt.IsSelected = true;
                }
                else if (btn.Name.ToLower().Contains("wskg_"))
                {
                    tiGreenskirts.IsSelected = true;
                }
                else if (btn.Name.ToLower().Contains("more_"))
                {
                    tiMore.IsSelected = true;
                }
                if (btn.Name.ToLower().Contains("wcb_"))
                {
                    TiBlueCoat.IsSelected = true;
                }
                else if (btn.Name.ToLower().Contains("wsk_"))
                {
                    tiBlueTrou.IsSelected = true;
                }
                else if (btn.Name.ToLower().Contains("wcg_"))
                {
                    TiGreencoat.IsSelected = true;
                }
                Subtract(lbl, btn);
                lbl.Content = SleeveValue;
                num = 0;
                foreach (KeyValuePair<string, int> item in dicButtonCount)
                {
                    if (btn.Name.ToLower().Contains("wc_"))
                    {
                        if (item.Key.ToLower().Contains("wc_") && item.Value != 0)
                        {
                            num += item.Value;
                        }
                    }
                    else if (btn.Name.ToLower().Contains("ws_"))
                    {
                        if (item.Key.ToLower().Contains("ws_") && item.Value != 0)
                        {
                            num += item.Value;
                        }
                    }
                    else if (btn.Name.ToLower().Contains("wsk_"))
                    {
                        if (item.Key.ToLower().Contains("wsk_") && item.Value != 0)
                        {
                            num += item.Value;
                        }
                    }
                    else if (btn.Name.ToLower().Contains("wsl_"))
                    {
                        if (item.Key.ToLower().Contains("wsl_") && item.Value != 0)
                        {
                            num += item.Value;
                        }
                    }
                    else if (btn.Name.ToLower().Contains("more_"))
                    {
                        if (item.Key.ToLower().Contains("more_") && item.Value != 0)
                        {
                            num += item.Value;
                        }
                    }
                    else if (btn.Name.ToLower().Contains("wslg_"))
                    {
                        if (item.Key.ToLower().Contains("wslg_") && item.Value != 0)
                        {
                            num += item.Value;
                        }
                    }
                    else if (btn.Name.ToLower().Contains("wslb_"))
                    {
                        if (item.Key.ToLower().Contains("wslb_") && item.Value != 0)
                        {
                            num += item.Value;
                        }
                    }
                    else if (btn.Name.ToLower().Contains("dm_"))
                    {
                        if (item.Key.ToLower().Contains("dm_") && item.Value != 0)
                        {
                            num += item.Value;
                        }
                    }
                    else if (btn.Name.ToLower().Contains("pfc_"))
                    {
                        if (item.Key.ToLower().Contains("pfc_") && item.Value != 0)
                        {
                            num += item.Value;
                        }
                    }
                    else if (btn.Name.ToLower().Contains("cam_") && item.Key.ToLower().Contains("cam_") && item.Value != 0)
                    {
                        num += item.Value;
                    }
                }
                if (btn.Name.ToLower().Contains("more_") && num == 0)
                {
                    tiMore.Style = (Style)FindResource("MoreTabItemStyle");
                }
                else if (btn.Name.ToLower().Contains("wslg_") && num == 0)
                {
                    tiGreenTrou.Style = (Style)FindResource("SlacksTabItemStyle");
                }
                else if (btn.Name.ToLower().Contains("wslb_") && num == 0)
                {
                    tiBlueTrou.Style = (Style)FindResource("BlueSlacksTabItemStyle");
                }
                else if (btn.Name.ToLower().Contains("ws_") && num == 0)
                {
                    tiShirts.Style = (Style)FindResource("BlueShirtsTabItemStyle");
                }
                else if (btn.Name.ToLower().Contains("pfc_") && num == 0)
                {
                    tiPFC.Style = (Style)FindResource("PFCTabItemStyle");
                }
                else if (btn.Name.ToLower().Contains("dm_") && num == 0)
                {
                    tiDM.Style = (Style)FindResource("DMTabItemStyle");
                }
                else if (btn.Name.ToLower().Contains("cam_") && num == 0)
                {
                    tiCam.Style = (Style)FindResource("CamTabItemStyle");
                }
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
            }
            inTabProcess = false;
        }

        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            Loading.Visibility = Visibility.Visible;
            AlertDetails.isAlertDetail = false;
            IsBusy = true;
            BackgroundWorker backgroundWorker = new BackgroundWorker();
            backgroundWorker.DoWork += delegate
            {
                try
                {
                    base.Dispatcher.Invoke(delegate
                    {
                        GetMeasurementDetails();
                    });
                }
                catch (Exception ex)
                {
                    FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                    MessageBox.Show(ex.Message);
                }
            };
            backgroundWorker.RunWorkerCompleted += delegate
            {
                IsBusy = false;
                Loading.Visibility = Visibility.Hidden;
            };
            backgroundWorker.RunWorkerAsync();
        }

        private void btnHome_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (MessageBox.Show("Data is not saved, Do you want to continue?", "Confirm", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    MainMenu mainMenu = new MainMenu();
                    mainMenu.Show();
                    base.Closing -= Window_Closing;
                    Close();
                }
                else
                {
                    TiBlueCoat.IsSelected = true;
                }
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
            }
        }

        private void btnNotes_Click(object sender, RoutedEventArgs e)
        {
            AlterationDetailPopup.IsOpen = true;
        }

        private void txtblckClose_Click(object sender, RoutedEventArgs e)
        {
            AlterationDetailPopup.IsOpen = false;
        }

        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (MessageBox.Show("Are you sure, you want to reset?", "Confirm", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    grdMeasurementItems.Children.Clear();
                    grdMeasurementItems.RowDefinitions.Clear();
                    TiBlueCoat.Style = (Style)FindResource("BlueCoatTabItemStyle");
                    grdshirtsMeasurementItems.Children.Clear();
                    grdshirtsMeasurementItems.RowDefinitions.Clear();
                    tiShirts.Style = (Style)FindResource("BlueShirtsTabItemStyle");
                    grdBTMeasurementItems.Children.Clear();
                    grdBTMeasurementItems.RowDefinitions.Clear();
                    tiBlueTrou.Style = (Style)FindResource("SkirtsTabItemStyle");
                    grdGTMeasurementItems.Children.Clear();
                    grdGTMeasurementItems.RowDefinitions.Clear();
                    tiGreenTrou.Style = (Style)FindResource("SlacksTabItemStyle");
                    grdMoreMeasurementItems.Children.Clear();
                    grdMoreMeasurementItems.RowDefinitions.Clear();
                    tiMore.Style = (Style)FindResource("MoreTabItemStyle");
                    isReset = true;
                    TabItem tiGreencoat = TiGreencoat;
                    bool isEnabled = (TiBlueCoat.IsEnabled = false);
                    tiGreencoat.IsEnabled = isEnabled;
                    TabItem tiGreencoat2 = TiGreencoat;
                    Visibility visibility2 = (TiBlueCoat.Visibility = Visibility.Collapsed);
                    tiGreencoat2.Visibility = visibility2;
                    GetBCItems(13, grdBTMeasurementItems, tiBlueTrou);
                    GetBCItems(14, grdGTMeasurementItems, tiGreenTrou);
                    GetBCItems(6, grdshirtsMeasurementItems, tiShirts);
                    GetBCItems(4, grdCamMeasurementItems, tiCam);
                    GetBCItems(5, grdMoreMeasurementItems, tiMore);
                    GetDMPFCItems(Dress.DM, grdDMMeasurementItems, tiDM);
                    GetDMPFCItems(Dress.PFC, grdPFCMeasurementItems, tiPFC);
                    tiBlueTrou.IsSelected = true;
                    BindRecruitDetails();
                }
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
            }
        }

        private void tcMeasurement_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (inTabProcess && btn != null)
            {
                return;
            }
            try
            {
                if (tiDM != null && (TiBlueCoat.IsSelected || TiGreencoat.IsSelected || tiPFC.IsSelected || tiShirts.IsSelected || tiMore.IsSelected || tiCam.IsSelected || tiBlackSkirt.IsSelected || tiGreenskirts.IsSelected || tiBlueTrou.IsSelected || tiPFC.IsSelected || tiGreenTrou.IsSelected) && !tiDM.IsSelected)
                {
                    ValidateMeasurement();
                }
            }
            catch
            {
            }
            btn = new Button();
            lbl = new Label();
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

        private void btnSubmit_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            Loading.Visibility = Visibility.Visible;
        }

        private void Window1_SourceInitialized(object sender, EventArgs e)
        {
            WindowInteropHelper windowInteropHelper = new WindowInteropHelper(this);
            HwndSource hwndSource = HwndSource.FromHwnd(windowInteropHelper.Handle);
            hwndSource.AddHook(WndProc);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            int synced = 0;
            int sonabend = 0;
            int session = 0;
            int verified = 0;
            int measured = 0;
            try
            {
                if (dtAttributes.Rows[0]["LastModifiedDate"].ToString() != "")
                {
                    synced = 1;
                    sonabend = 1;
                    session = 1;
                    verified = 1;
                    measured = 1;
                }
                AlertDetails.isAlertDetail = false;
                if (MessageBox.Show("This will clear all current measurements.  Are you sure you want to do this?", "Close Form", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    int num = SBDataAccess.DeleteRecruitFromSession(Login.connectionString, recruitID, verified, session, sonabend, measured, synced);
                    MainMenu mainMenu = new MainMenu();
                    mainMenu.Show();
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

        private void CheckAndEnableDMOptions()
        {
            List<string> list = new List<string>();
            List<int> list2 = new List<int>();
            List<int> list3 = new List<int>();
            List<int> list4 = new List<int>();
            List<int> list5 = new List<int>();
            DataTable dMButtonData = SBDataAccess.GetDMButtonData(Login.connectionString, 8);
            if (dMButtonData == null || dMButtonData.Rows.Count == 0)
            {
                return;
            }
            DMCount = dMButtonData.Rows.Count;
            foreach (DataRow row in dMButtonData.Rows)
            {
                list.Add(row["DMDress"].ToString());
                list2.Add(Convert.ToInt32(row["DressID"]));
                list3.Add(1);
                list4.Add(Convert.ToInt32(row["DMMaxValue"]));
                list5.Add(Convert.ToInt32(row["DressMasterID"]));
            }
            for (int i = 0; i < list.Count; i++)
            {
                int num = i * 3;
                Button button = (Button)grdDMMeasurementItems.Children[num];
                Grid grid = (Grid)button.Content;
                Label label = (Label)grid.Children[1];
                string name = button.Name;
                if (label.Content == null)
                {
                    label.Content = 0;
                }
                int num2 = Util.CInt(label.Content);
                ComboBox comboBox = (ComboBox)grdDMMeasurementItems.Children[num + 1];
                ComboBox comboBox2 = (ComboBox)grdDMMeasurementItems.Children[num + 2];
                bool isEnabled;
                if (num2 > 0)
                {
                    isEnabled = (comboBox2.IsEnabled = true);
                    comboBox.IsEnabled = isEnabled;
                    continue;
                }
                comboBox.SelectedIndex = 0;
                comboBox2.SelectedIndex = 0;
                isEnabled = (comboBox2.IsEnabled = false);
                comboBox.IsEnabled = isEnabled;
            }
        }

        private bool ValidateMeasurement()
        {
            for (int i = 0; i < DMCount; i++)
            {
                int num = i * 3;
                btn = (Button)grdDMMeasurementItems.Children[num];
                Grid grid = (Grid)btn.Content;
                Label label = (Label)grid.Children[1];
                string name = btn.Name;
                int num2 = Util.CInt(label.Content);
                if (num2 > 0)
                {
                    ComboBox comboBox = (ComboBox)grdDMMeasurementItems.Children[num + 1];
                    if (comboBox.Visibility != Visibility.Hidden && Util.CInt(comboBox.SelectedValue) <= 0)
                    {
                        tiDM.IsSelected = true;
                        MessageBox.Show("Please select size value");
                        Loading.Visibility = Visibility.Hidden;
                        return false;
                    }
                    ComboBox comboBox2 = (ComboBox)grdDMMeasurementItems.Children[num + 2];
                    if (comboBox2.Visibility != Visibility.Hidden && Util.CInt(comboBox2.SelectedValue) <= 0)
                    {
                        tiDM.IsSelected = true;
                        MessageBox.Show("Please select length value");
                        Loading.Visibility = Visibility.Hidden;
                        return false;
                    }
                }
            }
            return true;
        }

        private void GetButton(Grid grd, int value, string buttonName)
        {
            foreach (object child in grd.Children)
            {
                if (child.GetType() != typeof(Button))
                {
                    continue;
                }
                Button button = (Button)child;
                Grid grid = new Grid();
                grid = (Grid)button.Content;
                Label label = new Label();
                label = (Label)grid.Children[1];
                if (button.Name.ToLower().IndexOf(buttonName) <= -1)
                {
                    continue;
                }
                label.Content = value.ToString();
                int num = Util.CInt(label.Content);
                dicButtonCount[button.Name] = num;
                if (num > 0)
                {
                    label.Visibility = Visibility.Visible;
                    ImageBrush imageBrush = new ImageBrush();
                    BitmapImage bitmapImage = new BitmapImage();
                    bitmapImage.BeginInit();
                    bitmapImage.UriSource = new Uri(path + "/Images/5Rows_Button_Pink_" + GetColor(button, "B") + ".png", UriKind.Absolute);
                    bitmapImage.EndInit();
                    imageBrush.ImageSource = bitmapImage;
                    button.Background = imageBrush;
                }
                else
                {
                    label.Visibility = Visibility.Hidden;
                    ImageBrush imageBrush2 = new ImageBrush();
                    BitmapImage bitmapImage2 = new BitmapImage();
                    bitmapImage2.BeginInit();
                    bitmapImage2.UriSource = new Uri(path + "/Images/5Rows_Button_White_" + GetColor(button, "W") + ".png", UriKind.Absolute);
                    bitmapImage2.EndInit();
                    imageBrush2.ImageSource = bitmapImage2;
                    button.Background = imageBrush2;
                }
                break;
            }
        }
    }
}
