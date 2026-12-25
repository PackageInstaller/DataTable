using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.SDK;

public static class SDKHelper
{
	public class UnixTimeStamp
	{
		private static DateTime originTime = new DateTime(1970, 1, 1);

		public static long From(DateTime p1)
		{
			return (p1 - originTime).Ticks / 10000000;
		}
	}

	public enum SharePlatform
	{
		AllPlatform,
		WeChat,
		WeChatFriend,
		WeiBo,
		FaceBook,
		QQ,
		QQFriend,
		Twitter,
		Instagram
	}

	public class DailyPushNotification
	{
		public int m_id;

		public int m_notfiyHour;

		public int m_notfiyMinute;

		public string m_contentStrKey;

		public string m_titleStrKey;
	}

	public static class LoginTypeDefine
	{
		public const string Guest = "guest";

		public const string FaceBook = "facebook";

		public const string Google = "google";

		public const string ZilongGame = "zlongame";

		public const string Twitter = "twitter";

		public const string Line = "line";

		public const string GameCenter = "gamecenter";
	}

	[Flags]
	public enum SpecialEditionMark
	{
		Normal = 0,
		HuaWei = 1
	}

	private static SpecialEditionMark m_editionMark = SpecialEditionMark.Normal;

	private const float ShareThumbImageWidth = 150f;

	private const string ShareTitle = "第二银河手游";

	private const string ShareContent = "#第二银河手游#\\r\\nhttp://sg.zlongame.com/";

	private const string ShareTitleUrl = "https://secondgalaxy.zlongame.com";

	private const string ShareSiteUrl = "https://secondgalaxy.zlongame.com";

	private const string ShareUrl = "https://secondgalaxy.zlongame.com";

	private const int LocalPushNotificationDays = 14;

	public const string PrivacyUrl = "https://secondgalaxy.zlongame.com/privacy.html";

	public const string AgreementUrl = "https://secondgalaxy.zlongame.com/agreement.html";

	public static readonly Dictionary<string, string> CurrencySymbolDict = new Dictionary<string, string>
	{
		{ "MOP", "P" },
		{ "HKD", "HK$" },
		{ "ILS", "₪" },
		{ "RUB", "₽" },
		{ "CAD", "C$" },
		{ "EUR", "€" },
		{ "INR", "₨" },
		{ "IDR", "Rp" },
		{ "TWD", "NT$" },
		{ "KZT", "лв" },
		{ "TRY", "₺" },
		{ "MXN", "Mex$" },
		{ "BRL", "R$" },
		{ "JPY", "JPY¥" },
		{ "THB", "฿" },
		{ "AUD", "A$" },
		{ "USD", "$" },
		{ "VND", "₫" },
		{ "KRW", "₩" },
		{ "MYR", "RM" },
		{ "CNY", "CNY¥" },
		{ "GBP", "£" },
		{ "SGD", "S$" },
		{ "UAH", "₴" },
		{ "NZD", "NZ$" }
	};

	public static bool IsIosReview { get; set; }

	public static string ShareImagePath => Application.temporaryCachePath + "/ShareImage.jpg";

	public static string ShareThumbImagePath => Application.temporaryCachePath + "/ThumbShareImage.jpg";

	public static bool IsUseSdk()
	{
		return GameManager.Instance.GameClientSetting.LoginSetting.LoginUseSDK;
	}

	public static bool CheckSdkState()
	{
		if (PDSDK.Instance == null || !PDSDK.Instance.isInit || !PDSDK.IsLogin)
		{
			return false;
		}
		return true;
	}

	public static bool CheckSdkInitial()
	{
		if (PDSDK.Instance == null || !PDSDK.Instance.isInit)
		{
			return false;
		}
		return true;
	}

