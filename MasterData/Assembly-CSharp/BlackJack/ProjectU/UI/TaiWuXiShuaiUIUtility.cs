using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

internal static class TaiWuXiShuaiUIUtility
{
	private const int CricketMinGrade = 1;

	private const int CricketMaxGrade = 8;

	private const string CricketPrefabPath = "Assets/GameProject/RuntimeAssets/Spine/UIspine/ui_cricket/ui_cricket_Graphic_Prefab.prefab";

	private static string s_cricketSpinePoolName;

	public static string FormatBattleLog(TaiWuXiShuaiBattleLogInfo _1)
	{
		if (_1 == null)
		{
			return string.Empty;
		}
		switch (_1.LogType)
		{
		case TaiWuXiShuaiBattleLogType.CombatStart:
			return $"第{_1.MatchIndex}局开始";
		case TaiWuXiShuaiBattleLogType.CheckWithoutFight:
			return string.Format("无需交战：{0}，我方{1}", _1.WithoutFightType, _1.IsSelfWin ? "胜" : "负");
		case TaiWuXiShuaiBattleLogType.RoundStart:
			return $"第{_1.Round}回合";
		case TaiWuXiShuaiBattleLogType.Interlude:
			if (!_1.SelfFirst)
			{
				return "敌方先手";
			}
			return "我方先手";
		case TaiWuXiShuaiBattleLogType.Damage:
			return $"{_1.AttackerRuntimeId} -> {_1.DefenderRuntimeId}  HP-{_1.Damage.Hp} SP-{_1.Damage.Sp} 耐久-{_1.Damage.Durability}";
		case TaiWuXiShuaiBattleLogType.Skill:
			return $"技能触发：{_1.SkillType}";
		case TaiWuXiShuaiBattleLogType.SkillPropertyModify:
			return $"{_1.PropertyType} {_1.PropertyModifyType} {_1.PropertyModifyValue}";
		case TaiWuXiShuaiBattleLogType.RoundEnd:
			return $"第{_1.Round}回合结束";
		case TaiWuXiShuaiBattleLogType.CombatEnd:
			return string.Format("第{0}局结束，我方{1}", _1.MatchIndex, _1.IsSelfWin ? "胜" : "负");
		default:
			return _1.LogType.ToString();
		}
	}

	public static string GetCricketName(TaiWuXiShuaiCricketInfo _1)
	{
		if (_1 == null)
		{
			return "空";
		}
		if (_1.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Normal)
		{
			ConfigDataTaiWuXiShuaiCricketNormalColorInfo configDataTaiWuXiShuaiCricketNormalColorInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketNormalColorInfo(_1.ColorId);
			ConfigDataTaiWuXiShuaiCricketPartInfo configDataTaiWuXiShuaiCricketPartInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketPartInfo(_1.PartId);
			return GetNormalCricketName(configDataTaiWuXiShuaiCricketNormalColorInfo, configDataTaiWuXiShuaiCricketPartInfo, _1.ColorId.ToString(), _1.PartId.ToString());
		}
		if (_1.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_TrueColor)
		{
			ConfigDataTaiWuXiShuaiTrueColorCricketInfo configDataTaiWuXiShuaiTrueColorCricketInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiTrueColorCricketInfo(_1.SpecialId);
			if (configDataTaiWuXiShuaiTrueColorCricketInfo != null)
			{
				return configDataTaiWuXiShuaiTrueColorCricketInfo.TrueColorName;
			}
			return string.Format(StringTableId.StringTableId_TaiWuXiShuaiMsg31.GetString(), _1.SpecialId);
		}
		ConfigDataTaiWuXiShuaiRareCricketInfo configDataTaiWuXiShuaiRareCricketInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiRareCricketInfo(_1.SpecialId);
		if (configDataTaiWuXiShuaiRareCricketInfo != null)
		{
			return configDataTaiWuXiShuaiRareCricketInfo.RareCricketName;
		}
		return string.Format(StringTableId.StringTableId_TaiWuXiShuaiMsg32.GetString(), _1.SpecialId);
	}

