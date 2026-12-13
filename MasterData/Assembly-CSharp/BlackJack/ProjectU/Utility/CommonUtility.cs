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

	public static void ShowErrorCodeStringInfo(int _1)
	{
		string text = ConfigDataUtils._0024lGb(_1);
		Debug.LogWarningFormat("[{0}]ErrorCode: {1}，Info: {2}", Time.realtimeSinceStartup, _1, text);
		TipWindowUITask.ShowTipWindow(text);
	}

	public static void ShowErroCodesStringInfoAndSpecial(int _1)
	{
		string text = ConfigDataUtils._0024lGb(_1);
		Debug.LogWarningFormat("[{0}]ErrorCode: {1}，Info: {2}", Time.realtimeSinceStartup, _1, text);
		TipWindowUITask.ShowTipWindow(text);
		if (_1 == 2005 || _1 == 5105)
		{
			BuyEnergyUITask.StartUITask();
		}
	}

	public static void ShowErrorCodeMessageBox(int _1, Action _1)
	{
		string text = ConfigDataUtils._0024lGb(_1);
		Debug.LogWarningFormat("[{0}]ErrorCode: {1}，Info: {2}", Time.realtimeSinceStartup, _1, text);
		MessageBox.Show(text, _1);
	}

	public static void ShowVitalErrorCodeMessageBox(int _1, Action _1)
	{
		string name = typeof(MessageBoxUITask).Name;
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(name);
		if (uITaskBase != null && uITaskBase.State == Task.TaskState.Running)
		{
			uITaskBase.Stop();
		}
		string text = ConfigDataUtils._0024lGb(_1);
		Debug.LogWarningFormat("[{0}]ErrorCode: {1}，Info: {2}", Time.realtimeSinceStartup, _1, text);
		MessageBox.Show(text, _1, MessageBoxType.System);
	}

	public static void ShowDetailLevelLockTip(GameFunctionType _1, int _1, int _1 = 0)
	{
		if (_1 == GameFunctionType.GameFunctionType_RiftChapter)
		{
			string arg = ConfigDataUtils._0024kGb(ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(_1).NameStrKey);
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_LevelXIsNotOpenYet), arg));
		}
	}

	public static void ShoGameFunctionOpenMessage(GameFunctionType _1)
	{
		Dictionary<int, ConfigDataGameFunctionOpenInfo> allConfigDataGameFunctionOpenInfo = ConfigDataLoader.Instance.GetAllConfigDataGameFunctionOpenInfo();
		ConfigDataGameFunctionOpenInfo configDataGameFunctionOpenInfo = null;
		foreach (KeyValuePair<int, ConfigDataGameFunctionOpenInfo> item in allConfigDataGameFunctionOpenInfo)
		{
			ConfigDataGameFunctionOpenInfo value = item.Value;
			if (value.GameFunctionType == _1)
			{
				configDataGameFunctionOpenInfo = value;
				break;
			}
		}
		if (configDataGameFunctionOpenInfo == null)
		{
			Debug.LogError("功能开启 不存在对应的配置， " + _1);
		}
		else
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024kGb(configDataGameFunctionOpenInfo.MessageStrKey));
		}
	}

	public static ConfigDataGameFunctionOpenInfo GetFunctionInfo(GameFunctionType _1)
	{
		Dictionary<int, ConfigDataGameFunctionOpenInfo> allConfigDataGameFunctionOpenInfo = ConfigDataLoader.Instance.GetAllConfigDataGameFunctionOpenInfo();
		ConfigDataGameFunctionOpenInfo result = null;
		foreach (KeyValuePair<int, ConfigDataGameFunctionOpenInfo> item in allConfigDataGameFunctionOpenInfo)
		{
			ConfigDataGameFunctionOpenInfo value = item.Value;
			if (value.GameFunctionType == _1)
			{
				result = value;
				break;
			}
		}
		return result;
	}

	public static void FireWorldMapEnterEnd(UIIntent _1 = null, bool _1 = true)
	{
		if (!(_1 is UIIntentReturnable { PrevTaskIntent: not null } uIIntentReturnable) || uIIntentReturnable.PrevTaskIntent.TargetTaskName == "WorldMapUITask")
		{
			Singleton<EventManager>.Instance._0024RNb(EventID.WorldMap_OnEnterMapEnd);
		}
	}

	public static ConfigDataBattleMapInfo OpenFromFile(string _1)
	{
		if (!File.Exists(_1))
		{
			return null;
		}
		byte[] data = File.ReadAllBytes(_1);
		return ConfigDataBattleMapInfo.Parser.ParseFrom(data);
	}

	public static int GetBornChannelIdFromUserId(string _1)
	{
		if (!ulong.TryParse(_1, out var result))
		{
			return 0;
		}
		return (int)(result >> 49);
	}

	public static int GetCurrChannelIdFromUserId(string _1)
	{
		int bornChannelIdFromUserId = GetBornChannelIdFromUserId(_1);
		foreach (LoginUIServerInfo.ServerInfo server in LoginUITask.ServerList)
		{
			if (server.m_bornChannelId == bornChannelIdFromUserId)
			{
				return server.m_channelId;
			}
		}
		return -1;
	}

	public static string GetPropertyPath(ActorSign _1, int _1 = 0)
	{
		ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)_1);
		if (configDataActorSignInfo != null)
		{
			if (!CharacterUtil.IsURLCollectionChr(_1))
			{
				return configDataActorSignInfo.NormalIconPath;
			}
			return configDataActorSignInfo.LLRIconPath;
		}
		return string.Empty;
	}

	public static string GetPropertySignPath(ActorSign _1, int _1 = 0)
	{
		ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)_1);
		if (configDataActorSignInfo != null)
		{
			return configDataActorSignInfo.NormalSignIconPath;
		}
		return string.Empty;
	}

	public static string GetCareerPath(CareerType _1, bool _1 = false)
	{
		ConfigDataCareerInfo configDataCareerInfo = ConfigDataLoader.Instance.GetConfigDataCareerInfo((int)_1);
		if (configDataCareerInfo != null)
		{
			if (!_1)
			{
				return configDataCareerInfo.BattleIconPath;
			}
			return configDataCareerInfo.NormalIconPath;
		}
		return string.Empty;
	}

	public static int GetConstValue(ConfigableConstId _1, int _1 = 0)
	{
		if (ConfigDataLoader.Instance != null)
		{
			ConfigDataConfigableConst configDataConfigableConst = ConfigDataLoader.Instance.GetConfigDataConfigableConst((int)_1);
			if (configDataConfigableConst != null)
			{
				_1 = configDataConfigableConst.Value;
			}
		}
		return _1;
	}

	public static Vector3 GetTouchPosition()
	{
		Vector3 zero = Vector3.zero;
		if (Input.touchCount > 0)
		{
			return Input.GetTouch(0).position;
		}
		return zero;
	}

	public static bool GetTouchDown()
	{
		if (Input.touchCount > 0)
		{
			return Input.GetTouch(0).phase == TouchPhase.Began;
		}
		return false;
	}

	public static bool GetTouchUp()
	{
		if (Input.touchCount > 0)
		{
			return Input.GetTouch(0).phase == TouchPhase.Ended;
		}
		return false;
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

	public static string Url(string _1)
	{
		if (_1.StartsWith("http://"))
		{
			return $"{_1}?p={UnityEngine.Random.Range(100000000, 1000000000)}";
		}
		return $"http://{_1}?p={UnityEngine.Random.Range(100000000, 1000000000)}";
	}

	public static long UnixTimeStampFrom(DateTime _1)
	{
		return (_1 - originTime).Ticks / 10000000;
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

	public static void ConfigureVideoPlayback(CriManaMovieMaterial _1)
	{
	}

	public static void ConfigureVideoPlaybackInChildren(GameObject _1)
	{
	}

	public static string GetVideoFilePath(string _1)
	{
		if (ResourceManager.Instance != null && ResourceManager.Instance.CollectResourceLogOpen)
		{
			Debug.Log($"collection usm path = {_1}");
		}
		if (Application.isEditor && GameManager.Instance.GameClientSetting.ResourcesSetting.DisableAssetBundle)
		{
			return $"{Application.dataPath}/{GameManager.Instance.GameClientSetting.AudioSetting.CRIVideoAssetPathRootForEditor}/{_1}.usm";
		}
		string text = $"{Application.persistentDataPath}/{GameManager.Instance.GameClientSetting.ResourcesSetting.ResaveFileDestDir}/{GameManager.Instance.GameClientSetting.AudioSetting.CRIVideoAssetPathRoot}/{_1}.usm";
		if (File.Exists(text))
		{
			return text;
		}
		return $"{GameManager.Instance.GameClientSetting.ResourcesSetting.ResaveFileDestDir}/{GameManager.Instance.GameClientSetting.AudioSetting.CRIVideoAssetPathRoot}/{_1}.usm";
	}

	public static bool VideoNeedCheckSDK(string _1)
	{
		if (Application.isEditor && GameManager.Instance.GameClientSetting.ResourcesSetting.DisableAssetBundle)
		{
			return false;
		}
		if (File.Exists($"{Application.persistentDataPath}/{GameManager.Instance.GameClientSetting.ResourcesSetting.ResaveFileDestDir}/{GameManager.Instance.GameClientSetting.AudioSetting.CRIVideoAssetPathRoot}/{_1}.usm"))
		{
			return false;
		}
		if (PDSDK.Instance != null && PDSDK.Instance.isInit)
		{
			return true;
		}
		return false;
	}

	public static string GetVideoFilePathInStreamAsset(string _1)
	{
		return $"{GameManager.Instance.GameClientSetting.ResourcesSetting.ResaveFileDestDir}/{GameManager.Instance.GameClientSetting.AudioSetting.CRIVideoAssetPathRoot}/{_1}.usm";
	}

	public static void CallIsVideoFileReady(VideoFileCheck _1)
	{
		if (PDSDK.Instance != null && PDSDK.Instance.isInit)
		{
			PDSDK.Instance.singleFileDownload(_1.FileNameCheck, ref _1.iRet);
		}
	}

	public static bool IsVideoFileReady(VideoFileCheck _1)
	{
		switch (_1.iRet)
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
			return _1.iRet >= 100;
		}
	}

	public static IEnumerator VideoSDKCheckCoroutine(VideoFileCheck _1, Action<string, int> _1)
	{
		if (VideoNeedCheckSDK(_1.FileName))
		{
			PDSDK.Instance.EventSingleFileDownloadSuccess += _1;
			CallIsVideoFileReady(_1);
			Debug.Log("VideoSDKCheckCoroutine 1");
			while (!IsVideoFileReady(_1))
			{
				yield return 1;
			}
			Debug.Log("VideoSDKCheckCoroutine 2");
			PDSDK.Instance.EventSingleFileDownloadSuccess -= _1;
		}
	}

	public static Texture2D ResizeTexture(Texture2D _1, ImageFilterMode _1, float _1)
	{
		Color[] pixels = _1.GetPixels(0);
		Vector2 vector = new Vector2(_1.width, _1.height);
		float num = Mathf.RoundToInt((float)_1.width * _1);
		float num2 = Mathf.RoundToInt((float)_1.height * _1);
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
			switch (_1)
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

	public static string FilterEmoji(string _1)
	{
		foreach (string item in m_emojPatten)
		{
			_1 = Regex.Replace(_1, item, "");
		}
		return _1;
	}

	public static string FilterUnvalidChar(string _1)
	{
		string[] array = _1.Split('\r', '\n');
		StringBuilder stringBuilder = new StringBuilder(_1.Length);
		for (int i = 0; i < array.Length; i++)
		{
			stringBuilder.Append(array[i]);
		}
		return stringBuilder.ToString();
	}

	public static int GetReconnectBattleId()
	{
		return PlayerPrefs.GetInt($"ReconnectBattleId_{GameStaticVar.gamePlayer._0024PeD()}");
	}

	public static int GetReconnectBattleCount()
	{
		return PlayerPrefs.GetInt($"ReconnectCount_{GameStaticVar.gamePlayer._0024PeD()}");
	}

	public static void SetReconnectBattleId(int _1)
	{
		PlayerPrefs.SetInt($"ReconnectBattleId_{GameStaticVar.gamePlayer._0024PeD()}", _1);
		PlayerPrefs.Save();
	}

	public static void SetReconnectBattleCount(int _1)
	{
		PlayerPrefs.SetInt($"ReconnectCount_{GameStaticVar.gamePlayer._0024PeD()}", _1);
		PlayerPrefs.Save();
	}

	public static int DecodeChar(int _1)
	{
		if (_1 < 0 || _1 > 255)
		{
			return _1;
		}
		int num = (_1 << 3) & 0xFF;
		int num2 = (_1 >> 5) & 0xFF;
		return (num + num2) ^ 0x65;
	}

	public static int EncodeChar(int _1)
	{
		if (_1 < 0 || _1 > 255)
		{
			return _1;
		}
		_1 ^= 0x65;
		int num = (_1 << 5) & 0xFF;
		int num2 = (_1 >> 3) & 0xFF;
		return num + num2;
	}

	public static string GetBattleEffectSkinPath(SceneActorBase _1, string _1)
	{
		if (_1 == null || _1.BattleActorInfo == null || _1.BattleActorInfo.BattleActor == null)
		{
			return _1;
		}
		CharInstanceInfo charInstanceInfo = _1.BattleActorInfo.BattleActor._0024mI();
		if (charInstanceInfo != null && (charInstanceInfo.SourceFrom == CharInstanceSourceFrom.SourceFrom_FriendAid || charInstanceInfo.SourceFrom == CharInstanceSourceFrom.SourceFrom_BotGameAid))
		{
			return _1;
		}
		try
		{
			int num = _1.BattleActorInfo.BattleActor._0024SeC();
			if (num <= 0)
			{
				return _1;
			}
			string suffix = ConfigDataLoader.Instance.GetConfigDataCharacterSkillEffectInfo(num).Suffix;
			if (ResourceManager.Instance == null)
			{
				return _1;
			}
			int length = _1.Length;
			int num2 = Math.Max(_1.LastIndexOf('/'), _1.LastIndexOf('\\'));
			int num3 = _1.LastIndexOf('.');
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
				stringBuilder.Append(_1, 0, num4);
			}
			stringBuilder.Append(suffix).Append('/');
			if (num6 > 0)
			{
				stringBuilder.Append(_1, num5, num6);
			}
			stringBuilder.Append(suffix);
			if (num7 > 0)
			{
				stringBuilder.Append(_1, num3, num7);
			}
			string text = Util.ReformPathString(stringBuilder.ToString());
			if (string.IsNullOrEmpty(ResourceManager.Instance.GetBundleNameByAssetPath(text)))
			{
				return _1;
			}
			return text;
		}
		catch (Exception ex)
		{
			Debug.LogWarningFormat("GetBattleEffectSkinPath error. {0}", ex);
			return _1;
		}
	}

	public static string GetEffectSkinSkillIcon(IStaticActor _1, string _1)
	{
		if (_1 == null)
		{
			return _1;
		}
		int num = _1._0024SeC();
		if (_1._0024PGD() == StaticActorSourceFromType.FriendAid || _1._0024PGD() == StaticActorSourceFromType.BotGameAid)
		{
			return _1;
		}
		return GetEffectSkinSkillIcon(_1, num);
	}

	public static string GetEffectSkinSkillIcon(BattleActorBase _1, string _1)
	{
		if (!(_1 is BattleActorChar battleActorChar))
		{
			return _1;
		}
		CharInstanceInfo charInstanceInfo = battleActorChar._0024mI();
		if (charInstanceInfo != null && (charInstanceInfo.SourceFrom == CharInstanceSourceFrom.SourceFrom_FriendAid || charInstanceInfo.SourceFrom == CharInstanceSourceFrom.SourceFrom_BotGameAid))
		{
			return _1;
		}
		int num = battleActorChar._0024SeC();
		return GetEffectSkinSkillIcon(_1, num);
	}

	private static string GetEffectSkinSkillIcon(string _1, int _1)
	{
		if (_1 <= 0)
		{
			return _1;
		}
		try
		{
			string suffix = ConfigDataLoader.Instance.GetConfigDataCharacterSkillEffectInfo(_1).Suffix;
			int num = _1.LastIndexOf('@');
			string text = ((num >= 0) ? _1.Substring(0, num) : _1);
			string value = ((num >= 0) ? _1.Substring(num + 1) : string.Empty);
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
			string text2 = Util.ReformPathString(stringBuilder.ToString());
			if (string.IsNullOrEmpty(ResourceManager.Instance.GetBundleNameByAssetPath(text2)))
			{
				return _1;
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
			return _1;
		}
	}

	public static string AddSkillDescEffectColorRichText(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return _1;
		}
		StringBuilder stringBuilder = null;
		int num = 0;
		int num2 = 0;
		while (num2 < _1.Length)
		{
			if (!TryGetSkillDescColorMarker(_1, num2, out var _2))
			{
				num2++;
				continue;
			}
			if (stringBuilder == null)
			{
				stringBuilder = new StringBuilder(_1.Length + 64);
			}
			stringBuilder.Append(_1, num, num2 - num);
			stringBuilder.Append("<color=");
			stringBuilder.Append(_2.Color);
			stringBuilder.Append(">");
			stringBuilder.Append(_2.MarkerText);
			stringBuilder.Append("</color>");
			num2 += _2.MarkerText.Length;
			num = num2;
		}
		if (stringBuilder == null)
		{
			return _1;
		}
		stringBuilder.Append(_1, num, _1.Length - num);
		return stringBuilder.ToString();
	}

	public static void FormatSkillDesc(string _1, SkillTypeEnum _1, List<SkillFormatInfo> _1, bool _1 = true)
	{
		FormatSkillDesc(_1, _1, _1, _1);
	}

	private static void FormatSkillDesc(string _1, List<SkillFormatInfo> _1, bool _1, SkillTypeEnum _1)
	{
		try
		{
			if (_1 == null)
			{
				return;
			}
			RecycleSkillFormatInfoList(_1);
			if (string.IsNullOrEmpty(_1))
			{
				return;
			}
			if (m_makerList == null)
			{
				m_makerList = new List<SkillDescSplitMarker>(8);
			}
			m_makerList.Clear();
			GetSkillDescSplitMarkerList(_1, m_makerList);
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
			AddSkillDescSpecialMarker(_1, m_makerList);
			if (m_makerList.Count <= 0)
			{
				if (_1)
				{
					AddDefaultSkillDescSection(_1, _1, _1);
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
				string _2 = string.Empty;
				SkillFormatType _3 = SkillFormatType.Special;
				if (_1 && !flag)
				{
					TryGetDefaultSkillDescSectionInfo(_1, out _2, out _3);
				}
				AddSkillDescSection(_1, _2, _1, 0, m_makerList.get_Item(0).StartIndex, _3);
			}
			for (int j = 0; j < m_makerList.Count; j++)
			{
				SkillDescSplitMarker skillDescSplitMarker = m_makerList.get_Item(j);
				int num = ((j + 1 < m_makerList.Count) ? m_makerList.get_Item(j + 1).StartIndex : _1.Length);
				if (num > skillDescSplitMarker.EndIndex)
				{
					AddSkillDescSection(_1, skillDescSplitMarker.Key, _1, skillDescSplitMarker.EndIndex, num - skillDescSplitMarker.EndIndex, skillDescSplitMarker.FormatType);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("FormatSkillDesc error " + ex.Message);
		}
	}

	private static void AddDefaultSkillDescSection(List<SkillFormatInfo> _1, string _1, SkillTypeEnum _1)
	{
		if (TryGetDefaultSkillDescSectionInfo(_1, out var _2, out var _3))
		{
			AddSkillDescSection(_1, _2, _1, 0, _1.Length, _3);
		}
	}

	private static bool TryGetDefaultSkillDescSectionInfo(SkillTypeEnum _1, out string _1, out SkillFormatType _1)
	{
		switch (_1)
		{
		case SkillTypeEnum.PositiveSkill:
			_1 = "主动";
			_1 = SkillFormatType.Positive;
			return true;
		case SkillTypeEnum.PassiveSkill:
			_1 = "被动";
			_1 = SkillFormatType.Passive;
			return true;
		default:
			_1 = string.Empty;
			_1 = SkillFormatType.Special;
			return false;
		}
	}

	private static void GetSkillDescSplitMarkerList(string _1, List<SkillDescSplitMarker> _1)
	{
		AddSkillDescFixedMarker(_1, "[被动]", "被动", 0, SkillFormatType.Passive, _1);
		AddSkillDescFixedMarker(_1, "[主动]", "主动", 1, SkillFormatType.Positive, _1);
		AddSkillDescFixedMarker(_1, "[协攻]", "协攻", 2, SkillFormatType.Assist, _1);
		AddSkillDescFixedMarker(_1, "[共势]", "共势", 3, SkillFormatType.Collective, _1);
	}

	private static void AddSkillDescFixedMarker(string _1, string _1, string _1, int _1, SkillFormatType _1, List<SkillDescSplitMarker> _1)
	{
		int num = 0;
		while (num < _1.Length)
		{
			int num2 = _1.IndexOf(_1, num, StringComparison.Ordinal);
			if (num2 >= 0)
			{
				_1.Add(new SkillDescSplitMarker
				{
					StartIndex = num2,
					EndIndex = num2 + _1.Length,
					Key = _1,
					Priority = _1,
					FormatType = _1
				});
				num = num2 + _1.Length;
				continue;
			}
			break;
		}
	}

	private static void AddSkillDescSpecialMarker(string _1, List<SkillDescSplitMarker> _1)
	{
		int num = 0;
		while (num < _1.Length)
		{
			int num2 = _1.IndexOf('「', num);
			if (num2 < 0)
			{
				break;
			}
			int num3 = _1.IndexOf('」', num2 + 1);
			if (num3 < 0)
			{
				break;
			}
			int i;
			for (i = num3 + 1; i < _1.Length && _1.get_Chars(i) != '\r' && _1.get_Chars(i) != '\n' && char.IsWhiteSpace(_1.get_Chars(i)); i++)
			{
			}
			if (i < _1.Length && (_1.get_Chars(i) == ':' || _1.get_Chars(i) == '：'))
			{
				int j = num2 + 1;
				int num4;
				for (num4 = num3 - 1; j <= num4 && char.IsWhiteSpace(_1.get_Chars(j)); j++)
				{
				}
				while (num4 >= j && char.IsWhiteSpace(_1.get_Chars(num4)))
				{
					num4--;
				}
				if (j <= num4)
				{
					string key = _1.Substring(j, num4 - j + 1);
					_1.Add(new SkillDescSplitMarker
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

	private static int CompareSkillDescSplitMarker(SkillDescSplitMarker _1, SkillDescSplitMarker _1)
	{
		int num = _1.StartIndex.CompareTo(_1.StartIndex);
		if (num != 0)
		{
			return num;
		}
		return _1.Priority.CompareTo(_1.Priority);
	}

	private static void AddSkillDescSection(List<SkillFormatInfo> _1, string _1, string _1, int _1, int _1, SkillFormatType _1)
	{
		if (_1 <= 0)
		{
			return;
		}
		int i = _1;
		int num;
		for (num = _1 + _1 - 1; i <= num && char.IsWhiteSpace(_1.get_Chars(i)); i++)
		{
		}
		while (num >= i && char.IsWhiteSpace(_1.get_Chars(num)))
		{
			num--;
		}
		if (i <= num)
		{
			string text = _1.Substring(i, num - i + 1);
			SkillFormatInfo skillDescSection = GetSkillDescSection(_1, _1);
			if (skillDescSection != null)
			{
				skillDescSection.m_desc = (string.IsNullOrEmpty(skillDescSection.m_desc) ? text : (skillDescSection.m_desc + "\n" + text));
				skillDescSection.m_formatType = _1;
				return;
			}
			skillDescSection = GetSkillFormatInfo();
			skillDescSection.m_title = _1;
			skillDescSection.m_desc = text;
			skillDescSection.m_formatType = _1;
			_1.Add(skillDescSection);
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

	private static void RecycleSkillFormatInfoList(List<SkillFormatInfo> _1)
	{
		for (int i = 0; i < _1.Count; i++)
		{
			RecycleSkillFormatInfo(_1.get_Item(i));
		}
		_1.Clear();
	}

	private static void RecycleSkillFormatInfo(SkillFormatInfo _1)
	{
		if (_1 != null)
		{
			_1.m_title = null;
			_1.m_desc = null;
			_1.m_formatType = SkillFormatType.Passive;
			if (m_skillFormatInfoPool == null)
			{
				m_skillFormatInfoPool = new List<SkillFormatInfo>(8);
			}
			m_skillFormatInfoPool.Add(_1);
		}
	}

	private static SkillFormatInfo GetSkillDescSection(List<SkillFormatInfo> _1, string _1)
	{
		for (int i = 0; i < _1.Count; i++)
		{
			SkillFormatInfo skillFormatInfo = _1.get_Item(i);
			if (skillFormatInfo != null && skillFormatInfo.m_title == _1)
			{
				return skillFormatInfo;
			}
		}
		return null;
	}

	private static bool TryGetSkillDescColorMarker(string _1, int _1, out SkillDescColorMarker _1)
	{
		for (int i = 0; i < m_skillDescColorMarkers.Length; i++)
		{
			SkillDescColorMarker skillDescColorMarker = m_skillDescColorMarkers[i];
			if (_1 + skillDescColorMarker.MarkerText.Length <= _1.Length && string.Compare(_1, _1, skillDescColorMarker.MarkerText, 0, skillDescColorMarker.MarkerText.Length, StringComparison.Ordinal) == 0)
			{
				_1 = skillDescColorMarker;
				return true;
			}
		}
		_1 = default;
		return TryGetSkillDescSpecialColorMarker(_1, _1, out _1);
	}

	private static bool TryGetSkillDescSpecialColorMarker(string _1, int _1, out SkillDescColorMarker _1)
	{
		if (_1.get_Chars(_1) != '「')
		{
			_1 = default;
			return false;
		}
		int num = _1.IndexOf('」', _1 + 1);
		if (num < 0)
		{
			_1 = default;
			return false;
		}
		int i = _1 + 1;
		int num2;
		for (num2 = num - 1; i <= num2 && char.IsWhiteSpace(_1.get_Chars(i)); i++)
		{
		}
		while (num2 >= i && char.IsWhiteSpace(_1.get_Chars(num2)))
		{
			num2--;
		}
		if (i > num2)
		{
			_1 = default;
			return false;
		}
		int j;
		for (j = num + 1; j < _1.Length && _1.get_Chars(j) != '\r' && _1.get_Chars(j) != '\n' && char.IsWhiteSpace(_1.get_Chars(j)); j++)
		{
		}
		if (j >= _1.Length || (_1.get_Chars(j) != ':' && _1.get_Chars(j) != '：'))
		{
			_1 = default;
			return false;
		}
		_1 = new SkillDescColorMarker
		{
			MarkerText = _1.Substring(_1, j - _1 + 1),
			Color = "#A36815FF"
		};
		return true;
	}
}
