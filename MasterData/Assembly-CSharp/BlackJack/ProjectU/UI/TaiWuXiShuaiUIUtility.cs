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

	public static string FormatBattleLog(TaiWuXiShuaiBattleLogInfo p1)
	{
		if (p1 == null)
		{
			return string.Empty;
		}
		switch (p1.LogType)
		{
		case TaiWuXiShuaiBattleLogType.CombatStart:
			return $"第{p1.MatchIndex}局开始";
		case TaiWuXiShuaiBattleLogType.CheckWithoutFight:
			return string.Format("无需交战：{0}，我方{1}", p1.WithoutFightType, p1.IsSelfWin ? "胜" : "负");
		case TaiWuXiShuaiBattleLogType.RoundStart:
			return $"第{p1.Round}回合";
		case TaiWuXiShuaiBattleLogType.Interlude:
			if (!p1.SelfFirst)
			{
				return "敌方先手";
			}
			return "我方先手";
		case TaiWuXiShuaiBattleLogType.Damage:
			return $"{p1.AttackerRuntimeId} -> {p1.DefenderRuntimeId}  HP-{p1.Damage.Hp} SP-{p1.Damage.Sp} 耐久-{p1.Damage.Durability}";
		case TaiWuXiShuaiBattleLogType.Skill:
			return $"技能触发：{p1.SkillType}";
		case TaiWuXiShuaiBattleLogType.SkillPropertyModify:
			return $"{p1.PropertyType} {p1.PropertyModifyType} {p1.PropertyModifyValue}";
		case TaiWuXiShuaiBattleLogType.RoundEnd:
			return $"第{p1.Round}回合结束";
		case TaiWuXiShuaiBattleLogType.CombatEnd:
			return string.Format("第{0}局结束，我方{1}", p1.MatchIndex, p1.IsSelfWin ? "胜" : "负");
		default:
			return p1.LogType.ToString();
		}
	}

	public static string GetCricketName(TaiWuXiShuaiCricketInfo p1)
	{
		if (p1 == null)
		{
			return "空";
		}
		if (p1.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Normal)
		{
			ConfigDataTaiWuXiShuaiCricketNormalColorInfo configDataTaiWuXiShuaiCricketNormalColorInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketNormalColorInfo(p1.ColorId);
			ConfigDataTaiWuXiShuaiCricketPartInfo configDataTaiWuXiShuaiCricketPartInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketPartInfo(p1.PartId);
			return GetNormalCricketName(configDataTaiWuXiShuaiCricketNormalColorInfo, configDataTaiWuXiShuaiCricketPartInfo, p1.ColorId.ToString(), p1.PartId.ToString());
		}
		if (p1.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_TrueColor)
		{
			ConfigDataTaiWuXiShuaiTrueColorCricketInfo configDataTaiWuXiShuaiTrueColorCricketInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiTrueColorCricketInfo(p1.SpecialId);
			if (configDataTaiWuXiShuaiTrueColorCricketInfo != null)
			{
				return configDataTaiWuXiShuaiTrueColorCricketInfo.TrueColorName;
			}
			return string.Format(StringTableId.StringTableId_TaiWuXiShuaiMsg31.GetString(), p1.SpecialId);
		}
		ConfigDataTaiWuXiShuaiRareCricketInfo configDataTaiWuXiShuaiRareCricketInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiRareCricketInfo(p1.SpecialId);
		if (configDataTaiWuXiShuaiRareCricketInfo != null)
		{
			return configDataTaiWuXiShuaiRareCricketInfo.RareCricketName;
		}
		return string.Format(StringTableId.StringTableId_TaiWuXiShuaiMsg32.GetString(), p1.SpecialId);
	}

	public static string GetNormalCricketName(ConfigDataTaiWuXiShuaiCricketNormalColorInfo p1, ConfigDataTaiWuXiShuaiCricketPartInfo p2, string p3, string p4)
	{
		string text = ((p1 == null) ? p3 : p1.ColorName);
		string text2 = ((p2 == null) ? p4 : p2.PartName);
		if (p1 == null || p2 == null)
		{
			return $"{text}{text2}";
		}
		if (p1.NameOrder >= p2.NameOrder)
		{
			string arg = (string.IsNullOrEmpty(p2.NameAtSecond) ? text2 : p2.NameAtSecond);
			return $"{text}{arg}";
		}
		string arg2 = (string.IsNullOrEmpty(p1.NameAtSecond) ? text : p1.NameAtSecond);
		return $"{text2}{arg2}";
	}

	public static string GetCricketName(TaiWuXiShuaiBattleCricketSnapshot p1)
	{
		if (p1 == null)
		{
			return "未知促织";
		}
		if (!string.IsNullOrEmpty(p1.Name))
		{
			return p1.Name;
		}
		return GetCricketName(new TaiWuXiShuaiCricketInfo
		{
			CricketType = p1.CricketType,
			ColorId = p1.ColorId,
			PartId = p1.PartId,
			SpecialId = p1.SpecialId
		});
	}

	public static string GetCricketQualityStateName(int p1)
	{
		return Mathf.Clamp(p1 + 1, 1, 9).ToString();
	}

	public static float CalcCricketCallingWwiseVolume(int p1, int p2)
	{
		if (p1 <= 0)
		{
			return 0f;
		}
		float a = 55f + 45f * Mathf.Clamp01((float)(Mathf.Clamp(p2, 1, 8) - 3) / 5f);
		float b = 40f + 0.6f * (float)p1 - (float)(8 - Mathf.Clamp(p2, 1, 8)) * 2.5f;
		return Mathf.Clamp(Mathf.Min(a, b), 0f, 100f);
	}

	public static float CalcTaiWuCricketCallingWwiseVolume(int p1, int p2)
	{
		if (p1 <= 0)
		{
			return 0f;
		}
		int cricketSingGradeParam = GetCricketSingGradeParam(p2);
		return Mathf.Clamp01(0.4f + 0.6f * (float)p1 / 100f - (float)(8 - cricketSingGradeParam) * 0.025f);
	}

	public static float CalcTaiWuCricketCallingPitch(TaiWuXiShuaiCricketInfo p1)
	{
		if (!TryGetSingParams(p1, out var p2, out var _))
		{
			return 1f;
		}
		return CalcTaiWuCricketCallingPitch(p2);
	}

	public static float CalcTaiWuCricketCallingPitch(int p1)
	{
		return 1.25f - 0.65f * (float)p1 / 100f;
	}

	public static float CalcTaiWuCricketCallingSize(int p1)
	{
		return 0.2f + 0.8f * (float)p1 / 100f;
	}

	public static int GetCricketSingGradeParam(int p1)
	{
		return Mathf.Clamp(p1, 1, 8);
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

	public static string GetCricketIcon(TaiWuXiShuaiBattleCricketSnapshot p1)
	{
		if (p1 == null)
		{
			return string.Empty;
		}
		if (p1.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Normal)
		{
			ConfigDataTaiWuXiShuaiCricketPartInfo configDataTaiWuXiShuaiCricketPartInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketPartInfo(p1.PartId);
			if (configDataTaiWuXiShuaiCricketPartInfo != null)
			{
				return configDataTaiWuXiShuaiCricketPartInfo.CricketIcon;
			}
			return string.Empty;
		}
		if (p1.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_TrueColor)
		{
			ConfigDataTaiWuXiShuaiTrueColorCricketInfo configDataTaiWuXiShuaiTrueColorCricketInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiTrueColorCricketInfo(p1.SpecialId);
			if (configDataTaiWuXiShuaiTrueColorCricketInfo != null)
			{
				return configDataTaiWuXiShuaiTrueColorCricketInfo.CricketIcon;
			}
			return string.Empty;
		}
		ConfigDataTaiWuXiShuaiRareCricketInfo configDataTaiWuXiShuaiRareCricketInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiRareCricketInfo(p1.SpecialId);
		if (configDataTaiWuXiShuaiRareCricketInfo != null)
		{
			return configDataTaiWuXiShuaiRareCricketInfo.CricketIcon;
		}
		return string.Empty;
	}

	public static bool TryGetSingParams(TaiWuXiShuaiCricketInfo p1, out int p2, out int p3)
	{
		p2 = 0;
		p3 = 0;
		if (p1 == null)
		{
			return false;
		}
		if (p1.CricketType == TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Normal)
		{
			ConfigDataTaiWuXiShuaiCricketNormalColorInfo configDataTaiWuXiShuaiCricketNormalColorInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketNormalColorInfo(p1.ColorId);
			ConfigDataTaiWuXiShuaiCricketPartInfo configDataTaiWuXiShuaiCricketPartInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketPartInfo(p1.PartId);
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
			p2 = configDataTaiWuXiShuaiBattleInfo.SingPitch + configDataTaiWuXiShuaiBattleInfo2.SingPitch;
			p3 = configDataTaiWuXiShuaiBattleInfo.SingSize + configDataTaiWuXiShuaiBattleInfo2.SingSize;
			return true;
		}
		int p4 = ((p1.CricketType != TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_TrueColor) ? (ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiRareCricketInfo(p1.SpecialId)?.BattleProp ?? 0) : (ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiTrueColorCricketInfo(p1.SpecialId)?.BattleProp ?? 0));
		ConfigDataTaiWuXiShuaiBattleInfo configDataTaiWuXiShuaiBattleInfo3 = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiBattleInfo(p4);
		if (configDataTaiWuXiShuaiBattleInfo3 == null)
		{
			return false;
		}
		p2 = configDataTaiWuXiShuaiBattleInfo3.SingPitch;
		p3 = configDataTaiWuXiShuaiBattleInfo3.SingSize;
		return true;
	}

	public static void CleanCricketSpinePool(bool p1 = true)
	{
		if (MonoSingleton<CharacterPrefabPoolManager>.HasInstance() && !string.IsNullOrEmpty(s_cricketSpinePoolName))
		{
			MonoSingleton<CharacterPrefabPoolManager>.Instance.ReleasePoolByName(s_cricketSpinePoolName, p1);
		}
	}

	public static TaiWuXiShuaiCricketSpine SpawnOrDeSpawnCricketSpine(Transform p1, Transform p2 = null)
	{
		if (p2 != null)
		{
			MonoSingleton<CharacterPrefabPoolManager>.Instance.DeSpawn(p2);
			return null;
		}
		if (p1 == null)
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
		return MonoSingleton<CharacterPrefabPoolManager>.Instance.Spawn("Assets/GameProject/RuntimeAssets/Spine/UIspine/ui_cricket/ui_cricket_Graphic_Prefab.prefab", gameObject.transform, p1, CharResType.Spine).GetComponent<TaiWuXiShuaiCricketSpine>();
	}
}
