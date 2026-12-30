using System.Text;
using System.Text.RegularExpressions;
using System.Globalization;
using System.Web;
using System.Data;
using System.Collections;
using System.Configuration;

namespace Celexsa.Utilities.Integrations
{
	public static class CommonFuncs
	{


		#region CommonFunctions
		public static string strErrorMessage = "";

		// code for get the safe string from textbox 
		public static string WebSafeString(string strText, int intLen)
		{
			string strResult = "";
			if (string.IsNullOrEmpty(strText) || string.IsNullOrWhiteSpace(strText)) { return strResult; }

			object objSplChar = (char)34;
			strText = strText.Trim();
			strText = strText.Replace("'", "`");
			strText = strText.Replace("<", "&lt;");
			strText = strText.Replace(">", "&gt;");
			strText = strText.Replace(objSplChar.ToString(), "&quot;");

			if (strText.Length > intLen) strText = strText.Substring(0, intLen);

			return strText;
		}

		//--------Server Email Validation
		public static bool EmailValidation(string strEmail)
		{
			string strPattern = "^([0-9a-zA-Z]([-\\.\\w]*[0-9a-zA-Z])*@([0-9a-zA-Z][-\\w]*[0-9a-zA-Z]\\.)+[a-zA-Z]{2,9})$";
			return (Regex.IsMatch(strEmail, strPattern));
		}

		//Domain name validation.....
		public static bool DomainNameValidation(string strDomainName)
		{
			string strPattern = "^([0-9a-zA-Z]([-\\.\\w]*[0-9a-zA-Z])+[a-zA-Z]{2,9})$";
			return (Regex.IsMatch(strDomainName, strPattern));
		}


		public static bool MultipleEmailValidation(string strEmailAddressList, out string strOutEmail)
		{
			strOutEmail = "";
			bool bValid = true;
			if (strEmailAddressList == "")
			{
				return true;
			}

			string strPattern = "^([0-9a-zA-Z]([-\\.\\w]*[0-9a-zA-Z])*@([0-9a-zA-Z][-\\w]*[0-9a-zA-Z]\\.)+[a-zA-Z]{2,9})$";

			string[] arrEmail = strEmailAddressList.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries);

			for (var i = 0; i <= arrEmail.Length - 1; i++)
			{
				string strEmail = arrEmail[i].ToString();
				strEmail = strEmail.Trim();
				if (strEmail == "" || strEmail == "undefined" || strEmail == null) { strOutEmail = ""; return false; }

				if (!Regex.IsMatch(strEmail, strPattern))
				{
					bValid = false;
					strOutEmail = strEmail;
					//20180130(Tamilmani - added to return false if invalid email address occured)
					return bValid;
				}
				else
					bValid = true;
			}

			return bValid;
		}

		//---------------- convert Object to string
		public static string ConvertObjToString(object objstr)
		{
			try { string str = objstr.ToString(); return str; }
			catch { return ""; }
		}

		//---------------Convert Number Double Type
		public static double ConvertNumber(string str)
		{
			double dobResult = 0;
			if (str == null) { return dobResult; }
			str = str.Trim();
			if (str.Length > 7) { str = str.Substring(0, 7); }
			try { dobResult = Convert.ToDouble(str); }
			catch (Exception) { dobResult = 0; }
			return dobResult;
		}

		//---------------Convert Number Int Type
		public static int ConvertintNumber(string str)
		{
			int intResult = 0;
			if (str == null) { return intResult; }
			str = str.Trim();
			if (str.Length > 7) { str = str.Substring(0, 7); }
			try { intResult = Convert.ToInt32(str); }
			catch (Exception) { intResult = 0; }
			return intResult;
		}

		//---------------Convert Number Int Type
		public static long ConvertintNumber64(string str)
		{
			long intResult = 0;
			if (str == null) { return intResult; }
			str = str.Trim();
			if (str.Length > 7) { str = str.Substring(0, 7); }
			try { intResult = Convert.ToInt64(str); }
			catch (Exception) { intResult = 0; }
			return intResult;
		}

		//-------------------Convert object to integer
		public static int ConvertObjToNumber(object obj)
		{
			int intResult = 0;
			if (obj == null)
				return intResult;

			try { intResult = Convert.ToInt32(obj); }
			catch (Exception) { intResult = 0; }
			return intResult;
		}

		//-------------------Convert object to Double
		public static double ConvertObjToDouble(object obj)
		{
			double intResult = 0;
			if (obj == null)
				return intResult;
			try { intResult = Convert.ToDouble(obj); }
			catch (Exception) { intResult = 0; }
			return intResult;
		}

		//-------------------Convert object to Double
		public static decimal ConvertObjToDecimal(object obj)
		{
			decimal intResult = 0;
			if (obj == null) return intResult;

			try { intResult = Convert.ToDecimal(obj); }
			catch (Exception) { intResult = 0; }

			return intResult;
		}

		//-------------------LowerCase
		public static string ProcessSeoURL(string strSeoURL)
		{
			strSeoURL = strSeoURL.ToLower();
			strSeoURL = strSeoURL.Replace("\n", "-");
			strSeoURL = strSeoURL.Replace("\r", "-");
			strSeoURL = strSeoURL.Replace("\t", "-");
			strSeoURL = strSeoURL.Replace(" ", "-");
			strSeoURL = strSeoURL.Replace("--", "-");
			strSeoURL = strSeoURL.Replace("\\", "/");

			do
			{
				strSeoURL = strSeoURL.Replace("--", "-");
			} while (strSeoURL.Contains("--"));

			do
			{
				strSeoURL = strSeoURL.Replace("//", "/");
			} while (strSeoURL.Contains("//"));

			do
			{
				strSeoURL = strSeoURL.Replace("||", "|");
			} while (strSeoURL.Contains("||"));

			strSeoURL = strSeoURL.Replace("-/", "/");
			strSeoURL = strSeoURL.Replace("/-", "/");

			strSeoURL = strSeoURL.Replace("|/", "/");
			strSeoURL = strSeoURL.Replace("/|", "/");

			strSeoURL = RemoveLastSlash(strSeoURL);

			while (strSeoURL.Substring(strSeoURL.Length - 1) == "-")
			{
				strSeoURL = strSeoURL.Substring(0, strSeoURL.Length - 1);
			}

			return strSeoURL;
		}

