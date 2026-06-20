using AlterationRecords.DataAccess;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace AlterationRecords
{
	/// <summary>
	/// Interaction logic for Measurements.xaml
	/// </summary>
	public partial class Measurements : Window, IComponentConnector
	{
		public static Dictionary<string, string> Aletrs = new Dictionary<string, string>();

		public static Dictionary<string, int> maxvalue = new Dictionary<string, int>();

		public static Dictionary<string, int> RecruitID = new Dictionary<string, int>();

		public static int SessionID = 0;

		public static Dictionary<string, int> dicButtonCount = new Dictionary<string, int>();

		private int lblCount = 0;

		private int SleeveValue = 0;

		private Label lbl = new Label();

		private Button btn = new Button();

		private int recruitID = ((AlterationDetails.RecruitID > 0) ? AlterationDetails.RecruitID : Verify.recruitID);

		private string path = Environment.CurrentDirectory;

		private bool isReset = false;

		private const uint SC_CLOSE = 61536u;

		private DataTable dtAttributes = null;

		private DataTable dtSchools = null;

		private DataTable dtRecruitFit = null;

		private Dictionary<int, string> dicDMMeasurements = null;

		private Dictionary<int, string> dicPFCMeasurements = null;

		private Dictionary<int, int> dicRecruits = null;

		private bool inTabProcess = false;

		private int DMCount = 6;

		private Button previousButton = new Button();

		private Label previousLabel = new Label();

		private bool IsBusy = false;

		private const int WM_SYSCOMMAND = 274;

		private const int SC_MOVE = 61456;

		[DllImport("user32.dll")]
		private static extern IntPtr GetSystemMenu(IntPtr hwnd, bool revert);

		[DllImport("user32.dll")]
		private static extern bool DeleteMenu(IntPtr hMenu, uint position, uint flags);

		public Measurements()
		{
			InitializeComponent();
			base.SourceInitialized += Window1_SourceInitialized;
			try
			{
				dicButtonCount.Clear();
				dtAttributes = SBDataAccess.GetRecruitByID(Login.connectionString, recruitID);
				dtSchools = SBDataAccess.GetMeasurements(Login.connectionString, 0, 1);
				dicRecruits = SBDataAccess.GetRecruitDetails1(Login.connectionString, recruitID);
				dicDMMeasurements = SBDataAccess.GetDMMeasurements(Login.connectionString, recruitID, 1);
				dicPFCMeasurements = SBDataAccess.GetPFCMeasurements(Login.connectionString, recruitID, 1);
				dtRecruitFit = SBDataAccess.GetRecruitFit(Login.connectionString, recruitID);
				BindRecruitDetails(dtAttributes);
				BindPlusMinusImages();
				BindDressTabItems();
				CheckAndEnableDMOptions();
			}
			catch (Exception ex)
			{
				FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		private void BindDressTabItems()
		{
			TabItem tiGreencoat = TiGreencoat;
			TabItem tabItem = tiBlueTrou;
			TabItem tabItem2 = tiGreenTrou;
			TabItem tabItem3 = tiCam;
			TabItem tabItem4 = tiMore;
			TabItem tabItem5 = tiDM;
			bool flag2 = (tiPFC.IsEnabled = true);
			bool flag4 = (tabItem5.IsEnabled = flag2);
			bool flag6 = (tabItem4.IsEnabled = flag4);
			bool flag8 = (tabItem3.IsEnabled = flag6);
			bool flag10 = (tabItem2.IsEnabled = flag8);
			bool isEnabled = (tabItem.IsEnabled = flag10);
			tiGreencoat.IsEnabled = isEnabled;
			GetBCItems(Dress.BlueCoat, grdMeasurementItems, TiBlueCoat);
			GetBCItems(Dress.GreenCoat, grdGCMeasurementItems, TiGreencoat);
			GetBCItems(Dress.BlueTrousers, grdBTMeasurementItems, tiBlueTrou);
			GetBCItems(Dress.GreenTrousers, grdGTMeasurementItems, tiGreenTrou);
			GetBCItems(Dress.Cammies, grdCamMeasurementItems, tiCam);
			GetBCItems(Dress.More, grdMoreMeasurementItems, tiMore);
			GetDMPFCItems(Dress.DM, grdDMMeasurementItems, tiDM);
			GetDMPFCItems(Dress.PFC, grdPFCMeasurementItems, tiPFC);
			if (Verify.Dressid > 0)
			{
				switch ((Dress)Verify.Dressid)
				{
					case Dress.BlueCoat:
						TiBlueCoat.IsSelected = true;
						break;
					case Dress.GreenCoat:
						TiGreencoat.IsSelected = true;
						break;
					case Dress.BlueTrousers:
						tiBlueTrou.IsSelected = true;
						break;
					case Dress.GreenTrousers:
						tiGreenTrou.IsSelected = true;
						break;
					case Dress.DM:
						tiDM.IsSelected = true;
						break;
					case Dress.PFC:
						tiPFC.IsSelected = true;
						break;
				}
			}
			else
			{
				TiBlueCoat.IsSelected = true;
			}
		}

		private void BindPlusMinusImages()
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
					bitmapImage.UriSource = new Uri(path + "/Images/" + GetButtonStyle(btn.Name) + "Rows_Button_White_" + GetColor(btn, "W") + ".png", UriKind.Absolute);
					bitmapImage.EndInit();
					imageBrush.ImageSource = bitmapImage;
					btn.Background = imageBrush;
				}
				else
				{
					ImageBrush imageBrush2 = new ImageBrush();
					BitmapImage bitmapImage2 = new BitmapImage();
					bitmapImage2.BeginInit();
					bitmapImage2.UriSource = new Uri(path + "/Images/" + GetButtonStyle(btn.Name) + "Rows_Button_Pink_" + GetColor(btn, "B") + ".png", UriKind.Absolute);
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
			if (text.IndexOf("gc_") >= 0 || text.IndexOf("gt_") >= 0)
			{
				return "G";
			}
			if (text.IndexOf("dm_") >= 0)
			{
				try
				{
					if (text.IndexOf("green") > 0)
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

		private string GetButtonStyle(string btnName)
		{
			return "5";
		}

		private void Add(Label lbl, Button btn)
		{
			try
			{
				int num = 0;
				int num2 = Util.CInt(lbl.Content);
				SleeveValue = Util.CInt(lbl.Content);
				int num3 = 0;
				foreach (KeyValuePair<string, int> item in dicButtonCount)
				{
					if (item.Key.ToLower().Contains("pfc_btn") && item.Value != 0)
					{
						num3 += item.Value;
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
					bitmapImage.UriSource = new Uri(path + "/Images/" + GetButtonStyle(btn.Name) + "Rows_Button_White_" + GetColor(btn, "W") + ".png", UriKind.Absolute);
					bitmapImage.EndInit();
					imageBrush.ImageSource = bitmapImage;
					btn.Background = imageBrush;
					return;
				}
				if (SleeveValue > 0)
				{
					lbl.Visibility = Visibility.Visible;
					if (SleeveValue < num && num > 0)
					{
						SleeveValue = Util.CInt(SleeveValue) + 1;
					}
					else if (num == 0)
					{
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
					bitmapImage2.UriSource = new Uri(path + "/Images/" + GetButtonStyle(btn.Name) + "Rows_Button_Pink_" + GetColor(btn, "B") + ".png", UriKind.Absolute);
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
				if (SleeveValue > 0)
				{
					if (btn.Name.ToLower().IndexOf("bc_btnreplacecollar") > -1)
					{
						GetButton(grdMeasurementItems, SleeveValue, "bc_btnhooks");
					}
					else if (btn.Name.ToLower().IndexOf("bc_btnhooks") > -1)
					{
						GetButton(grdMeasurementItems, SleeveValue, "bc_btnreplacecollar");
					}
					else if (btn.Name.ToLower().IndexOf("bc_btnshoulders") > -1)
					{
						GetButton(grdMeasurementItems, SleeveValue, "bc_btnshoulderpadding");
					}
					else if (btn.Name.ToLower().IndexOf("gc_btnshoulders") > -1)
					{
						GetButton(grdGCMeasurementItems, SleeveValue, "gc_btnshoulderpadding");
					}
					else if (btn.Name.ToLower().IndexOf("bc_btnshoulderpadding") > -1)
					{
						GetButton(grdMeasurementItems, SleeveValue, "bc_btnshoulders");
					}
					else if (btn.Name.ToLower().IndexOf("gc_btnshoulderpadding") > -1)
					{
						GetButton(grdGCMeasurementItems, SleeveValue, "gc_btnshoulders");
					}
                    //Added By Gangadhar on 03/20/2025 Start
                    else if (btn.Name.ToLower().IndexOf("bc_btncoatfront") > -1)
                    {
                        GetButton(grdMeasurementItems, 0, "bc_btnadjustfrontpanel");
                    }
                    else if (btn.Name.ToLower().IndexOf("gc_btncoatfront") > -1)
                    {
                        GetButton(grdGCMeasurementItems, 0, "gc_btnadjustfrontpanel");
                    }
                    //Added By Gangadhar on 03/20/2025 End
                }
                if (btn.Name.ToLower().IndexOf("bc_btnpfcbutton") > -1 || btn.Name.ToLower().IndexOf("gc_btnpfcbutton") > -1)
				{
					if (SleeveValue > 0)
					{
						GetButton(grdGCMeasurementItems, 1, "gc_btnpfcbutton");
						GetButton(grdMeasurementItems, 1, "bc_btnpfcbutton");
					}
				}
				else if (btn.Name.ToLower().IndexOf("bt_btn") > -1 || btn.Name.ToLower().IndexOf("gt_btn") > -1)
				{
					if (btn.Name.ToLower() == "bt_btnwaist")
					{
						if (SleeveValue > 0)
						{
							GetButton(grdBTMeasurementItems, SleeveValue, "bt_btnseat");
						}
					}
					else if (btn.Name.ToLower() == "gt_btnwaist" && SleeveValue > 0)
					{
						GetButton(grdGTMeasurementItems, SleeveValue, "gt_btnseat");
					}
				}
				else
				{
					if (btn.Name.ToLower().IndexOf("pfc_btn") <= -1)
					{
						return;
					}
					if (SleeveValue > 0)
					{
						if (num3 == 0)
						{
							for (int i = 0; i < 2; i++)
							{
								string dmbtName = "dm_btnbluecoat";
								if (i == 1)
								{
									dmbtName = "dm_btngreencoat";
								}
								ClearDMData(dmbtName);
							}
							CheckMenuTick("dm");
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
						else
						{
							num3 += SleeveValue;
							num3 -= num2;
							int num4 = Math.Min(7, num3);
						}
						tiPFC.Focus();
					}
					btn.Focus();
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
			string text = "";
			if (btn.Name.ToLower().IndexOf("bc_btn") > -1 || btn.Name.ToLower().IndexOf("gc_btn") > -1 || btn.Name.ToLower().IndexOf("pfc_btn") > -1)
			{
				if (btn.Name.ToLower().IndexOf("bc_btn") > -1 || btn.Name.ToLower().IndexOf("pfc_btnbluecoat") > -1)
				{
					text = "dm_btnbluecoat";
				}
				else if (btn.Name.ToLower().IndexOf("gc_btn") > -1 || btn.Name.ToLower().IndexOf("pfc_btngreencoat") > -1)
				{
					text = "dm_btngreencoat";
				}
			}
			else if (btn.Name.ToLower().IndexOf("bt_btn") > -1 || btn.Name.ToLower().IndexOf("gt_btn") > -1)
			{
				text = ((btn.Name.ToLower().IndexOf("bt_btn") <= -1) ? "dm_btngreentrouser" : "dm_btnbluetrouser");
			}
			else if (btn.Name.ToLower().IndexOf("dm_btnbluetrouser") > -1 || btn.Name.ToLower().IndexOf("dm_btngreentrouser") > -1)
			{
				Grid grid = grdBTMeasurementItems;
				if (btn.Name.ToLower().IndexOf("dm_btnbluetrouser") < 0)
				{
					grid = grdGTMeasurementItems;
				}
				if (SleeveValue > 0)
				{
					ReduceCountsWhenDMSelected(grid, btn);
				}
			}
			else if (btn.Name.ToLower().IndexOf("dm_btnbluecoat") > -1 || btn.Name.ToLower().IndexOf("dm_btngreencoat") > -1)
			{
				Grid grid2 = grdMeasurementItems;
				bool flag = btn.Name.ToLower().IndexOf("dm_btnbluecoat") >= 0;
				if (!flag)
				{
					grid2 = grdGCMeasurementItems;
				}
				if (SleeveValue > 0)
				{
					ReduceCountsWhenDMSelected(grid2, btn);
					if (flag)
					{
						CheckMenuTick("bc");
						GetButton(grdPFCMeasurementItems, 0, "pfc_btnbluecoat");
					}
					else
					{
						CheckMenuTick("gc");
						GetButton(grdPFCMeasurementItems, 0, "pfc_btngreencoat");
					}
					CheckMenuTick("pfc");
					tiDM.Focus();
				}
				int num = 0;
				foreach (KeyValuePair<string, int> item in dicButtonCount)
				{
					if (item.Key.ToLower().Contains("pfc_btn") && item.Value != 0)
					{
						num += item.Value;
					}
				}
			}
			if (text != "")
			{
				ClearDMData(text);
				int num2 = 0;
				foreach (KeyValuePair<string, int> item2 in dicButtonCount)
				{
					if (item2.Key.ToLower().Contains("dm_") && item2.Value != 0)
					{
						num2 += item2.Value;
					}
				}
				if (num2 == 0)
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

		private void ReduceCountsWhenDMSelected(Grid grid, Button btn)
		{
			int num = 0;
			foreach (Button child in grid.Children)
			{
				Button button2 = child;
				Grid grid2 = new Grid();
				grid2 = (Grid)button2.Content;
				Label label = new Label();
				label = (Label)grid2.Children[1];
				int num2 = 0;
				try
				{
					num2 = Util.CInt(label.Content);
				}
				catch
				{
				}
				if (num2 > 0)
				{
					num2--;
				}
				num += num2;
				if (button2.Name.ToLower().IndexOf("btnskirt") > 0 && num2 == 1)
				{
					num2--;
					num--;
				}
				label.Content = num2.ToString();
				int num3 = Util.CInt(label.Content);
				if (dicButtonCount.ContainsKey(button2.Name))
				{
					dicButtonCount[button2.Name] = num3;
				}
				else
				{
					dicButtonCount.Add(button2.Name, num3);
				}
				if (num3 > 0)
				{
					label.Visibility = Visibility.Visible;
					ImageBrush imageBrush = new ImageBrush();
					BitmapImage bitmapImage = new BitmapImage();
					bitmapImage.BeginInit();
					bitmapImage.UriSource = new Uri(path + "/Images/" + GetButtonStyle(button2.Name) + "Rows_Button_Pink_" + GetColor(button2, "B") + ".png", UriKind.Absolute);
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
					bitmapImage2.UriSource = new Uri(path + "/Images/" + GetButtonStyle(button2.Name) + "Rows_Button_White_" + GetColor(button2, "W") + ".png", UriKind.Absolute);
					bitmapImage2.EndInit();
					imageBrush2.ImageSource = bitmapImage2;
					button2.Background = imageBrush2;
				}
			}
			if (num == 0)
			{
				if (btn.Name.ToLower().IndexOf("dm_btnbluetrouser") >= 0)
				{
					tiBlueTrou.Style = (Style)FindResource("BlueTrouTabItemStyle");
				}
				else if (btn.Name.ToLower().IndexOf("dm_btngreentrouser") >= 0)
				{
					tiGreenTrou.Style = (Style)FindResource("GreenTrouTabItemStyle");
				}
				else if (btn.Name.ToLower().IndexOf("dm_btngreencoat") >= 0)
				{
					TiGreencoat.Style = (Style)FindResource("GreenCoatTabItemStyle");
				}
				else if (btn.Name.ToLower().IndexOf("dm_btnbluecoat") >= 0)
				{
					TiBlueCoat.Style = (Style)FindResource("GreenCoatTabItemStyle");
				}
			}
			tiDM.Focus();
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
				SleeveValue = Util.CInt((lbl.Content.ToString() == "") ? ((object)0) : lbl.Content);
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
					bitmapImage.UriSource = new Uri(path + "/Images/" + GetButtonStyle(btn.Name) + "Rows_Button_White_" + GetColor(btn, "W") + ".png", UriKind.Absolute);
					bitmapImage.EndInit();
					imageBrush.ImageSource = bitmapImage;
					btn.Background = imageBrush;
					if (btn.Name.ToLower().IndexOf("bc_btnpfcbutton") > -1)
					{
						imgPFC.Visibility = Visibility.Hidden;
						imgGCPFC.Visibility = Visibility.Hidden;
					}
					else if (btn.Name.ToLower().IndexOf("gc_btnpfcbutton") > -1)
					{
						imgGCPFC.Visibility = Visibility.Hidden;
						imgPFC.Visibility = Visibility.Hidden;
					}
				}
				if (btn.Name.ToLower().IndexOf("bt_btnwaist") > -1)
				{
					if (!btn.Name.ToLower().Contains("band"))
					{
						int num = ((!(lbl.Content.ToString() == "")) ? Util.CInt(SleeveValue) : 0);
					}
				}
				else if (btn.Name.ToLower().IndexOf("gt_btnwaist") > -1)
				{
					if (!btn.Name.ToLower().Contains("band"))
					{
						int num2 = ((!(lbl.Content.ToString() == "")) ? Util.CInt(SleeveValue) : 0);
					}
				}
				else if (btn.Name.ToLower().IndexOf("bc_btnreplacecollar") > -1)
				{
					GetButton(grdMeasurementItems, SleeveValue, "bc_btnhooks");
				}
				else if (btn.Name.ToLower().IndexOf("bc_btnhooks") > -1)
				{
					GetButton(grdMeasurementItems, SleeveValue, "bc_btnreplacecollar");
				}
				else if (btn.Name.ToLower().IndexOf("bc_btnshoulders") > -1)
				{
					GetButton(grdMeasurementItems, SleeveValue, "bc_btnshoulderpadding");
				}
				else if (btn.Name.ToLower().IndexOf("bc_btnshoulderpadding") > -1)
				{
					GetButton(grdMeasurementItems, SleeveValue, "bc_btnshoulders");
				}
				else if (btn.Name.ToLower().IndexOf("gc_btnshoulders") > -1)
				{
					GetButton(grdGCMeasurementItems, SleeveValue, "gc_btnshoulderpadding");
				}
				else if (btn.Name.ToLower().IndexOf("gc_btnshoulderpadding") > -1)
				{
					GetButton(grdGCMeasurementItems, SleeveValue, "gc_btnshoulders");
				}
				else if (btn.Name.ToLower().IndexOf("bc_btnpfcbutton") > -1 || btn.Name.ToLower().IndexOf("gc_btnpfcbutton") > -1)
				{
					int num3 = ((!(lbl.Content.ToString() == "")) ? Util.CInt(SleeveValue) : 0);
					if (SleeveValue == 0)
					{
						GetButton(grdGCMeasurementItems, SleeveValue, "gc_btnpfcbutton");
						GetButton(grdMeasurementItems, SleeveValue, "bc_btnpfcbutton");
					}
					else if (SleeveValue > 0)
					{
						GetButton(grdGCMeasurementItems, SleeveValue, "gc_btnpfcbutton");
						GetButton(grdMeasurementItems, SleeveValue, "bc_btnpfcbutton");
					}
				}
				else
				{
					if (btn.Name.ToLower().IndexOf("pfc_btn") <= -1)
					{
						return;
					}
					int num4 = 0;
					foreach (KeyValuePair<string, int> item in dicButtonCount)
					{
						if (item.Key.ToLower().Contains("pfc_") && item.Value != 0)
						{
							num4 += item.Value;
						}
					}
					int sleeveValue = SleeveValue;
					SleeveValue = sleeveValue;
					if (num4 == 0)
					{
						int num5 = 0;
						foreach (KeyValuePair<string, int> item2 in dicButtonCount)
						{
							if (item2.Key.ToLower().Contains("more_") && !item2.Key.ToLower().Contains("more_btnchevronssewon") && item2.Value != 0)
							{
								num5 += item2.Value;
							}
						}
						if (num5 == 0)
						{
							tiMore.Style = (Style)FindResource("MoreTabItemStyle");
							tiMore.IsSelected = false;
							tiPFC.Focus();
						}
						imgPFCPFC.Visibility = Visibility.Hidden;
					}
					tiPFC.Focus();
				}
			}
			catch (Exception ex)
			{
				FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		private void GetBCItems(Dress dress, Grid grdName, TabItem Ti)
		{
			try
			{
				dtSchools.DefaultView.RowFilter = "DressID =" + (int)dress;
				DataView defaultView = dtSchools.DefaultView;
				if (dress == Dress.More && !isReset)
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
							Ti.Style = (Style)FindResource("GreenCoatDisabledTabItemStyle");
							break;
						case "tibluetrou":
							Ti.Style = (Style)FindResource("BlueTrouDisabledTabItemStyle");
							break;
						case "tigreentrou":
							Ti.Style = (Style)FindResource("GreenTrouDisabledTabItemStyle");
							break;
						case "ticam":
							Ti.Style = (Style)FindResource("CamTabDisabledItemStyle");
							break;
						case "tidm":
							Ti.Style = (Style)FindResource("DMDisabledTabItemStyle");
							break;
						case "tipfc":
							Ti.Style = (Style)FindResource("PFCDisabledTabItemStyle");
							break;
					}
				}
				int num4 = Util.CInt(grdName.ColumnDefinitions.Count);
				int num5 = Util.CInt(Math.Ceiling((decimal)num3 / (decimal)num4));
				grdName.Height = num5 * 110 + num5 * 2;
				for (int j = 0; j < num5; j++)
				{
					RowDefinition value = new RowDefinition();
					grdName.RowDefinitions.Add(value);
					string text = "";
					for (int k = 0; k < grdName.ColumnDefinitions.Count; k++)
					{
						if (num3 == num2)
						{
							return;
						}
						switch (dress)
						{
							case Dress.BlueCoat:
								text = "BC_";
								break;
							case Dress.GreenCoat:
								text = "GC_";
								break;
							case Dress.BlueTrousers:
								text = "BT_";
								break;
							case Dress.GreenTrousers:
								text = "GT_";
								break;
							case Dress.Cammies:
								text = "CAM_";
								break;
							case Dress.More:
								text = "MORE_";
								break;
						}
						string text2 = text + "btn" + defaultView[num2]["Abbrivation"].ToString().Trim().Replace(" ", "");
						Button button = new Button();
						button.Name = text2;
						button.Click += btn_Click;
						button.BorderThickness = new Thickness(0.0);
						button.Style = (Style)FindResource("ImageButtonStyle_N");
						button.CommandParameter = ((defaultView[num2]["FirstPressValue"].ToString() != "") ? defaultView[num2]["FirstPressValue"] : ((object)(-1)));
						if (!maxvalue.Keys.Contains(text2))
						{
							maxvalue.Add(text2, (defaultView[num2]["MaxValue"].ToString() != "") ? Util.CInt(defaultView[num2]["MaxValue"]) : (-1));
						}
						ImageBrush imageBrush = new ImageBrush();
						BitmapImage bitmapImage = new BitmapImage();
						bitmapImage.BeginInit();
						bitmapImage.UriSource = new Uri(path + "/Images/" + GetButtonStyle(button.Name) + "Rows_Button_White_" + GetColor(button, "W") + ".png", UriKind.Absolute);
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
								label.Content = defaultView[num2]["Abbrivation"].ToString();
								label.Style = (Style)FindResource("NameLabel");
								Grid.SetColumn(label, 0);
								grid.Children.Add(label);
								continue;
							}
							DataColumn dataColumn = new DataColumn(text2);
							Label label2 = new Label();
							label2.Name = "lbl" + defaultView[num2]["Abbrivation"].ToString().Trim().Replace(" ", "") + "Value";
							label2.Margin = new Thickness(0.0, 0.0, 0.0, 0.0);
							label2.Style = (Style)FindResource("IncrementLabel_N");
							Grid.SetColumn(label2, 1);
							grid.Children.Add(label2);
							if (recruitID > 0 && dtAttributes.Rows[0]["IsSyncedUp"].ToString() == "False")
							{
								txtNotes.Text = dtAttributes.Rows[0]["Note"].ToString();
								int recruitValue = getRecruitValue(Util.CInt(defaultView[num2]["MeasurementAttributeID"]));
								label2.Content = ((recruitValue > 0) ? recruitValue.ToString() : "");
								if (!dicButtonCount.Keys.Contains(text2))
								{
									dicButtonCount.Add(text2, recruitValue);
								}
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
								bitmapImage2.UriSource = new Uri(path + "/Images/" + GetButtonStyle(button.Name) + "Rows_Button_Pink_" + GetColor(button, "B") + ".png", UriKind.Absolute);
								bitmapImage2.EndInit();
								imageBrush2.ImageSource = bitmapImage2;
								button.Background = imageBrush2;
								if (label != null)
								{
									label.Style = (Style)FindResource("NameLabel_W");
								}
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
										Ti.Style = (Style)FindResource("BlueTrouTabItemStyleTick");
										Ti.IsSelected = false;
										break;
									case "tigreentrou":
										Ti.Style = (Style)FindResource("GreenTrouTabItemStyleTick");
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
									case "tidm":
										Ti.Style = (Style)FindResource("DMTabItemStyleTick");
										Ti.IsSelected = false;
										break;
									case "tipfc":
										Ti.Style = (Style)FindResource("PFCTabItemStyleTick");
										Ti.IsSelected = false;
										break;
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
				throw ex;
			}
		}

		private void GetDMPFCItems(Dress dress, Grid grdName, TabItem Ti)
		{
			if (dress == Dress.DM)
			{
				int num = Util.CInt(grdName.ColumnDefinitions.Count);
				List<string> list = new List<string>();
				List<int> list2 = new List<int>();
				List<int> list3 = new List<int>();
				List<int> list4 = new List<int>();
				List<int> list5 = new List<int>();
				DataTable dMButtonData = SBDataAccess.GetDMButtonData(Login.connectionString, 1);
				if (dMButtonData == null || dMButtonData.Rows.Count <= 0)
				{
					return;
				}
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
							string text2 = text + "btn" + list[i].ToString().Trim().Replace(" ", "");
							Button button = new Button();
							button.Name = text2;
							button.Click += btn_Click;
							button.BorderThickness = new Thickness(0.0);
							button.Style = (Style)FindResource("DMButtonStyle");
							button.CommandParameter = list3[i];
							if (!maxvalue.Keys.Contains(text2))
							{
								maxvalue.Add(text2, list4[i]);
							}
							ImageBrush imageBrush = new ImageBrush();
							BitmapImage bitmapImage = new BitmapImage();
							bitmapImage.BeginInit();
							bitmapImage.UriSource = new Uri(path + "/Images/" + GetButtonStyle(button.Name) + "Rows_Button_White_" + GetColor(button, "W") + ".png", UriKind.Absolute);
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
								DataColumn dataColumn = new DataColumn(text2);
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
									if (!dicButtonCount.Keys.Contains(text2))
									{
										dicButtonCount.Add(text2, dMRecruitValue);
									}
								}
								if ((dtAttributes.Rows[0]["LastModifiedDate"].ToString() == "" &&
									dtAttributes.Rows[0]["IsMeasured"].ToString() == "False") ||
									dtAttributes.Rows[0]["IsSyncedUp"].ToString() == "True")
								{
								}
								else if (dtRecruitFit.Rows.Count > 0 && (!(dtRecruitFit.Rows[0]["IsFirstFit"].ToString() == "True") ||
									!(dtRecruitFit.Rows[0]["IsSecondFit"].ToString() == "False") ||
									!(dtRecruitFit.Rows[0]["IsThirdFit"].ToString() == "False") ||
									!(dtRecruitFit.Rows[0]["IsFourthFit"].ToString() == "False") ||
									!(dtAttributes.Rows[0]["LastModifiedDate"].ToString() != "")))
								{ 
								
								}
								if (Util.CInt(label2.Content) > 0)
								{
									label2.Visibility = Visibility.Visible;
									button.Style = (Style)FindResource("DMButtonStyle");
									ImageBrush imageBrush2 = new ImageBrush();
									BitmapImage bitmapImage2 = new BitmapImage();
									bitmapImage2.BeginInit();
									bitmapImage2.UriSource = new Uri(path + "/Images/" + GetButtonStyle(button.Name) + "Rows_Button_Pink_" + GetColor(button, "B") + ".png", UriKind.Absolute);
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
							dataTable = SBDataAccess.GetSizeList(Login.connectionString, list2[i], 1);
						}
						else
						{
							comboBox.Name = "DM_COM_LENGTH_" + list2[i];
							dataTable = SBDataAccess.GetLengthList(Login.connectionString, list2[i], 1);
							if (list2[i] == 53)
							{
								comboBox.Visibility = Visibility.Hidden;
							}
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
			DataTable chevlonData = SBDataAccess.GetChevlonData(Login.connectionString, 1);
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
				string text3 = "";
				for (int m = 0; m < grdName.ColumnDefinitions.Count; m++)
				{
					if (chevlonData.Rows.Count == num2)
					{
						return;
					}
					text3 = "PFC_";
					string text4 = text3 + "btn" + list6[num2].ToString().Trim().Replace(" ", "");
					Button button2 = new Button();
					button2.Name = text4;
					button2.Click += btn_Click;
					button2.BorderThickness = new Thickness(0.0);
					button2.Style = (Style)FindResource("ImageButtonStyle_N");
					button2.CommandParameter = ((list8[num2].ToString() != "") ? list8[num2] : (-1));
					if (!maxvalue.Keys.Contains(text4))
					{
						maxvalue.Add(text4, (list9[num2].ToString() != "") ? Util.CInt(list9[num2]) : (-1));
					}
					ImageBrush imageBrush3 = new ImageBrush();
					BitmapImage bitmapImage3 = new BitmapImage();
					bitmapImage3.BeginInit();
					bitmapImage3.UriSource = new Uri(path + "/Images/" + GetButtonStyle(button2.Name) + "Rows_Button_White_" + GetColor(button2, "W") + ".png", UriKind.Absolute);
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
						DataColumn dataColumn2 = new DataColumn(text4);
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
							if (!dicButtonCount.Keys.Contains(text4))
							{
								dicButtonCount.Add(text4, pFCRecruitValue);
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
							bitmapImage4.UriSource = new Uri(path + "/Images/" + GetButtonStyle(button2.Name) + "Rows_Button_Pink_" + GetColor(button2, "B") + ".png", UriKind.Absolute);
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

		private int getRecruitValue(int measurementID)
		{
			if (dicRecruits.ContainsKey(measurementID))
			{
				return dicRecruits[measurementID];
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

		private void GetMeasurementDetails()
		{
			try
			{
				Dictionary<string, int> dictionary = new Dictionary<string, int>();
				Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
				Dictionary<string, string> dictionary3 = new Dictionary<string, string>();
				DataTable abbrivations = SBDataAccess.GetAbbrivations(Login.connectionString, 1);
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
					abbrivations.DefaultView.RowFilter = "DressID =" + row["DressID"];
					defaultView = abbrivations.DefaultView;
					if (row["DressID"].ToString() == 5.ToString() && !isReset)
					{
						defaultView.Delete(8);
					}
					switch (row["DressID"].ToString())
					{
						case "1":
							grid = grdMeasurementItems;
							break;
						case "2":
							grid = grdGCMeasurementItems;
							break;
						case "9":
							grid = grdBTMeasurementItems;
							break;
						case "10":
							grid = grdGTMeasurementItems;
							break;
						case "4":
							grid = grdCamMeasurementItems;
							break;
						case "5":
							grid = grdMoreMeasurementItems;
							break;
					}
					for (int i = 0; i < defaultView.Count; i++)
					{
						button = (Button)grid.Children[i];
						Grid grid2 = (Grid)button.Content;
						Label label = (Label)grid2.Children[1];
						string name = button.Name;
						if (label.Content == null)
						{
							label.Content = 0;
						}
						if (recruitByID.Rows[0]["LastModifiedDate"].ToString() == "")
						{
							if (name.ToLower().IndexOf("gt_btnwaist") > -1)
							{
								if (!name.ToLower().Contains("band"))
								{
									int num = Util.CInt(label.Content);
								}
							}
							else if (name.ToLower().IndexOf("bt_btnwaist") > -1)
							{
								if (!name.ToLower().Contains("band"))  
								{
									int num2 = Util.CInt(label.Content);
								}
							}
							else if (name.ToLower().IndexOf("bc_btnpfcbutton") > -1 || name.ToLower().IndexOf("gc_btnpfcbutton") > -1)
							{
								int num3 = Util.CInt(label.Content);
								if (num3 > 0)
								{
									if (!dictionary.Keys.Contains("BC_btnPFCButton"))
									{
										dictionary.Add("BC_btnPFCButton", 1);
									}
									if (!dictionary.Keys.Contains("GC_btnPFCButton"))
									{
										dictionary.Add("GC_btnPFCButton", 1);
									}
								}
							}
						}
						int num4 = Util.CInt(label.Content);
						if (num4 >= 0 && !dictionary.Keys.Contains(name))
						{
							dictionary.Add(name, num4);
							if (!RecruitID.Keys.Contains(name))
							{
								RecruitID.Add(name, recruitID);
							}
						}
					}
				}
				grid = grdDMMeasurementItems;
				List<string> list = new List<string>();
				List<int> list2 = new List<int>();
				DataTable dMButtonData = SBDataAccess.GetDMButtonData(Login.connectionString, 1);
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
					int num5 = j * 3;
					button = (Button)grid.Children[num5];
					Grid grid3 = (Grid)button.Content;
					Label label2 = (Label)grid3.Children[1];
					string name2 = button.Name;
					if (label2.Content == null)
					{
						label2.Content = 0;
					}
					int num6 = Util.CInt(label2.Content);
					if (num6 >= 0 && !dictionary2.Keys.Contains(name2))
					{
						int num7 = 0;
						int num8 = 0;
						ComboBox comboBox = (ComboBox)grid.Children[num5 + 1];
						if (comboBox.Visibility != Visibility.Hidden)
						{
							num7 = Util.CInt(comboBox.SelectedValue);
						}
						ComboBox comboBox2 = (ComboBox)grid.Children[num5 + 2];
						if (comboBox2.Visibility != Visibility.Hidden)
						{
							num8 = Util.CInt(comboBox2.SelectedValue);
						}
						dictionary2.Add(name2, num6.ToString() + "," + list2[j] + "," + num7 + "," + num8);
						if (!RecruitID.Keys.Contains(name2))
						{
							RecruitID.Add(name2, recruitID);
						}
					}
				}
				grid = grdPFCMeasurementItems;
				List<string> list3 = new List<string>();
				List<int> list4 = new List<int>();
				DataTable chevlonData = SBDataAccess.GetChevlonData(Login.connectionString, 1);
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
					int num9 = Util.CInt(label3.Content);
					if (num9 >= 0 && !dictionary3.Keys.Contains(name3))
					{
						dictionary3.Add(name3, num9.ToString() + "," + list4[k]);
						if (!RecruitID.Keys.Contains(name3))
						{
							RecruitID.Add(name3, recruitID);
						}
					}
				}
				Dictionary<string, string> dictionary4 = VerifyValues(dictionary);
				if (!dictionary.Keys.Contains("MORE_btnAcceleratedDlvry"))
				{
					dictionary.Add("MORE_btnAcceleratedDlvry", 0);
				}
				int num10 = dictionary.Sum((KeyValuePair<string, int> v) => v.Value);
				try
				{
					num10 += dicButtonCount.Sum((KeyValuePair<string, int> v) => v.Value);
				}
				catch
				{
				}
				if (num10 <= 0)
				{
					MessageBox.Show("You have not recorded any measurements. Submit will not save any information.");
				}
				else if (dictionary4.Count > 0)
				{
					string text = "";
					foreach (KeyValuePair<string, string> aletr in Aletrs)
					{
						string[] array = aletr.Key.Split('_');
						text = text + array[1].Replace("btn", "") + ",";
					}
					text = text.Trim().Remove(text.Trim().LastIndexOf(","));
					if (MessageBox.Show("Warning: The number of alteration(s) you've entered for " + text + " isn't standard.Are you sure you want to continue?", "Confirm", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
					{
						return;
					}
					int num11 = 0;
					if (dictionary.Count > 0)
					{
						num11 = SBDataAccess.InsertMeasurementsRTR(Login.connectionString, dictionary, recruitID, txtNotes.Text.Replace("'", "''"), Login.tailorID, 1, Login.UserID);
						int num12 = SBDataAccess.InsertMeasurementsDM(Login.connectionString, dictionary2, recruitID, txtNotes.Text.Replace("'", "''"), Login.tailorID, 1, Login.UserID);
						int num13 = SBDataAccess.InsertMeasurementsPFC(Login.connectionString, dictionary3, recruitID, txtNotes.Text.Replace("'", "''"), Login.tailorID, 1, Login.UserID);
						int fileIDByRecruit = SBDataAccess.GetFileIDByRecruit(Login.connectionString, recruitID);
						SessionID = fileIDByRecruit;
					}
					if (num11 > 0)
					{
						int num14 = SBDataAccess.UpdateRecruitMeasured(Login.connectionString, 1, recruitID);
						if (Login.roleID == 3)
						{
							AlterationDetails alterationDetails = new AlterationDetails();
							alterationDetails.Show();
							base.Closing -= Window_Closing;
							Close();
						}
						else
						{
							Verify verify = new Verify();
							verify.Show();
							base.Closing -= Window_Closing;
							Close();
						}
					}
				}
				else
				{
					int num15 = 0;
					if (dictionary.Count > 0)
					{
						num15 = SBDataAccess.InsertMeasurementsRTR(Login.connectionString, dictionary, recruitID, txtNotes.Text.Replace("'", "''"), Login.tailorID, 1, Login.UserID);
						int num16 = SBDataAccess.InsertMeasurementsDM(Login.connectionString, dictionary2, recruitID, txtNotes.Text.Replace("'", "''"), Login.tailorID, 1, Login.UserID);
						int num17 = SBDataAccess.InsertMeasurementsPFC(Login.connectionString, dictionary3, recruitID, txtNotes.Text.Replace("'", "''"), Login.tailorID, 1, Login.UserID);
						int fileIDByRecruit2 = SBDataAccess.GetFileIDByRecruit(Login.connectionString, recruitID);
						SessionID = fileIDByRecruit2;
					}
					if (num15 > 0)
					{
						int num18 = SBDataAccess.UpdateRecruitMeasured(Login.connectionString, 1, recruitID);
						AlterationDetails alterationDetails2 = new AlterationDetails();
						alterationDetails2.Show();
						base.Closing -= Window_Closing;
						Close();
					}
				}
			}
			catch (Exception ex)
			{
				FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
				MessageBox.Show(ex.Message);
				Loading.Visibility = Visibility.Hidden;
			}
		}

		private void CheckAndEnableDMOptions()
		{
			List<string> list = new List<string> { "Blue Coat", "Green Coat", "Blue Trouser", "Green Trouser", "LS Khaki", "SS Khaki" };
			List<int> list2 = new List<int> { 1, 2, 9, 10, 52, 53 };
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
				SleeveValue = Util.CInt(label.Content);
				dicButtonCount[button.Name] = SleeveValue;
				if (SleeveValue > 0)
				{
					label.Visibility = Visibility.Visible;
					ImageBrush imageBrush = new ImageBrush();
					BitmapImage bitmapImage = new BitmapImage();
					bitmapImage.BeginInit();
					bitmapImage.UriSource = new Uri(path + "/Images/" + GetButtonStyle(buttonName) + "Rows_Button_Pink_" + GetColor(button, "B") + ".png", UriKind.Absolute);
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
					bitmapImage2.UriSource = new Uri(path + "/Images/" + GetButtonStyle(buttonName) + "Rows_Button_White_" + GetColor(button, "W") + ".png", UriKind.Absolute);
					bitmapImage2.EndInit();
					imageBrush2.ImageSource = bitmapImage2;
					button.Background = imageBrush2;
				}
				break;
			}
		}

		private void BindRecruitDetails(DataTable dtRecruit)
		{
			try
			{
				if (recruitID <= 0)
				{
					return;
				}
				string text = "";
				text = dtRecruit.Rows[0]["PlatoonNumber"].ToString();
				Label label = lblName;
				Label label2 = lblGCoatName;
				Label label3 = lblBTName;
				Label label4 = lblGTName;
				Label label5 = lblCamName;
				Label label6 = lblMName;
				Label label7 = lblDName;
				object obj2 = (lblPFCName.Content = dtRecruit.Rows[0]["RecruitName"]);
				object obj4 = (label7.Content = obj2);
				object obj6 = (label6.Content = obj4);
				object obj8 = (label5.Content = obj6);
				object obj10 = (label4.Content = obj8);
				object obj12 = (label3.Content = obj10);
				object content = (label2.Content = obj12);
				label.Content = content;
				Label label8 = lblID;
				Label label9 = lblGCoatID;
				Label label10 = lblBTID;
				Label label11 = lblGTID;
				Label label12 = lblCamID;
				Label label13 = lblMID;
				Label label14 = lblDID;
				obj2 = (lblPFCID.Content = dtRecruit.Rows[0]["SSN"].ToString().Substring(dtRecruit.Rows[0]["SSN"].ToString().Trim().Length - 4, 4));
				obj4 = (label14.Content = obj2);
				obj6 = (label13.Content = obj4);
				obj8 = (label12.Content = obj6);
				obj10 = (label11.Content = obj8);
				obj12 = (label10.Content = obj10);
				content = (label9.Content = obj12);
				label8.Content = content;
				Label label15 = lblNum;
				Label label16 = lblGCoatNum;
				Label label17 = lblBTNum;
				Label label18 = lblGTNum;
				Label label19 = lblCamNum;
				Label label20 = lblMNum;
				Label label21 = lblDNum;
				obj2 = (lblPFCNum.Content = "PLT " + text);
				obj4 = (label21.Content = obj2);
				obj6 = (label20.Content = obj4);
				obj8 = (label19.Content = obj6);
				obj10 = (label18.Content = obj8);
				obj12 = (label17.Content = obj10);
				content = (label16.Content = obj12);
				label15.Content = content;
				Label label22 = lblDate;
				Label label23 = lblGCDate;
				Label label24 = lblBTDate;
				Label label25 = lblGTDate;
				Label label26 = lblCamDate;
				Label label27 = lblMDate;
				Visibility visibility2 = (lblDDate.Visibility = Visibility.Hidden);
				Visibility visibility4 = (label27.Visibility = visibility2);
				Visibility visibility6 = (label26.Visibility = visibility4);
				Visibility visibility8 = (label25.Visibility = visibility6);
				Visibility visibility10 = (label24.Visibility = visibility8);
				Visibility visibility12 = (label23.Visibility = visibility10);
				label22.Visibility = visibility12;
				Label label28 = lblSe;
				Label label29 = lblGCSe;
				Label label30 = lblBTSe;
				Label label31 = lblGTSe;
				Label label32 = lblMSe;
				Label label33 = lblCamSe;
				Label label34 = lblDSe;
				Visibility visibility14 = (lblPFCSe.Visibility = Visibility.Hidden);
				visibility2 = (label34.Visibility = visibility14);
				visibility4 = (label33.Visibility = visibility2);
				visibility6 = (label32.Visibility = visibility4);
				visibility8 = (label31.Visibility = visibility6);
				visibility10 = (label30.Visibility = visibility8);
				visibility12 = (label29.Visibility = visibility10);
				label28.Visibility = visibility12;
				if (dtRecruit.Rows[0]["LastModifiedDate"].ToString() == "" || dtRecruit.Rows[0]["LastModifiedDate"] == null)
				{
					Label label35 = lblDate;
					Label label36 = lblGCDate;
					Label label37 = lblBTDate;
					Label label38 = lblGTDate;
					Label label39 = lblCamDate;
					Label label40 = lblMDate;
					visibility2 = (lblDDate.Visibility = Visibility.Hidden);
					visibility4 = (label40.Visibility = visibility2);
					visibility6 = (label39.Visibility = visibility4);
					visibility8 = (label38.Visibility = visibility6);
					visibility10 = (label37.Visibility = visibility8);
					visibility12 = (label36.Visibility = visibility10);
					label35.Visibility = visibility12;
					Label label41 = lblSe;
					Label label42 = lblGCSe;
					Label label43 = lblBTSe;
					Label label44 = lblGTSe;
					Label label45 = lblMSe;
					Label label46 = lblCamSe;
					Label label47 = lblDSe;
					visibility14 = (lblPFCSe.Visibility = Visibility.Hidden);
					visibility2 = (label47.Visibility = visibility14);
					visibility4 = (label46.Visibility = visibility2);
					visibility6 = (label45.Visibility = visibility4);
					visibility8 = (label44.Visibility = visibility6);
					visibility10 = (label43.Visibility = visibility8);
					visibility12 = (label42.Visibility = visibility10);
					label41.Visibility = visibility12;
				}
				else if (dtRecruit.Rows[0]["IsSyncedUp"].ToString() == "True")
				{
					string[] array = dtRecruit.Rows[0]["LastModifiedDate"].ToString().Split(' ');
					Label label48 = lblDate;
					Label label49 = lblGCDate;
					Label label50 = lblBTDate;
					Label label51 = lblGTDate;
					Label label52 = lblCamDate;
					Label label53 = lblMDate;
					Label label54 = lblDDate;
					visibility14 = (lblPFCDate.Visibility = Visibility.Visible);
					visibility2 = (label54.Visibility = visibility14);
					visibility4 = (label53.Visibility = visibility2);
					visibility6 = (label52.Visibility = visibility4);
					visibility8 = (label51.Visibility = visibility6);
					visibility10 = (label50.Visibility = visibility8);
					visibility12 = (label49.Visibility = visibility10);
					label48.Visibility = visibility12;
					Label label55 = lblSe;
					Label label56 = lblGCSe;
					Label label57 = lblBTSe;
					Label label58 = lblGTSe;
					Label label59 = lblMSe;
					Label label60 = lblCamSe;
					Label label61 = lblDSe;
					visibility14 = (lblPFCSe.Visibility = Visibility.Visible);
					visibility2 = (label61.Visibility = visibility14);
					visibility4 = (label60.Visibility = visibility2);
					visibility6 = (label59.Visibility = visibility4);
					visibility8 = (label58.Visibility = visibility6);
					visibility10 = (label57.Visibility = visibility8);
					visibility12 = (label56.Visibility = visibility10);
					label55.Visibility = visibility12;
					Label label62 = lblDate;
					Label label63 = lblGCDate;
					Label label64 = lblBTDate;
					Label label65 = lblGTDate;
					Label label66 = lblCamDate;
					Label label67 = lblMDate;
					Label label68 = lblDDate;
					obj2 = (lblPFCDate.Content = array[0].Replace("/", "-"));
					obj4 = (label68.Content = obj2);
					obj6 = (label67.Content = obj4);
					obj8 = (label66.Content = obj6);
					obj10 = (label65.Content = obj8);
					obj12 = (label64.Content = obj10);
					content = (label63.Content = obj12);
					label62.Content = content;
				}
				else
				{
					string[] array2 = dtRecruit.Rows[0]["LastModifiedDate"].ToString().Split(' ');
					Label label69 = lblDate;
					Label label70 = lblGCDate;
					Label label71 = lblBTDate;
					Label label72 = lblGTDate;
					Label label73 = lblCamDate;
					Label label74 = lblMDate;
					Label label75 = lblDDate;
					visibility14 = (lblPFCDate.Visibility = Visibility.Visible);
					visibility2 = (label75.Visibility = visibility14);
					visibility4 = (label74.Visibility = visibility2);
					visibility6 = (label73.Visibility = visibility4);
					visibility8 = (label72.Visibility = visibility6);
					visibility10 = (label71.Visibility = visibility8);
					visibility12 = (label70.Visibility = visibility10);
					label69.Visibility = visibility12;
					Label label76 = lblSe;
					Label label77 = lblGCSe;
					Label label78 = lblBTSe;
					Label label79 = lblGTSe;
					Label label80 = lblMSe;
					Label label81 = lblCamSe;
					Label label82 = lblDSe;
					visibility14 = (lblPFCSe.Visibility = Visibility.Visible);
					visibility2 = (label82.Visibility = visibility14);
					visibility4 = (label81.Visibility = visibility2);
					visibility6 = (label80.Visibility = visibility4);
					visibility8 = (label79.Visibility = visibility6);
					visibility10 = (label78.Visibility = visibility8);
					visibility12 = (label77.Visibility = visibility10);
					label76.Visibility = visibility12;
					Label label83 = lblDate;
					Label label84 = lblGCDate;
					Label label85 = lblBTDate;
					Label label86 = lblGTDate;
					Label label87 = lblCamDate;
					Label label88 = lblMDate;
					Label label89 = lblDDate;
					obj2 = (lblPFCDate.Content = array2[0].Replace("/", "-"));
					obj4 = (label89.Content = obj2);
					obj6 = (label88.Content = obj4);
					obj8 = (label87.Content = obj6);
					obj10 = (label86.Content = obj8);
					obj12 = (label85.Content = obj10);
					content = (label84.Content = obj12);
					label83.Content = content;
				}
				string[] array3 = dtRecruit.Rows[0]["LastModifiedDate"].ToString().Split(' ');
				if (dtRecruit.Rows[0]["IsFirstFit"] != null && Convert.ToBoolean(dtRecruit.Rows[0]["IsFirstFit"]) && Convert.ToBoolean(dtRecruit.Rows[0]["IsSyncedUp"]))
				{
					if (Convert.ToBoolean(dtRecruit.Rows[0]["IsSyncedUp"]))
					{
						Label label90 = lblCamDate;
						Label label91 = lblMDate;
						Label label92 = lblGTDate;
						Label label93 = lblBTDate;
						Label label94 = lblGCDate;
						Label label95 = lblDate;
						Label label96 = lblDDate;
						Brush brush = (lblPFCDate.Background = Brushes.Yellow);
						Brush brush3 = (label96.Background = brush);
						Brush brush5 = (label95.Background = brush3);
						Brush brush7 = (label94.Background = brush5);
						Brush brush9 = (label93.Background = brush7);
						Brush brush11 = (label92.Background = brush9);
						Brush background = (label91.Background = brush11);
						label90.Background = background;
					}
				}
				else if (dtRecruit.Rows[0]["IsSecondFit"] != null && Convert.ToBoolean(dtRecruit.Rows[0]["IsSecondFit"]))
				{
					if (Convert.ToBoolean(dtRecruit.Rows[0]["IsSyncedUp"]))
					{
						Label label97 = lblCamDate;
						Label label98 = lblMDate;
						Label label99 = lblGTDate;
						Label label100 = lblBTDate;
						Label label101 = lblGCDate;
						Label label102 = lblDate;
						Label label103 = lblDDate;
						Brush brush = (lblPFCDate.Background = Brushes.DeepSkyBlue);
						Brush brush3 = (label103.Background = brush);
						Brush brush5 = (label102.Background = brush3);
						Brush brush7 = (label101.Background = brush5);
						Brush brush9 = (label100.Background = brush7);
						Brush brush11 = (label99.Background = brush9);
						Brush background = (label98.Background = brush11);
						label97.Background = background;
					}
					else
					{
						Label label104 = lblCamDate;
						Label label105 = lblMDate;
						Label label106 = lblGTDate;
						Label label107 = lblBTDate;
						Label label108 = lblGCDate;
						Label label109 = lblDate;
						Label label110 = lblDDate;
						Brush brush = (lblPFCDate.Background = Brushes.Yellow);
						Brush brush3 = (label110.Background = brush);
						Brush brush5 = (label109.Background = brush3);
						Brush brush7 = (label108.Background = brush5);
						Brush brush9 = (label107.Background = brush7);
						Brush brush11 = (label106.Background = brush9);
						Brush background = (label105.Background = brush11);
						label104.Background = background;
					}
				}
				else if (dtRecruit.Rows[0]["IsThirdFit"] != null && Convert.ToBoolean(dtRecruit.Rows[0]["IsThirdFit"]))
				{
					if (Convert.ToBoolean(dtRecruit.Rows[0]["IsSyncedUp"]))
					{
						Label label111 = lblCamDate;
						Label label112 = lblMDate;
						Label label113 = lblGTDate;
						Label label114 = lblBTDate;
						Label label115 = lblGCDate;
						Label label116 = lblDate;
						Label label117 = lblDDate;
						Brush brush = (lblPFCDate.Background = Brushes.Red);
						Brush brush3 = (label117.Background = brush);
						Brush brush5 = (label116.Background = brush3);
						Brush brush7 = (label115.Background = brush5);
						Brush brush9 = (label114.Background = brush7);
						Brush brush11 = (label113.Background = brush9);
						Brush background = (label112.Background = brush11);
						label111.Background = background;
					}
					else
					{
						Label label118 = lblCamDate;
						Label label119 = lblMDate;
						Label label120 = lblGTDate;
						Label label121 = lblBTDate;
						Label label122 = lblGCDate;
						Label label123 = lblDate;
						Label label124 = lblDDate;
						Brush brush = (lblPFCDate.Background = Brushes.DeepSkyBlue);
						Brush brush3 = (label124.Background = brush);
						Brush brush5 = (label123.Background = brush3);
						Brush brush7 = (label122.Background = brush5);
						Brush brush9 = (label121.Background = brush7);
						Brush brush11 = (label120.Background = brush9);
						Brush background = (label119.Background = brush11);
						label118.Background = background;
					}
				}
				else if (dtRecruit.Rows[0]["IsFourthFit"] != null && Convert.ToBoolean(dtRecruit.Rows[0]["IsFourthFit"]))
				{
					Label label125 = lblCamDate;
					Label label126 = lblMDate;
					Label label127 = lblGTDate;
					Label label128 = lblBTDate;
					Label label129 = lblGCDate;
					Label label130 = lblDate;
					Label label131 = lblDDate;
					Brush brush = (lblPFCDate.Background = Brushes.Red);
					Brush brush3 = (label131.Background = brush);
					Brush brush5 = (label130.Background = brush3);
					Brush brush7 = (label129.Background = brush5);
					Brush brush9 = (label128.Background = brush7);
					Brush brush11 = (label127.Background = brush9);
					Brush background = (label126.Background = brush11);
					label125.Background = background;
				}
				else if (dtRecruit.Rows[0]["IsSubsequentFit"] != null && Convert.ToBoolean(dtRecruit.Rows[0]["IsSubsequentFit"]))
				{
					Label label132 = lblCamDate;
					Label label133 = lblMDate;
					Label label134 = lblGTDate;
					Label label135 = lblBTDate;
					Label label136 = lblGCDate;
					Label label137 = lblDate;
					Label label138 = lblDDate;
					Brush brush = (lblPFCDate.Background = Brushes.Red);
					Brush brush3 = (label138.Background = brush);
					Brush brush5 = (label137.Background = brush3);
					Brush brush7 = (label136.Background = brush5);
					Brush brush9 = (label135.Background = brush7);
					Brush brush11 = (label134.Background = brush9);
					Brush background = (label133.Background = brush11);
					label132.Background = background;
				}
				lblDate.Content = array3[0].Replace("/", "-");
				if (dtRecruit.Rows[0]["Component"].ToString() == "True")
				{
					Label label139 = lblAR;
					Label label140 = lblGCAR;
					Label label141 = lblBTAR;
					Label label142 = lblGTAR;
					Label label143 = lblCamAR;
					Label label144 = lblMAR;
					Label label145 = lblDAR;
					obj2 = (lblPFCAR.Content = "A");
					obj4 = (label145.Content = obj2);
					obj6 = (label144.Content = obj4);
					obj8 = (label143.Content = obj6);
					obj10 = (label142.Content = obj8);
					obj12 = (label141.Content = obj10);
					content = (label140.Content = obj12);
					label139.Content = content;
				}
				else if (dtRecruit.Rows[0]["Component"].ToString() == "False")
				{
					Label label146 = lblAR;
					Label label147 = lblGCAR;
					Label label148 = lblBTAR;
					Label label149 = lblGTAR;
					Label label150 = lblCamAR;
					Label label151 = lblMAR;
					Label label152 = lblDAR;
					obj2 = (lblPFCAR.Content = "R");
					obj4 = (label152.Content = obj2);
					obj6 = (label151.Content = obj4);
					obj8 = (label150.Content = obj6);
					obj10 = (label149.Content = obj8);
					obj12 = (label148.Content = obj10);
					content = (label147.Content = obj12);
					label146.Content = content;
				}
				int recruitValue = getRecruitValue(9);
				if (recruitValue <= 0 || !(dtAttributes.Rows[0]["IsSyncedUp"].ToString() == "False"))
				{
					imgPFC.Visibility = Visibility.Hidden;
				}
				int recruitValue2 = getRecruitValue(24);
				if (recruitValue2 <= 0 || !(dtAttributes.Rows[0]["IsSyncedUp"].ToString() == "False"))
				{
					imgGCPFC.Visibility = Visibility.Hidden;
				}
			}
			catch (Exception ex)
			{
				FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		public Dictionary<string, string> VerifyValues(Dictionary<string, int> dic)
		{
			try
			{
				Aletrs.Clear();
				foreach (KeyValuePair<string, int> item in dic)
				{
					string key = item.Key;
					int value = item.Value;
					if (key.ToLower().IndexOf("bc_btnshortencoat") > -1 || key.ToLower().IndexOf("bc_btnunderarm") > -1 || key.ToLower().IndexOf("gc_btnshortencoat") > -1 || key.ToLower().IndexOf("gc_btnunderarm") > -1)
					{
						if (value > 1 && !Aletrs.Keys.Contains(key))
						{
							if (key.ToLower().Contains("bc"))
							{
								Aletrs.Add(key, "Warning :" + value + " Underarm for Blue Coat");
							}
							else
							{
								Aletrs.Add(key, "Warning :" + value + " Underarm for Green Coat");
							}
						}
					}
					else if (key.ToLower().IndexOf("bc_btnshoulderpadding") > -1 || key.ToLower().IndexOf("gc_btnshoulderpadding") > -1)
					{
						if (value > 1 && !Aletrs.Keys.Contains(key))
						{
							if (key.ToLower().Contains("bc"))
							{
								Aletrs.Add(key, "Warning :" + value + " Shoulder Padding for Blue Coat");
							}
							else
							{
								Aletrs.Add(key, "Warning :" + value + " Shoulder Padding for Green Coat");
							}
						}
					}
					else if (key.ToLower().IndexOf("bc_btnshoulders") > -1 || key.ToLower().IndexOf("gc_btnshoulders") > -1)
					{
						if (value > 1 && !Aletrs.Keys.Contains(key))
						{
							if (key.ToLower().Contains("bc"))
							{
								Aletrs.Add(key, "Warning :" + value + " Shoulders for Blue Coat");
							}
							else
							{
								Aletrs.Add(key, "Warning :" + value + " Shoulders for Green Coat");
							}
						}
					}
					else if (key.ToLower().IndexOf("bc_btnhooks") > -1)
					{
						if (value > 2 && !Aletrs.Keys.Contains(key))
						{
							Aletrs.Add(key, "Warning :" + value + " Hooks for Blue Coat");
						}
					}
					else if (key.ToLower().IndexOf("bc_btnreplacecollar") > -1)
					{
						if (value > 3 && !Aletrs.Keys.Contains(key))
						{
							Aletrs.Add(key, "Warning: :" + value + " Replace Colar for Blue Coat");
						}
					}
					else if (key.ToLower().IndexOf("bt_btnfacetrousers") > -1 || key.ToLower().IndexOf("gt_btnfacetrousers") > -1)
					{
						if (value > 2 && !Aletrs.Keys.Contains(key))
						{
							if (key.ToLower().Contains("bt"))
							{
								Aletrs.Add(key, "Warning :" + value + " Face Trousers for Blue Trou");
							}
							else
							{
								Aletrs.Add(key, "Warning :" + value + " Face Trousers for Green Trou");
							}
						}
					}
					else if (key.ToLower().IndexOf("bt_btnwaistband") > -1 || key.ToLower().IndexOf("gt_btnwaistband") > -1)
					{
						if (value > 2 && !Aletrs.Keys.Contains(key))
						{
							if (key.ToLower().Contains("bt"))
							{
								Aletrs.Add(key, "Warning :" + value + " Waist Band for Blue Trou");
							}
							else
							{
								Aletrs.Add(key, "Warning :" + value + " Waist Band for Green Trou");
							}
						}
					}
					else if ((key.ToLower().IndexOf("bt_btnstride") > -1 || key.ToLower().IndexOf("gt_btnstride") > -1) && value > 2 && !Aletrs.Keys.Contains(key))
					{
						if (key.ToLower().Contains("bt"))
						{
							Aletrs.Add(key, "Warning :" + value + " Stride for Blue Trou");
						}
						else
						{
							Aletrs.Add(key, "Warning :" + value + " Stride for Green Trou");
						}
					}
				}
			}
			catch (Exception ex)
			{
				FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
				throw ex;
			}
			return Aletrs;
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
			if (btnNam.Contains("bc_"))
			{
				TiBlueCoat.IsSelected = true;
				TiBlueCoat.Style = (Style)FindResource("BlueCoatTabItemStyleTick");
			}
			else if (btnNam.Contains("gc_"))
			{
				TiGreencoat.IsSelected = true;
				TiGreencoat.Style = (Style)FindResource("GreenCoatTabItemStyleTick");
			}
			else if (btnNam.Contains("bt_"))
			{
				tiBlueTrou.IsSelected = true;
				tiBlueTrou.Style = (Style)FindResource("BlueTrouTabItemStyleTick");
			}
			else if (btnNam.Contains("gt_"))
			{
				tiGreenTrou.IsSelected = true;
				tiGreenTrou.Style = (Style)FindResource("GreenTrouTabItemStyleTick");
			}
			else if (btnNam.Contains("cam_"))
			{
				tiCam.IsSelected = true;
				tiCam.Style = (Style)FindResource("CamTabItemStyleTick");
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
				lbl = (Label)grid.Children[1];
				CheckBUttonStyle();
				previousButton = btn;
				ImageBrush imageBrush = new ImageBrush();
				BitmapImage bitmapImage = new BitmapImage();
				bitmapImage.BeginInit();
				bitmapImage.UriSource = new Uri(path + "/Images/" + GetButtonStyle(btn.Name) + "Rows_Button_Pink_" + GetColor(btn, "B") + ".png", UriKind.Absolute);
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
				if (btn.Name.ToLower().Contains("bc_"))
				{
					TiBlueCoat.IsSelected = true;
				}
				else if (btn.Name.ToLower().Contains("gc_"))
				{
					TiGreencoat.IsSelected = true;
				}
				else if (btn.Name.ToLower().Contains("bt_"))
				{
					tiBlueTrou.IsSelected = true;
				}
				else if (btn.Name.ToLower().Contains("gt_"))
				{
					tiGreenTrou.IsSelected = true;
				}
				else if (btn.Name.ToLower().Contains("cam_"))
				{
					tiCam.IsSelected = true;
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
				Subtract(lbl, btn);
				lbl.Content = SleeveValue;
				lblCount = 0;
				foreach (KeyValuePair<string, int> item in dicButtonCount)
				{
					if (btn.Name.ToLower().Contains("bc_"))
					{
						if (item.Key.ToLower().Contains("bc_") && item.Value != 0)
						{
							lblCount += item.Value;
						}
					}
					else if (btn.Name.ToLower().Contains("gc_"))
					{
						if (item.Key.ToLower().Contains("gc_") && item.Value != 0)
						{
							lblCount += item.Value;
						}
					}
					else if (btn.Name.ToLower().Contains("bt_"))
					{
						if (item.Key.ToLower().Contains("bt_") && item.Value != 0)
						{
							lblCount += item.Value;
						}
					}
					else if (btn.Name.ToLower().Contains("gt_"))
					{
						if (item.Key.ToLower().Contains("gt_") && item.Value != 0)
						{
							lblCount += item.Value;
						}
					}
					else if (btn.Name.ToLower().Contains("cam_"))
					{
						if (item.Key.ToLower().Contains("cam_") && item.Value != 0)
						{
							lblCount += item.Value;
						}
					}
					else if (btn.Name.ToLower().Contains("more_"))
					{
						if (item.Key.ToLower().Contains("more_") && item.Value != 0)
						{
							lblCount += item.Value;
						}
					}
					else if (btn.Name.ToLower().Contains("dm_"))
					{
						if (item.Key.ToLower().Contains("dm_") && item.Value != 0)
						{
							lblCount += item.Value;
						}
					}
					else if (btn.Name.ToLower().Contains("pfc_") && item.Key.ToLower().Contains("pfc_") && item.Value != 0)
					{
						lblCount += item.Value;
					}
				}
				if (btn.Name.ToLower().Contains("bc_") && lblCount == 0)
				{
					TiBlueCoat.Style = (Style)FindResource("BlueCoatTabItemStyle");
				}
				else if (btn.Name.ToLower().Contains("gc_") && lblCount == 0)
				{
					TiGreencoat.Style = (Style)FindResource("GreenCoatTabItemStyle");
				}
				else if (btn.Name.ToLower().Contains("bt_") && lblCount == 0)
				{
					tiBlueTrou.Style = (Style)FindResource("BlueTrouTabItemStyle");
				}
				else if (btn.Name.ToLower().Contains("gt_") && lblCount == 0)
				{
					tiGreenTrou.Style = (Style)FindResource("GreenTrouTabItemStyle");
				}
				else if (btn.Name.ToLower().Contains("cam_") && lblCount == 0)
				{
					tiCam.Style = (Style)FindResource("CamTabItemStyle");
				}
				else if (btn.Name.ToLower().Contains("more_") && lblCount == 0)
				{
					tiMore.Style = (Style)FindResource("MoreTabItemStyle");
				}
				else if (btn.Name.ToLower().Contains("dm_") && lblCount == 0)
				{
					tiDM.Style = (Style)FindResource("DMTabItemStyle");
				}
				else if (btn.Name.ToLower().Contains("pfc_") && lblCount == 0)
				{
					tiPFC.Style = (Style)FindResource("PFCTabItemStyle");
				}
				CheckAndEnableDMOptions();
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
			try
			{
				GetMeasurementDetails();
			}
			catch (Exception ex)
			{
				FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
				MessageBox.Show(ex.Message);
			}
		}

		private void btnHome_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				tiHome.IsSelected = false;
				if (MessageBox.Show("Data is not saved, Do you want to continue?", "Confirm", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
				{
					dicButtonCount.Clear();
					MainMenu mainMenu = new MainMenu();
					mainMenu.Show();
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

		private void tcMeasurement_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (inTabProcess && btn != null)
			{
				return;
			}
			try
			{
				if (tiDM != null && (TiBlueCoat.IsSelected || TiGreencoat.IsSelected || tiPFC.IsSelected || tiMore.IsSelected || tiCam.IsSelected || tiBlueTrou.IsSelected || tiPFC.IsSelected || tiGreenTrou.IsSelected) && !tiDM.IsSelected)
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

		private void mainWindow_GotFocus(object sender, RoutedEventArgs e)
		{
			AutomationElement rootElement = AutomationElement.RootElement;
			System.Windows.Automation.Condition condition = new PropertyCondition(AutomationElement.NameProperty, "Doesn't matter");
			AutomationElement automationElement = rootElement.FindFirst(TreeScope.Children, condition);
			((Window)sender).GotFocus -= mainWindow_GotFocus;
		}

		private void Window_ContentRendered(object sender, EventArgs e)
		{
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