	public static void SDKDebug(string p1, string p2 = "")
	{
		bool flag = IsUseSdk();
		Debug.Log(string.Format("<color=yellow>SDKDebug: {0}    ----------------------------------    {1}</color>", flag.ToString(), p1 + ":" + p2));
		if (flag)
		{
			PDSDK.Instance.printGameEventLog(p1, p2);
		}
		else
		{
			Debug.Log(p1 + ":" + p2);
		}
	}

	public static IEnumerator DoShare(SharePlatform p1, Texture2D p2, Action<bool> p3)
	{
		if (!CheckSdkState())
		{
			p3?.Invoke(obj: false);
			yield break;
		}
		string shareImagePath = ShareImagePath;
		string shareThumbImagePath = ShareThumbImagePath;
		JsonData jsonData = new JsonData();
		jsonData["TitleUrl"] = "https://secondgalaxy.zlongame.com";
		if (p1 == SharePlatform.WeiBo)
		{
			jsonData["Text"] = GetWeiBoShareString();
		}
		else
		{
			jsonData["Text"] = "";
		}
		jsonData["ImagePath"] = shareImagePath;
		jsonData["thumbImagePath"] = shareThumbImagePath;
		jsonData["SiteUrl"] = "https://secondgalaxy.zlongame.com";
		jsonData["Url"] = "https://secondgalaxy.zlongame.com";
		jsonData["shareType"] = 2;
		jsonData["sharePlatform"] = (int)p1;
		PDSDK.Instance.doshare(jsonData.ToJson());
		p3?.Invoke(obj: true);
	}

	public static string GetWeiBoShareString()
	{
		return "我已成为《第二银河》的荣誉指挥官！在这里我们将驾驶宇宙舰船，征战遨游于星际！来吧，加入我们，与群星作伴，感受属于太空的浪漫！";
	}

	public static string GetPushToken()
	{
		return PDSDK.Instance.GetPustToken();
	}

	public static void SetLocalPushNotifications()
	{
		if (!CheckSdkState())
		{
			return;
		}
		DateTime currTime = Timer.m_currTime;
		List<DailyPushNotification> list = new List<DailyPushNotification>();
		foreach (KeyValuePair<int, DailyPushNotification> item in (Dictionary<int, DailyPushNotification>)null)
		{
			if (item.Value.m_notfiyHour == -1)
			{
				DateTime localPushNotificationTime = GetLocalPushNotificationTime(item.Value);
				if (localPushNotificationTime != DateTime.MinValue && DateTime.Compare(localPushNotificationTime, currTime) >= 0)
				{
					PDSDK.Instance.doAddLocalPush(ConfigDataHelper.StringTableProvider.GetStringInDefaultStringTable(item.Value.m_titleStrKey), ConfigDataHelper.StringTableProvider.GetStringInDefaultStringTable(item.Value.m_contentStrKey), $"{localPushNotificationTime:yyyyMMdd}", localPushNotificationTime.Hour.ToString("00"), localPushNotificationTime.Minute.ToString("00"));
				}
			}
			else
			{
				list.Add(item.Value);
			}
		}
		DateTime today = DateTime.Today;
		for (int i = 0; i < 14; i++)
		{
			foreach (DailyPushNotification item2 in list)
			{
				DateTime dateTime = ServerTimeToLocalTime(today.AddHours(item2.m_notfiyHour).AddMinutes(item2.m_notfiyMinute));
				if (DateTime.Compare(dateTime, currTime) >= 0)
				{
					PDSDK.Instance.doAddLocalPush(ConfigDataHelper.StringTableProvider.GetStringInDefaultStringTable(item2.m_titleStrKey), ConfigDataHelper.StringTableProvider.GetStringInDefaultStringTable(item2.m_contentStrKey), $"{dateTime:yyyyMMdd}", dateTime.Hour.ToString("00"), dateTime.Minute.ToString("00"));
				}
			}
		}
	}

