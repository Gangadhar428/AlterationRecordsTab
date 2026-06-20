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
    /// Interaction logic for RTRWomen.xaml
    /// </summary>
    public partial class RTRWomen : Window, IComponentConnector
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

        public RTRWomen()
        {
            InitializeComponent();
            base.SourceInitialized += Window1_SourceInitialized;
            int dressid = Verify.Dressid;
            inTabProcess = true;
            try
            {
                dtSchools = SBDataAccess.GetMeasurements(Login.connectionString, 0, 7);
                dtAttributes = SBDataAccess.GetRecruitByID(Login.connectionString, recruitID);
                dicRecruitValues = SBDataAccess.GetRecruitDetails1(Login.connectionString, recruitID);
                dicDMMeasurements = SBDataAccess.GetDMMeasurements(Login.connectionString, recruitID, 7);
                dicPFCMeasurements = SBDataAccess.GetPFCMeasurements(Login.connectionString, recruitID, 7);
                BindRecruitDetails();
                GetPlusMinus();
                TabItem tiGreencoat = TiGreencoat;
                TabItem tabItem = tiBlueTrou;
                TabItem tabItem2 = tiGreenTrou;
                bool flag2 = (tiMore.IsEnabled = true);
                bool flag4 = (tabItem2.IsEnabled = flag2);
                bool isEnabled = (tabItem.IsEnabled = flag4);
                tiGreencoat.IsEnabled = isEnabled;
                GetBCItems(11, grdMeasurementItems, TiBlueCoat);
                GetBCItems(12, grdGCMeasurementItems, TiGreencoat);
                GetBCItems(13, grdBTMeasurementItems, tiBlueTrou);
                GetBCItems(14, grdGTMeasurementItems, tiGreenTrou);
                GetBCItems(5, grdMoreMeasurementItems, tiMore);
                GetBCItems(4, grdCamMeasurementItems, tiCam);
                GetBCItems(15, grdBSMeasurementItems, tiBlackSkirt);
                GetBCItems(16, grdGSMeasurementItems, tiGreenskirts);
                GetBCItems(6, grdshirtsMeasurementItems, tiShirts);
                GetDMPFCItems(Dress.DM, grdDMMeasurementItems, tiDM);
                GetDMPFCItems(Dress.PFC, grdPFCMeasurementItems, tiPFC);
                CheckAndEnableDMOptions();
                if (dressid > 0)
                {
                    switch (dressid)
                    {
                        case 11:
                            TiBlueCoat.IsSelected = true;
                            break;
                        case 12:
                            TiGreencoat.IsSelected = true;
                            break;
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
                        case 7:
                        case 8:
                        case 9:
                        case 10:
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
                    bitmapImage.UriSource = new Uri(path + "/Images/5Rows_Button_White_" + GetColor(btn, "W") + ".png", UriKind.Absolute);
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
            if (text.IndexOf("wslg_") >= 0 || text.IndexOf("wcg_") >= 0 || text.IndexOf("wskg_") >= 0)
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
                        SleeveValue = Util.CInt(SleeveValue) + 1;
                    }
                    else
                    {
                        if (num != 0)
                        {
                            return;
                        }
                        SleeveValue = Util.CInt(SleeveValue) + 1;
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
                    if (btn.Name.ToLower().IndexOf("wcb_btnpfcbutton") <= -1 && btn.Name.ToLower().IndexOf("wcg_btnpfcbutton") <= -1)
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
                if (btn.Name.ToLower().IndexOf("wcb_btnpfcbutton") > -1 || btn.Name.ToLower().IndexOf("wcg_btnpfcbutton") > -1)
                {
                    int num3 = Util.CInt(SleeveValue);
                    if (SleeveValue > 0)
                    {
                        GetButton(grdGCMeasurementItems, 1, "wcg_btnpfcbutton");
                        GetButton(grdMeasurementItems, 1, "wcb_btnpfcbutton");
                    }
                }
                else if (btn.Name.ToLower().IndexOf("wcb_btnhooks") > -1)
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
                else if (btn.Name.ToLower().IndexOf("wcb_btnshoulders") > -1)
                {
                    if (SleeveValue > 0)
                    {
                        GetButton(grdMeasurementItems, SleeveValue, "wcb_btnshoulderpadding");
                    }
                }
                else if (btn.Name.ToLower().IndexOf("pfc_btn") > -1 && SleeveValue > 0 && num2 == 0)
                {
                    if (btn.Name.ToLower().IndexOf("bluecoat") == -1)
                    {
                        GetButton(grdPFCMeasurementItems, 1, "pfc_btnbluecoat");
                    }
                    if (btn.Name.ToLower().IndexOf("greencoat") == -1)
                    {
                        GetButton(grdPFCMeasurementItems, 1, "pfc_btngreencoat");
                    }
                    if (btn.Name.ToLower().IndexOf("lskhaki") == -1)
                    {
                        GetButton(grdPFCMeasurementItems, 2, "pfc_btnlskhaki");
                    }
                    if (btn.Name.ToLower().IndexOf("sskhaki") == -1)
                    {
                        GetButton(grdPFCMeasurementItems, 3, "pfc_btnsskhaki");
                    }
                }
                //Added By Gangadhar on 03/20/2025 Start
                else if (btn.Name.ToLower().IndexOf("wcb_btndarts") > -1 && SleeveValue > 0)
                {
                    GetButton(grdMeasurementItems, 0, "wcb_btnadjustfrontpanel");
                }
                else if (btn.Name.ToLower().IndexOf("wcg_btndarts") > -1 && SleeveValue > 0)
                {
                    GetButton(grdGCMeasurementItems, 0, "wcg_btnadjustfrontpanel");
                }
                else if (btn.Name.ToLower().IndexOf("wslb_btnwaist") > -1 && SleeveValue > 0)
                {
                    GetButton(grdBTMeasurementItems, 1, "wslb_btnhips");
                }
                //Added By Gangadhar on 03/20/2025 End

                //Added By Gangadhar on 07/05/2025 Start
                else if (btn.Name.ToLower().IndexOf("wslb_btnwaist") > -1 && SleeveValue > 0)
                {
                    GetButton(grdBTMeasurementItems, SleeveValue, "wslb_btnhips");
                }
                else if (btn.Name.ToLower().IndexOf("wslg_btnwaist") > -1 && SleeveValue > 0)
                {
                    GetButton(grdGTMeasurementItems, SleeveValue, "wslg_btnhips");
                }
                //else if (btn.Name.ToLower().IndexOf("pfc_btnbluecoat") > -1 && SleeveValue > 0)
                //{
                //    GetButton(grdPFCMeasurementItems, 1, "pfc_btngreencoat");
                //    GetButton(grdPFCMeasurementItems, 3, "pfc_btnsskhaki");
                //    GetButton(grdPFCMeasurementItems, 2, "pfc_btnlskhaki");
                //}
                //Added By Gangadhar on 07/05/2025 End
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
                        ClearDMData("dm_btn57");
                        ClearDMData("dm_btn58");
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
                if (btn.Name.ToLower().IndexOf("57") > 0 || btn.Name.ToLower().IndexOf("58") > 0)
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
                    if (btn.Name.ToLower().IndexOf("57") > 0)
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
                    if (button2.Name.ToLower().IndexOf("btnskirt") > 0 && num6 == 1)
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
            else if (name.Contains("wcg_"))
            {
                TiGreencoat.Style = (Style)FindResource("GreenCoatTabItemStyle");
            }
            else if (name.Contains("wskb_"))
            {
                tiBlackSkirt.Style = (Style)FindResource("SkirtsTabItemStyle");
            }
            else if (name.Contains("wslg_"))
            {
                tiGreenTrou.Style = (Style)FindResource("SlacksTabItemStyle");
            }
            else if (name.Contains("wslb_"))
            {
                tiBlueTrou.Style = (Style)FindResource("BlueSlacksTabItemStyle");
            }
            else if (name.Contains("wskg_"))
            {
                tiGreenskirts.Style = (Style)FindResource("GreenSkirtsTabItemStyle");
            }
            else if (name.Contains("ws_"))
            {
                tiShirts.Style = (Style)FindResource("BlueShirtsTabItemStyle");
            }
            else if (name.Contains("wsk_"))
            {
                tiBlueTrou.Style = (Style)FindResource("BlueSlacksTabItemStyle");
            }
            else if (name.Contains("wsl_"))
            {
                tiShirts.Style = (Style)FindResource("SlacksTabItemStyle");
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
            try
            {
                switch ((Dress)Convert.ToInt32(name.ToLower().Replace("dm_btn", "")))
                {
                    case Dress.WomenDressBlueCoat:
                        return grdMeasurementItems;
                    case Dress.WomenDressGreenCoat:
                        return grdGCMeasurementItems;
                    case Dress.WomensBlueSlacks:
                        return grdBTMeasurementItems;
                    case Dress.WomensGreenSlacks:
                        return grdGTMeasurementItems;
                    case Dress.WomensBlueSkirt:
                        return grdBSMeasurementItems;
                    case Dress.WomensGreenSkirt:
                        return grdBSMeasurementItems;
                    case Dress.Shirts:
                        return grdshirtsMeasurementItems;
                    case Dress.Skirt:
                    case Dress.Slacks:
                    case Dress.BlueTrousers:
                    case Dress.GreenTrousers:
                        break;
                }
            }
            catch
            {
            }
            return null;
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
                SleeveValue = Util.CInt(lbl.Content);
                if (SleeveValue > 0)
                {
                    SleeveValue = Util.CInt(SleeveValue) - 1;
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
                    if (btn.Name.ToLower().IndexOf("wcb_btnpfcbutton") > -1)
                    {
                        imgPFC.Visibility = Visibility.Hidden;
                        imgGCPFC.Visibility = Visibility.Hidden;
                    }
                    else if (btn.Name.ToLower().IndexOf("wcg_btnpfcbutton") > -1)
                    {
                        imgGCPFC.Visibility = Visibility.Hidden;
                        imgPFC.Visibility = Visibility.Hidden;
                    }
                }
                if (btn.Name.ToLower().IndexOf("wcb_btnpfcbutton") > -1 || btn.Name.ToLower().IndexOf("wcg_btnpfcbutton") > -1)
                {
                    int num = Util.CInt(SleeveValue);
                    if (SleeveValue == 0)
                    {
                        GetButton(grdGCMeasurementItems, SleeveValue, "wcg_btnpfcbutton");
                        GetButton(grdMeasurementItems, SleeveValue, "wcb_btnpfcbutton");
                    }
                    else if (SleeveValue > 0)
                    {
                        GetButton(grdGCMeasurementItems, SleeveValue, "wcg_btnpfcbutton");
                        GetButton(grdMeasurementItems, SleeveValue, "wcb_btnpfcbutton");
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
                int num3 = Util.CInt(defaultView.Count);
                if (num3 > 0)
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
                            Ti.Style = (Style)FindResource("GreenCoatTabItemStyle");
                            break;
                        case "tibluetrou":
                            Ti.Style = (Style)FindResource("BlueSlacksDisabledTabItemStyle");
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
                            Ti.Style = (Style)FindResource("SkirtsDisabledTabItemStyle");
                            break;
                    }
                }
                int b = Util.CInt(grdName.ColumnDefinitions.Count);
                int num4 = 0;
                int result = 0;
                num4 = Math.DivRem(num3, b, out result);
                int num5 = num4;
                if (result > 0)
                {
                    num5 = num4 + 1;
                }
                grdName.Height = num5 * 110 + num5 * 2;
                grdName.VerticalAlignment = VerticalAlignment.Top;
                for (int j = 0; j < num5; j++)
                {
                    string text = "";
                    RowDefinition value = new RowDefinition();
                    grdName.RowDefinitions.Add(value);
                    for (int k = 0; k < grdName.ColumnDefinitions.Count; k++)
                    {
                        if (num3 == num2)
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
                                int num6 = Util.CInt(defaultView[num2]["DefaultValue"]);
                                if (num6 > 0)
                                {
                                    label2.Content = num6.ToString();
                                    if (!dicButtonCount.Keys.Contains(text2))
                                    {
                                        dicButtonCount.Add(text2, num6);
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
                                        Ti.Style = (Style)FindResource("GreenCoatTabItemStyleTick");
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
                                    case "ticam":
                                        Ti.Style = (Style)FindResource("CamTabItemStyleTick");
                                        Ti.IsSelected = false;
                                        break;
                                    case "timore":
                                        Ti.Style = (Style)FindResource("MoreTabItemStyleTick");
                                        Ti.IsSelected = false;
                                        break;
                                    case "tishirts":
                                        Ti.Style = (Style)FindResource("BlueShirtsTabItemStyleTick");
                                        Ti.IsSelected = false;
                                        break;
                                    case "tiblackskirt":
                                        Ti.Style = (Style)FindResource("SkirtsTabItemStyleTick");
                                        break;
                                    case "tigreenskirts":
                                        Ti.Style = (Style)FindResource("GreenSkirtsTabItemStyleTick");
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
                DataTable dMButtonData = SBDataAccess.GetDMButtonData(Login.connectionString, 7);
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
                            dataTable = SBDataAccess.GetSizeList(Login.connectionString, list2[i], 7);
                        }
                        else
                        {
                            comboBox.Name = "DM_COM_LENGTH_" + list2[i];
                            dataTable = SBDataAccess.GetLengthList(Login.connectionString, list2[i], 7);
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
            DataTable chevlonData = SBDataAccess.GetChevlonData(Login.connectionString, 7);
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
                            if (dtAttributes.Rows[0]["LastModifiedDate"].ToString() == "" && dtAttributes.Rows[0]["IsMeasured"].ToString() == "False" && Util.CInt(label4.Content) > 0)
                            {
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
                DataTable abbrivations = SBDataAccess.GetAbbrivations(Login.connectionString, 7);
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
                    abbrivations.DefaultView.RowFilter = string.Concat("DressID =", row["DressID"], "AND SchoolID =7");
                    defaultView = abbrivations.DefaultView;
                    if (row["DressID"].ToString() == 5.ToString())
                    {
                        defaultView.Delete(8);
                    }
                    switch (row["DressID"].ToString())
                    {
                        case "6":
                            grid = grdshirtsMeasurementItems;
                            break;
                        case "7":
                            grid = grdBTMeasurementItems;
                            break;
                        case "8":
                            grid = grdGTMeasurementItems;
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
                        case "15":
                            grid = grdBSMeasurementItems;
                            break;
                        case "16":
                            grid = grdGSMeasurementItems;
                            break;
                        case "11":
                            grid = grdMeasurementItems;
                            break;
                        case "12":
                            grid = grdGCMeasurementItems;
                            break;
                        case "4":
                            grid = grdCamMeasurementItems;
                            break;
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
                DataTable dMButtonData = SBDataAccess.GetDMButtonData(Login.connectionString, 7);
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
                DataTable chevlonData = SBDataAccess.GetChevlonData(Login.connectionString, 7);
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
                    num7 = SBDataAccess.InsertMeasurements(Login.connectionString, dictionary, recruitID, txtNotes.Text.Replace("'", "''"), Login.tailorID, 7, Login.UserID);
                    int num9 = SBDataAccess.InsertMeasurementsDM(Login.connectionString, dictionary2, recruitID, txtNotes.Text.Replace("'", "''"), Login.tailorID, 7, Login.UserID);
                    int num10 = SBDataAccess.InsertMeasurementsPFC(Login.connectionString, dictionary3, recruitID, txtNotes.Text.Replace("'", "''"), Login.tailorID, 7, Login.UserID);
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
                Label label2 = lblBSName;
                Label label3 = lblGSName;
                Label label4 = lblBTName;
                Label label5 = lblGTName;
                Label label6 = lblCamName;
                Label label7 = lblshirtsName;
                Label label8 = lblGCoatName;
                Label label9 = lblBTName;
                Label label10 = lblGTName;
                Label label11 = lblMName;
                Label label12 = lblDName;
                object obj2 = (lblPFCName.Content = recruitByID.Rows[0]["RecruitName"]);
                object obj4 = (label12.Content = obj2);
                object obj6 = (label11.Content = obj4);
                object obj8 = (label10.Content = obj6);
                object obj10 = (label9.Content = obj8);
                object obj12 = (label8.Content = obj10);
                object obj14 = (label7.Content = obj12);
                object obj16 = (label6.Content = obj14);
                object obj18 = (label5.Content = obj16);
                object obj20 = (label4.Content = obj18);
                object obj22 = (label3.Content = obj20);
                object content = (label2.Content = obj22);
                label.Content = content;
                Label label13 = lblID;
                Label label14 = lblBSID;
                Label label15 = lblGSID;
                Label label16 = lblGTID;
                Label label17 = lblBTID;
                Label label18 = lblCamID;
                Label label19 = lblshirtsID;
                Label label20 = lblGCoatID;
                Label label21 = lblBTID;
                Label label22 = lblGTID;
                Label label23 = lblMID;
                Label label24 = lblDID;
                obj2 = (lblPFCID.Content = recruitByID.Rows[0]["SSN"].ToString().Substring(recruitByID.Rows[0]["SSN"].ToString().Trim().Length - 4, 4));
                obj4 = (label24.Content = obj2);
                obj6 = (label23.Content = obj4);
                obj8 = (label22.Content = obj6);
                obj10 = (label21.Content = obj8);
                obj12 = (label20.Content = obj10);
                obj14 = (label19.Content = obj12);
                obj16 = (label18.Content = obj14);
                obj18 = (label17.Content = obj16);
                obj20 = (label16.Content = obj18);
                obj22 = (label15.Content = obj20);
                content = (label14.Content = obj22);
                label13.Content = content;
                Label label25 = lblNum;
                Label label26 = lblBSNum;
                Label label27 = lblGSNum;
                Label label28 = lblBTNum;
                Label label29 = lblGTNum;
                Label label30 = lblCamNum;
                Label label31 = lblshirtsNum;
                Label label32 = lblGCoatNum;
                Label label33 = lblBTNum;
                Label label34 = lblGTNum;
                Label label35 = lblMNum;
                Label label36 = lblDNum;
                obj2 = (lblPFCNum.Content = "PLT " + text);
                obj4 = (label36.Content = obj2);
                obj6 = (label35.Content = obj4);
                obj8 = (label34.Content = obj6);
                obj10 = (label33.Content = obj8);
                obj12 = (label32.Content = obj10);
                obj14 = (label31.Content = obj12);
                obj16 = (label30.Content = obj14);
                obj18 = (label29.Content = obj16);
                obj20 = (label28.Content = obj18);
                obj22 = (label27.Content = obj20);
                content = (label26.Content = obj22);
                label25.Content = content;
                Label label37 = lblDate;
                Label label38 = lblBSDate;
                Label label39 = lblGSDate;
                Label label40 = lblBTDate;
                Label label41 = lblGTDate;
                Label label42 = lblCamDate;
                Label label43 = lblshirtsDate;
                Label label44 = lblGCDate;
                Label label45 = lblBTDate;
                Label label46 = lblGTDate;
                Label label47 = lblMDate;
                Label label48 = lblDDate;
                Visibility visibility2 = (lblPFCDate.Visibility = Visibility.Hidden);
                Visibility visibility4 = (label48.Visibility = visibility2);
                Visibility visibility6 = (label47.Visibility = visibility4);
                Visibility visibility8 = (label46.Visibility = visibility6);
                Visibility visibility10 = (label45.Visibility = visibility8);
                Visibility visibility12 = (label44.Visibility = visibility10);
                Visibility visibility14 = (label43.Visibility = visibility12);
                Visibility visibility16 = (label42.Visibility = visibility14);
                Visibility visibility18 = (label41.Visibility = visibility16);
                Visibility visibility20 = (label40.Visibility = visibility18);
                Visibility visibility22 = (label39.Visibility = visibility20);
                Visibility visibility24 = (label38.Visibility = visibility22);
                label37.Visibility = visibility24;
                Label label49 = lblSe;
                Label label50 = lblBSSe;
                Label label51 = lblGSSe;
                Label label52 = lblBTSe;
                Label label53 = lblGTSe;
                Label label54 = lblCamSe;
                Label label55 = lblshirtsSe;
                Label label56 = lblGCSe;
                Label label57 = lblBTSe;
                Label label58 = lblGTSe;
                Label label59 = lblMSe;
                Label label60 = lblDSe;
                visibility2 = (lblPFCSe.Visibility = Visibility.Hidden);
                visibility4 = (label60.Visibility = visibility2);
                visibility6 = (label59.Visibility = visibility4);
                visibility8 = (label58.Visibility = visibility6);
                visibility10 = (label57.Visibility = visibility8);
                visibility12 = (label56.Visibility = visibility10);
                visibility14 = (label55.Visibility = visibility12);
                visibility16 = (label54.Visibility = visibility14);
                visibility18 = (label53.Visibility = visibility16);
                visibility20 = (label52.Visibility = visibility18);
                visibility22 = (label51.Visibility = visibility20);
                visibility24 = (label50.Visibility = visibility22);
                label49.Visibility = visibility24;
                if (recruitByID.Rows[0]["LastModifiedDate"].ToString() == "" || recruitByID.Rows[0]["LastModifiedDate"] == null)
                {
                    Label label61 = lblDate;
                    Label label62 = lblBSDate;
                    Label label63 = lblGSDate;
                    Label label64 = lblBTDate;
                    Label label65 = lblGTDate;
                    Label label66 = lblCamDate;
                    Label label67 = lblshirtsDate;
                    Label label68 = lblGCDate;
                    Label label69 = lblBTDate;
                    Label label70 = lblGTDate;
                    Label label71 = lblMDate;
                    Label label72 = lblDDate;
                    visibility2 = (lblPFCDate.Visibility = Visibility.Hidden);
                    visibility4 = (label72.Visibility = visibility2);
                    visibility6 = (label71.Visibility = visibility4);
                    visibility8 = (label70.Visibility = visibility6);
                    visibility10 = (label69.Visibility = visibility8);
                    visibility12 = (label68.Visibility = visibility10);
                    visibility14 = (label67.Visibility = visibility12);
                    visibility16 = (label66.Visibility = visibility14);
                    visibility18 = (label65.Visibility = visibility16);
                    visibility20 = (label64.Visibility = visibility18);
                    visibility22 = (label63.Visibility = visibility20);
                    visibility24 = (label62.Visibility = visibility22);
                    label61.Visibility = visibility24;
                    Label label73 = lblSe;
                    Label label74 = lblBSSe;
                    Label label75 = lblGSSe;
                    Label label76 = lblBTSe;
                    Label label77 = lblGTSe;
                    Label label78 = lblCamSe;
                    Label label79 = lblshirtsSe;
                    Label label80 = lblGCSe;
                    Label label81 = lblBTSe;
                    Label label82 = lblGTSe;
                    Label label83 = lblMSe;
                    Label label84 = lblDSe;
                    visibility2 = (lblPFCSe.Visibility = Visibility.Hidden);
                    visibility4 = (label84.Visibility = visibility2);
                    visibility6 = (label83.Visibility = visibility4);
                    visibility8 = (label82.Visibility = visibility6);
                    visibility10 = (label81.Visibility = visibility8);
                    visibility12 = (label80.Visibility = visibility10);
                    visibility14 = (label79.Visibility = visibility12);
                    visibility16 = (label78.Visibility = visibility14);
                    visibility18 = (label77.Visibility = visibility16);
                    visibility20 = (label76.Visibility = visibility18);
                    visibility22 = (label75.Visibility = visibility20);
                    visibility24 = (label74.Visibility = visibility22);
                    label73.Visibility = visibility24;
                }
                else if (recruitByID.Rows[0]["IsSyncedUp"].ToString() == "True")
                {
                    string[] array = recruitByID.Rows[0]["LastModifiedDate"].ToString().Split(' ');
                    Label label85 = lblDate;
                    Label label86 = lblBSDate;
                    Label label87 = lblGSDate;
                    Label label88 = lblBTDate;
                    Label label89 = lblGTDate;
                    Label label90 = lblCamDate;
                    Label label91 = lblshirtsDate;
                    Label label92 = lblGCDate;
                    Label label93 = lblBTDate;
                    Label label94 = lblGTDate;
                    Label label95 = lblMDate;
                    Label label96 = lblDDate;
                    visibility2 = (lblPFCDate.Visibility = Visibility.Visible);
                    visibility4 = (label96.Visibility = visibility2);
                    visibility6 = (label95.Visibility = visibility4);
                    visibility8 = (label94.Visibility = visibility6);
                    visibility10 = (label93.Visibility = visibility8);
                    visibility12 = (label92.Visibility = visibility10);
                    visibility14 = (label91.Visibility = visibility12);
                    visibility16 = (label90.Visibility = visibility14);
                    visibility18 = (label89.Visibility = visibility16);
                    visibility20 = (label88.Visibility = visibility18);
                    visibility22 = (label87.Visibility = visibility20);
                    visibility24 = (label86.Visibility = visibility22);
                    label85.Visibility = visibility24;
                    Label label97 = lblSe;
                    Label label98 = lblBSSe;
                    Label label99 = lblGSSe;
                    Label label100 = lblBTSe;
                    Label label101 = lblGTSe;
                    Label label102 = lblCamSe;
                    Label label103 = lblshirtsSe;
                    Label label104 = lblGCSe;
                    Label label105 = lblBTSe;
                    Label label106 = lblGTSe;
                    Label label107 = lblMSe;
                    Label label108 = lblDSe;
                    visibility2 = (lblPFCSe.Visibility = Visibility.Visible);
                    visibility4 = (label108.Visibility = visibility2);
                    visibility6 = (label107.Visibility = visibility4);
                    visibility8 = (label106.Visibility = visibility6);
                    visibility10 = (label105.Visibility = visibility8);
                    visibility12 = (label104.Visibility = visibility10);
                    visibility14 = (label103.Visibility = visibility12);
                    visibility16 = (label102.Visibility = visibility14);
                    visibility18 = (label101.Visibility = visibility16);
                    visibility20 = (label100.Visibility = visibility18);
                    visibility22 = (label99.Visibility = visibility20);
                    visibility24 = (label98.Visibility = visibility22);
                    label97.Visibility = visibility24;
                    Label label109 = lblDate;
                    Label label110 = lblBSDate;
                    Label label111 = lblGSDate;
                    Label label112 = lblBTDate;
                    Label label113 = lblGTDate;
                    Label label114 = lblCamDate;
                    Label label115 = lblshirtsDate;
                    Label label116 = lblGCDate;
                    Label label117 = lblBTDate;
                    Label label118 = lblGTDate;
                    Label label119 = lblMDate;
                    Label label120 = lblDDate;
                    obj2 = (lblPFCDate.Content = array[0].Replace("/", "-"));
                    obj4 = (label120.Content = obj2);
                    obj6 = (label119.Content = obj4);
                    obj8 = (label118.Content = obj6);
                    obj10 = (label117.Content = obj8);
                    obj12 = (label116.Content = obj10);
                    obj14 = (label115.Content = obj12);
                    obj16 = (label114.Content = obj14);
                    obj18 = (label113.Content = obj16);
                    obj20 = (label112.Content = obj18);
                    obj22 = (label111.Content = obj20);
                    content = (label110.Content = obj22);
                    label109.Content = content;
                }
                else
                {
                    string[] array2 = recruitByID.Rows[0]["LastModifiedDate"].ToString().Split(' ');
                    Label label121 = lblDate;
                    Label label122 = lblBSDate;
                    Label label123 = lblGSDate;
                    Label label124 = lblshirtsDate;
                    Label label125 = lblGCDate;
                    Label label126 = lblBTDate;
                    Label label127 = lblGTDate;
                    Label label128 = lblMDate;
                    Label label129 = lblDDate;
                    visibility8 = (lblPFCDate.Visibility = Visibility.Visible);
                    visibility10 = (label129.Visibility = visibility8);
                    visibility12 = (label128.Visibility = visibility10);
                    visibility14 = (label127.Visibility = visibility12);
                    visibility16 = (label126.Visibility = visibility14);
                    visibility18 = (label125.Visibility = visibility16);
                    visibility20 = (label124.Visibility = visibility18);
                    visibility22 = (label123.Visibility = visibility20);
                    visibility24 = (label122.Visibility = visibility22);
                    label121.Visibility = visibility24;
                    Label label130 = lblSe;
                    Label label131 = lblBSSe;
                    Label label132 = lblGSSe;
                    Label label133 = lblshirtsSe;
                    Label label134 = lblCamSe;
                    Label label135 = lblGCSe;
                    Label label136 = lblBTSe;
                    Label label137 = lblGTSe;
                    Label label138 = lblMSe;
                    Label label139 = lblDSe;
                    visibility6 = (lblPFCSe.Visibility = Visibility.Visible);
                    visibility8 = (label139.Visibility = visibility6);
                    visibility10 = (label138.Visibility = visibility8);
                    visibility12 = (label137.Visibility = visibility10);
                    visibility14 = (label136.Visibility = visibility12);
                    visibility16 = (label135.Visibility = visibility14);
                    visibility18 = (label134.Visibility = visibility16);
                    visibility20 = (label133.Visibility = visibility18);
                    visibility22 = (label132.Visibility = visibility20);
                    visibility24 = (label131.Visibility = visibility22);
                    label130.Visibility = visibility24;
                    Label label140 = lblDate;
                    Label label141 = lblBSDate;
                    Label label142 = lblGSDate;
                    Label label143 = lblshirtsDate;
                    Label label144 = lblGCDate;
                    Label label145 = lblCamDate;
                    Label label146 = lblBTDate;
                    Label label147 = lblGTDate;
                    Label label148 = lblMDate;
                    Label label149 = lblDDate;
                    obj6 = (lblPFCDate.Content = array2[0].Replace("/", "-"));
                    obj8 = (label149.Content = obj6);
                    obj10 = (label148.Content = obj8);
                    obj12 = (label147.Content = obj10);
                    obj14 = (label146.Content = obj12);
                    obj16 = (label145.Content = obj14);
                    obj18 = (label144.Content = obj16);
                    obj20 = (label143.Content = obj18);
                    obj22 = (label142.Content = obj20);
                    content = (label141.Content = obj22);
                    label140.Content = content;
                }
                string[] array3 = recruitByID.Rows[0]["LastModifiedDate"].ToString().Split(' ');
                if (recruitByID.Rows[0]["IsFirstFit"] != null && Convert.ToBoolean(recruitByID.Rows[0]["IsFirstFit"]) && Convert.ToBoolean(recruitByID.Rows[0]["IsSyncedUp"]))
                {
                    if (Convert.ToBoolean(recruitByID.Rows[0]["IsSyncedUp"]))
                    {
                        Label label150 = lblshirtsDate;
                        Label label151 = lblCamDate;
                        Label label152 = lblBSDate;
                        Label label153 = lblGSDate;
                        Label label154 = lblBSDate;
                        Label label155 = lblGCDate;
                        Label label156 = lblMDate;
                        Label label157 = lblGTDate;
                        Label label158 = lblBTDate;
                        Label label159 = lblGCDate;
                        Label label160 = lblCamDate;
                        Label label161 = lblDate;
                        Label label162 = lblDDate;
                        Brush brush = (lblPFCDate.Background = Brushes.Yellow);
                        Brush brush3 = (label162.Background = brush);
                        Brush brush5 = (label161.Background = brush3);
                        Brush brush7 = (label160.Background = brush5);
                        Brush brush9 = (label159.Background = brush7);
                        Brush brush11 = (label158.Background = brush9);
                        Brush brush13 = (label157.Background = brush11);
                        Brush brush15 = (label156.Background = brush13);
                        Brush brush17 = (label155.Background = brush15);
                        Brush brush19 = (label154.Background = brush17);
                        Brush brush21 = (label153.Background = brush19);
                        Brush brush23 = (label152.Background = brush21);
                        Brush background = (label151.Background = brush23);
                        label150.Background = background;
                        Label label163 = lblshirtsDate;
                        Label label164 = lblCamDate;
                        Label label165 = lblBSDate;
                        Label label166 = lblGSDate;
                        Label label167 = lblBSDate;
                        Label label168 = lblGCDate;
                        Label label169 = lblMDate;
                        Label label170 = lblGTDate;
                        Label label171 = lblBTDate;
                        Label label172 = lblGCDate;
                        Label label173 = lblCamDate;
                        Label label174 = lblBSDate;
                        Label label175 = lblGSDate;
                        Label label176 = lblBSDate;
                        Label label177 = lblGCDate;
                        Label label178 = lblMDate;
                        Label label179 = lblGTDate;
                        Label label180 = lblBTDate;
                        Label label181 = lblGCDate;
                        Label label182 = lblDate;
                        Label label183 = lblCamDate;
                        Label label184 = lblPFCDate;
                        object obj66 = (lblDDate.Content = array3[0].Replace("/", "-"));
                        object obj68 = (label184.Content = obj66);
                        object obj70 = (label183.Content = obj68);
                        object obj72 = (label182.Content = obj70);
                        object obj74 = (label181.Content = obj72);
                        object obj76 = (label180.Content = obj74);
                        object obj78 = (label179.Content = obj76);
                        object obj80 = (label178.Content = obj78);
                        object obj82 = (label177.Content = obj80);
                        object obj84 = (label176.Content = obj82);
                        obj2 = (label175.Content = obj84);
                        obj4 = (label174.Content = obj2);
                        obj6 = (label173.Content = obj4);
                        obj8 = (label172.Content = obj6);
                        obj10 = (label171.Content = obj8);
                        obj12 = (label170.Content = obj10);
                        obj14 = (label169.Content = obj12);
                        obj16 = (label168.Content = obj14);
                        obj18 = (label167.Content = obj16);
                        obj20 = (label166.Content = obj18);
                        obj22 = (label165.Content = obj20);
                        content = (label164.Content = obj22);
                        label163.Content = content;
                    }
                }
                else if (recruitByID.Rows[0]["IsSecondFit"] != null && Convert.ToBoolean(recruitByID.Rows[0]["IsSecondFit"]))
                {
                    if (Convert.ToBoolean(recruitByID.Rows[0]["IsSyncedUp"]))
                    {
                        Label label185 = lblshirtsDate;
                        Label label186 = lblCamDate;
                        Label label187 = lblBSDate;
                        Label label188 = lblGSDate;
                        Label label189 = lblBSDate;
                        Label label190 = lblGCDate;
                        Label label191 = lblMDate;
                        Label label192 = lblGTDate;
                        Label label193 = lblBTDate;
                        Label label194 = lblGCDate;
                        Label label195 = lblDate;
                        Label label196 = lblDDate;
                        Brush brush3 = (lblPFCDate.Background = Brushes.DeepSkyBlue);
                        Brush brush5 = (label196.Background = brush3);
                        Brush brush7 = (label195.Background = brush5);
                        Brush brush9 = (label194.Background = brush7);
                        Brush brush11 = (label193.Background = brush9);
                        Brush brush13 = (label192.Background = brush11);
                        Brush brush15 = (label191.Background = brush13);
                        Brush brush17 = (label190.Background = brush15);
                        Brush brush19 = (label189.Background = brush17);
                        Brush brush21 = (label188.Background = brush19);
                        Brush brush23 = (label187.Background = brush21);
                        Brush background = (label186.Background = brush23);
                        label185.Background = background;
                        Label label197 = lblshirtsDate;
                        Label label198 = lblCamDate;
                        Label label199 = lblBSDate;
                        Label label200 = lblGSDate;
                        Label label201 = lblBSDate;
                        Label label202 = lblGCDate;
                        Label label203 = lblMDate;
                        Label label204 = lblGTDate;
                        Label label205 = lblBTDate;
                        Label label206 = lblGCDate;
                        Label label207 = lblDate;
                        Label label208 = lblDate;
                        Label label209 = lblDDate;
                        object obj84 = (lblPFCDate.Content = array3[0].Replace("/", "-"));
                        obj2 = (label209.Content = obj84);
                        obj4 = (label208.Content = obj2);
                        obj6 = (label207.Content = obj4);
                        obj8 = (label206.Content = obj6);
                        obj10 = (label205.Content = obj8);
                        obj12 = (label204.Content = obj10);
                        obj14 = (label203.Content = obj12);
                        obj16 = (label202.Content = obj14);
                        obj18 = (label201.Content = obj16);
                        obj20 = (label200.Content = obj18);
                        obj22 = (label199.Content = obj20);
                        content = (label198.Content = obj22);
                        label197.Content = content;
                    }
                    else
                    {
                        Label label210 = lblshirtsDate;
                        Label label211 = lblCamDate;
                        Label label212 = lblBSDate;
                        Label label213 = lblGSDate;
                        Label label214 = lblBSDate;
                        Label label215 = lblGCDate;
                        Label label216 = lblMDate;
                        Label label217 = lblGTDate;
                        Label label218 = lblBTDate;
                        Label label219 = lblGCDate;
                        Label label220 = lblDate;
                        Label label221 = lblDDate;
                        Brush brush3 = (lblPFCDate.Background = Brushes.Yellow);
                        Brush brush5 = (label221.Background = brush3);
                        Brush brush7 = (label220.Background = brush5);
                        Brush brush9 = (label219.Background = brush7);
                        Brush brush11 = (label218.Background = brush9);
                        Brush brush13 = (label217.Background = brush11);
                        Brush brush15 = (label216.Background = brush13);
                        Brush brush17 = (label215.Background = brush15);
                        Brush brush19 = (label214.Background = brush17);
                        Brush brush21 = (label213.Background = brush19);
                        Brush brush23 = (label212.Background = brush21);
                        Brush background = (label211.Background = brush23);
                        label210.Background = background;
                        Label label222 = lblshirtsDate;
                        Label label223 = lblCamDate;
                        Label label224 = lblBSDate;
                        Label label225 = lblGSDate;
                        Label label226 = lblBSDate;
                        Label label227 = lblGCDate;
                        Label label228 = lblMDate;
                        Label label229 = lblGTDate;
                        Label label230 = lblBTDate;
                        Label label231 = lblGCDate;
                        Label label232 = lblDate;
                        Label label233 = lblDate;
                        Label label234 = lblCamDate;
                        Label label235 = lblBSDate;
                        Label label236 = lblGSDate;
                        Label label237 = lblBSDate;
                        Label label238 = lblGCDate;
                        Label label239 = lblMDate;
                        Label label240 = lblGTDate;
                        Label label241 = lblBTDate;
                        Label label242 = lblGCDate;
                        Label label243 = lblDate;
                        Label label244 = lblDDate;
                        object obj109 = (lblPFCDate.Content = array3[0].Replace("/", "-"));
                        object obj66 = (label244.Content = obj109);
                        object obj68 = (label243.Content = obj66);
                        object obj70 = (label242.Content = obj68);
                        object obj72 = (label241.Content = obj70);
                        object obj74 = (label240.Content = obj72);
                        object obj76 = (label239.Content = obj74);
                        object obj78 = (label238.Content = obj76);
                        object obj80 = (label237.Content = obj78);
                        object obj82 = (label236.Content = obj80);
                        object obj84 = (label235.Content = obj82);
                        obj2 = (label234.Content = obj84);
                        obj4 = (label233.Content = obj2);
                        obj6 = (label232.Content = obj4);
                        obj8 = (label231.Content = obj6);
                        obj10 = (label230.Content = obj8);
                        obj12 = (label229.Content = obj10);
                        obj14 = (label228.Content = obj12);
                        obj16 = (label227.Content = obj14);
                        obj18 = (label226.Content = obj16);
                        obj20 = (label225.Content = obj18);
                        obj22 = (label224.Content = obj20);
                        content = (label223.Content = obj22);
                        label222.Content = content;
                    }
                }
                else if (recruitByID.Rows[0]["IsThirdFit"] != null && Convert.ToBoolean(recruitByID.Rows[0]["IsThirdFit"]))
                {
                    if (Convert.ToBoolean(recruitByID.Rows[0]["IsSyncedUp"]))
                    {
                        Label label245 = lblshirtsDate;
                        Label label246 = lblCamDate;
                        Label label247 = lblBSDate;
                        Label label248 = lblGSDate;
                        Label label249 = lblBSDate;
                        Label label250 = lblGCDate;
                        Label label251 = lblMDate;
                        Label label252 = lblGTDate;
                        Label label253 = lblBTDate;
                        Label label254 = lblGCDate;
                        Label label255 = lblDate;
                        Label label256 = lblDDate;
                        Brush brush3 = (lblPFCDate.Background = Brushes.Red);
                        Brush brush5 = (label256.Background = brush3);
                        Brush brush7 = (label255.Background = brush5);
                        Brush brush9 = (label254.Background = brush7);
                        Brush brush11 = (label253.Background = brush9);
                        Brush brush13 = (label252.Background = brush11);
                        Brush brush15 = (label251.Background = brush13);
                        Brush brush17 = (label250.Background = brush15);
                        Brush brush19 = (label249.Background = brush17);
                        Brush brush21 = (label248.Background = brush19);
                        Brush brush23 = (label247.Background = brush21);
                        Brush background = (label246.Background = brush23);
                        label245.Background = background;
                        Label label257 = lblshirtsDate;
                        Label label258 = lblCamDate;
                        Label label259 = lblBSDate;
                        Label label260 = lblGSDate;
                        Label label261 = lblBSDate;
                        Label label262 = lblGCDate;
                        Label label263 = lblMDate;
                        Label label264 = lblGTDate;
                        Label label265 = lblBTDate;
                        Label label266 = lblGCDate;
                        Label label267 = lblDate;
                        Label label268 = lblDDate;
                        obj2 = (lblPFCDate.Content = array3[0].Replace("/", "-"));
                        obj4 = (label268.Content = obj2);
                        obj6 = (label267.Content = obj4);
                        obj8 = (label266.Content = obj6);
                        obj10 = (label265.Content = obj8);
                        obj12 = (label264.Content = obj10);
                        obj14 = (label263.Content = obj12);
                        obj16 = (label262.Content = obj14);
                        obj18 = (label261.Content = obj16);
                        obj20 = (label260.Content = obj18);
                        obj22 = (label259.Content = obj20);
                        content = (label258.Content = obj22);
                        label257.Content = content;
                    }
                    else
                    {
                        Label label269 = lblshirtsDate;
                        Label label270 = lblCamDate;
                        Label label271 = lblBSDate;
                        Label label272 = lblGSDate;
                        Label label273 = lblBSDate;
                        Label label274 = lblGCDate;
                        Label label275 = lblMDate;
                        Label label276 = lblGTDate;
                        Label label277 = lblBTDate;
                        Label label278 = lblGCDate;
                        Label label279 = lblDate;
                        Label label280 = lblDDate;
                        Brush brush3 = (lblPFCDate.Background = Brushes.DeepSkyBlue);
                        Brush brush5 = (label280.Background = brush3);
                        Brush brush7 = (label279.Background = brush5);
                        Brush brush9 = (label278.Background = brush7);
                        Brush brush11 = (label277.Background = brush9);
                        Brush brush13 = (label276.Background = brush11);
                        Brush brush15 = (label275.Background = brush13);
                        Brush brush17 = (label274.Background = brush15);
                        Brush brush19 = (label273.Background = brush17);
                        Brush brush21 = (label272.Background = brush19);
                        Brush brush23 = (label271.Background = brush21);
                        Brush background = (label270.Background = brush23);
                        label269.Background = background;
                        Label label281 = lblshirtsDate;
                        Label label282 = lblCamDate;
                        Label label283 = lblBSDate;
                        Label label284 = lblGSDate;
                        Label label285 = lblBSDate;
                        Label label286 = lblGCDate;
                        Label label287 = lblMDate;
                        Label label288 = lblGTDate;
                        Label label289 = lblBTDate;
                        Label label290 = lblGCDate;
                        Label label291 = lblDate;
                        Label label292 = lblDDate;
                        obj2 = (lblPFCDate.Content = array3[0].Replace("/", "-"));
                        obj4 = (label292.Content = obj2);
                        obj6 = (label291.Content = obj4);
                        obj8 = (label290.Content = obj6);
                        obj10 = (label289.Content = obj8);
                        obj12 = (label288.Content = obj10);
                        obj14 = (label287.Content = obj12);
                        obj16 = (label286.Content = obj14);
                        obj18 = (label285.Content = obj16);
                        obj20 = (label284.Content = obj18);
                        obj22 = (label283.Content = obj20);
                        content = (label282.Content = obj22);
                        label281.Content = content;
                    }
                }
                else if (recruitByID.Rows[0]["IsFourthFit"] != null && Convert.ToBoolean(recruitByID.Rows[0]["IsFourthFit"]))
                {
                    Label label293 = lblshirtsDate;
                    Label label294 = lblCamDate;
                    Label label295 = lblBSDate;
                    Label label296 = lblGSDate;
                    Label label297 = lblBSDate;
                    Label label298 = lblGCDate;
                    Label label299 = lblMDate;
                    Label label300 = lblGTDate;
                    Label label301 = lblBTDate;
                    Label label302 = lblGCDate;
                    Label label303 = lblDate;
                    Label label304 = lblPFCDate;
                    Brush brush3 = (lblDDate.Background = Brushes.Red);
                    Brush brush5 = (label304.Background = brush3);
                    Brush brush7 = (label303.Background = brush5);
                    Brush brush9 = (label302.Background = brush7);
                    Brush brush11 = (label301.Background = brush9);
                    Brush brush13 = (label300.Background = brush11);
                    Brush brush15 = (label299.Background = brush13);
                    Brush brush17 = (label298.Background = brush15);
                    Brush brush19 = (label297.Background = brush17);
                    Brush brush21 = (label296.Background = brush19);
                    Brush brush23 = (label295.Background = brush21);
                    Brush background = (label294.Background = brush23);
                    label293.Background = background;
                    Label label305 = lblshirtsDate;
                    Label label306 = lblCamDate;
                    Label label307 = lblBSDate;
                    Label label308 = lblGSDate;
                    Label label309 = lblBSDate;
                    Label label310 = lblGCDate;
                    Label label311 = lblMDate;
                    Label label312 = lblGTDate;
                    Label label313 = lblBTDate;
                    Label label314 = lblGCDate;
                    Label label315 = lblDate;
                    Label label316 = lblDDate;
                    obj2 = (lblPFCDate.Content = array3[0].Replace("/", "-"));
                    obj4 = (label316.Content = obj2);
                    obj6 = (label315.Content = obj4);
                    obj8 = (label314.Content = obj6);
                    obj10 = (label313.Content = obj8);
                    obj12 = (label312.Content = obj10);
                    obj14 = (label311.Content = obj12);
                    obj16 = (label310.Content = obj14);
                    obj18 = (label309.Content = obj16);
                    obj20 = (label308.Content = obj18);
                    obj22 = (label307.Content = obj20);
                    content = (label306.Content = obj22);
                    label305.Content = content;
                }
                else if (recruitByID.Rows[0]["IsSubsequentFit"] != null && Convert.ToBoolean(recruitByID.Rows[0]["IsSubsequentFit"]))
                {
                    Label label317 = lblshirtsDate;
                    Label label318 = lblCamDate;
                    Label label319 = lblBSDate;
                    Label label320 = lblGSDate;
                    Label label321 = lblBSDate;
                    Label label322 = lblGCDate;
                    Label label323 = lblMDate;
                    Label label324 = lblGTDate;
                    Label label325 = lblBTDate;
                    Label label326 = lblGCDate;
                    Label label327 = lblDate;
                    Label label328 = lblDDate;
                    Brush brush3 = (lblPFCDate.Background = Brushes.Red);
                    Brush brush5 = (label328.Background = brush3);
                    Brush brush7 = (label327.Background = brush5);
                    Brush brush9 = (label326.Background = brush7);
                    Brush brush11 = (label325.Background = brush9);
                    Brush brush13 = (label324.Background = brush11);
                    Brush brush15 = (label323.Background = brush13);
                    Brush brush17 = (label322.Background = brush15);
                    Brush brush19 = (label321.Background = brush17);
                    Brush brush21 = (label320.Background = brush19);
                    Brush brush23 = (label319.Background = brush21);
                    Brush background = (label318.Background = brush23);
                    label317.Background = background;
                    Label label329 = lblshirtsDate;
                    Label label330 = lblCamDate;
                    Label label331 = lblBSDate;
                    Label label332 = lblGSDate;
                    Label label333 = lblBSDate;
                    Label label334 = lblGCDate;
                    Label label335 = lblMDate;
                    Label label336 = lblGTDate;
                    Label label337 = lblBTDate;
                    Label label338 = lblGCDate;
                    Label label339 = lblDate;
                    Label label340 = lblDDate;
                    obj2 = (lblPFCDate.Content = array3[0].Replace("/", "-"));
                    obj4 = (label340.Content = obj2);
                    obj6 = (label339.Content = obj4);
                    obj8 = (label338.Content = obj6);
                    obj10 = (label337.Content = obj8);
                    obj12 = (label336.Content = obj10);
                    obj14 = (label335.Content = obj12);
                    obj16 = (label334.Content = obj14);
                    obj18 = (label333.Content = obj16);
                    obj20 = (label332.Content = obj18);
                    obj22 = (label331.Content = obj20);
                    content = (label330.Content = obj22);
                    label329.Content = content;
                }
                else
                {
                    Label label341 = lblshirtsDate;
                    Label label342 = lblCamDate;
                    Label label343 = lblBSDate;
                    Label label344 = lblGSDate;
                    Label label345 = lblBSDate;
                    Label label346 = lblGCDate;
                    Label label347 = lblMDate;
                    Label label348 = lblGTDate;
                    Label label349 = lblBTDate;
                    Label label350 = lblGCDate;
                    Label label351 = lblDate;
                    Label label352 = lblDDate;
                    obj2 = (lblPFCDate.Content = "----");
                    obj4 = (label352.Content = obj2);
                    obj6 = (label351.Content = obj4);
                    obj8 = (label350.Content = obj6);
                    obj10 = (label349.Content = obj8);
                    obj12 = (label348.Content = obj10);
                    obj14 = (label347.Content = obj12);
                    obj16 = (label346.Content = obj14);
                    obj18 = (label345.Content = obj16);
                    obj20 = (label344.Content = obj18);
                    obj22 = (label343.Content = obj20);
                    content = (label342.Content = obj22);
                    label341.Content = content;
                }
                Label label353 = lblAR;
                Label label354 = lblshirtsAR;
                Label label355 = lblGSAR;
                Label label356 = lblBSAR;
                Label label357 = lblGCAR;
                Label label358 = lblBTAR;
                Label label359 = lblGTAR;
                Label label360 = lblMAR;
                Label label361 = lblPFCAR;
                Label label362 = lblDAR;
                visibility6 = (lblCamAR.Visibility = Visibility.Hidden);
                visibility8 = (label362.Visibility = visibility6);
                visibility10 = (label361.Visibility = visibility8);
                visibility12 = (label360.Visibility = visibility10);
                visibility14 = (label359.Visibility = visibility12);
                visibility16 = (label358.Visibility = visibility14);
                visibility18 = (label357.Visibility = visibility16);
                visibility20 = (label356.Visibility = visibility18);
                visibility22 = (label355.Visibility = visibility20);
                visibility24 = (label354.Visibility = visibility22);
                label353.Visibility = visibility24;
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
                if (btn.Name.ToLower().Contains("cam_"))
                {
                    tiCam.IsSelected = true;
                }
                else if (btn.Name.ToLower().Contains("wcb_"))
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
                else if (btn.Name.ToLower().Contains("wcg_"))
                {
                    TiGreencoat.IsSelected = true;
                }
                else if (btn.Name.ToLower().Contains("more_"))
                {
                    tiMore.IsSelected = true;
                }
                else if (btn.Name.ToLower().Contains("dm_"))
                {
                    tiDM.IsSelected = true;
                }
                else if (btn.Name.ToLower().Contains("pfc_"))
                {
                    tiPFC.IsSelected = true;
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
            if (btnNam.Contains("wcb_"))
            {
                TiBlueCoat.IsSelected = true;
                TiBlueCoat.Style = (Style)FindResource("BlueCoatTabItemStyleTick");
            }
            else if (btnNam.Contains("ws_"))
            {
                tiShirts.IsSelected = true;
                tiShirts.Style = (Style)FindResource("BlueShirtsTabItemStyleTick");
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
            else if (btnNam.Contains("cam_"))
            {
                tiCam.IsSelected = true;
                tiCam.Style = (Style)FindResource("CamTabItemStyleTick");
            }
            else if (btnNam.Contains("pfc_"))
            {
                tiPFC.IsSelected = true;
                tiPFC.Style = (Style)FindResource("PFCTabItemStyleTick");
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
                else if (btn.Name.ToLower().Contains("wcg_"))
                {
                    TiGreencoat.IsSelected = true;
                }
                else if (btn.Name.ToLower().Contains("more_"))
                {
                    tiMore.IsSelected = true;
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
                    else if (btn.Name.ToLower().Contains("wcg_"))
                    {
                        if (item.Key.ToLower().Contains("wcg_") && item.Value != 0)
                        {
                            num += item.Value;
                        }
                    }
                    else if (btn.Name.ToLower().Contains("wc_"))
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
                    else if (btn.Name.ToLower().Contains("wskb_"))
                    {
                        if (item.Key.ToLower().Contains("wskb_") && item.Value != 0)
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
                    else if (btn.Name.ToLower().Contains("wskg_"))
                    {
                        if (item.Key.ToLower().Contains("wskg_") && item.Value != 0)
                        {
                            num += item.Value;
                        }
                    }
                    else if (btn.Name.ToLower().Contains("cam_") && item.Key.ToLower().Contains("cam_") && item.Value != 0)
                    {
                        num += item.Value;
                    }
                }
                if (btn.Name.ToLower().Contains("wcb_") && num == 0)
                {
                    TiBlueCoat.Style = (Style)FindResource("BlueCoatTabItemStyle");
                }
                else if (btn.Name.ToLower().Contains("cam_") && num == 0)
                {
                    tiCam.Style = (Style)FindResource("CamTabItemStyle");
                }
                if (btn.Name.ToLower().Contains("wcg_") && num == 0)
                {
                    TiGreencoat.Style = (Style)FindResource("GreenCoatTabItemStyle");
                }
                else if (btn.Name.ToLower().Contains("ws_") && num == 0)
                {
                    tiShirts.Style = (Style)FindResource("BlueShirtsTabItemStyle");
                }
                else if (btn.Name.ToLower().Contains("wsk_") && num == 0)
                {
                    tiBlueTrou.Style = (Style)FindResource("BlueSlacksTabItemStyle");
                }
                else if (btn.Name.ToLower().Contains("wsl_") && num == 0)
                {
                    tiShirts.Style = (Style)FindResource("SlacksTabItemStyle");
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
                else if (btn.Name.ToLower().Contains("wskb_") && num == 0)
                {
                    tiBlackSkirt.Style = (Style)FindResource("SkirtsTabItemStyle");
                }
                else if (btn.Name.ToLower().Contains("wslg_") && num == 0)
                {
                    tiGreenTrou.Style = (Style)FindResource("SlacksTabItemStyle");
                }
                else if (btn.Name.ToLower().Contains("wslb_") && num == 0)
                {
                    tiBlueTrou.Style = (Style)FindResource("BlueSlacksTabItemStyle");
                }
                else if (btn.Name.ToLower().Contains("wskg_") && num == 0)
                {
                    tiGreenskirts.Style = (Style)FindResource("GreenSkirtsTabItemStyle");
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
                    grdGCMeasurementItems.Children.Clear();
                    grdGCMeasurementItems.RowDefinitions.Clear();
                    TiGreencoat.Style = (Style)FindResource("GreenCoatTabItemStyle");
                    grdBTMeasurementItems.Children.Clear();
                    grdBTMeasurementItems.RowDefinitions.Clear();
                    tiBlueTrou.Style = (Style)FindResource("BlueSlacksTabItemStyle");
                    grdGTMeasurementItems.Children.Clear();
                    grdGTMeasurementItems.RowDefinitions.Clear();
                    tiGreenTrou.Style = (Style)FindResource("SlacksTabItemStyle");
                    grdMoreMeasurementItems.Children.Clear();
                    grdMoreMeasurementItems.RowDefinitions.Clear();
                    tiMore.Style = (Style)FindResource("MoreTabItemStyle");
                    grdMoreMeasurementItems.Children.Clear();
                    grdMoreMeasurementItems.RowDefinitions.Clear();
                    tiShirts.Style = (Style)FindResource("BlueShirtsTabItemStyle");
                    isReset = true;
                    GetBCItems(3, grdMeasurementItems, TiBlueCoat);
                    GetBCItems(6, grdGCMeasurementItems, TiGreencoat);
                    GetBCItems(7, grdBTMeasurementItems, tiBlueTrou);
                    GetBCItems(8, grdGTMeasurementItems, tiGreenTrou);
                    GetBCItems(5, grdMoreMeasurementItems, tiMore);
                    GetBCItems(4, grdCamMeasurementItems, tiCam);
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
                if (tiDM != null && (TiBlueCoat.IsSelected || TiGreencoat.IsSelected || tiPFC.IsSelected || tiMore.IsSelected || tiCam.IsSelected || tiBlackSkirt.IsSelected || tiGreenskirts.IsSelected || tiBlueTrou.IsSelected || tiPFC.IsSelected || tiGreenTrou.IsSelected || tiShirts.IsSelected) && !tiDM.IsSelected)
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
            DataTable dMButtonData = SBDataAccess.GetDMButtonData(Login.connectionString, 7);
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