	public static string GetNormalCricketName(ConfigDataTaiWuXiShuaiCricketNormalColorInfo _1, ConfigDataTaiWuXiShuaiCricketPartInfo _1, string _1, string _1)
	{
		string text = ((_1 == null) ? _1 : _1.ColorName);
		string text2 = ((_1 == null) ? _1 : _1.PartName);
		if (_1 == null || _1 == null)
		{
			return $"{text}{text2}";
		}
		if (_1.NameOrder >= _1.NameOrder)
		{
			string arg = (string.IsNullOrEmpty(_1.NameAtSecond) ? text2 : _1.NameAtSecond);
			return $"{text}{arg}";
		}
		string arg2 = (string.IsNullOrEmpty(_1.NameAtSecond) ? text : _1.NameAtSecond);
		return $"{text2}{arg2}";
	}

	public static string GetCricketName(TaiWuXiShuaiBattleCricketSnapshot _1)
	{
		if (_1 == null)
		{
			return "未知促织";
		}
		if (!string.IsNullOrEmpty(_1.Name))
		{
			return _1.Name;
		}
		return GetCricketName(new TaiWuXiShuaiCricketInfo
		{
			CricketType = _1.CricketType,
			ColorId = _1.ColorId,
			PartId = _1.PartId,
			SpecialId = _1.SpecialId
		});
	}

	public static string GetCricketQualityStateName(int _1)
	{
		return Mathf.Clamp(_1 + 1, 1, 9).ToString();
	}

	public static float CalcCricketCallingWwiseVolume(int _1, int _1)
	{
		if (_1 <= 0)
		{
			return 0f;
		}
		float a = 55f + 45f * Mathf.Clamp01((float)(Mathf.Clamp(_1, 1, 8) - 3) / 5f);
		float b = 40f + 0.6f * (float)_1 - (float)(8 - Mathf.Clamp(_1, 1, 8)) * 2.5f;
		return Mathf.Clamp(Mathf.Min(a, b), 0f, 100f);
	}

	public static float CalcTaiWuCricketCallingWwiseVolume(int _1, int _1)
	{
		if (_1 <= 0)
		{
			return 0f;
		}
		int cricketSingGradeParam = GetCricketSingGradeParam(_1);
		return Mathf.Clamp01(0.4f + 0.6f * (float)_1 / 100f - (float)(8 - cricketSingGradeParam) * 0.025f);
	}

	public static float CalcTaiWuCricketCallingPitch(TaiWuXiShuaiCricketInfo _1)
	{
		if (!TryGetSingParams(_1, out var _2, out var _))
		{
			return 1f;
		}
		return CalcTaiWuCricketCallingPitch(_2);
	}

	public static float CalcTaiWuCricketCallingPitch(int _1)
	{
		return 1.25f - 0.65f * (float)_1 / 100f;
	}

	public static float CalcTaiWuCricketCallingSize(int _1)
	{
		return 0.2f + 0.8f * (float)_1 / 100f;
	}

	public static int GetCricketSingGradeParam(int _1)
	{
		return Mathf.Clamp(_1, 1, 8);
	}

