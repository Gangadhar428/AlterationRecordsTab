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
    /// Interaction logic for Verify.xaml
    /// </summary>
    public partial class Verify : Window, IComponentConnector
    {
        private const uint SC_CLOSE = 61536u;

        public static Dictionary<string, string> Aletrs = new Dictionary<string, string>();

        public static Dictionary<string, int> RecruitID = new Dictionary<string, int>();

        public static Dictionary<string, string> dicRecruitDetails = new Dictionary<string, string>();

        public static string message;

        public static int Dressid = 0;

        public static int recruitID = 0;

        public static int currentSchoolId = 0;

        private Dictionary<string, string> dict = new Dictionary<string, string>();

        private bool IsBusy = false;

        private const int WM_SYSCOMMAND = 274;

        private const int SC_MOVE = 61456;

        [DllImport("user32.dll")]
        private static extern IntPtr GetSystemMenu(IntPtr hwnd, bool revert);

        [DllImport("user32.dll")]
        private static extern bool DeleteMenu(IntPtr hMenu, uint position, uint flags);

        public Verify()
        {
            InitializeComponent();
            try
            {
                base.SourceInitialized += Window1_SourceInitialized;
                VerifySessions();
                VerifyValues();
                GetVerified();
                GetDMData();
                AlertDetails.isAlertDetail = true;
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
            }
        }

        private void GetVerified()
        {
            try
            {
                DataTable measurementReportValues = SBDataAccess.GetMeasurementReportValues(Login.connectionString, 1);
                foreach (DataRow row in measurementReportValues.Rows)
                {
                    if (!Convert.ToBoolean(row["Verified"]))
                    {
                        btnGreenCheck.Visibility = Visibility.Hidden;
                        break;
                    }
                    btnGreenCheck.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
            }
        }

        private void SetAlerts(KeyValuePair<string, int> kp, int value, DataSet ds, int recruitID, string msg)
        {
            if (!Aletrs.Keys.Contains(kp.Key))
            {
                Aletrs.Add(kp.Key, "Warning :" + kp.Value + msg);
                if (value > 0 && !dicRecruitDetails.Keys.Contains(Aletrs[kp.Key]))
                {
                    dicRecruitDetails.Add(Aletrs[kp.Key], recruitID.ToString());
                }
                else if (dicRecruitDetails.Keys.Contains(Aletrs[kp.Key]) && value > 0 && !dicRecruitDetails[Aletrs[kp.Key]].Contains(recruitID.ToString()))
                {
                    dicRecruitDetails[Aletrs[kp.Key]] = dicRecruitDetails[Aletrs[kp.Key]] + "," + recruitID;
                }
            }
            else
            {
                Aletrs[kp.Key] = "Warning :" + kp.Value + msg;
                if (value > 0 && !dicRecruitDetails.Keys.Contains(Aletrs[kp.Key]))
                {
                    dicRecruitDetails.Add(Aletrs[kp.Key], recruitID.ToString());
                }
                else if (dicRecruitDetails.Keys.Contains(Aletrs[kp.Key]) && value > 0 && !dicRecruitDetails[Aletrs[kp.Key]].Contains(recruitID.ToString()))
                {
                    dicRecruitDetails[Aletrs[kp.Key]] = dicRecruitDetails[Aletrs[kp.Key]] + "," + recruitID;
                }
            }
            if (!RecruitID.Keys.Contains(kp.Key))
            {
                RecruitID.Add(kp.Key, recruitID);
            }
        }

        private string[] GetVerifyCriteria(string key, int count, int schoolID)
        {
            string[] array = new string[2];
            switch (schoolID)
            {
                case 1:
                    if (key.ToLower().IndexOf("bc") == 0)
                    {
                        if (key.ToLower().IndexOf("bc_btnshortencoat") > -1 || key.ToLower().IndexOf("bc_btnunderarm") > -1)
                        {
                            array[0] = Convert.ToString(count);
                            array[1] = " Underarm for Blue Coat";
                        }
                        else if (key.ToLower().IndexOf("bc_btnshoulderpadding") > -1)
                        {
                            array[0] = Convert.ToString(count);
                            array[1] = " Shoulder Padding for Blue Coat";
                        }
                        else if (key.ToLower().IndexOf("bc_btnshoulders") > -1)
                        {
                            array[0] = Convert.ToString(count);
                            array[1] = " Shoulders for Blue Coat";
                        }
                        else if (key.ToLower().IndexOf("bc_btnhooks") > -1)
                        {
                            array[0] = Convert.ToString(count * 2);
                            array[1] = " Hooks for Blue Coat";
                        }
                        else if (key.ToLower().IndexOf("bc_btnreplacecollar") > -1)
                        {
                            array[0] = Convert.ToString(count * 2);
                            array[1] = " Replace Collar for Blue Coat";
                        }
                        else if (key.ToLower().IndexOf("bc_btncoatfront") > -1)
                        {
                            array[0] = Convert.ToString(count * 5 / 100);
                            array[1] = " Coat Front for Blue Coat";
                        }
                    }
                    else if (key.ToLower().IndexOf("gc") == 0)
                    {
                        if (key.ToLower().IndexOf("gc_btnshortencoat") > -1 || key.ToLower().IndexOf("gc_btnunderarm") > -1)
                        {
                            array[0] = Convert.ToString(count);
                            array[1] = " Underarm for Green Coat";
                        }
                        else if (key.ToLower().IndexOf("gc_btnshoulderpadding") > -1)
                        {
                            array[0] = Convert.ToString(count);
                            array[1] = " Shoulder Padding for Green Coat";
                        }
                        else if (key.ToLower().IndexOf("gc_btnshoulders") > -1)
                        {
                            array[0] = Convert.ToString(count);
                            array[1] = " Shoulders for Green Coat";
                        }
                        else if (key.ToLower().IndexOf("gc_btncoatfront") > -1)
                        {
                            array[0] = Convert.ToString(count * 5 / 100);
                            array[1] = " Coat Front for Green Coat";
                        }
                    }
                    else if (key.ToLower().IndexOf("bt") == 0)
                    {
                        if (key.ToLower().IndexOf("bt_btnfacetrousers") > -1)
                        {
                            array[0] = Convert.ToString(count * 2);
                            array[1] = " Face Trousers for Blue Trou";
                        }
                        else if (key.ToLower().IndexOf("bt_btnwaistband") > -1)
                        {
                            array[0] = Convert.ToString(count * 2);
                            array[1] = " Waist Band for Blue Trou";
                        }
                        else if (key.ToLower().IndexOf("bt_btnstride") > -1)
                        {
                            array[0] = Convert.ToString(count * 2);
                            array[1] = " Stride for Blue Trou";
                        }
                    }
                    else if (key.ToLower().IndexOf("gt") == 0)
                    {
                        if (key.ToLower().IndexOf("gt_btnfacetrousers") > -1)
                        {
                            array[0] = Convert.ToString(count * 2);
                            array[1] = " Face Trousers for Green Trou";
                        }
                        else if (key.ToLower().IndexOf("gt_btnwaistband") > -1)
                        {
                            array[0] = Convert.ToString(count * 2);
                            array[1] = " Waist Band for Green Trou";
                        }
                        else if (key.ToLower().IndexOf("gt_btnstride") > -1)
                        {
                            array[0] = Convert.ToString(count * 2);
                            array[1] = " Stride for Green Trou";
                        }
                    }
                    break;
                case 2:
                    if (key.ToLower().IndexOf("bc") == 0)
                    {
                        if (key.ToLower().IndexOf("bc_btnshortencoat") > -1 || key.ToLower().IndexOf("bc_btnunderarm") > -1)
                        {
                            array[0] = Convert.ToString(count * 2);
                            array[1] = " Underarm for Blue Coat";
                        }
                        else if (key.ToLower().IndexOf("bc_btnshoulderpadding") > -1)
                        {
                            array[0] = Convert.ToString(count * 2);
                            array[1] = " Shoulder Padding for Blue Coat";
                        }
                        else if (key.ToLower().IndexOf("bc_btnshoulders") > -1)
                        {
                            array[0] = Convert.ToString(count * 2);
                            array[1] = " Shoulders for Blue Coat";
                        }
                        else if (key.ToLower().IndexOf("bc_btnhooks") > -1)
                        {
                            array[0] = Convert.ToString(count * 2);
                            array[1] = " Hooks for Blue Coat";
                        }
                        else if (key.ToLower().IndexOf("bc_btnreplacecollar") > -1)
                        {
                            array[0] = Convert.ToString(count * 6);
                            array[1] = " Replace Collar for Blue Coat";
                        }
                        else if (key.ToLower().IndexOf("bc_btncoatfront") > -1)
                        {
                            array[0] = Convert.ToString(count * 10 / 100);
                            array[1] = " Coat Front for Blue Coat";
                        }
                    }
                    else if (key.ToLower().IndexOf("bt") == 0)
                    {
                        if (key.ToLower().IndexOf("bt_btnfacetrousers") > -1)
                        {
                            array[0] = Convert.ToString(count * 2);
                            array[1] = " Face Trousers for Blue Trou";
                        }
                        else if (key.ToLower().IndexOf("bt_btnwaistband") > -1)
                        {
                            array[0] = Convert.ToString(count * 2);
                            array[1] = " Waist Band for Blue Trou";
                        }
                        else if (key.ToLower().IndexOf("bt_btnstride") > -1)
                        {
                            array[0] = Convert.ToString(count * 2);
                            array[1] = " Stride for Blue Trou";
                        }
                    }
                    break;
            }
            return array;
        }

        private void VerifySessions()
        {
            try
            {
                if (AlertDetails.isAlertDetail)
                {
                    return;
                }
                RecruitID.Clear();
                dicRecruitDetails.Clear();
                Aletrs.Clear();
                DataTable measurementValues = SBDataAccess.GetMeasurementValues(Login.connectionString, 0);
                DataView defaultView = measurementValues.DefaultView;
                string[] columnNames = new string[1] { "SchoolID" };
                DataTable dataTable = measurementValues.DefaultView.ToTable(distinct: true, columnNames);
                foreach (DataRow row in dataTable.Rows)
                {
                    int num = Convert.ToInt32(row["SchoolID"]);
                    if (currentSchoolId <= 0)
                    {
                        currentSchoolId = num;
                    }
                    if (num > 2)
                    {
                        continue;
                    }
                    DataSet totalCountbyID = SBDataAccess.GetTotalCountbyID(Login.connectionString, num);
                    if (measurementValues == null || totalCountbyID == null || totalCountbyID.Tables.Count == 0)
                    {
                        return;
                    }
                    Dictionary<string, int> dic = new Dictionary<string, int>();
                    Dictionary<string, int> dictionary = new Dictionary<string, int>();
                    string[] columnNames2 = new string[3] { "ButtonName", "value", "SchoolID" };
                    DataTable dataTable2 = totalCountbyID.Tables[0].DefaultView.ToTable(distinct: true, columnNames2);
                    dictionary = SBDataAccess.GetSUM(Login.connectionString, dic, num);
                    Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
                    DataSet dataSet = new DataSet();
                    dataSet = totalCountbyID;
                    DataView defaultView2 = measurementValues.DefaultView;
                    DataTable dataTable3 = measurementValues.DefaultView.ToTable(true, "RecruitID");
                    measurementValues.DefaultView.RowFilter = "SchoolID =" + num;
                    DataView defaultView3 = measurementValues.DefaultView;
                    string[] columnNames3 = new string[3] { "SchoolID", "RecruitID", "RecruitName" };
                    DataTable dataTable4 = defaultView3.ToTable(distinct: true, columnNames3);
                    foreach (DataRow row2 in dataTable4.Rows)
                    { 
                        foreach (KeyValuePair<string, int> item in dictionary)
                        {
                            dataSet.Tables[0].DefaultView.RowFilter = "ButtonName ='" + item.Key + "' AND recruitID =" + row2["RecruitID"];
                            int num2 = 0;
                            if (dataSet.Tables[0].DefaultView.Count > 0)
                            {
                                num2 = Convert.ToInt32(dataSet.Tables[0].DefaultView[dataSet.Tables[0].DefaultView.Count - 1]["Value"]);
                            }
                            string[] verifyCriteria = GetVerifyCriteria(item.Key, dataTable4.Rows.Count, num);
                            if (num2 > Convert.ToInt32(verifyCriteria[0]) && verifyCriteria[0] != null)
                            {
                                SetAlerts(item, num2, totalCountbyID, Convert.ToInt32(row2["RecruitID"]), verifyCriteria[1]);
                            }
                        }
                    }
                }
                int num3 = 0;
                DataTable valuesOfDress = SBDataAccess.GetValuesOfDress(Login.connectionString);
                foreach (DataRow row3 in valuesOfDress.Rows)
                {
                    string text = "";
                    num3 = Convert.ToInt32(row3["Value"]);
                    switch (row3["DressID"].ToString())
                    {
                        case "1":
                            text = "Blue Coat";
                            break;
                        case "2":
                            text = "Green Coat";
                            break;
                        case "3":
                            text = "Womens Blue Coat";
                            break;
                        case "4":
                            text = "MCCUU Cammies";
                            break;
                        case "6":
                            text = "Womens Shirts";
                            break;
                        case "7":
                            text = "Womens Skirt";
                            break;
                        case "8":
                            text = "Womens Slacks";
                            break;
                        case "9":
                            text = "Blue Trousers";
                            break;
                        case "10":
                            text = "Green Trousers";
                            break;
                    }
                    if (num3 != 0 || Convert.ToInt32(row3["DressID"]) == 5)
                    {
                        continue;
                    }
                    if (!Aletrs.Keys.Contains(text))
                    {
                        Aletrs.Add(text, "Warning :Recruits not checked in " + text);
                        if (!dicRecruitDetails.Keys.Contains(Aletrs[text]))
                        {
                            dicRecruitDetails.Add(Aletrs[text], row3["RecruitID"].ToString());
                        }
                        else if (dicRecruitDetails.Keys.Contains(Aletrs[text]) && !dicRecruitDetails[Aletrs[text]].Contains(row3["RecruitID"].ToString()))
                        {
                            dicRecruitDetails[Aletrs[text]] = dicRecruitDetails[Aletrs[text]] + "," + row3["RecruitID"].ToString();
                        }
                    }
                    else
                    {
                        Aletrs[text] = "Warning :Recruits not checked in " + text;
                        if (!dicRecruitDetails.Keys.Contains(Aletrs[text]))
                        {
                            dicRecruitDetails.Add(Aletrs[text], row3["RecruitID"].ToString());
                        }
                        else if (dicRecruitDetails.Keys.Contains(Aletrs[text]) && !dicRecruitDetails[Aletrs[text]].Contains(row3["RecruitID"].ToString()))
                        {
                            dicRecruitDetails[Aletrs[text]] = dicRecruitDetails[Aletrs[text]] + "," + row3["RecruitID"].ToString();
                        }
                    }
                    if (!RecruitID.Keys.Contains(text))
                    {
                        RecruitID.Add(text, Convert.ToInt32(row3["RecruitID"]));
                    }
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

        public static string RemoveSpecialCharacters(string s)
        {
            return Regex.Replace(s, "[^a-zA-Z0-9]", "", RegexOptions.Compiled);
        }

        private void VerifyValues()
        {
            dict.Clear();
            int num = 1;
            try
            {
                if (Aletrs.Count <= 0 || RecruitID.Count <= 0)
                {
                    lblMsg.Content = "No Alerts avaliable for verification";
                    lblMsg.Visibility = Visibility.Visible;
                    lblson.Visibility = Visibility.Hidden;
                    lblSup.Visibility = Visibility.Hidden;
                }
                else
                {
                    lblson.Visibility = Visibility.Visible;
                    lblSup.Visibility = Visibility.Visible;
                    lblMsg.Visibility = Visibility.Hidden;
                }
                List<string> list = new List<string>();
                DataSet totalCountbyID = SBDataAccess.GetTotalCountbyID(Login.connectionString, 0);
                DataView dataView = new DataView(totalCountbyID.Tables[0]);
                dataView.RowFilter = "ButtonName ='BC_btnPFCButton' or ButtonName ='WCB_btnPFCButton'";
                for (int i = 0; i < dataView.Count; i++)
                {
                    if (Convert.ToInt32(dataView[i]["Value"]) > 0)
                    {
                        list.Add(dataView[i]["RecruitID"].ToString());
                        if (!dict.ContainsKey(dataView[i]["RecruitID"].ToString()))
                        {
                            string pfcName = SBDataAccess.GetPfcName(Login.connectionString, dataView[i]["RecruitID"].ToString());
                            dict.Add(dataView[i]["RecruitID"].ToString(), SwapName(pfcName) + "NOLINK");
                        }
                    }
                }
                try
                {
                    if (currentSchoolId <= 0)
                    {
                        currentSchoolId = 1;
                    }
                    DataTable pFCCounts = SBDataAccess.GetPFCCounts(Login.connectionString, currentSchoolId);
                    foreach (DataRow row in pFCCounts.Rows)
                    {
                        list.Add(row["RecruitID"].ToString());
                        if (!dict.ContainsKey(row["RecruitID"].ToString()))
                        {
                            dict.Add(row["RecruitID"].ToString(), SwapName(row["RecruitName"].ToString()));
                        }
                    }
                }
                catch
                {
                }
                List<KeyValuePair<string, string>> list2 = dict.ToList();
                //Commented By Gangadhar 02/15/2025 : This sorting handled on SP
                //list2.Sort((KeyValuePair<string, string> pair1, KeyValuePair<string, string> pair2) => pair1.Value.CompareTo(pair2.Value));
                int num2 = 0;
                if (list2.Count > 0)
                {
                    TextBlock textBlock = new TextBlock();
                    textBlock.HorizontalAlignment = HorizontalAlignment.Right;
                    textBlock.VerticalAlignment = VerticalAlignment.Top;
                    textBlock.Inlines.Add(new Run("List of RecruitNames recorded as PFCs : " + list2.Count));
                    textBlock.Inlines.Add(new LineBreak());
                    textBlock.Inlines.Add(new Run("====================================="));
                    Grid.SetRow(textBlock, num2++);
                    Grid.SetColumn(textBlock, 0);
                    RowDefinition value = new RowDefinition();
                    grdPfcButton.RowDefinitions.Add(value);
                    grdPfcButton.Children.Add(textBlock);
                    RowDefinition value2 = new RowDefinition();
                    grdPfcButton.RowDefinitions.Add(value2);
                    int num3 = 0;
                    foreach (KeyValuePair<string, string> item in list2)
                    {
                        string pfcName2 = SBDataAccess.GetPfcName(Login.connectionString, item.Key);
                        Button button = new Button();
                        button.Name = "btn_" + item.Key;
                        button.Style = (Style)FindResource("PopUpButtonStyle");
                        button.Click += btnPFC_Click;
                        double top = 0.0;
                        if (num3 == 0)
                        {
                            top = 10.0;
                            num3++;
                        }
                        button.Margin = new Thickness(10.0, top, 0.0, 0.0);
                        TextBlock textBlock2 = new TextBlock();
                        textBlock2.Name = RemoveSpecialCharacters(SwapName(pfcName2));
                        textBlock2.HorizontalAlignment = HorizontalAlignment.Left;
                        textBlock2.Text = SwapName(pfcName2);
                        textBlock2.Style = (Style)FindResource("LinkButtonBlue");
                        button.Content = textBlock2;
                        RowDefinition value3 = new RowDefinition();
                        grdPfcButton.RowDefinitions.Add(value3);
                        Grid.SetRow(button, num3++);
                        Grid.SetColumn(button, 0);
                        grdPfcButton.Children.Add(button);
                    }
                }
                foreach (KeyValuePair<string, string> aletr in Aletrs)
                {
                    if (RecruitID.Count <= 0)
                    {
                        break;
                    }
                    DataTable recruitByID = SBDataAccess.GetRecruitByID(Login.connectionString, Convert.ToInt32(RecruitID[aletr.Key]));
                    RowDefinition value4 = new RowDefinition();
                    grdMenu.RowDefinitions.Add(value4);
                    for (int j = 0; j < grdMenu.ColumnDefinitions.Count; j++)
                    {
                        switch (j)
                        {
                            case 0:
                                {
                                    CheckBox checkBox2 = new CheckBox();
                                    checkBox2.Name = "son" + RemoveSpecialCharacters(aletr.Key).Replace(" ", "");
                                    checkBox2.HorizontalAlignment = HorizontalAlignment.Center;
                                    checkBox2.VerticalAlignment = VerticalAlignment.Center;
                                    if (recruitByID.Rows[0]["VerifiedByRoleID"].ToString() != "" && !(recruitByID.Rows[0]["SonabendApproved"].ToString() == "False"))
                                    {
                                        checkBox2.IsChecked = Convert.ToBoolean(recruitByID.Rows[0]["Verified"]);
                                    }
                                    Grid.SetRow(checkBox2, num);
                                    Grid.SetColumn(checkBox2, j);
                                    grdMenu.Children.Add(checkBox2);
                                    break;
                                }
                            case 1:
                                {
                                    CheckBox checkBox = new CheckBox();
                                    checkBox.Name = "sup" + RemoveSpecialCharacters(aletr.Key).Replace(" ", "");
                                    checkBox.HorizontalAlignment = HorizontalAlignment.Center;
                                    checkBox.VerticalAlignment = VerticalAlignment.Center;
                                    if (recruitByID.Rows[0]["VerifiedByRoleID"].ToString() != "" && !(recruitByID.Rows[0]["SessionApproved"].ToString() == "False"))
                                    {
                                        checkBox.IsChecked = Convert.ToBoolean(recruitByID.Rows[0]["Verified"]);
                                    }
                                    Grid.SetRow(checkBox, num);
                                    Grid.SetColumn(checkBox, j);
                                    grdMenu.Children.Add(checkBox);
                                    break;
                                }
                            case 2:
                                {
                                    string[] array = aletr.Key.Split('_');
                                    Button button2 = new Button();
                                    int num4 = 0;
                                    DataSet totalCountbyID2 = SBDataAccess.GetTotalCountbyID(Login.connectionString, 0);
                                    totalCountbyID2.Tables[0].DefaultView.RowFilter = "ButtonName ='" + aletr.Key + "'";
                                    DataView dataView2 = new DataView();
                                    dataView2 = totalCountbyID2.Tables[0].DefaultView;
                                    for (int k = 0; k < totalCountbyID2.Tables[0].DefaultView.Count; k++)
                                    {
                                        if (Convert.ToInt32((dataView2[k]["Value"].ToString() != "") ? dataView2[k]["Value"] : ((object)0)) > 0)
                                        {
                                            num4 = Convert.ToInt32(dataView2[k]["RecruitID"]);
                                        }
                                    }
                                    if (totalCountbyID2.Tables[0].DefaultView.Count > 0)
                                    {
                                        button2.Name = array[1] + "_" + RecruitID[aletr.Key];
                                    }
                                    else
                                    {
                                        button2.Name = "btn" + RemoveSpecialCharacters(array[0]).Replace(" ", "");
                                    }
                                    button2.Style = (Style)FindResource("PopUpButtonStyle");
                                    button2.PreviewMouseDown += btn_PreviewMouseButton;
                                    button2.Click += btn_Click;
                                    TextBlock textBlock3 = new TextBlock();
                                    if (totalCountbyID2.Tables[0].DefaultView.Count > 0)
                                    {
                                        textBlock3.Name = RemoveSpecialCharacters(aletr.Key);
                                    }
                                    else
                                    {
                                        textBlock3.Name = "txt" + RemoveSpecialCharacters(aletr.Key).Split('_')[0].Replace(" ", "");
                                    }
                                    textBlock3.HorizontalAlignment = HorizontalAlignment.Left;
                                    textBlock3.Text = aletr.Value;
                                    textBlock3.Style = (Style)FindResource("LinkButton");
                                    button2.Content = textBlock3;
                                    Grid.SetRow(button2, num);
                                    Grid.SetColumn(button2, j);
                                    grdMenu.Children.Add(button2);
                                    break;
                                }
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

        private void tcMeasurement_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
        }

        private void GetDMData()
        {
            try
            {
                DataTable dMCounts = SBDataAccess.GetDMCounts(Login.connectionString);
                int num = 0;
                DataTable dMDetail = SBDataAccess.GetDMDetail(Login.connectionString);
                Dictionary<string, string> dMSizeDetail = GetDMSizeDetail(dMDetail);
                bool flag = false;
                for (int i = 0; i < dMCounts.Rows.Count; i++)
                {
                    DataRow dataRow = dMCounts.Rows[i];
                    TextBlock textBlock = new TextBlock();
                    textBlock.Name = dataRow["DMDress"].ToString().Replace(" ", "");
                    textBlock.HorizontalAlignment = HorizontalAlignment.Left;
                    textBlock.Text = GetDressName(dataRow["DMDress"].ToString()) + " : " + dataRow["Count"].ToString();
                    textBlock.Style = (Style)FindResource("DMLableN");
                    RowDefinition value = new RowDefinition();
                    grdDMNames.RowDefinitions.Add(value);
                    Grid.SetRow(textBlock, num);
                    num++;
                    Grid.SetColumn(textBlock, 0);
                    grdDMNames.Children.Add(textBlock);
                    foreach (KeyValuePair<string, string> item in dMSizeDetail)
                    {
                        string text = item.Key.Split('_')[0];
                        if (dataRow["DMDress"].ToString().Replace(" ", "") == text.Replace(" ", ""))
                        {
                            string text2 = item.Key.Split('_')[1];
                            string value2 = item.Value;
                            flag = true;
                            TextBlock textBlock2 = new TextBlock();
                            textBlock2.Name = "txtsize_" + num;
                            textBlock2.HorizontalAlignment = HorizontalAlignment.Left;
                            textBlock2.Text = text2;
                            textBlock2.Style = (Style)FindResource("DMLable");
                            RowDefinition value3 = new RowDefinition();
                            grdDMNames.RowDefinitions.Add(value3);
                            Grid.SetRow(textBlock2, num);
                            num++;
                            Grid.SetColumn(textBlock2, 0);
                            grdDMNames.Children.Add(textBlock2);
                            string[] array = value2.Split(',');
                            foreach (string text3 in array)
                            {
                                string text4 = text3.Split('_')[1].Trim();
                                string text5 = text3.Split('_')[0].Trim();
                                Button button = new Button();
                                button.Name = "btn_" + text5 + "_" + num;
                                button.Style = (Style)FindResource("PopUpButtonStyle");
                                button.Click += btnDM_Click;
                                TextBlock textBlock3 = new TextBlock();
                                textBlock3.Name = "txtName" + num;
                                textBlock3.HorizontalAlignment = HorizontalAlignment.Left;
                                textBlock3.Text = text4;
                                textBlock3.Style = (Style)FindResource("LinkButtonBlueN");
                                button.Content = textBlock3;
                                RowDefinition value4 = new RowDefinition();
                                grdDMNames.RowDefinitions.Add(value4);
                                Grid.SetRow(button, num);
                                num++;
                                Grid.SetColumn(button, 0);
                                grdDMNames.Children.Add(button);
                            }
                        }
                    }
                }
                if (flag)
                {
                    tiDM.Style = (Style)FindResource("DMTabItemStyleTick");
                    TiBlueCoat.IsSelected = true;
                }
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
            }
        }

        private string GetDressName(string v)
        {
            return v switch
            {
                "BC" => "Blue Coat",
                "GC" => "Green Coat",
                "BT" => "Blue Trouser",
                "GT" => "Green Trouser",
                "LSK" => "Long Sleeve Khaki",
                "SSK" => "Short Sleeve Khaki",
                "WBC" => "Women Blue Coat",
                "WGC" => "Women Green Coat",
                "BSL" => "Blue Slacks",
                "WBSLK" => "Women Blue Trouser",
                "WGSLK" => "Women Green Trouser",
                "WBSK" => "Women Blue Skirt",
                "WGSK" => "Women Green Skirt",
                _ => v,
            };
        }

        private Dictionary<string, string> GetDMSizeDetail(DataTable dtDetail)
        {
            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            for (int i = 0; i < dtDetail.Rows.Count; i++)
            {
                DataRow dataRow = dtDetail.Rows[i];
                string text = GetValue(dataRow["DMDress"]).Replace(" ", "");
                string text2 = GetValue(dataRow["Size"]);
                string value = GetValue(dataRow["LengthSize"]);
                if (value != "")
                {
                    text2 = text2 + "-" + value;
                }
                if (!dictionary.ContainsKey(text + "_" + text2))
                {
                    dictionary.Add(text + "_" + text2, GetValue(dataRow["RecruitID"]) + "_" + GetValue(dataRow["RecruitName"]));
                    continue;
                }
                string text3 = dictionary[text + "_" + text2];
                Dictionary<string, string> dictionary2 = dictionary;
                string key = text + "_" + text2;
                dictionary2[key] = dictionary2[key] + ", " + GetValue(dataRow["RecruitID"]) + "_" + GetValue(dataRow["RecruitName"]);
            }
            return dictionary;
        }

        private string GetValue(object obj)
        {
            try
            {
                return obj.ToString();
            }
            catch
            {
            }
            return "";
        }

        private string SwapName(string name)
        {
            name = name.Trim();
            //Commented By Gangadhar 02/15/2025 : For reverse the name aaded new function and modified on the SP
            //if (name.IndexOf(" ") > 0)
            //{
            //    string text = name.Substring(0, name.IndexOf(' ')).Trim();
            //    string text2 = name.Substring(name.IndexOf(' ')).Trim();
            //    name = text2 + " " + text;
            //}
            return name;
        }

        private void btnDM_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;
            try
            {
                int iD = Convert.ToInt32(button.Name.Split('_')[1]);
                Dressid = 17;
                AlterationDetails.RecruitID = iD;
                DataTable recruitByID = SBDataAccess.GetRecruitByID(Login.connectionString, iD);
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
                            Close();
                            break;
                        }
                    case "8":
                        {
                            DIWomen dIWomen = new DIWomen();
                            dIWomen.Show();
                            Close();
                            break;
                        }
                    case "9":
                        {
                            CareerRecruitersWomen careerRecruitersWomen = new CareerRecruitersWomen();
                            careerRecruitersWomen.Show();
                            Close();
                            break;
                        }
                    case "10":
                        {
                            CareerPlannersWomen careerPlannersWomen = new CareerPlannersWomen();
                            careerPlannersWomen.Show();
                            Close();
                            break;
                        }
                }
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
            }
        }

        private void btnPFC_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;
            try
            {
                int iD = Convert.ToInt32(button.Name.Split('_')[1]);
                if (dict.ContainsKey(iD.ToString()) && dict[iD.ToString()].IndexOf("NOLINK") == -1)
                {
                    AlterationDetails.RecruitID = iD;
                    DataTable recruitByID = SBDataAccess.GetRecruitByID(Login.connectionString, iD);
                    Dressid = 18;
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
                                Close();
                                break;
                            }
                        case "8":
                            {
                                DIWomen dIWomen = new DIWomen();
                                dIWomen.Show();
                                Close();
                                break;
                            }
                        case "9":
                            {
                                CareerRecruitersWomen careerRecruitersWomen = new CareerRecruitersWomen();
                                careerRecruitersWomen.Show();
                                Close();
                                break;
                            }
                        case "10":
                            {
                                CareerPlannersWomen careerPlannersWomen = new CareerPlannersWomen();
                                careerPlannersWomen.Show();
                                Close();
                                break;
                            }
                    }
                }
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
            }
        }

        private void btn_PreviewMouseButton(object sender, MouseButtonEventArgs e)
        {
            loading.Visibility = Visibility.Visible;
        }

        private void GetReports()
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

        private void btnHome_Click(object sender, RoutedEventArgs e)
        {
            MainMenu mainMenu = new MainMenu();
            mainMenu.Show();
            Close();
        }

        private void btn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button button = sender as Button;
                TextBlock textBlock = (TextBlock)button.Content;
                message = textBlock.Text;
                IsBusy = true;
                loading.Visibility = Visibility.Visible;
                BackgroundWorker backgroundWorker = new BackgroundWorker();
                AlertDetails alertDetails = new AlertDetails();
                alertDetails.Show();
                Close();
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DataTable recruitInSession = SBDataAccess.GetRecruitInSession(Login.connectionString);
                int num = SBDataAccess.UpdateRecruitVerified(Login.connectionString, recruitInSession);
                ApproveWarnings approveWarnings = new ApproveWarnings();
                approveWarnings.Show();
                Hide();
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

        private void btnNotes_Click(object sender, EventArgs e)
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

        private void GetDressMeasurementMismatch()
        {
            try
            {
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}