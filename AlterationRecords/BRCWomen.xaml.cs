using AlterationRecords.DataAccess;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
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
    /// Interaction logic for BRCWomen.xaml
    /// </summary>
    public partial class BRCWomen : Window, IComponentConnector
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

        public BRCWomen()
        {
            InitializeComponent();
            base.SourceInitialized += Window1_SourceInitialized;
            int dressid = Verify.Dressid;
            inTabProcess = true;
            try
            {
                dtSchools = SBDataAccess.GetMeasurements(Login.connectionString, 0, 3);
                dtAttributes = SBDataAccess.GetRecruitByID(Login.connectionString, recruitID);
                dicRecruitValues = SBDataAccess.GetRecruitDetails1(Login.connectionString, recruitID);
                dicDMMeasurements = SBDataAccess.GetDMMeasurements(Login.connectionString, recruitID, 3);
                dicPFCMeasurements = SBDataAccess.GetPFCMeasurements(Login.connectionString, recruitID, 3);
                BindRecruitDetails();
                GetPlusMinus();
                TiGreencoat.Visibility = Visibility.Collapsed;
                GetBCItems(11, grdMeasurementItems, TiBlueCoat);
                TabItem tiGreencoat = TiGreencoat;
                TabItem tabItem = tiBlueTrou;
                TabItem tabItem2 = tiGreenTrou;
                bool flag2 = (tiMore.IsEnabled = true);
                bool flag4 = (tabItem2.IsEnabled = flag2);
                bool isEnabled = (tabItem.IsEnabled = flag4);
                tiGreencoat.IsEnabled = isEnabled;
                GetBCItems(15, grdBTMeasurementItems, tiBlueTrou);
                GetBCItems(13, grdGTMeasurementItems, tiGreenTrou);
                GetBCItems(5, grdMoreMeasurementItems, tiMore);
                GetBCItems(6, grdshirtsMeasurementItems, tiShirts);
                GetDMPFCItems(Dress.DM, grdDMMeasurementItems, tiDM);
                GetDMPFCItems(Dress.PFC, grdPFCMeasurementItems, tiPFC);
                CheckAndEnableDMOptions();
                if (dressid > 0)
                {
                    switch (dressid)
                    {
                        case 3:
                            TiBlueCoat.IsSelected = true;
                            break;
                        case 7:
                            tiBlueTrou.IsSelected = true;
                            break;
                        case 8:
                            tiGreenTrou.IsSelected = true;
                            break;
                        case 17:
                            tiDM.IsSelected = true;
                            break;
                        case 18:
                            tiPFC.IsSelected = true;
                            break;
                        case 6:
                            tiShirts.IsSelected = true;
                            break;
                    }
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
            inTabProcess = false;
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
            return "B";
        }

        private void Add(Label lbl, Button btn)
        {
            try
            {
                int num = 0;
                if (lbl.Content == null)
                {
                    lbl.Content = 0;
                }
                SleeveValue = Util.CInt(lbl.Content);
                int num2 = 0;
                foreach (KeyValuePair<string, int> item in dicButtonCount)
                {
                    if (item.Key.ToLower().Contains("pfc_btn") && item.Value != 0)
                    {
                        num2 += item.Value;
                    }
                }
                if (maxvalue.ContainsKey(btn.Name))
                {
                    num = maxvalue[btn.Name];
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
                if (btn.Name.ToLower().IndexOf("pfc_btn") > -1 && SleeveValue > 0)
                {
                    try
                    {
                        if (num2 == 0)
                        {
                            foreach (KeyValuePair<string, int> item2 in maxvalue)
                            {
                                if (item2.Key.ToLower().IndexOf("pfc_btn") >= 0)
                                {
                                    GetButton(grdPFCMeasurementItems, item2.Value, item2.Key.ToLower());
                                }
                            }
                        }
                    }
                    catch
                    {
                    }
                }
                if (btn.Name.ToLower().IndexOf("wcb_btnhooks") > -1)
                {
                    if (SleeveValue > 0)
                    {
                        GetButton(grdMeasurementItems, SleeveValue, "wcb_btnreplacecollar");
                    }
                }
                else if (btn.Name.ToLower().IndexOf("wcb_btnreplacecollar") > -1)
                {
                    if (SleeveValue > 0)
                    {
                        GetButton(grdMeasurementItems, SleeveValue, "wcb_btnhooks");
                    }
                }
                else if (btn.Name.ToLower().IndexOf("wcb_btnshoulders") > -1 && SleeveValue > 0)
                {
                    GetButton(grdMeasurementItems, SleeveValue, "wcb_btnshoulderpadding");
                }
                //Added By Gangadhar on 03/20/2025 Start
                else if (btn.Name.ToLower().IndexOf("wcb_btndarts") > -1 && SleeveValue > 0)
                {
                    GetButton(grdMeasurementItems, 0, "wcb_btnadjustfrontpanel");
                }
                //Added By Gangadhar on 03/20/2025 End
                //Added By Gangadhar on 07/05/2025 Start
                else if (btn.Name.ToLower().IndexOf("wcg_btndarts") > -1 && SleeveValue > 0)
                {
                    GetButton(grdGCMeasurementItems, 0, "wcg_btnadjustfrontpanel");
                }
                else if (btn.Name.ToLower().IndexOf("wslb_btnwaist") > -1 && SleeveValue > 0)
                {
                    GetButton(grdGTMeasurementItems, SleeveValue, "wslb_btnhips");
                }
                else if (btn.Name.ToLower().IndexOf("pfc_btnbluecoat") > -1 && SleeveValue > 0)
                {
                    GetButton(grdPFCMeasurementItems, 2, "pfc_btnsskhaki");
                    GetButton(grdPFCMeasurementItems, 2, "pfc_btnlskhaki");
                }
                //Added By Gangadhar on 07/05/2025 Start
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
                        ClearDMData("dm_btn77");
                        ClearDMData("dm_btn78");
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
                if (btn.Name.ToLower().IndexOf("77") > 0 || btn.Name.ToLower().IndexOf("78") > 0)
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
                    if (btn.Name.ToLower().IndexOf("77") > 0)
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
                    if (button2.Name.ToLower().IndexOf("btnskirt") > 0 && num6 > 0)
                    {
                        num6--;
                        num5--;
                    }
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
            else if (name.Contains("wskb_"))
            {
                tiBlueTrou.Style = (Style)FindResource("SkirtsTabItemStyle");
            }
            else if (name.Contains("wslb_"))
            {
                tiGreenTrou.Style = (Style)FindResource("BlueSlacksTabItemStyle");
            }
            else if (name.Contains("ws_"))
            {
                tiShirts.Style = (Style)FindResource("BlueShirtsTabItemStyle");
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
                Dress.WomensBlueSkirt => grdBTMeasurementItems,
                Dress.WomensBlueSlacks => grdGTMeasurementItems,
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
                    case "CAM_":
                        num = 4;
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
                    }
                }
                int b = Util.CInt(grdName.ColumnDefinitions.Count);
                int num3 = 0;
                int result = 0;
                num3 = Math.DivRem(count, b, out result);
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
                            case 6:
                                text = "WS_";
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
                            case 11:
                                text = "WCB_";
                                break;
                            case 12:
                                text = "WCG_";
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
                            case 4:
                                text = "CAM_";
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
                                if (defaultView[num2]["Abbrivation"].ToString().Length <= 20)
                                {
                                    label.Style = (Style)FindResource("NameLabel");
                                }
                                else
                                {
                                    label.Style = (Style)FindResource("NameLabel2");
                                }
                                label.Content = defaultView[num2]["Abbrivation"].ToString().Replace(" or ", " / ");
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
                                        Ti.Style = (Style)FindResource("SkirtsTabItemStyleTick");
                                        Ti.IsSelected = false;
                                        break;
                                    case "tigreentrou":
                                        Ti.Style = (Style)FindResource("BlueSlacksTabItemStyleTick");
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
                DataTable dMButtonData = SBDataAccess.GetDMButtonData(Login.connectionString, 3);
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
                            dataTable = SBDataAccess.GetSizeList(Login.connectionString, list2[i], 3);
                        }
                        else
                        {
                            comboBox.Name = "DM_COM_LENGTH_" + list2[i];
                            dataTable = SBDataAccess.GetLengthList(Login.connectionString, list2[i], 3);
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
            DataTable chevlonData = SBDataAccess.GetChevlonData(Login.connectionString, 3);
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
                DataTable abbrivations = SBDataAccess.GetAbbrivations(Login.connectionString, 3);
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
                    abbrivations.DefaultView.RowFilter = string.Concat("DressID =", row["DressID"], "AND SchoolID =3");
                    defaultView = abbrivations.DefaultView;
                    if (row["DressID"].ToString() == 5.ToString())
                    {
                        defaultView.Delete(8);
                    }
                    grid = null;
                    switch (row["DressID"].ToString())
                    {
                        case "11":
                            grid = grdMeasurementItems;
                            break;
                        case "15":
                            grid = grdBTMeasurementItems;
                            break;
                        case "13":
                            grid = grdGTMeasurementItems;
                            break;
                        case "5":
                            grid = grdMoreMeasurementItems;
                            break;
                        case "6":
                            grid = grdshirtsMeasurementItems;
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
                DataTable dMButtonData = SBDataAccess.GetDMButtonData(Login.connectionString, 3);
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
                DataTable chevlonData = SBDataAccess.GetChevlonData(Login.connectionString, 3);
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
                    num7 = SBDataAccess.InsertMeasurements(Login.connectionString, dictionary, recruitID, txtNotes.Text.Replace("'", "''"), Login.tailorID, 3, Login.UserID);
                    int num9 = SBDataAccess.InsertMeasurementsDM(Login.connectionString, dictionary2, recruitID, txtNotes.Text.Replace("'", "''"), Login.tailorID, 3, Login.UserID);
                    int num10 = SBDataAccess.InsertMeasurementsPFC(Login.connectionString, dictionary3, recruitID, txtNotes.Text.Replace("'", "''"), Login.tailorID, 3, Login.UserID);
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
                Label label2 = lblshirtsName;
                Label label3 = lblGCoatName;
                Label label4 = lblBTName;
                Label label5 = lblGTName;
                Label label6 = lblMName;
                Label label7 = lblPFCName;
                object obj2 = (lblDName.Content = recruitByID.Rows[0]["RecruitName"]);
                object obj4 = (label7.Content = obj2);
                object obj6 = (label6.Content = obj4);
                object obj8 = (label5.Content = obj6);
                object obj10 = (label4.Content = obj8);
                object obj12 = (label3.Content = obj10);
                object content = (label2.Content = obj12);
                label.Content = content;
                Label label8 = lblID;
                Label label9 = lblshirtsID;
                Label label10 = lblGCoatID;
                Label label11 = lblBTID;
                Label label12 = lblGTID;
                Label label13 = lblMID;
                Label label14 = lblPFCID;
                obj2 = (lblDID.Content = recruitByID.Rows[0]["SSN"].ToString().Substring(recruitByID.Rows[0]["SSN"].ToString().Trim().Length - 4, 4));
                obj4 = (label14.Content = obj2);
                obj6 = (label13.Content = obj4);
                obj8 = (label12.Content = obj6);
                obj10 = (label11.Content = obj8);
                obj12 = (label10.Content = obj10);
                content = (label9.Content = obj12);
                label8.Content = content;
                Label label15 = lblNum;
                Label label16 = lblshirtsNum;
                Label label17 = lblGCoatNum;
                Label label18 = lblBTNum;
                Label label19 = lblGTNum;
                Label label20 = lblMNum;
                Label label21 = lblPFCNum;
                obj2 = (lblDNum.Content = "PLT " + text);
                obj4 = (label21.Content = obj2);
                obj6 = (label20.Content = obj4);
                obj8 = (label19.Content = obj6);
                obj10 = (label18.Content = obj8);
                obj12 = (label17.Content = obj10);
                content = (label16.Content = obj12);
                label15.Content = content;
                Label label22 = lblDate;
                Label label23 = lblshirtsDate;
                Label label24 = lblGCDate;
                Label label25 = lblBTDate;
                Label label26 = lblGTDate;
                Label label27 = lblMDate;
                Label label28 = lblPFCDate;
                Visibility visibility2 = (lblDDate.Visibility = Visibility.Hidden);
                Visibility visibility4 = (label28.Visibility = visibility2);
                Visibility visibility6 = (label27.Visibility = visibility4);
                Visibility visibility8 = (label26.Visibility = visibility6);
                Visibility visibility10 = (label25.Visibility = visibility8);
                Visibility visibility12 = (label24.Visibility = visibility10);
                Visibility visibility14 = (label23.Visibility = visibility12);
                label22.Visibility = visibility14;
                Label label29 = lblSe;
                Label label30 = lblshirtsSe;
                Label label31 = lblGCSe;
                Label label32 = lblBTSe;
                Label label33 = lblGTSe;
                Label label34 = lblMSe;
                Label label35 = lblPFCSe;
                visibility2 = (lblDSe.Visibility = Visibility.Hidden);
                visibility4 = (label35.Visibility = visibility2);
                visibility6 = (label34.Visibility = visibility4);
                visibility8 = (label33.Visibility = visibility6);
                visibility10 = (label32.Visibility = visibility8);
                visibility12 = (label31.Visibility = visibility10);
                visibility14 = (label30.Visibility = visibility12);
                label29.Visibility = visibility14;
                if (recruitByID.Rows[0]["LastModifiedDate"].ToString() == "" || recruitByID.Rows[0]["LastModifiedDate"] == null)
                {
                    Label label36 = lblDate;
                    Label label37 = lblshirtsDate;
                    Label label38 = lblGCDate;
                    Label label39 = lblBTDate;
                    Label label40 = lblGTDate;
                    Label label41 = lblMDate;
                    Label label42 = lblPFCDate;
                    visibility2 = (lblDDate.Visibility = Visibility.Hidden);
                    visibility4 = (label42.Visibility = visibility2);
                    visibility6 = (label41.Visibility = visibility4);
                    visibility8 = (label40.Visibility = visibility6);
                    visibility10 = (label39.Visibility = visibility8);
                    visibility12 = (label38.Visibility = visibility10);
                    visibility14 = (label37.Visibility = visibility12);
                    label36.Visibility = visibility14;
                    Label label43 = lblSe;
                    Label label44 = lblshirtsSe;
                    Label label45 = lblGCSe;
                    Label label46 = lblBTSe;
                    Label label47 = lblGTSe;
                    Label label48 = lblMSe;
                    Label label49 = lblPFCSe;
                    visibility2 = (lblDSe.Visibility = Visibility.Hidden);
                    visibility4 = (label49.Visibility = visibility2);
                    visibility6 = (label48.Visibility = visibility4);
                    visibility8 = (label47.Visibility = visibility6);
                    visibility10 = (label46.Visibility = visibility8);
                    visibility12 = (label45.Visibility = visibility10);
                    visibility14 = (label44.Visibility = visibility12);
                    label43.Visibility = visibility14;
                }
                else if (recruitByID.Rows[0]["IsSyncedUp"].ToString() == "True")
                {
                    string[] array = recruitByID.Rows[0]["LastModifiedDate"].ToString().Split(' ');
                    Label label50 = lblDate;
                    Label label51 = lblshirtsDate;
                    Label label52 = lblGCDate;
                    Label label53 = lblBTDate;
                    Label label54 = lblGTDate;
                    Label label55 = lblMDate;
                    Label label56 = lblPFCDate;
                    visibility2 = (lblDDate.Visibility = Visibility.Visible);
                    visibility4 = (label56.Visibility = visibility2);
                    visibility6 = (label55.Visibility = visibility4);
                    visibility8 = (label54.Visibility = visibility6);
                    visibility10 = (label53.Visibility = visibility8);
                    visibility12 = (label52.Visibility = visibility10);
                    visibility14 = (label51.Visibility = visibility12);
                    label50.Visibility = visibility14;
                    Label label57 = lblSe;
                    Label label58 = lblshirtsSe;
                    Label label59 = lblGCSe;
                    Label label60 = lblBTSe;
                    Label label61 = lblGTSe;
                    Label label62 = lblMSe;
                    Label label63 = lblPFCSe;
                    visibility2 = (lblDSe.Visibility = Visibility.Visible);
                    visibility4 = (label63.Visibility = visibility2);
                    visibility6 = (label62.Visibility = visibility4);
                    visibility8 = (label61.Visibility = visibility6);
                    visibility10 = (label60.Visibility = visibility8);
                    visibility12 = (label59.Visibility = visibility10);
                    visibility14 = (label58.Visibility = visibility12);
                    label57.Visibility = visibility14;
                    Label label64 = lblDate;
                    Label label65 = lblshirtsDate;
                    Label label66 = lblGCDate;
                    Label label67 = lblBTDate;
                    Label label68 = lblGTDate;
                    Label label69 = lblMDate;
                    obj4 = (lblPFCDate.Content = array[0].Replace("/", "-"));
                    obj6 = (label69.Content = obj4);
                    obj8 = (label68.Content = obj6);
                    obj10 = (label67.Content = obj8);
                    obj12 = (label66.Content = obj10);
                    content = (label65.Content = obj12);
                    label64.Content = content;
                }
                else
                {
                    string[] array2 = recruitByID.Rows[0]["LastModifiedDate"].ToString().Split(' ');
                    Label label70 = lblDate;
                    Label label71 = lblshirtsDate;
                    Label label72 = lblGCDate;
                    Label label73 = lblBTDate;
                    Label label74 = lblGTDate;
                    Label label75 = lblMDate;
                    Label label76 = lblPFCDate;
                    visibility2 = (lblDDate.Visibility = Visibility.Visible);
                    visibility4 = (label76.Visibility = visibility2);
                    visibility6 = (label75.Visibility = visibility4);
                    visibility8 = (label74.Visibility = visibility6);
                    visibility10 = (label73.Visibility = visibility8);
                    visibility12 = (label72.Visibility = visibility10);
                    visibility14 = (label71.Visibility = visibility12);
                    label70.Visibility = visibility14;
                    Label label77 = lblSe;
                    Label label78 = lblGCSe;
                    Label label79 = lblBTSe;
                    Label label80 = lblGTSe;
                    Label label81 = lblMSe;
                    Label label82 = lblPFCSe;
                    visibility4 = (lblDSe.Visibility = Visibility.Visible);
                    visibility6 = (label82.Visibility = visibility4);
                    visibility8 = (label81.Visibility = visibility6);
                    visibility10 = (label80.Visibility = visibility8);
                    visibility12 = (label79.Visibility = visibility10);
                    visibility14 = (label78.Visibility = visibility12);
                    label77.Visibility = visibility14;
                    Label label83 = lblDate;
                    Label label84 = lblGCDate;
                    Label label85 = lblBTDate;
                    Label label86 = lblGTDate;
                    Label label87 = lblMDate;
                    Label label88 = lblPFCDate;
                    obj4 = (lblDDate.Content = array2[0].Replace("/", "-"));
                    obj6 = (label88.Content = obj4);
                    obj8 = (label87.Content = obj6);
                    obj10 = (label86.Content = obj8);
                    obj12 = (label85.Content = obj10);
                    content = (label84.Content = obj12);
                    label83.Content = content;
                }
                string[] array3 = recruitByID.Rows[0]["LastModifiedDate"].ToString().Split(' ');
                if (recruitByID.Rows[0]["IsFirstFit"] != null && Convert.ToBoolean(recruitByID.Rows[0]["IsFirstFit"]) && Convert.ToBoolean(recruitByID.Rows[0]["IsSyncedUp"]))
                {
                    if (Convert.ToBoolean(recruitByID.Rows[0]["IsSyncedUp"]))
                    {
                        Label label89 = lblMDate;
                        Label label90 = lblshirtsDate;
                        Label label91 = lblGTDate;
                        Label label92 = lblBTDate;
                        Label label93 = lblGCDate;
                        Label label94 = lblDate;
                        Label label95 = lblPFCDate;
                        Brush brush = (lblDDate.Background = Brushes.Yellow);
                        Brush brush3 = (label95.Background = brush);
                        Brush brush5 = (label94.Background = brush3);
                        Brush brush7 = (label93.Background = brush5);
                        Brush brush9 = (label92.Background = brush7);
                        Brush brush11 = (label91.Background = brush9);
                        Brush background = (label90.Background = brush11);
                        label89.Background = background;
                        lblDate.Content = array3[0].Replace("/", "-");
                    }
                }
                else if (recruitByID.Rows[0]["IsSecondFit"] != null && Convert.ToBoolean(recruitByID.Rows[0]["IsSecondFit"]))
                {
                    if (Convert.ToBoolean(recruitByID.Rows[0]["IsSyncedUp"]))
                    {
                        Label label96 = lblMDate;
                        Label label97 = lblshirtsDate;
                        Label label98 = lblGTDate;
                        Label label99 = lblBTDate;
                        Label label100 = lblGCDate;
                        Label label101 = lblDate;
                        Label label102 = lblPFCDate;
                        Brush brush = (lblDDate.Background = Brushes.DeepSkyBlue);
                        Brush brush3 = (label102.Background = brush);
                        Brush brush5 = (label101.Background = brush3);
                        Brush brush7 = (label100.Background = brush5);
                        Brush brush9 = (label99.Background = brush7);
                        Brush brush11 = (label98.Background = brush9);
                        Brush background = (label97.Background = brush11);
                        label96.Background = background;
                        lblDate.Content = array3[0].Replace("/", "-");
                    }
                    else
                    {
                        Label label103 = lblMDate;
                        Label label104 = lblshirtsDate;
                        Label label105 = lblGTDate;
                        Label label106 = lblBTDate;
                        Label label107 = lblGCDate;
                        Label label108 = lblDate;
                        Label label109 = lblPFCDate;
                        Brush brush = (lblDDate.Background = Brushes.Yellow);
                        Brush brush3 = (label109.Background = brush);
                        Brush brush5 = (label108.Background = brush3);
                        Brush brush7 = (label107.Background = brush5);
                        Brush brush9 = (label106.Background = brush7);
                        Brush brush11 = (label105.Background = brush9);
                        Brush background = (label104.Background = brush11);
                        label103.Background = background;
                        lblDate.Content = array3[0].Replace("/", "-");
                    }
                }
                else if (recruitByID.Rows[0]["IsThirdFit"] != null && Convert.ToBoolean(recruitByID.Rows[0]["IsThirdFit"]))
                {
                    if (Convert.ToBoolean(recruitByID.Rows[0]["IsSyncedUp"]))
                    {
                        Label label110 = lblMDate;
                        Label label111 = lblshirtsDate;
                        Label label112 = lblGTDate;
                        Label label113 = lblBTDate;
                        Label label114 = lblGCDate;
                        Label label115 = lblDate;
                        Label label116 = lblPFCDate;
                        Brush brush = (lblDDate.Background = Brushes.Red);
                        Brush brush3 = (label116.Background = brush);
                        Brush brush5 = (label115.Background = brush3);
                        Brush brush7 = (label114.Background = brush5);
                        Brush brush9 = (label113.Background = brush7);
                        Brush brush11 = (label112.Background = brush9);
                        Brush background = (label111.Background = brush11);
                        label110.Background = background;
                        lblDate.Content = array3[0].Replace("/", "-");
                    }
                    else
                    {
                        Label label117 = lblMDate;
                        Label label118 = lblshirtsDate;
                        Label label119 = lblGTDate;
                        Label label120 = lblBTDate;
                        Label label121 = lblGCDate;
                        Label label122 = lblDate;
                        Label label123 = lblPFCDate;
                        Brush brush = (lblDDate.Background = Brushes.DeepSkyBlue);
                        Brush brush3 = (label123.Background = brush);
                        Brush brush5 = (label122.Background = brush3);
                        Brush brush7 = (label121.Background = brush5);
                        Brush brush9 = (label120.Background = brush7);
                        Brush brush11 = (label119.Background = brush9);
                        Brush background = (label118.Background = brush11);
                        label117.Background = background;
                        lblDate.Content = array3[0].Replace("/", "-");
                    }
                }
                else if (recruitByID.Rows[0]["IsFourthFit"] != null && Convert.ToBoolean(recruitByID.Rows[0]["IsFourthFit"]))
                {
                    Label label124 = lblMDate;
                    Label label125 = lblshirtsDate;
                    Label label126 = lblGTDate;
                    Label label127 = lblBTDate;
                    Label label128 = lblGCDate;
                    Label label129 = lblDate;
                    Label label130 = lblPFCDate;
                    Brush brush = (lblDDate.Background = Brushes.Red);
                    Brush brush3 = (label130.Background = brush);
                    Brush brush5 = (label129.Background = brush3);
                    Brush brush7 = (label128.Background = brush5);
                    Brush brush9 = (label127.Background = brush7);
                    Brush brush11 = (label126.Background = brush9);
                    Brush background = (label125.Background = brush11);
                    label124.Background = background;
                    lblDate.Content = array3[0].Replace("/", "-");
                }
                else if (recruitByID.Rows[0]["IsSubsequentFit"] != null && Convert.ToBoolean(recruitByID.Rows[0]["IsSubsequentFit"]))
                {
                    Label label131 = lblMDate;
                    Label label132 = lblshirtsDate;
                    Label label133 = lblGTDate;
                    Label label134 = lblBTDate;
                    Label label135 = lblGCDate;
                    Label label136 = lblDate;
                    Label label137 = lblPFCDate;
                    Brush brush = (lblDDate.Background = Brushes.Red);
                    Brush brush3 = (label137.Background = brush);
                    Brush brush5 = (label136.Background = brush3);
                    Brush brush7 = (label135.Background = brush5);
                    Brush brush9 = (label134.Background = brush7);
                    Brush brush11 = (label133.Background = brush9);
                    Brush background = (label132.Background = brush11);
                    label131.Background = background;
                    lblDate.Content = array3[0].Replace("/", "-");
                }
                else
                {
                    lblDate.Content = "----";
                }
                Label label138 = lblAR;
                Label label139 = lblshirtsAR;
                Label label140 = lblGCAR;
                Label label141 = lblBTAR;
                Label label142 = lblGTAR;
                Label label143 = lblMAR;
                Label label144 = lblPFCAR;
                visibility2 = (lblDAR.Visibility = Visibility.Hidden);
                visibility4 = (label144.Visibility = visibility2);
                visibility6 = (label143.Visibility = visibility4);
                visibility8 = (label142.Visibility = visibility6);
                visibility10 = (label141.Visibility = visibility8);
                visibility12 = (label140.Visibility = visibility10);
                visibility14 = (label139.Visibility = visibility12);
                label138.Visibility = visibility14;
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
            }
        }

        private void SetCurrentTab(string btnNam)
        {
            if (btnNam.Contains("wcb_"))
            {
                TiBlueCoat.IsSelected = true;
                TiBlueCoat.Style = (Style)FindResource("BlueCoatTabItemStyleTick");
            }
            else if (btnNam.Contains("wc_"))
            {
                TiBlueCoat.IsSelected = true;
                TiBlueCoat.Style = (Style)FindResource("BlueCoatTabItemStyleTick");
            }
            else if (btnNam.Contains("ws_"))
            {
                tiShirts.IsSelected = true;
                tiShirts.Style = (Style)FindResource("BlueShirtsTabItemStyleTick");
            }
            else if (btnNam.Contains("wskb_"))
            {
                tiBlueTrou.IsSelected = true;
                tiBlueTrou.Style = (Style)FindResource("SkirtsTabItemStyleTick");
            }
            else if (btnNam.Contains("wslb_"))
            {
                tiGreenTrou.IsSelected = true;
                tiGreenTrou.Style = (Style)FindResource("BlueSlacksTabItemStyleTick");
            }
            else if (btn.Name.ToLower().Contains("more_"))
            {
                tiMore.IsSelected = true;
                tiMore.Style = (Style)FindResource("MoreTabItemStyleTick");
            }
            else if (btn.Name.ToLower().Contains("dm_"))
            {
                tiDM.IsSelected = true;
                tiDM.Style = (Style)FindResource("DMTabItemStyleTick");
            }
            else if (btn.Name.ToLower().Contains("pfc_"))
            {
                tiPFC.IsSelected = true;
                tiPFC.Style = (Style)FindResource("PFCTabItemStyleTick");
            }
        }

        private void CheckAndEnableDMOptions()
        {
            List<string> list = new List<string>();
            List<int> list2 = new List<int>();
            List<int> list3 = new List<int>();
            List<int> list4 = new List<int>();
            List<int> list5 = new List<int>();
            DataTable dMButtonData = SBDataAccess.GetDMButtonData(Login.connectionString, 3);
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
            try
            {
                inTabProcess = true;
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
                if (btn.Name.ToLower().Contains("wcb_"))
                {
                    TiBlueCoat.IsSelected = true;
                }
                else if (btn.Name.ToLower().Contains("ws_"))
                {
                    tiShirts.IsSelected = true;
                }
                else if (btn.Name.ToLower().Contains("wsk_"))
                {
                    tiBlueTrou.IsSelected = true;
                }
                else if (btn.Name.ToLower().Contains("wsl_"))
                {
                    tiGreenTrou.IsSelected = true;
                }
                else if (btn.Name.ToLower().Contains("more_"))
                {
                    tiMore.IsSelected = true;
                }
                Subtract(lbl, btn);
                lbl.Content = SleeveValue;
                num = 0;
                foreach (KeyValuePair<string, int> item in dicButtonCount)
                {
                    if (btn.Name.ToLower().Contains("wcb_"))
                    {
                        if (item.Key.ToLower().Contains("wcb_") && item.Value != 0)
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
                    else if (btn.Name.ToLower().Contains("wslb_"))
                    {
                        if (item.Key.ToLower().Contains("wslb_") && item.Value != 0)
                        {
                            num += item.Value;
                        }
                    }
                    else if (btn.Name.ToLower().Contains("wskb_"))
                    {
                        if (item.Key.ToLower().Contains("wskb_") && item.Value != 0)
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
                    else if (btn.Name.ToLower().Contains("pfc_") && item.Key.ToLower().Contains("pfc_") && item.Value != 0)
                    {
                        num += item.Value;
                    }
                }
                if (btn.Name.ToLower().Contains("wcb_") && num == 0)
                {
                    TiBlueCoat.Style = (Style)FindResource("BlueCoatTabItemStyle");
                }
                else if (btn.Name.ToLower().Contains("ws_") && num == 0)
                {
                    tiShirts.Style = (Style)FindResource("BlueShirtsTabItemStyle");
                }
                else if (btn.Name.ToLower().Contains("wskb_") && num == 0)
                {
                    tiBlueTrou.Style = (Style)FindResource("SkirtsTabItemStyle");
                }
                else if (btn.Name.ToLower().Contains("wslb_") && num == 0)
                {
                    tiGreenTrou.Style = (Style)FindResource("BlueSlacksTabItemStyle");
                }
                else if (btn.Name.ToLower().Contains("more_") && num == 0)
                {
                    tiMore.Style = (Style)FindResource("MoreTabItemStyle");
                }
                else if (btn.Name.ToLower().Contains("dm_") && num == 0)
                {
                    tiDM.Style = (Style)FindResource("DMTabItemStyle");
                }
                else if (btn.Name.ToLower().Contains("pfc_") && num == 0)
                {
                    tiPFC.Style = (Style)FindResource("PFCTabItemStyle");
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
                    grdBTMeasurementItems.Children.Clear();
                    grdBTMeasurementItems.RowDefinitions.Clear();
                    tiBlueTrou.Style = (Style)FindResource("SkirtsTabItemStyle");
                    grdGTMeasurementItems.Children.Clear();
                    grdGTMeasurementItems.RowDefinitions.Clear();
                    tiGreenTrou.Style = (Style)FindResource("BlueSlacksTabItemStyle");
                    grdshirtsMeasurementItems.Children.Clear();
                    grdshirtsMeasurementItems.RowDefinitions.Clear();
                    tiShirts.Style = (Style)FindResource("BlueShirtsTabItemStyle");
                    grdMoreMeasurementItems.Children.Clear();
                    grdMoreMeasurementItems.RowDefinitions.Clear();
                    tiMore.Style = (Style)FindResource("MoreTabItemStyle");
                    isReset = true;
                    GetBCItems(11, grdMeasurementItems, TiBlueCoat);
                    GetBCItems(15, grdBTMeasurementItems, tiBlueTrou);
                    GetBCItems(13, grdGTMeasurementItems, tiGreenTrou);
                    GetBCItems(5, grdMoreMeasurementItems, tiMore);
                    GetBCItems(6, grdshirtsMeasurementItems, tiShirts);
                    GetDMPFCItems(Dress.DM, grdDMMeasurementItems, tiDM);
                    GetDMPFCItems(Dress.PFC, grdPFCMeasurementItems, tiPFC);
                    TiBlueCoat.IsSelected = true;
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
                if (tiDM != null && (TiBlueCoat.IsSelected || TiGreencoat.IsSelected || tiPFC.IsSelected || tiShirts.IsSelected || tiMore.IsSelected || tiBlueTrou.IsSelected || tiPFC.IsSelected || tiGreenTrou.IsSelected) && !tiDM.IsSelected)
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
    }
}