	public static string GetCurrLocalizationStringFromGMJsonStr(string p1)
	{
		if (string.IsNullOrEmpty(p1))
		{
			return p1;
		}
		if (!p1.StartsWith("{") || !p1.EndsWith("}"))
		{
			return p1;
		}
		JsonData jsonData = null;
		try
		{
			jsonData = JsonMapper.ToObject(p1);
		}
		catch (Exception arg)
		{
			Debug.LogError(string.Format("{0} : {1}", "SDKHelper.GetCurrLocalizationStringFromGMJsonStr", arg));
			return p1;
		}
		if (jsonData == null)
		{
			return p1;
		}
		return string.Empty;
	}

	public static void SetSdkLangueType(string p1)
	{
	}

	private static DateTime GetLocalPushNotificationTime(DailyPushNotification p1)
	{
		return DateTime.MinValue;
	}

	private static DateTime ServerTimeToLocalTime(DateTime p1)
	{
		return p1;
	}

	public static DateTime GetNextNoticeCenterStateRefreshTime(string p1)
	{
		if (PDSDK.Instance.nextNoticeCenterStateTimeDic.TryGetValue(p1, out var value))
		{
			return value;
		}
		return DateTime.MaxValue;
	}

	public static bool IsNoticeShouldShowRedPoint(string p1)
	{
		try
		{
			if (PDSDK.Instance.noticeCenterStateInfoDic.TryGetValue(p1, out var value))
			{
				return int.Parse(value["status"].ToString()) > 0;
			}
		}
		catch (Exception arg)
		{
			Debug.LogError(string.Format("{0} : {1}", "SDKHelper.IsNoticeShouldShowRedPoint", arg));
		}
		return false;
	}

	public static bool IsForExternal()
	{
		if (CheckSdkInitial())
		{
			try
			{
				string eCID = PDSDK.Instance.getECID();
				PDSDK.Instance.getChannelID();
				if (string.IsNullOrEmpty(eCID) || eCID == "3010141001" || eCID == "3010121001")
				{
					Debug.Log($"SDKHelper::PDSDK.Instance.getECID(): string.IsNullOrEmpty(ecid) or ecid = {eCID}");
					return false;
				}
				Debug.Log("SDKHelper::PDSDK.Instance.getECID():" + eCID);
				return true;
			}
			catch (Exception arg)
			{
				Debug.LogError(string.Format("{0} : {1}", "SDKHelper.IsForExternal", arg));
			}
		}
		return false;
	}

	public static bool IsSteam()
	{
		try
		{
			if (!CheckSdkInitial())
			{
				return false;
			}
			string eCID = PDSDK.Instance.getECID();
			Debug.Log($"SDKHelper.IsSteam ecid={eCID}");
			if (!string.IsNullOrEmpty(eCID) && "3010111001" == eCID)
			{
				return true;
			}
		}
		catch (Exception arg)
		{
			Debug.LogError(string.Format("{0} : {1}", "SDKHelper.IsSteam", arg));
		}
		return false;
	}

	public static bool IsAccountBound()
	{
		if (CheckSdkState())
		{
			try
			{
				string text = PDSDK.Instance.UserLoginType();
				Debug.Log($"SDKHelper.IsAccountBound: UserLoginType={text}");
				return "guest" != text;
			}
			catch (Exception arg)
			{
				Debug.LogError(string.Format("{0} : {1}", "SDKHelper.IsAccountBound", arg));
			}
		}
		return false;
	}

	public static string GetCurrencySymbol(string p1, out bool p2)
	{
		p2 = false;
		if (CurrencySymbolDict.ContainsKey(p1))
		{
			return CurrencySymbolDict.get_Item(p1);
		}
		p2 = true;
		return "$";
	}

	public static void SetSpecialEditionMark(SpecialEditionMark p1, bool p2)
	{
		if (p2)
		{
			m_editionMark |= p1;
		}
		else
		{
			m_editionMark &= ~p1;
		}
	}

	public static bool IsSpecialEdition(SpecialEditionMark p1)
	{
		return (m_editionMark & p1) != 0;
	}

	public static void HandleHarmonyBackPressed()
	{
	}
}
