using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.Utility;

public class CommonUtility
{
	public class VideoFileCheck
	{
		public string FileName;

		public string FileNameCheck;

		public int iRet;
	}

	public enum ImageFilterMode
	{
		Nearest,
		Biliner,
		Average
	}

	private struct SkillDescColorMarker
	{
		public string MarkerText;

		public string Color;
	}

	private struct SkillDescSplitMarker
	{
		public int StartIndex;

		public int EndIndex;

		public string Key;

		public int Priority;

		public SkillFormatType FormatType;
	}

	private static PointerEventData m_pointData = new PointerEventData(EventSystem.current);

	private static DateTime originTime = new DateTime(1970, 1, 1);

	private static readonly List<string> m_emojPatten = new List<string> { "\\p{Cs}", "\\p{Co}", "\\p{Cn}", "[\\u2702-\\u27B0]" };

	private const int cKey = 101;

	private static string m_effectIconRootPath = "Assets/GameProject/RuntimeAssets/UI/UIImage/IconEffectSkill/Skill02_ABS/";

	private const string SkillDescPassiveEffectColor = "#254E91FF";

	private const string SkillDescPositiveEffectColor = "#942B2CFF";

	private const string SkillDescCollectiveEffectColor = "#254E91FF";

	private const string SkillDescSpecialEffectColor = "#A36815FF";

	private static readonly SkillDescColorMarker[] m_skillDescColorMarkers = new SkillDescColorMarker[3]
	{
		new SkillDescColorMarker
		{
			MarkerText = "[被动]",
			Color = "#254E91FF"
		},
		new SkillDescColorMarker
		{
			MarkerText = "[主动]",
			Color = "#942B2CFF"
		},
		new SkillDescColorMarker
		{
			MarkerText = "[共势]",
			Color = "#254E91FF"
		}
	};

	private static List<SkillDescSplitMarker> m_makerList;

	private static List<SkillFormatInfo> m_skillFormatInfoPool;

	private static Comparison<SkillDescSplitMarker> m_compareSkillDescSplitMarker;

	public static void ShowErrorCodeStringInfo(int p1)
	{
		string text = ConfigDataUtils._0024Thb(p1);
		Debug.LogWarningFormat("[{0}]ErrorCode: {1}，Info: {2}", Time.realtimeSinceStartup, p1, text);
		TipWindowUITask.ShowTipWindow(text);
	}

	public static void ShowErroCodesStringInfoAndSpecial(int p1)
	{
		string text = ConfigDataUtils._0024Thb(p1);
		Debug.LogWarningFormat("[{0}]ErrorCode: {1}，Info: {2}", Time.realtimeSinceStartup, p1, text);
		TipWindowUITask.ShowTipWindow(text);
		if (p1 == 2005 || p1 == 5105)
		{
			BuyEnergyUITask.StartUITask();
		}
	}

	public static void ShowErrorCodeMessageBox(int p1, Action p2)
	{
		string text = ConfigDataUtils._0024Thb(p1);
		Debug.LogWarningFormat("[{0}]ErrorCode: {1}，Info: {2}", Time.realtimeSinceStartup, p1, text);
		MessageBox.Show(text, p2);
	}

	public static void ShowVitalErrorCodeMessageBox(int p1, Action p2)
	{
		string name = typeof(MessageBoxUITask).Name;
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(name);
		if (uITaskBase != null && uITaskBase.State == Task.TaskState.Running)
		{
			uITaskBase.Stop();
		}
		string text = ConfigDataUtils._0024Thb(p1);
		Debug.LogWarningFormat("[{0}]ErrorCode: {1}，Info: {2}", Time.realtimeSinceStartup, p1, text);
		MessageBox.Show(text, p2, MessageBoxType.System);
	}