		public static string RemoveLastSlash(string SeoUrl)
		{
			if (SeoUrl.Length > 0)
			{
				string lastChar = SeoUrl.Substring(SeoUrl.Length - 1);

				if (lastChar == "/")
				{
					SeoUrl = SeoUrl.Substring(0, SeoUrl.Length - 1);

					SeoUrl = RemoveLastSlash(SeoUrl);
				}

			}

			return SeoUrl;
		}

		public static string FileRename(string strFileName)
		{
			strFileName = strFileName.ToLower();
			strFileName = strFileName.Replace(" ", "-");
			strFileName = strFileName.Replace("--", "-");
			return strFileName;
		}

		public static decimal ConvertDecimal(string pValue)
		{
			decimal decResult;
			try
			{
				decResult = Convert.ToDecimal(pValue);
			}
			catch
			{
				decResult = 0;
			}

			return decResult;
		}

		public static float ConvertFloat(string pValue)
		{
			float floResult;
			try
			{
				floResult = float.Parse(pValue, CultureInfo.InvariantCulture.NumberFormat);
			}
			catch
			{
				floResult = 0;
			}

			return floResult;
		}

		//Function For Checking Form Validation
		public static bool CheckValidTextEntry(string pText, string pItemName, out string pErrorText)
		{
			pErrorText = "";
			bool IsValid = true;
			string ErrMsg = "Please enter a valid entry for ";
			if (string.IsNullOrWhiteSpace(pText))
			{
				pErrorText = ErrMsg + pItemName;
				strErrorMessage = pErrorText;

				IsValid = false;
			}
			return IsValid;
		}

		#region Delete Functions
		// delete the file on that particular path
		public static void DeleteXML(string XMLPath)
		{
			if (File.Exists(XMLPath))
				File.Delete(XMLPath);
		}

		//----------------- Delete file from physical path
		//public static void DeleteFile(string FilePath)
		//{
		//	if (File.Exists(FilePath))
		//		File.Delete(FilePath);
		//}


		public static void DeleteDirectory(string DeletePath)
		{
			if (File.Exists(DeletePath))
				Directory.Delete(DeletePath, true);
		}

		public static void DeleteDirectoryIfExists(string DeletePath)
		{
			if (Directory.Exists(DeletePath))
				Directory.Delete(DeletePath, true);
		}

		public static bool DeleteFile(string FilePath)
		{
			bool bIsHavingRecord = false;

			if (File.Exists(FilePath))
			{
				File.Delete(FilePath);
				bIsHavingRecord = true;
			}

			return bIsHavingRecord;
		}

		//Added On 20170210 - Sridharan - Check File exists or not
		public static bool FileExists(string strPath)
		{
			bool exists = false;
			if (File.Exists(strPath))
			{
				return true;
			}
			return exists;
		}

		#endregion

		//Remove Special Characters and return string
		public static string RemoveSpecialCharacters(string strValue)
		{
			return Regex.Replace(strValue, "[^a-zA-Z0-9_.]+", "", RegexOptions.Compiled);
		}


		// check the string is null or having values
		public static bool CheckStringNull(string strValue)
		{
			bool Isvalid = false;
			if (strValue == null)
			{
				if (!string.IsNullOrWhiteSpace(strValue))
				{
					Isvalid = true;
				}
			}

			return Isvalid;
		}

		/// <summary>
		/// Checks whether the string is Null Or Empty
		/// </summary>
		/// <param name="theInput"></param>
		/// <returns></returns>
		public static bool IsNullEmpty(string theInput)
		{
			return string.IsNullOrEmpty(theInput);
		}


		// replace the html template
		public static void HTMLStringReplace(string strfilepath, string findText, string ReplaceText)
		{
			string content = ReadFileContent(strfilepath);
			content = Regex.Replace(content, findText, ReplaceText);


			StreamWriter objStreamWriter = new StreamWriter(strfilepath);
			objStreamWriter.Write(content);
			objStreamWriter.Close();
		}

		//--------------------------Move Image From Source to Destination
		public static bool MoveFile(string SourcePath, string DestinationPath, out string strErrorMessage)
		{
			bool isValid = false;
			strErrorMessage = "";
			if (File.Exists(SourcePath))
			{
				//-------------------Remove file from Destination Path if Exist
				if (File.Exists(DestinationPath)) File.Delete(DestinationPath);

				//------------------Create Directory if not exists
				CreateDirectoryFromFilePath(DestinationPath);

				//----------------Move File from source to destination
				File.Move(SourcePath, DestinationPath);
				isValid = true;
			}
			else
				strErrorMessage = "Image Not Exist in the Source Path";

			return isValid;
		}

		//-------------------------Create Directory
		public static void CreateDirectory(string FolderPath)
		{
			if (!File.Exists(FolderPath))
				System.IO.Directory.CreateDirectory(FolderPath);
		}
		//added on 20191213
		public static void CreateDirectoryFromFilePath(string FilePath)
		{
			string FolderPath = Path.GetDirectoryName(FilePath);
			CreateDirectory(FolderPath);
		}

		//-------------Querystring Value Checking
		public static bool QuerySting_IDCheck(string strQueryID, out int Resultvalue)
		{
			bool isValid = false;
			Resultvalue = 0;
			if (!string.IsNullOrWhiteSpace(strQueryID))
			{
				if (ConvertObjToDouble(strQueryID) > 0)
				{
					Resultvalue = Convert.ToInt32(ConvertObjToDouble(strQueryID));
					isValid = true;
				}
			}
			return isValid;
		}

