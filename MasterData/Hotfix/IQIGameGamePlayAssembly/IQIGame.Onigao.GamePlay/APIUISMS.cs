namespace IQIGame.Onigao.GamePlay;

public static class APIUISMS
{
	public const int SMSPreviewMaxLength = 6;

	public static float SMSDefaultInterval = 1f;

	public static int SMSCareMaxCount = 3;

	public static int SMSRewardItemCid = 50;

	public static string SMSImagePreviewText = "[图片]";

	public static int Care_Full = 20181;

	public static int DontHave_Sms = 20182;

	public static float GetSMSInterval(string smsContent)
	{
		int length = smsContent.Length;
		if (length >= 10 && length < 30)
		{
			return 2.5f;
		}
		if (length >= 30)
		{
			return 4f;
		}
		return SMSDefaultInterval;
	}
}