	public static void RefreshUI3DAudioListener()
	{
		SceneManager instance = SceneManager.Instance;
		if (instance == null)
		{
			return;
		}
		GameObject rootCanvas = instance.GetRootCanvas();
		Canvas canvas = ((rootCanvas == null) ? null : rootCanvas.GetComponent<Canvas>());
		Camera camera = ((canvas != null && canvas.worldCamera != null) ? canvas.worldCamera : instance.m_uiSceneGroup1Camera);
		if (!(camera == null))
		{
			float num = ((canvas == null) ? 0f : canvas.planeDistance);
			if (num <= 0f)
			{
				num = Mathf.Max(camera.nearClipPlane, 0.01f);
			}
			AudioPlayUtility.Set3DListener(camera.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, num)), camera.transform.rotation);
		}
	}

	public static string GetCricketIcon(TaiWuXiShuaiBattleCricketSnapshot _1)
	{
		if (_1 == null)
		{
			return string.Empty;
		}
		if (_1.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Normal)
		{
			ConfigDataTaiWuXiShuaiCricketPartInfo configDataTaiWuXiShuaiCricketPartInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketPartInfo(_1.PartId);
			if (configDataTaiWuXiShuaiCricketPartInfo != null)
			{
				return configDataTaiWuXiShuaiCricketPartInfo.CricketIcon;
			}
			return string.Empty;
		}
		if (_1.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_TrueColor)
		{
			ConfigDataTaiWuXiShuaiTrueColorCricketInfo configDataTaiWuXiShuaiTrueColorCricketInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiTrueColorCricketInfo(_1.SpecialId);
			if (configDataTaiWuXiShuaiTrueColorCricketInfo != null)
			{
				return configDataTaiWuXiShuaiTrueColorCricketInfo.CricketIcon;
			}
			return string.Empty;
		}
		ConfigDataTaiWuXiShuaiRareCricketInfo configDataTaiWuXiShuaiRareCricketInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiRareCricketInfo(_1.SpecialId);
		if (configDataTaiWuXiShuaiRareCricketInfo != null)
		{
			return configDataTaiWuXiShuaiRareCricketInfo.CricketIcon;
		}
		return string.Empty;
	}

	public static bool TryGetSingParams(TaiWuXiShuaiCricketInfo _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		if (_1 == null)
		{
			return false;
		}
		if (_1.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Normal)
		{
			ConfigDataTaiWuXiShuaiCricketNormalColorInfo configDataTaiWuXiShuaiCricketNormalColorInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketNormalColorInfo(_1.ColorId);
			ConfigDataTaiWuXiShuaiCricketPartInfo configDataTaiWuXiShuaiCricketPartInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketPartInfo(_1.PartId);
			if (configDataTaiWuXiShuaiCricketNormalColorInfo == null || configDataTaiWuXiShuaiCricketPartInfo == null)
			{
				return false;
			}
			ConfigDataTaiWuXiShuaiBattleInfo configDataTaiWuXiShuaiBattleInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiBattleInfo(configDataTaiWuXiShuaiCricketNormalColorInfo.BattleProp);
			ConfigDataTaiWuXiShuaiBattleInfo configDataTaiWuXiShuaiBattleInfo2 = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiBattleInfo(configDataTaiWuXiShuaiCricketPartInfo.BattleProp);
			if (configDataTaiWuXiShuaiBattleInfo == null || configDataTaiWuXiShuaiBattleInfo2 == null)
			{
				return false;
			}
			_1 = configDataTaiWuXiShuaiBattleInfo.SingPitch + configDataTaiWuXiShuaiBattleInfo2.SingPitch;
			_1 = configDataTaiWuXiShuaiBattleInfo.SingSize + configDataTaiWuXiShuaiBattleInfo2.SingSize;
			return true;
		}
		int num = ((_1.CricketType != TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_TrueColor) ? (ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiRareCricketInfo(_1.SpecialId)?.BattleProp ?? 0) : (ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiTrueColorCricketInfo(_1.SpecialId)?.BattleProp ?? 0));
		ConfigDataTaiWuXiShuaiBattleInfo configDataTaiWuXiShuaiBattleInfo3 = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiBattleInfo(num);
		if (configDataTaiWuXiShuaiBattleInfo3 == null)
		{
			return false;
		}
		_1 = configDataTaiWuXiShuaiBattleInfo3.SingPitch;
		_1 = configDataTaiWuXiShuaiBattleInfo3.SingSize;
		return true;
	}

	public static void CleanCricketSpinePool(bool _1 = true)
	{
		if (MonoSingleton<CharacterPrefabPoolManager>.HasInstance() && !string.IsNullOrEmpty(s_cricketSpinePoolName))
		{
			MonoSingleton<CharacterPrefabPoolManager>.Instance.ReleasePoolByName(s_cricketSpinePoolName, _1);
		}
	}

	public static TaiWuXiShuaiCricketSpine SpawnOrDeSpawnCricketSpine(Transform _1, Transform _1 = null)
	{
		if (_1 != null)
		{
			MonoSingleton<CharacterPrefabPoolManager>.Instance.DeSpawn(_1);
			return null;
		}
		if (_1 == null)
		{
			Debug.LogError("[SpawnOrDeSpawnCricketSpine] parent is null");
			return null;
		}
		GameObject gameObject = ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/Spine/UIspine/ui_cricket/ui_cricket_Graphic_Prefab.prefab");
		if (gameObject == null)
		{
			Debug.LogError("[SpawnOrDeSpawnCricketSpine] Assets/GameProject/RuntimeAssets/Spine/UIspine/ui_cricket/ui_cricket_Graphic_Prefab.prefab is not exist");
			return null;
		}
		s_cricketSpinePoolName = gameObject.transform.name;
		return MonoSingleton<CharacterPrefabPoolManager>.Instance.Spawn("Assets/GameProject/RuntimeAssets/Spine/UIspine/ui_cricket/ui_cricket_Graphic_Prefab.prefab", gameObject.transform, _1, CharResType.Spine).GetComponent<TaiWuXiShuaiCricketSpine>();
	}
}