		//-------------Clear FileName
		public static string ClearFileName(string pFileName)
		{
			pFileName = pFileName.Replace("/", "");
			pFileName = pFileName.Replace("\\", "");
			pFileName = pFileName.Replace("*", "");
			pFileName = pFileName.Replace("<", "");
			pFileName = pFileName.Replace(">", "");
			pFileName = pFileName.Replace(":", "");
			pFileName = pFileName.Replace("?", "");
			pFileName = pFileName.Replace("|", "");
			return pFileName;

		}

		//-------------Url Encoding
		public static string EncodeURL(string strURL)
		{
			string strEncodeURL = HttpUtility.UrlEncode(strURL);
			return strEncodeURL;
		}

		//------------- Date Format
		public static string DateFormat(string strDate)
		{
			if (string.IsNullOrEmpty(strDate) || string.IsNullOrWhiteSpace(strDate)) return "";

			string format = "";
			try
			{
				CultureInfo culture = new CultureInfo("en-US");
				DateTime dt = Convert.ToDateTime(strDate);
				format = dt.ToString("dd/MMM/yyyy", culture);
				culture = null;
			}
			catch { }

			return format;
		}

		//------------- DateTime Format
		public static string DateTimeFormat(string strDate)
		{
			if (string.IsNullOrEmpty(strDate) || string.IsNullOrWhiteSpace(strDate)) return "";

			string format = "";
			try
			{
				CultureInfo culture = new CultureInfo("en-US");
				DateTime dt = Convert.ToDateTime(strDate);
				format = dt.ToString("dd/MMM/yyyy hh:mm:ss tt", culture);
				culture = null;
			}
			catch { }

			return format;
		}

		public static string DateTimeFormat_Report(string strDate)
		{
			if (string.IsNullOrEmpty(strDate) || string.IsNullOrWhiteSpace(strDate)) return "";

			string format = "";
			try
			{
				CultureInfo culture = new CultureInfo("en-US");
				DateTime dt = Convert.ToDateTime(strDate);
				format = dt.ToString("MMMM dd, yyyy", culture);
				culture = null;
			}
			catch { }

			return format;
		}

		//------------- Date Format for email 
		public static string DateFormat_Email(string strDate)
		{
			if (string.IsNullOrEmpty(strDate) || string.IsNullOrWhiteSpace(strDate)) return "";

			string format = "";
			try
			{
				CultureInfo culture = new CultureInfo("en-US");
				DateTime dt = Convert.ToDateTime(strDate);
				format = dt.ToString("dd/MMM/yyyy", culture);
				culture = null;
			}
			catch { }

			return format;
		}

		//------------- Date Format for Anjappar
		public static string DBDateFormat(string strDate)
		{
			if (string.IsNullOrEmpty(strDate) || string.IsNullOrWhiteSpace(strDate)) return "";

			string format = "";
			try
			{
				CultureInfo culture = new CultureInfo("en-US");
				DateTime dt = Convert.ToDateTime(strDate);
				format = dt.ToString("yyyy-MM-dd", culture);
				culture = null;
			}
			catch { }

			return format;
		}

		public static string DateFormat_DatePicker(string strDate)
		{
			if (string.IsNullOrEmpty(strDate) || string.IsNullOrWhiteSpace(strDate)) return "";

			string format = "";
			try
			{
				CultureInfo culture = new CultureInfo("en-US");
				DateTime dt = Convert.ToDateTime(strDate);
				format = dt.ToString("dd-MMM-yyyy", culture);
				culture = null;
			}
			catch { }

			return format;
		}

		// code for get the User Information
		public static void GetUserInformation(out string strBrowserType, out string strIPAddress)
		{
			strIPAddress = "";
			strBrowserType = "";
			/*
			if (HttpContext.Current.Request.ServerVariables["HTTP_CF_CONNECTING_IP"] != null)
				strIPAddress = HttpContext.Current.Request.ServerVariables["HTTP_CF_CONNECTING_IP"].ToString();

			if (strIPAddress == "")
				strIPAddress = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"].ToString();
			strBrowserType = HttpContext.Current.Request.ServerVariables["HTTP_USER_AGENT"];
			*/

			Regex objRegExp = new Regex("MSIE[^;]*;", RegexOptions.IgnoreCase);

			if (objRegExp.IsMatch(strBrowserType))
			{
				strBrowserType = Convert.ToString(objRegExp.Matches(strBrowserType)[0]);
				strBrowserType = strBrowserType.Replace(";", "");
			}

			objRegExp = new Regex("Firefox(.*)", RegexOptions.IgnoreCase);

			if (objRegExp.IsMatch(strBrowserType))
			{
				strBrowserType = Convert.ToString(objRegExp.Matches(strBrowserType)[0]);
				strBrowserType = strBrowserType.Replace("/", " ");
			}

			objRegExp = new Regex("Safari(.*)", RegexOptions.IgnoreCase);

			if (objRegExp.IsMatch(strBrowserType))
			{
				strBrowserType = Convert.ToString(objRegExp.Matches(strBrowserType)[0]);
				strBrowserType = strBrowserType.Replace("/", " ");
			}

			objRegExp = new Regex("Opera[^ ]*", RegexOptions.IgnoreCase);

			if (objRegExp.IsMatch(strBrowserType))
			{
				strBrowserType = Convert.ToString(objRegExp.Matches(strBrowserType)[0]);
				strBrowserType = strBrowserType.Replace("/", " ");
			}

			if (strBrowserType.Length > 50) strBrowserType = strBrowserType.Substring(1, 50);
		}


