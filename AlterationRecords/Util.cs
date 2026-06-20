using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlterationRecords
{
    public class Util
    {
        public static decimal CMoney(string money, decimal defaultValue)
        {
            string text = "";
            money = money.Trim();
            if (money.Length > 0)
            {
                bool flag = false;
                for (int i = 0; i < money.Length; i++)
                {
                    string text2 = money.Substring(i, 1);
                    string text3 = text2;
                    if (text3 == "$")
                    {
                        if (flag)
                        {
                            flag = false;
                        }
                    }
                    else
                    {
                        text += text2;
                    }
                }
            }
            return CDecimal(text, defaultValue);
        }

        public static decimal CDecimal(object obj, decimal defaultValue)
        {
            decimal result = defaultValue;
            try
            {
                result = Convert.ToDecimal(obj);
            }
            catch
            {
            }
            return result;
        }

        public static int CInt(object obj)
        {
            return CInt(obj, 0);
        }

        public static int CInt(object obj, int defaultValue)
        {
            int result = defaultValue;
            try
            {
                result = Convert.ToInt32(obj);
            }
            catch
            {
            }
            return result;
        }

        public static long CInt64(object obj)
        {
            return CInt64(obj, -2147483648L);
        }

        public static long CInt64(object obj, long defaultValue)
        {
            long result = defaultValue;
            try
            {
                result = Convert.ToInt64(obj);
            }
            catch
            {
            }
            return result;
        }

        public static bool CBool(object obj)
        {
            return CBool(obj, defaultValue: false);
        }

        public static bool CBool(object obj, bool defaultValue)
        {
            bool result = defaultValue;
            try
            {
                result = Convert.ToBoolean(obj);
            }
            catch
            {
            }
            return result;
        }

        public static double CDouble(object obj)
        {
            return CDouble(obj, double.MinValue);
        }

        public static double CDouble(object obj, double defaultValue)
        {
            double result = defaultValue;
            try
            {
                result = Convert.ToDouble(obj);
            }
            catch
            {
            }
            return result;
        }

        public static DateTime CDate(object obj)
        {
            return CDate(obj, DateTime.MinValue);
        }

        public static DateTime CDate(object obj, DateTime defaultValue)
        {
            DateTime result = defaultValue;
            if (obj != null)
            {
                try
                {
                    result = Convert.ToDateTime(obj);
                }
                catch
                {
                }
            }
            return result;
        }

        public static string CString(object obj)
        {
            return CString(obj, "");
        }

        public static string CString(object obj, bool useDefaultValueOnBlankString)
        {
            return CString(obj, "", useDefaultValueOnBlankString);
        }

        public static string CString(object obj, string defaultValue, bool useDefaultValueOnBlankString)
        {
            string text = defaultValue;
            if (obj != null)
            {
                try
                {
                    text = Convert.ToString(obj);
                    if (useDefaultValueOnBlankString && text.Length == 0)
                    {
                        text = defaultValue;
                    }
                }
                catch
                {
                }
            }
            return text;
        }

        public static string CString(object obj, string defaultValue)
        {
            return CString(obj, defaultValue, useDefaultValueOnBlankString: true);
        }
    }
}