	public static void ShowDetailLevelLockTip(GameFunctionType p1, int p2, int p3 = 0)
	{
		if (p1 == GameFunctionType.GameFunctionType_RiftChapter)
		{
			string arg = ConfigDataUtils._0024Shb(ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(p2).NameStrKey);
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_LevelXIsNotOpenYet), arg));
		}
	}

	public static void ShoGameFunctionOpenMessage(GameFunctionType p1)
	{
		Dictionary<int, ConfigDataGameFunctionOpenInfo> allConfigDataGameFunctionOpenInfo = ConfigDataLoader.Instance.GetAllConfigDataGameFunctionOpenInfo();
		ConfigDataGameFunctionOpenInfo configDataGameFunctionOpenInfo = null;
		foreach (KeyValuePair<int, ConfigDataGameFunctionOpenInfo> item in allConfigDataGameFunctionOpenInfo)
		{
			ConfigDataGameFunctionOpenInfo value = item.Value;
			if (value.GameFunctionType == p1)
			{
				configDataGameFunctionOpenInfo = value;
				break;
			}
		}
		if (configDataGameFunctionOpenInfo == null)
		{
			Debug.LogError("功能开启 不存在对应的配置， " + p1);
		}
		else
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024Shb(configDataGameFunctionOpenInfo.MessageStrKey));
		}
	}

	public static ConfigDataGameFunctionOpenInfo GetFunctionInfo(GameFunctionType p1)
	{
		Dictionary<int, ConfigDataGameFunctionOpenInfo> allConfigDataGameFunctionOpenInfo = ConfigDataLoader.Instance.GetAllConfigDataGameFunctionOpenInfo();
		ConfigDataGameFunctionOpenInfo result = null;
		foreach (KeyValuePair<int, ConfigDataGameFunctionOpenInfo> item in allConfigDataGameFunctionOpenInfo)
		{
			ConfigDataGameFunctionOpenInfo value = item.Value;
			if (value.GameFunctionType == p1)
			{
				result = value;
				break;
			}
		}
		return result;
	}

	public static void FireWorldMapEnterEnd(UIIntent p1 = null, bool p2 = true)
	{
		if (!(p1 is UIIntentReturnable { PrevTaskIntent: not null } uIIntentReturnable) || uIIntentReturnable.PrevTaskIntent.TargetTaskName == "WorldMapUITask")
		{
			Singleton<EventManager>.Instance._0024bOb(EventID.WorldMap_OnEnterMapEnd);
		}
	}

	public static ConfigDataBattleMapInfo OpenFromFile(string p1)
	{
		if (!File.Exists(p1))
		{
			return null;
		}
		byte[] data = File.ReadAllBytes(p1);
		return ConfigDataBattleMapInfo.Parser.ParseFrom(data);
	}

	public static int GetBornChannelIdFromUserId(string p1)
	{
		if (!ulong.TryParse(p1, out var result))
		{
			return 0;
		}
		return (int)(result >> 49);
	}

	public static int GetCurrChannelIdFromUserId(string p1)
	{
		int bornChannelIdFromUserId = GetBornChannelIdFromUserId(p1);
		foreach (LoginUIServerInfo.ServerInfo server in LoginUITask.ServerList)
		{
			if (server.m_bornChannelId == bornChannelIdFromUserId)
			{
				return server.m_channelId;
			}
		}
		return -1;
	}

	public static string GetPropertyPath(ActorSign p1, int p2 = 0)
	{
		ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)p1);
		if (configDataActorSignInfo != null)
		{
			if (!CharacterUtil.IsURLCollectionChr(p2))
			{
				return configDataActorSignInfo.NormalIconPath;
			}
			return configDataActorSignInfo.LLRIconPath;
		}
		return string.Empty;
	}

	public static string GetPropertySignPath(ActorSign p1, int p2 = 0)
	{
		ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)p1);
		if (configDataActorSignInfo != null)
		{
			return configDataActorSignInfo.NormalSignIconPath;
		}
		return string.Empty;
	}

	public static string GetCareerPath(CareerType p1, bool p2 = false)
	{
		ConfigDataCareerInfo configDataCareerInfo = ConfigDataLoader.Instance.GetConfigDataCareerInfo((int)p1);
		if (configDataCareerInfo != null)
		{
			if (!p2)
			{
				return configDataCareerInfo.BattleIconPath;
			}
			return configDataCareerInfo.NormalIconPath;
		}
		return string.Empty;
	}

	public static int GetConstValue(ConfigableConstId p1, int p2 = 0)
	{
		if (ConfigDataLoader.Instance != null)
		{
			ConfigDataConfigableConst configDataConfigableConst = ConfigDataLoader.Instance.GetConfigDataConfigableConst((int)p1);
			if (configDataConfigableConst != null)
			{
				p2 = configDataConfigableConst.Value;
			}
		}
		return p2;
	}

	public static Vector3 GetTouchPosition()
	{
		return Input.mousePosition;
	}

	public static bool GetTouchDown()
	{
		return Input.GetMouseButtonDown(0);
	}

	public static bool GetTouchUp()
	{
		return Input.GetMouseButtonUp(0);
	}

	public static bool IsTouchUI()
	{
		if (EventSystem.current == null)
		{
			return false;
		}
		Vector2 position = Vector2.zero;
		if (Input.touchCount > 0)
		{
			position = Input.GetTouch(0).position;
		}
		m_pointData.position = position;
		List<RaycastResult> list = new List<RaycastResult>();
		EventSystem.current.RaycastAll(m_pointData, list);
		if (list.Count == 0)
		{
			return false;
		}
		if (list.get_Item(0).gameObject.GetComponentInChildren<MeshCollider>() != null)
		{
			return false;
		}
		return true;
	}

	public static string Url(string p1)
	{
		if (p1.StartsWith("http://"))
		{
			return $"{p1}?p={UnityEngine.Random.Range(100000000, 1000000000)}";
		}
		return $"http://{p1}?p={UnityEngine.Random.Range(100000000, 1000000000)}";
	}

	public static long UnixTimeStampFrom(DateTime p1)
	{
		return (p1 - originTime).Ticks / 10000000;
	}

	public static string GetVersionData()
	{
		string text = "";
		if (Singleton<ServerSettingManager>.HasInstance)
		{
			text = Singleton<ServerSettingManager>.Instance.GetVersion();
		}
		if (string.IsNullOrEmpty(text))
		{
			return $"{Application.version}_{ResourceManager.Instance.GetBundleDataVersion()}";
		}
		return $"{text}_{ResourceManager.Instance.GetBundleDataVersion()}";
	}

	public static void ConfigureVideoPlayback(CriManaMovieMaterial p1)
	{
	}

	public static void ConfigureVideoPlaybackInChildren(GameObject p1)
	{
	}

	public static string GetVideoFilePath(string p1)
	{
		if (ResourceManager.Instance != null && ResourceManager.Instance.CollectResourceLogOpen)
		{
			Debug.Log($"collection usm path = {p1}");
		}
		if (Application.isEditor && GameManager.Instance.GameClientSetting.ResourcesSetting.DisableAssetBundle)
		{
			return $"{Application.dataPath}/{GameManager.Instance.GameClientSetting.AudioSetting.CRIVideoAssetPathRootForEditor}/{p1}.usm";
		}
		string text = $"{Application.persistentDataPath}/{GameManager.Instance.GameClientSetting.ResourcesSetting.ResaveFileDestDir}/{GameManager.Instance.GameClientSetting.AudioSetting.CRIVideoAssetPathRoot}/{p1}.usm";
		if (File.Exists(text))
		{
			return text;
		}
		return $"{GameManager.Instance.GameClientSetting.ResourcesSetting.ResaveFileDestDir}/{GameManager.Instance.GameClientSetting.AudioSetting.CRIVideoAssetPathRoot}/{p1}.usm";
	}

	public static bool VideoNeedCheckSDK(string p1)
	{
		if (Application.isEditor && GameManager.Instance.GameClientSetting.ResourcesSetting.DisableAssetBundle)
		{
			return false;
		}
		if (File.Exists($"{Application.persistentDataPath}/{GameManager.Instance.GameClientSetting.ResourcesSetting.ResaveFileDestDir}/{GameManager.Instance.GameClientSetting.AudioSetting.CRIVideoAssetPathRoot}/{p1}.usm"))
		{
			return false;
		}
		if (PDSDK.Instance != null && PDSDK.Instance.isInit)
		{
			return true;
		}
		return false;
	}

	public static string GetVideoFilePathInStreamAsset(string p1)
	{
		return $"{GameManager.Instance.GameClientSetting.ResourcesSetting.ResaveFileDestDir}/{GameManager.Instance.GameClientSetting.AudioSetting.CRIVideoAssetPathRoot}/{p1}.usm";
	}

	public static void CallIsVideoFileReady(VideoFileCheck p1)
	{
		if (PDSDK.Instance != null && PDSDK.Instance.isInit)
		{
			PDSDK.Instance.singleFileDownload(p1.FileNameCheck, ref p1.iRet);
		}
	}

	public static bool IsVideoFileReady(VideoFileCheck p1)
	{
		switch (p1.iRet)
		{
		case -1:
			return true;
		case -2:
			return true;
		case -5:
		case -4:
		case -3:
			return false;
		default:
			return p1.iRet >= 100;
		}
	}

	public static IEnumerator VideoSDKCheckCoroutine(VideoFileCheck p1, Action<string, int> p2)
	{
		if (VideoNeedCheckSDK(p1.FileName))
		{
			PDSDK.Instance.EventSingleFileDownloadSuccess += p2;
			CallIsVideoFileReady(p1);
			Debug.Log("VideoSDKCheckCoroutine 1");
			while (!IsVideoFileReady(p1))
			{
				yield return 1;
			}
			Debug.Log("VideoSDKCheckCoroutine 2");
			PDSDK.Instance.EventSingleFileDownloadSuccess -= p2;
		}
	}

	public static Texture2D ResizeTexture(Texture2D p1, ImageFilterMode p2, float p3)
	{
		Color[] pixels = p1.GetPixels(0);
		Vector2 vector = new Vector2(p1.width, p1.height);
		float num = Mathf.RoundToInt((float)p1.width * p3);
		float num2 = Mathf.RoundToInt((float)p1.height * p3);
		Texture2D texture2D = new Texture2D((int)num, (int)num2, TextureFormat.RGBA32, mipChain: false);
		int num3 = (int)num * (int)num2;
		Color[] array = new Color[num3];
		Vector2 vector2 = new Vector2(vector.x / num, vector.y / num2);
		Vector2 vector3 = default;
		for (int i = 0; i < num3; i++)
		{
			float num4 = (float)i % num;
			float num5 = Mathf.Floor((float)i / num);
			vector3.x = num4 / num * vector.x;
			vector3.y = num5 / num2 * vector.y;
			switch (p2)
			{
			case ImageFilterMode.Nearest:
			{
				vector3.x = Mathf.Round(vector3.x);
				vector3.y = Mathf.Round(vector3.y);
				int num15 = (int)(vector3.y * vector.x + vector3.x);
				array[i] = pixels[num15];
				break;
			}
			case ImageFilterMode.Biliner:
			{
				float t = vector3.x - Mathf.Floor(vector3.x);
				float t2 = vector3.y - Mathf.Floor(vector3.y);
				int num11 = (int)(Mathf.Floor(vector3.y) * vector.x + Mathf.Floor(vector3.x));
				int num12 = (int)(Mathf.Floor(vector3.y) * vector.x + Mathf.Ceil(vector3.x));
				int num13 = (int)(Mathf.Ceil(vector3.y) * vector.x + Mathf.Floor(vector3.x));
				int num14 = (int)(Mathf.Ceil(vector3.y) * vector.x + Mathf.Ceil(vector3.x));
				array[i] = Color.Lerp(Color.Lerp(pixels[num11], pixels[num12], t), Color.Lerp(pixels[num13], pixels[num14], t), t2);
				break;
			}
			case ImageFilterMode.Average:
			{
				int num6 = (int)Mathf.Max(Mathf.Floor(vector3.x - vector2.x * 0.5f), 0f);
				int num7 = (int)Mathf.Min(Mathf.Ceil(vector3.x + vector2.x * 0.5f), vector.x);
				int num8 = (int)Mathf.Max(Mathf.Floor(vector3.y - vector2.y * 0.5f), 0f);
				int num9 = (int)Mathf.Min(Mathf.Ceil(vector3.y + vector2.y * 0.5f), vector.y);
				Color color = default;
				float num10 = 0f;
				for (int j = num8; j < num9; j++)
				{
					for (int k = num6; k < num7; k++)
					{
						color += pixels[(int)((float)j * vector.x + (float)k)];
						num10++;
					}
				}
				array[i] = color / num10;
				break;
			}
			}
		}
		texture2D.SetPixels(array);
		texture2D.Apply();
		return texture2D;
	}

	public static string FilterEmoji(string p1)
	{
		foreach (string item in m_emojPatten)
		{
			p1 = Regex.Replace(p1, item, "");
		}
		return p1;
	}

	public static string FilterUnvalidChar(string p1)
	{
		string[] array = p1.Split('\r', '\n');
		StringBuilder stringBuilder = new StringBuilder(p1.Length);
		for (int i = 0; i < array.Length; i++)
		{
			stringBuilder.Append(array[i]);
		}
		return stringBuilder.ToString();
	}

	public static int GetReconnectBattleId()
	{
		return PlayerPrefs.GetInt($"ReconnectBattleId_{GameStaticVar.gamePlayer._0024qkD()}");
	}

	public static int GetReconnectBattleCount()
	{
		return PlayerPrefs.GetInt($"ReconnectCount_{GameStaticVar.gamePlayer._0024qkD()}");
	}

	public static void SetReconnectBattleId(int p1)
	{
		PlayerPrefs.SetInt($"ReconnectBattleId_{GameStaticVar.gamePlayer._0024qkD()}", p1);
		PlayerPrefs.Save();
	}

	public static void SetReconnectBattleCount(int p1)
	{
		PlayerPrefs.SetInt($"ReconnectCount_{GameStaticVar.gamePlayer._0024qkD()}", p1);
		PlayerPrefs.Save();
	}

	public static int DecodeChar(int p1)
	{
		if (p1 < 0 || p1 > 255)
		{
			return p1;
		}
		int num = (p1 << 3) & 0xFF;
		int num2 = (p1 >> 5) & 0xFF;
		return (num + num2) ^ 0x65;
	}

	public static int EncodeChar(int p1)
	{
		if (p1 < 0 || p1 > 255)
		{
			return p1;
		}
		p1 ^= 0x65;
		int num = (p1 << 5) & 0xFF;
		int num2 = (p1 >> 3) & 0xFF;
		return num + num2;
	}

	public static string GetBattleEffectSkinPath(SceneActorBase p1, string p2)
	{
		if (p1 == null || p1.BattleActorInfo == null || p1.BattleActorInfo.BattleActor == null)
		{
			return p2;
		}
		CharInstanceInfo charInstanceInfo = p1.BattleActorInfo.BattleActor._0024mI();
		if (charInstanceInfo != null && (charInstanceInfo.SourceFrom == CharInstanceSourceFrom.SourceFrom_FriendAid || charInstanceInfo.SourceFrom == CharInstanceSourceFrom.SourceFrom_BotGameAid))
		{
			return p2;
		}
		try
		{
			int num = p1.BattleActorInfo.BattleActor._0024KJC();
			if (num <= 0)
			{
				return p2;
			}
			string suffix = ConfigDataLoader.Instance.GetConfigDataCharacterSkillEffectInfo(num).Suffix;
			if (ResourceManager.Instance == null)
			{
				return p2;
			}
			int length = p2.Length;
			int num2 = Math.Max(p2.LastIndexOf('/'), p2.LastIndexOf('\\'));
			int num3 = p2.LastIndexOf('.');
			if (num3 <= num2)
			{
				num3 = length;
			}
			int num4 = ((num2 > 0) ? num2 : 0);
			int num5 = num2 + 1;
			int num6 = num3 - num5;
			int num7 = length - num3;
			StringBuilder stringBuilder = StrExt.GetStringBuilder();
			if (num4 > 0)
			{
				stringBuilder.Append(p2, 0, num4);
			}
			stringBuilder.Append(suffix).Append('/');
			if (num6 > 0)
			{
				stringBuilder.Append(p2, num5, num6);
			}
			stringBuilder.Append(suffix);
			if (num7 > 0)
			{
				stringBuilder.Append(p2, num3, num7);
			}
			string text = Util.ReformPathString(stringBuilder.ToString());
			if (string.IsNullOrEmpty(ResourceManager.Instance.GetBundleNameByAssetPath(text)))
			{
				return p2;
			}
			return text;
		}
		catch (Exception ex)
		{
			Debug.LogWarningFormat("GetBattleEffectSkinPath error. {0}", ex);
			return p2;
		}
	}

	public static string GetEffectSkinSkillIcon(IStaticActor p1, string p2)
	{
		if (p1 == null)
		{
			return p2;
		}
		int p3 = p1._0024KJC();
		if (p1._0024qMD() == StaticActorSourceFromType.FriendAid || p1._0024qMD() == StaticActorSourceFromType.BotGameAid)
		{
			return p2;
		}
		return GetEffectSkinSkillIcon(p2, p3);
	}

	public static string GetEffectSkinSkillIcon(BattleActorBase p1, string p2)
	{
		if (!(p1 is BattleActorChar battleActorChar))
		{
			return p2;
		}
		CharInstanceInfo charInstanceInfo = battleActorChar._0024mI();
		if (charInstanceInfo != null && (charInstanceInfo.SourceFrom == CharInstanceSourceFrom.SourceFrom_FriendAid || charInstanceInfo.SourceFrom == CharInstanceSourceFrom.SourceFrom_BotGameAid))
		{
			return p2;
		}
		int p3 = battleActorChar._0024KJC();
		return GetEffectSkinSkillIcon(p2, p3);
	}

	private static string GetEffectSkinSkillIcon(string p1, int p2)
	{
		if (p2 <= 0)
		{
			return p1;
		}
		try
		{
			string suffix = ConfigDataLoader.Instance.GetConfigDataCharacterSkillEffectInfo(p2).Suffix;
			int num = p1.LastIndexOf('@');
			string text = ((num >= 0) ? p1.Substring(0, num) : p1);
			string value = ((num >= 0) ? p1.Substring(num + 1) : string.Empty);
			int num2 = Math.Max(text.LastIndexOf('/'), text.LastIndexOf('\\'));
			int num3 = text.LastIndexOf('.');
			string value2;
			string value3;
			if (num3 > num2)
			{
				value2 = text.Substring(num2 + 1, num3 - num2 - 1);
				value3 = text.Substring(num3);
			}
			else
			{
				value2 = text.Substring(num2 + 1);
				value3 = string.Empty;
			}
			StringBuilder stringBuilder = StrExt.GetStringBuilder();
			stringBuilder.Append(m_effectIconRootPath);
			stringBuilder.Append(value2).Append(suffix).Append(value3);
			string p3 = Util.ReformPathString(stringBuilder.ToString());
			if (string.IsNullOrEmpty(ResourceManager.Instance.GetBundleNameByAssetPath(p3)))
			{
				return p1;
			}
			if (num >= 0)
			{
				stringBuilder.Append('@').Append(value).Append(suffix);
			}
			return Util.ReformPathString(stringBuilder.ToString());
		}
		catch (Exception ex)
		{
			Debug.LogWarningFormat("GetEffectSkinSkillIcon error. {0}", ex);
			return p1;
		}
	}

	public static string AddSkillDescEffectColorRichText(string p1)
	{
		if (string.IsNullOrEmpty(p1))
		{
			return p1;
		}
		StringBuilder stringBuilder = null;
		int num = 0;
		int num2 = 0;
		while (num2 < p1.Length)
		{
			if (!TryGetSkillDescColorMarker(p1, num2, out var p2))
			{
				num2++;
				continue;
			}
			if (stringBuilder == null)
			{
				stringBuilder = new StringBuilder(p1.Length + 64);
			}
			stringBuilder.Append(p1, num, num2 - num);
			stringBuilder.Append("<color=");
			stringBuilder.Append(p2.Color);
			stringBuilder.Append(">");
			stringBuilder.Append(p2.MarkerText);
			stringBuilder.Append("</color>");
			num2 += p2.MarkerText.Length;
			num = num2;
		}
		if (stringBuilder == null)
		{
			return p1;
		}
		stringBuilder.Append(p1, num, p1.Length - num);
		return stringBuilder.ToString();
	}

	public static void FormatSkillDesc(string p1, SkillTypeEnum p2, List<SkillFormatInfo> p3, bool p4 = true)
	{
		FormatSkillDesc(p1, p3, p4, p2);
	}

	private static void FormatSkillDesc(string p1, List<SkillFormatInfo> p2, bool p3, SkillTypeEnum p4)
	{
		try
		{
			if (p2 == null)
			{
				return;
			}
			RecycleSkillFormatInfoList(p2);
			if (string.IsNullOrEmpty(p1))
			{
				return;
			}
			if (m_makerList == null)
			{
				m_makerList = new List<SkillDescSplitMarker>(8);
			}
			m_makerList.Clear();
			GetSkillDescSplitMarkerList(p1, m_makerList);
			bool flag = false;
			for (int i = 0; i < m_makerList.Count; i++)
			{
				SkillFormatType formatType = m_makerList.get_Item(i).FormatType;
				if (formatType == SkillFormatType.Positive || formatType == SkillFormatType.Passive)
				{
					flag = true;
					break;
				}
			}
			AddSkillDescSpecialMarker(p1, m_makerList);
			if (m_makerList.Count <= 0)
			{
				if (p3)
				{
					AddDefaultSkillDescSection(p2, p1, p4);
				}
				return;
			}
			if (m_makerList.Count > 1)
			{
				if (m_compareSkillDescSplitMarker == null)
				{
					m_compareSkillDescSplitMarker = CompareSkillDescSplitMarker;
				}
				m_makerList.Sort(m_compareSkillDescSplitMarker);
			}
			if (m_makerList.Count > 0 && m_makerList.get_Item(0).StartIndex > 0)
			{
				string p5 = string.Empty;
				SkillFormatType p6 = SkillFormatType.Special;
				if (p3 && !flag)
				{
					TryGetDefaultSkillDescSectionInfo(p4, out p5, out p6);
				}
				AddSkillDescSection(p2, p5, p1, 0, m_makerList.get_Item(0).StartIndex, p6);
			}
			for (int j = 0; j < m_makerList.Count; j++)
			{
				SkillDescSplitMarker skillDescSplitMarker = m_makerList.get_Item(j);
				int num = ((j + 1 < m_makerList.Count) ? m_makerList.get_Item(j + 1).StartIndex : p1.Length);
				if (num > skillDescSplitMarker.EndIndex)
				{
					AddSkillDescSection(p2, skillDescSplitMarker.Key, p1, skillDescSplitMarker.EndIndex, num - skillDescSplitMarker.EndIndex, skillDescSplitMarker.FormatType);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("FormatSkillDesc error " + ex.Message);
		}
	}

	private static void AddDefaultSkillDescSection(List<SkillFormatInfo> p1, string p2, SkillTypeEnum p3)
	{
		if (TryGetDefaultSkillDescSectionInfo(p3, out var p4, out var p5))
		{
			AddSkillDescSection(p1, p4, p2, 0, p2.Length, p5);
		}
	}

	private static bool TryGetDefaultSkillDescSectionInfo(SkillTypeEnum p1, out string p2, out SkillFormatType p3)
	{
		switch (p1)
		{
		case SkillTypeEnum.PositiveSkill:
			p2 = "主动";
			p3 = SkillFormatType.Positive;
			return true;
		case SkillTypeEnum.PassiveSkill:
			p2 = "被动";
			p3 = SkillFormatType.Passive;
			return true;
		default:
			p2 = string.Empty;
			p3 = SkillFormatType.Special;
			return false;
		}
	}

	private static void GetSkillDescSplitMarkerList(string p1, List<SkillDescSplitMarker> p2)
	{
		AddSkillDescFixedMarker(p1, "[被动]", "被动", 0, SkillFormatType.Passive, p2);
		AddSkillDescFixedMarker(p1, "[主动]", "主动", 1, SkillFormatType.Positive, p2);
		AddSkillDescFixedMarker(p1, "[协攻]", "协攻", 2, SkillFormatType.Assist, p2);
		AddSkillDescFixedMarker(p1, "[共势]", "共势", 3, SkillFormatType.Collective, p2);
	}

	private static void AddSkillDescFixedMarker(string p1, string p2, string p3, int p4, SkillFormatType p5, List<SkillDescSplitMarker> p6)
	{
		int num = 0;
		while (num < p1.Length)
		{
			int num2 = p1.IndexOf(p2, num, StringComparison.Ordinal);
			if (num2 >= 0)
			{
				p6.Add(new SkillDescSplitMarker
				{
					StartIndex = num2,
					EndIndex = num2 + p2.Length,
					Key = p3,
					Priority = p4,
					FormatType = p5
				});
				num = num2 + p2.Length;
				continue;
			}
			break;
		}
	}

	private static void AddSkillDescSpecialMarker(string p1, List<SkillDescSplitMarker> p2)
	{
		int num = 0;
		while (num < p1.Length)
		{
			int num2 = p1.IndexOf('「', num);
			if (num2 < 0)
			{
				break;
			}
			int num3 = p1.IndexOf('」', num2 + 1);
			if (num3 < 0)
			{
				break;
			}
			int i;
			for (i = num3 + 1; i < p1.Length && p1.get_Chars(i) != '\r' && p1.get_Chars(i) != '\n' && char.IsWhiteSpace(p1.get_Chars(i)); i++)
			{
			}
			if (i < p1.Length && (p1.get_Chars(i) == ':' || p1.get_Chars(i) == '：'))
			{
				int j = num2 + 1;
				int num4;
				for (num4 = num3 - 1; j <= num4 && char.IsWhiteSpace(p1.get_Chars(j)); j++)
				{
				}
				while (num4 >= j && char.IsWhiteSpace(p1.get_Chars(num4)))
				{
					num4--;
				}
				if (j <= num4)
				{
					string key = p1.Substring(j, num4 - j + 1);
					p2.Add(new SkillDescSplitMarker
					{
						StartIndex = num2,
						EndIndex = i + 1,
						Key = key,
						Priority = 4,
						FormatType = SkillFormatType.Special
					});
				}
				num = i + 1;
			}
			else
			{
				num = num3 + 1;
			}
		}
	}

	private static int CompareSkillDescSplitMarker(SkillDescSplitMarker p1, SkillDescSplitMarker p2)
	{
		int num = p1.StartIndex.CompareTo(p2.StartIndex);
		if (num != 0)
		{
			return num;
		}
		return p1.Priority.CompareTo(p2.Priority);
	}

	private static void AddSkillDescSection(List<SkillFormatInfo> p1, string p2, string p3, int p4, int p5, SkillFormatType p6)
	{
		if (p5 <= 0)
		{
			return;
		}
		int i = p4;
		int num;
		for (num = p4 + p5 - 1; i <= num && char.IsWhiteSpace(p3.get_Chars(i)); i++)
		{
		}
		while (num >= i && char.IsWhiteSpace(p3.get_Chars(num)))
		{
			num--;
		}
		if (i <= num)
		{
			string text = p3.Substring(i, num - i + 1);
			SkillFormatInfo skillDescSection = GetSkillDescSection(p1, p2);
			if (skillDescSection != null)
			{
				skillDescSection.m_desc = (string.IsNullOrEmpty(skillDescSection.m_desc) ? text : (skillDescSection.m_desc + "\n" + text));
				skillDescSection.m_formatType = p6;
				return;
			}
			skillDescSection = GetSkillFormatInfo();
			skillDescSection.m_title = p2;
			skillDescSection.m_desc = text;
			skillDescSection.m_formatType = p6;
			p1.Add(skillDescSection);
		}
	}

	private static SkillFormatInfo GetSkillFormatInfo()
	{
		if (m_skillFormatInfoPool != null)
		{
			int num = m_skillFormatInfoPool.Count - 1;
			if (num >= 0)
			{
				SkillFormatInfo result = m_skillFormatInfoPool.get_Item(num);
				m_skillFormatInfoPool.RemoveAt(num);
				return result;
			}
		}
		return new SkillFormatInfo();
	}

	private static void RecycleSkillFormatInfoList(List<SkillFormatInfo> p1)
	{
		for (int i = 0; i < p1.Count; i++)
		{
			RecycleSkillFormatInfo(p1.get_Item(i));
		}
		p1.Clear();
	}

	private static void RecycleSkillFormatInfo(SkillFormatInfo p1)
	{
		if (p1 != null)
		{
			p1.m_title = null;
			p1.m_desc = null;
			p1.m_formatType = SkillFormatType.Passive;
			if (m_skillFormatInfoPool == null)
			{
				m_skillFormatInfoPool = new List<SkillFormatInfo>(8);
			}
			m_skillFormatInfoPool.Add(p1);
		}
	}

	private static SkillFormatInfo GetSkillDescSection(List<SkillFormatInfo> p1, string p2)
	{
		for (int i = 0; i < p1.Count; i++)
		{
			SkillFormatInfo skillFormatInfo = p1.get_Item(i);
			if (skillFormatInfo != null && skillFormatInfo.m_title == p2)
			{
				return skillFormatInfo;
			}
		}
		return null;
	}

	private static bool TryGetSkillDescColorMarker(string p1, int p2, out SkillDescColorMarker p3)
	{
		for (int i = 0; i < m_skillDescColorMarkers.Length; i++)
		{
			SkillDescColorMarker skillDescColorMarker = m_skillDescColorMarkers[i];
			if (p2 + skillDescColorMarker.MarkerText.Length <= p1.Length && string.Compare(p1, p2, skillDescColorMarker.MarkerText, 0, skillDescColorMarker.MarkerText.Length, StringComparison.Ordinal) == 0)
			{
				p3 = skillDescColorMarker;
				return true;
			}
		}
		p3 = default;
		return TryGetSkillDescSpecialColorMarker(p1, p2, out p3);
	}

	private static bool TryGetSkillDescSpecialColorMarker(string p1, int p2, out SkillDescColorMarker p3)
	{
		if (p1.get_Chars(p2) != '「')
		{
			p3 = default;
			return false;
		}
		int num = p1.IndexOf('」', p2 + 1);
		if (num < 0)
		{
			p3 = default;
			return false;
		}
		int i = p2 + 1;
		int num2;
		for (num2 = num - 1; i <= num2 && char.IsWhiteSpace(p1.get_Chars(i)); i++)
		{
		}
		while (num2 >= i && char.IsWhiteSpace(p1.get_Chars(num2)))
		{
			num2--;
		}
		if (i > num2)
		{
			p3 = default;
			return false;
		}
		int j;
		for (j = num + 1; j < p1.Length && p1.get_Chars(j) != '\r' && p1.get_Chars(j) != '\n' && char.IsWhiteSpace(p1.get_Chars(j)); j++)
		{
		}
		if (j >= p1.Length || (p1.get_Chars(j) != ':' && p1.get_Chars(j) != '：'))
		{
			p3 = default;
			return false;
		}
		p3 = new SkillDescColorMarker
		{
			MarkerText = p1.Substring(p2, j - p2 + 1),
			Color = "#A36815FF"
		};
		return true;
	}
}