		//-------------------Remove Uploaded File from PHP folder
		public static void RemoveFile(string strDestinationPath)
		{
			if (File.Exists(strDestinationPath)) { File.Delete(strDestinationPath); }
		}

		//--------------------Boolean Checking Result returns value for 0 or 1.
		public static int BooleanCheck(bool input)
		{
			int ResultValue = 0;
			if (input)
				ResultValue = 1;

			return ResultValue;
		}

		//---------------------Assing bool for Check/UnCheck Checkbox
		public static bool CheckBoxResult(string input)
		{
			bool ResultValue = false;
			int inpuvalue = Convert.ToInt32(ConvertintNumber(input));
			if (inpuvalue == 1)
				ResultValue = true;

			return ResultValue;
		}


		//----- Generate a new password
		public static string CreatePassword(int length)
		{
			const string validStr = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";
			StringBuilder res = new StringBuilder();
			Random rnd = new Random();

			while (0 < length--)
			{
				res.Append(validStr[rnd.Next(validStr.Length)]);
			}

			return res.ToString();
		}

		/*
		//------------------Session Convertion to int
		public static int ConvertSessiontoint(string strSessionname)
		{
			int intResultValue = 0;
			if (HttpContext.Current.Session[strSessionname] != null)
			{
				intResultValue = ConvertObjToNumber(HttpContext.Current.Session[strSessionname]);
			}
			return intResultValue;
		}

		//------------------Session Convertion to string
		public static string ConvertSessiontoString(string strSessionname)
		{
			string strResultValue = "";
			if (HttpContext.Current.Session[strSessionname] != null)
			{
				strResultValue = ConvertObjToString(HttpContext.Current.Session[strSessionname]);
			}
			return strResultValue;
		}
		*/
		//------------------CharactersRestriction added by kathir on 20171107
		public static string CharactersRestriction(string strcharacters)
		{
			string strRescharacters;
			if (strcharacters.Length > 20)
			{
				strRescharacters = strcharacters.Substring(0, 20);
				strRescharacters += "...";
			}
			else
			{
				strRescharacters = strcharacters;
			}

			return strRescharacters;
		}
		/*
		public static string ConvertQStoString(string strQueryStringName)
		{
			string strResultValue = "";
			if (HttpContext.Current.Request.QueryString[strQueryStringName] != null)
			{
				strResultValue = ConvertObjToString(HttpContext.Current.Request.QueryString[strQueryStringName]);
			}
			return strResultValue;
		}


		//------------------Cookie Convertion to int
		public static int ConvertCookietoInt(string strCookiename)
		{
			int intResultValue = 0;
			if (HttpContext.Current.Request.Cookies[strCookiename] != null)
			{
				intResultValue = ConvertObjToNumber(HttpContext.Current.Request.Cookies[strCookiename].Value);
			}
			return intResultValue;
		}

		//------------------Cookie Convertion to string
		public static string ConvertCookietoString(string strCookiename)
		{
			string strResultValue = "";
			if (HttpContext.Current.Request.Cookies[strCookiename] != null)
			{
				strResultValue = ConvertObjToString(HttpContext.Current.Request.Cookies[strCookiename].Value);
			}
			return strResultValue;
		}
		*/

		//Should process the phone number before sending sms
		public static string ProcessPhoneNumber(string pMobileNumberList, int Country_ISD_Code, int PhoneNo_length)
		{
			string strPhoneNumbersList = "";
			string[] arrPhoneNo;

			arrPhoneNo = pMobileNumberList.Split(',');
			foreach (string MobileNo in arrPhoneNo)
			{
				//Check for special characters
				string strTempMobileNo = GetNumbersOnlyFromString(MobileNo);

				//geting first 10 digits
				if (strTempMobileNo.Length > PhoneNo_length)
					strTempMobileNo = strTempMobileNo.Substring(0, PhoneNo_length - 1);

				if (strTempMobileNo.Length == PhoneNo_length)
				{
					//append india iso code in phone no.
					string strTempFinalNumber = Country_ISD_Code.ToString() + strTempMobileNo;

					//append comma delimiter in phone no
					strPhoneNumbersList = strPhoneNumbersList + strTempFinalNumber + ",";
				}
			}

			//remove last comma delimter in list
			if (strPhoneNumbersList.Length > 0) strPhoneNumbersList = strPhoneNumbersList.Substring(0, strPhoneNumbersList.Length - 1);

			return strPhoneNumbersList;
		}

		//replace special character with empty
		public static string GetNumbersOnlyFromString(string pPhoneNumber)
		{
			string strPattern = "[^0-9]";
			Regex rgx = new Regex(strPattern);
			string result = rgx.Replace(pPhoneNumber, "");
			return result;
		}

		public static string GetEncodedString(string pText)
		{
			return HttpUtility.UrlEncode(pText.Trim()).Replace("+", "%20");
		}


