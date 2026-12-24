namespace GCloud.TGPA
{
	public class TGPABiLinkHelper
	{
		public static int IsWirelessDisplaying()
		{
			int result = -1;
			try
			{
				result = int.Parse(TGPAHelper.GetDataFromTGPA("WirelessDisplay", ""));
			}
			catch (Exception)
			{
			}
			return result;
		}

		public static DualWifiSupportFlag GetDualWifiState()
		{
			int result = -1;
			try
			{
				result = int.Parse(TGPAHelper.GetDataFromTGPA("DualWifiState", ""));
			}
			catch (FormatException)
			{
			}
			return (DualWifiSupportFlag)result;
		}

		public static void MarkEvent(string key, string value)
		{
			using AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.ihoc.mgpa.bilink.BiLinkReportHelper");
			androidJavaClass.CallStatic("markEvent", key, value);
		}
	}
}