		public static void ConvertDTToExcel(DataTable objDT, string strPath, int intMode)
		{
			if (objDT == null) return;

			FileStream stream = new FileStream(strPath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite | FileShare.Delete);
			StreamWriter sw = new StreamWriter(stream);
			sw.Write(@"<!DOCTYPE HTML public static ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
			sw.Write("<font style = 'font-size:10.0pt; font-family:Calibri;'>");
			sw.Write(Environment.NewLine);
			sw.Write("<table><tr><td>Report Date: </td><td>" + DateTime.Now.AddDays(-1).ToString("dd-MMM-yyyy") + "</td></tr></table>");
			sw.Write(Environment.NewLine);

			if (intMode == 1)
			{
				sw.Write("<table border='1' bgcolor='#fffff' bordercolor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'>");
				sw.Write("<tr>");

				int intcolumncount = objDT.Columns.Count;

				for (int j = 0; j < intcolumncount; j++)
				{
					sw.Write("<td>");
					sw.Write("<b>");
					sw.Write(objDT.Columns[j].ToString());
					sw.Write("</b>");
					sw.Write("</td>");
				}
				sw.Write("</tr>");

				foreach (DataRow row in objDT.Rows)
				{
					sw.Write("<tr>");
					for (int i = 0; i < objDT.Columns.Count; i++)
					{
						sw.Write("<td>");
						sw.Write(row[i].ToString());
						sw.Write("</td>");
					}
					sw.Write("</tr>");
				}

			}
			else
			{
				int intcolumncount = objDT.Columns.Count - 1;
				string strReportHeader = "<table cellspacing='0' cellpadding='4' border='1' bgcolor='#fffff' bordercolor='#000000' style='border-collapse:collapse; font-size:10.0pt; font-family:Calibri; background:white;'>"
				+ "<tr align='center' style='background-color:#1CAF9A;font-weight:bold;white-space:nowrap; color:#fff;'>"
				+ "</tr>";
				sw.Write(strReportHeader);

				foreach (DataRow row in objDT.Rows)
				{
					string strState = row[0].ToString();
					string strCity = row[1].ToString();
					string strLocation = row[2].ToString();
					string strMode = row[3].ToString();
					string strCount = row[4].ToString();
					string strTotalAmount = row[5].ToString();
					string strAverage = row[6].ToString();
					int intIsCancelled = Convert.ToInt16(row[7]);

					string strModeCancelled;
					if (intIsCancelled == 1)
					{
						sw.Write("<tr style='background-color:red; font-style:bold; color:white; '>");
						strModeCancelled = "<td>" + strMode + " (Cancelled)" + "</td>";
					}
					else
					{
						sw.Write("<tr>");
						strModeCancelled = "<td>" + strMode + "</td>";
					}

					string strRow = "<td>" + strState + "</td>"
												+ "<td>" + strCity + "</td>"
												+ "<td>" + strLocation + "</td>"
												+ strModeCancelled
												+ "<td align='center'>" + strCount + "</td>"
												+ "<td>" + strTotalAmount + "</td>"
												+ "<td>" + strAverage + "</td>";
					sw.Write(strRow);
					sw.Write("</tr>");
				}
			}

			sw.Write("</table>");
			sw.Write("</font>");
			sw.Close();
			sw.Dispose();
			stream.Close();
			stream.Dispose();
		}



		// Generate the random number with date

		public static string GenerateRandomNumber(int intIsAddTime = 0)
		{
			string Day = DateTime.Now.Day.ToString();
			string Month = DateTime.Now.Month.ToString();
			string Year = DateTime.Now.Year.ToString();
			string Hour = DateTime.Now.Hour.ToString();
			string Minute = DateTime.Now.Minute.ToString();
			string Seconds = DateTime.Now.Second.ToString();

			Day = Right("000" + Day, 2);
			Month = Right("000" + Month, 2);

			Random r = new Random();

			int RndNumber;
			if (intIsAddTime == 1)
			{
				RndNumber = r.Next(100, 999);
			}
			else
			{
				RndNumber = r.Next(1000, 9999);
			}

			RndNumber *= RndNumber;

			string strResult;
			if (intIsAddTime == 1)
			{
				strResult = Year + Month + Day + Hour + Minute + Seconds + RndNumber;
			}
			else
			{
				strResult = Year + Month + Day + RndNumber;
			}

			return strResult;
		}

		public static string Right(string value, int length)
		{
			if (string.IsNullOrEmpty(value)) return string.Empty;

			return value.Length <= length ? value : value.Substring(value.Length - length);
		}

		public static string Left(string value, int length)
		{
			if (string.IsNullOrEmpty(value)) return value;

			return value.Length <= length ? value : value.Substring(0, length);
		}
		/*
		public static void DeleteCookie(string cookieName)
		{
			HttpCookie Cookie = HttpContext.Current.Request.Cookies[cookieName];
			if (Cookie != null)
			{
				Cookie.Expires = DateTime.Now.AddDays(-2);
				HttpContext.Current.Response.Cookies.Add(Cookie);
			}
		}

		public static void WriteJSONResponse(int pErrorCode, string pErrorText, object objData, string strObjDataName, int Status)
		{

			Dictionary<string, object> ResponseObj = new Dictionary<string, object>();

			if (!string.IsNullOrEmpty(strObjDataName) && !string.IsNullOrWhiteSpace(strObjDataName))
			{
				ResponseObj[strObjDataName] = objData;
			}

			ResponseObj["status"] = Status;

			if (pErrorCode > 0)
			{
				ResponseObj["errorCode"] = pErrorCode;
				ResponseObj["errorMessage"] = pErrorText;
			}

			string strOutput = ConvertJsonFormatFromDictionary(ResponseObj);

			HttpContext.Current.Response.ContentType = "application/json; charset=utf-8";
			HttpContext.Current.Response.Write(strOutput);
		}

		public static string ConvertJsonFormatFromDictionary(Dictionary<string, object> JsonOutData)
		{
			try
			{
				return JsonConvert.SerializeObject(JsonOutData);
			}
			catch
			{
				return "";
			}
		}
		*/

		public static DataTable ConvertCSVtoDataTable(string strFilePath)
		{
			if (!File.Exists(strFilePath)) return null;

			DataTable dt = new DataTable();

			using (StreamReader st = new StreamReader(strFilePath))
			{
				string[] headers = st.ReadLine().Split(',');

				foreach (string header in headers)
				{
					dt.Columns.Add(header);
				}

				while (!st.EndOfStream)
				{
					string[] rows = st.ReadLine().Split(',');

					if (rows.Length > 1)
					{
						DataRow dr = dt.NewRow();

						for (int i = 0; i < headers.Length; i++)
						{
							dr[i] = rows[i].Trim();
						}
						dt.Rows.Add(dr);
					}
				}
			}

			return dt;
		}


		//file stream 
		public static string ReadFileContent(string strFilePath)
		{
			//strFilePath = HttpContext.Current.Server.MapPath(strFilePath);
			return ReadFilePathContent(strFilePath);
		}

		//file stream 
		public static string ReadFilePathContent(string strFilePath)
		{
			string strFileContent = "";

			if (File.Exists(strFilePath))
			{
				using (FileStream stream = new FileStream(strFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
				{
					using (StreamReader streamReader = new StreamReader(stream, Encoding.UTF8, true))
					{
						strFileContent = streamReader.ReadToEnd();
						streamReader.Close();
						streamReader.Dispose();
					}
					stream.Close();
					stream.Dispose();
				}
			}

			return strFileContent;
		}





		#region DateFunctions
		public static bool IsValidDate(string pDate)
		{
			try
			{
				DateTime dt = DateTime.Parse(pDate);
				return true;
			}
			catch
			{
				return false;
			}
		}

		//20161021(Tamilmani - to get Time interval between two dates )
		public static string GetDateDifference(string strTimeDiff)
		{
			int TimeDiff = ConvertObjToNumber(strTimeDiff);
			if (TimeDiff < 1) return "Just Now";

			string ResultVar = "";
			int Days = 0;
			int Hours = 0;
			int Minutes = 0;
			if (TimeDiff > (60 * 24)) Days = TimeDiff / (60 * 24);
			if (Days > 0) TimeDiff -= (Days * 60 * 24);

			if (TimeDiff > 60) Hours = TimeDiff / 60;
			if (Hours > 0) TimeDiff -= (Hours * 60);
			if (TimeDiff > 0) Minutes = TimeDiff;

			string strHours = "0" + Hours.ToString();
			string strMinutes = "0" + Minutes.ToString();
			if (strHours.Length > 2) strHours = strHours.Substring(strHours.Length - 2, 2);
			if (strMinutes.Length > 2) strMinutes = strMinutes.Substring(strMinutes.Length - 2, 2);

			if (Days > 1)
			{
				ResultVar = Days.ToString() + " days";
			}
			else
			{
				if (Days > 0) ResultVar = Days.ToString() + " day ";
				ResultVar += strHours + ":" + strMinutes + " Hrs";
			}
			return ResultVar;
		}

		public static bool ChangeDateFormat(string strDate, out DateTime dt)
		{
			try
			{
				dt = new DateTime();
				dt = DateTime.Parse(strDate);

				return true;
			}
			catch
			{
				dt = new DateTime();
				return false;
			}
		}

		public static bool ValidateDate(string strDate)
		{
			bool IsValid = false;
			if (strDate != "")
			{
				if (Regex.IsMatch(strDate, "(((0|1)[0-9]|2[0-9]|3[0-1])\\/(0[1-9]|1[0-2])\\/((19|20)\\d\\d))$"))
				{
					DateTime dt;
					IsValid = DateTime.TryParseExact(strDate, "dd/mm/yyyy", new CultureInfo("en-GB"), DateTimeStyles.None, out dt);
				}
			}
			return IsValid;
		}

		public static bool ValidateDate1(string strDate)
		{
			bool IsValid = false;
			if (strDate != "")
			{
				if (Regex.IsMatch(strDate, "(((0|1)[0-9]|2[0-9]|3[0-1])\\/(0[1-9]|1[0-2])\\/((19|20)\\d\\d))$"))
				{
					DateTime dt;
					IsValid = DateTime.TryParseExact(strDate, "yyyy-mm-dd", new CultureInfo("en-GB"), DateTimeStyles.None, out dt);
				}
			}
			return IsValid;
		}



		public static int DaysBetween(DateTime D1, DateTime D2)
		{
			TimeSpan span = D2.Subtract(D1);
			return (int)span.TotalDays;
		}
		#endregion



		public static string GetDashBordTitle(int intDateDiff)
		{
			string strDays = "";
			if (intDateDiff == 0) strDays = "Today";
			if (intDateDiff == 6) strDays = "Last 7 Days";
			if (intDateDiff == 29) strDays = "Last 30 Days";

			return strDays;
		}


		//Date Range Validation between currentdate to before 5 year.
		public static bool ValidateDateRange(string strDate)
		{
			bool isValid = false;

			string Date1 = DateTime.Now.AddYears(-5).ToShortDateString();
			string Date = DateTime.Now.ToShortDateString();

			if (Convert.ToDateTime(strDate) <= Convert.ToDateTime(Date) && Convert.ToDateTime(strDate) >= Convert.ToDateTime(Date1))
			{
				isValid = true;
			}
			return isValid;
		}

		//AddedOn 20170211 - Sridharan - Checking given file is exists or not.
		public static bool CheckFileValidation(string strPath, string strFileName, string strFileExtension)
		{
			bool boolExists = true;
			int dotPosition = strFileName.LastIndexOf('.');
			if (dotPosition > 0)
			{
				strPath += strFileName;
			}
			else
			{
				strPath += strFileName + strFileExtension;
			}

			if (!FileExists(strPath))
			{
				return false;
			}
			return boolExists;
		}

		public static void WriteFile(string FilePath, string strData)
		{
			CreateDirectoryFromFilePath(FilePath);

			if (File.Exists(FilePath))
			{
				byte[] data = new UTF8Encoding().GetBytes(strData);

				using (Stream f = File.Open(FilePath, FileMode.Truncate, FileAccess.ReadWrite, FileShare.Read | FileShare.ReadWrite | FileShare.Delete))
				{
					f.Write(data, 0, data.Length);
					f.Close();
					f.Dispose();
				}
			}
			else
				WriteFile1(FilePath, strData);
		}

		//Added On 20171214 - Sridharan - Write the file Unicode characters are supported.
		public static void WriteFile1(string FilePath, string strData)
		{
			CreateDirectoryFromFilePath(FilePath);

			FileStream fs = new FileStream(FilePath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.Read | FileShare.ReadWrite | FileShare.Delete);

			using (StreamWriter sw = new StreamWriter(fs))
			{
				sw.Write(strData);
				sw.Close();
				sw.Dispose();
			}

			fs.Close();
			fs.Dispose();
		}


		public static void AppendFile(string FilePath, string strData)
		{

			using (StreamWriter stream = new FileInfo(FilePath).AppendText())//ur file location//.AppendText())
			{
				stream.WriteLine(strData);
			}
		}


		public static void WriteXML(string strPath, DataTable DTOutData)
		{
			if (File.Exists(strPath))
			{
				File.Delete(strPath);
			}

			CreateDirectory(Path.GetDirectoryName(strPath));

			DTOutData.WriteXml(strPath, XmlWriteMode.WriteSchema);
		}
		/*

		//20170824(Tamilmani - added to download file)
		public static void DownloadFile(string strFilePath, bool DeleteFile = false, string strDownloadFileName = "", string strContentType = "")
		{
			if (!File.Exists(strFilePath))
			{
				HttpContext.Current.Response.Write("<script>alert('File does not exists');</script>");
				return;
			}

			string strFileName = strDownloadFileName != "" ? strDownloadFileName : Path.GetFileName(strFilePath);
			string strContentDisposition = "inline; filename=\"" + strFileName + "\"";
			if (strContentType == "")
			{
				strContentType = "application/octet-stream";
				strContentDisposition = "attachment; filename=\"" + strFileName + "\"";
			}

			FileStream fs = File.Open(strFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
			byte[] btfile = new byte[fs.Length];
			fs.Read(btfile, 0, Convert.ToInt32(fs.Length));
			fs.Close();
			fs.Dispose();


			if (DeleteFile) File.Delete(strFilePath); // DELETE THE FILE BEFORE CREATING A NEW ONE.

			HttpContext.Current.Response.Clear();
			HttpContext.Current.Response.ClearContent();
			HttpContext.Current.Response.ClearHeaders();
			HttpContext.Current.Response.Buffer = true;
			HttpContext.Current.Response.AddHeader("content-disposition", strContentDisposition);
			HttpContext.Current.Response.ContentType = strContentType;

			HttpContext.Current.Response.BinaryWrite(btfile);
			HttpContext.Current.Response.End();
		}

		/// <summary>
		/// Clear files in cache/ folder
		/// </summary>
		/// <param name="strCacheStatus">
		///		Cache cleared status : 
		///		0 - Cleared
		///		1 - No cache files to be removed
		///		2 - Directory does not exists
		/// </param>
		/// <param name="strDirectory">optional</param>
		/// <param name="intIsContentPath">
		/// 0 - /Cache/Static/ parent folder
		/// 1 - /Content/ parent folder
		/// 2 - /Cache/lang/ parent folder
		/// </param>
		public static void ClearCache(out string strCacheStatus, string strDirectory, int intIsContentPath = 0)
		{
			strCacheStatus = "";
			string StaticDirectoryPath = "";

			if (intIsContentPath == 1)
			{
				StaticDirectoryPath = HttpContext.Current.Server.MapPath(IncAppConstants.CONTENT_PATH + strDirectory);
			}
			else if (intIsContentPath == 2)
			{
				StaticDirectoryPath = HttpContext.Current.Server.MapPath(IncAppConstants.CACHE_LANG_PATH + strDirectory);
			}
			else
			{
				StaticDirectoryPath = HttpContext.Current.Server.MapPath(IncAppConstants.CACHE_PATH + strDirectory);
			}

			//Deletes all the files in the given path.		
			if (Directory.Exists(StaticDirectoryPath))
			{
				string[] strFilePaths = Directory.GetFiles(StaticDirectoryPath, "*.*", SearchOption.AllDirectories).Where(s => s.EndsWith(IncAppConstants.EXTN_JSON) || s.EndsWith(".htm") || s.EndsWith(".xml") || s.EndsWith(".html") || s.EndsWith(".txt") || s.EndsWith(".png") || s.EndsWith(".jpg") || s.EndsWith(".jpeg") || s.EndsWith(".gif") || s.EndsWith(".pdf")).ToArray();

				if (strFilePaths.Length > 0)
				{
					foreach (string filepath in strFilePaths)
						File.Delete(filepath);

					//Cache Cleared Successfully
					strCacheStatus = "0";
				}
				else
				{
					//No cache files to be removed.
					strCacheStatus = "1";
				}
			}
			else
			{
				//No cache files to be removed.
				strCacheStatus = "2";
			}

		}

		public static void ClearCache(string[] strDirectory, int intIsContentPath = 0)
		{
			for (int i = 0; i < strDirectory.Length; i++)
			{
				if (strDirectory[i] != null)
				{
					string strPath = strDirectory[i].ToString();
					string strStatus;
					ClearCache(out strStatus, strPath, intIsContentPath);
				}
			}
		}


		*/


		public static bool BarcodeValidation(string strBarcode)
		{
			string strPattern = "^[A-Z0-9]+$";
			return (Regex.IsMatch(strBarcode, strPattern));
		}

		//endcode data to base 64
		public static string Base64Encode(string EncodeData)
		{
			var plainTextBytes = Encoding.UTF8.GetBytes(EncodeData);
			return System.Convert.ToBase64String(plainTextBytes);
		}

		//endcode data to base 64
		public static string Base64Decode(string DecodeData)
		{
			var Decodedatabytes = System.Convert.FromBase64String(DecodeData);
			string Decodedata = System.Text.Encoding.UTF8.GetString(Decodedatabytes);
			return Decodedata;
		}
		/*converts byte to encrypted string*/
		public static string ByteToString(byte[] buff)
		{
			string sbinary = "";

			for (int i = 0; i < buff.Length; i++)
			{
				sbinary += buff[i].ToString("X2"); // hex format
			}

			return (sbinary);
		}


		//--------------Preparing post form
		public static string PreparePOSTForm(string url, Hashtable data)
		{
			//Set a name for the form
			string formID = "PostForm";
			//Build the form using the specified data to be posted.
			StringBuilder strForm = new StringBuilder();
			strForm.Append("<form id=\"" + formID + "\" name=\"" + formID + "\" action=\"" + url + "\" method=\"POST\">");

			foreach (DictionaryEntry key in data)
			{
				strForm.Append("<input type=\"hidden\" name=\"" + key.Key + "\" value=\"" + key.Value + "\">");
			}


			strForm.Append("</form>");
			//Build the JavaScript which will do the Posting operation.
			StringBuilder strScript = new StringBuilder();
			strScript.Append("<script language='javascript'>");
			strScript.Append("var v" + formID + " = document." + formID + ";");
			strScript.Append("v" + formID + ".submit();");
			strScript.Append("</script>");
			//Return the form and the script concatenated.
			//(The order is important, Form then JavaScript)

			return strForm.ToString() + strScript.ToString();
		}

		public static bool IsDate(string strDate)
		{
			try
			{
				DateTime dt = DateTime.Parse(strDate);
				return true;
			}
			catch
			{
				return false;
			}
		}

		public static int MinuteDiff(string startTime)
		{
			DateTime endTime = DateTime.Now;
			DateTime startTime1 = Convert.ToDateTime(startTime);

			TimeSpan span = endTime.Subtract(startTime1);

			return span.Minutes;

		}





		public static int SecondsDiff(string startTime)
		{
			DateTime endTime = DateTime.Now;
			DateTime startTime1 = Convert.ToDateTime(startTime);

			TimeSpan span = endTime.Subtract(startTime1);

			return span.Seconds;

		}

		/*
		//Generate hash by HMACSHA512 algorithm
		public static string HashGeneration_HMACSHA512(string Message, string strHashKey)
		{

			System.Text.ASCIIEncoding encoding = new System.Text.ASCIIEncoding();

			byte[] keyByte = encoding.GetBytes(strHashKey);
			HMACSHA512 hmacsha512 = new HMACSHA512(keyByte);
			byte[] messageBytes = encoding.GetBytes(Message);
			byte[] hashmessage = hmacsha512.ComputeHash(messageBytes);

			string hmac5 = ByteToString(hashmessage);

			return hmac5;
		}
		public static string GetCheckSumContent(string strElementID, string strUploadType, string strfiletype, string strAdditionalFileTypes, string strWidth, string strHeight, string strSecurityKey)
		{
			string Hash_data = strElementID + strUploadType + strfiletype + strAdditionalFileTypes + strWidth + strHeight;
			string CheckSumContent = HashGeneration_HMACSHA512(Hash_data, strSecurityKey);
			return CheckSumContent;
		}

		*/




		//Added on 20171117 - kathir - Seo URL
		public static string SetSeoTitle(string pValue)
		{
			int intLoopCounter;
			var empty = " ";
			pValue = pValue.Trim();

			//Swap to lower case
			pValue = pValue.ToLower();

			pValue = pValue.Replace(".", "");
			pValue = pValue.Replace("/", " ");

			//Replace underscores spaces
			pValue = pValue.Replace("_", " ");


			//Loop through the ASCII characters
			for (intLoopCounter = 0; intLoopCounter <= 31; intLoopCounter++)
				pValue = pValue.Replace(Convert.ToChar(intLoopCounter).ToString(), "");

			//Loop through the ASCII characters
			for (intLoopCounter = 33; intLoopCounter <= 44; intLoopCounter++)
				pValue = pValue.Replace(Convert.ToChar(intLoopCounter).ToString(), "");

			//Loop through the ASCII characters
			for (intLoopCounter = 46; intLoopCounter <= 47; intLoopCounter++)
				pValue = pValue.Replace(Convert.ToChar(intLoopCounter).ToString(), "");

			//Loop through the ASCII characters
			for (intLoopCounter = 58; intLoopCounter <= 96; intLoopCounter++)
				pValue = pValue.Replace(Convert.ToChar(intLoopCounter).ToString(), "");

			//Loop through the extended ASCII characters
			for (intLoopCounter = 123; intLoopCounter <= 255; intLoopCounter++)
				pValue = pValue.Replace(Convert.ToChar(intLoopCounter).ToString(), "");

			//Trim the final result
			pValue = pValue.Trim();

			//Replace spaces with hyphans
			pValue = pValue.Replace(empty, "-");

			//Replace double hyphens
			do
			{
				pValue = pValue.Replace("--", "-");
			} while ((pValue.IndexOf("--") > 0));

			return pValue;
		}

		//added by karthick for unesacape data
		public static string UnescapeData(string strData)
		{
			string strUnescapedData = "";
			if (strData != "")
				strUnescapedData = HttpUtility.UrlDecode(strData);

			return strUnescapedData;
		}


		public static string EscapeData(string strData)
		{
			string strescapedData = "";
			if (strData != "")
				strescapedData = HttpUtility.UrlEncode(strData);

			return strescapedData;
		}



		public static string CheckIncorrectSlashOnURL(string strServerPath, string strPostURl)
		{
			char cLastIndex = char.MinValue;
			char cFirstIndex = char.MinValue;

			if (strServerPath.Length > 0) cLastIndex = strServerPath[strServerPath.Length - 1];
			if (strPostURl.Length > 0) cFirstIndex = strPostURl[0];

			if (cFirstIndex == '/' && cLastIndex == '/')
				strPostURl = strPostURl.Remove(0, 1);

			if (cFirstIndex != '/' && cLastIndex != '/')
				strServerPath += "/";

			return strServerPath + strPostURl;
		}

		#endregion
	}
}
