using System.Collections.Generic;
using CfgTable;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class APIUIMap
{
	public const float MinScale = 0.5f;

	public const float MaxScale = 2f;

	public const float MapScaleStep = 0.2f;

	public const int QuestTrackHintEffectResCid = 100061;

	public static readonly Color BgColorOutOfPlayerRoom = APICommon.ConvertHexRGB2Color(8355711);

	public static readonly Color EntityIconColorOutOfPlayerRoom = APICommon.ConvertHexRGB2Color(8355711);

	public static readonly Color NotActiveCheckPointColor = new Color(0.6f, 0.6f, 0.6f, 1f);

	private static IReadOnlyList<(string, string)> _localizedIconIntroduceItems;

	public const string QuestTargetAreaSelectPath = "Res/05_Images/Sprite/UILevelMap/QuestArea2.png";

	public const int Notice_MapTeleportFail = 20134;

	public static IReadOnlyList<(string, string)> IconIntroduceItems
	{
		get
		{
			object obj = _localizedIconIntroduceItems;
			if (obj == null)
			{
				obj = new List<(string, string)>
				{
					("Res/05_Images/Sprite/UILevelMap/Player.png", UIAPI.GetText(1000151)),
					("Res/05_Images/Sprite/UILevelMap/Map_Icon_12.png", UIAPI.GetText(1000152)),
					("Res/05_Images/Sprite/UILevelMap/quest.png", UIAPI.GetText(1000153)),
					("Res/05_Images/Sprite/UILevelMap/Map_Icon_13.png", UIAPI.GetText(1000154)),
					("Res/05_Images/Sprite/UILevelMap/PortalIcon.png", UIAPI.GetText(1000155)),
					("Res/05_Images/Sprite/UILevelMap/Map_Icon_MainCity_PortalIcon02.png", UIAPI.GetText(1000156)),
					("Res/05_Images/Sprite/UILevelMap/Map_Icon_MainCity_PortalIcon.png", UIAPI.GetText(1000157)),
					("Res/05_Images/Sprite/UILevelMap/Map_Icon_18.png", UIAPI.GetText(1000158)),
					("Res/05_Images/Sprite/UILevelMap/Map_Icon_entry.png", UIAPI.GetText(1000159)),
					("Res/05_Images/Sprite/UILevelMap/UILevelMap_BtnIcon02.png", UIAPI.GetText(1000160)),
					("Res/05_Images/Sprite/UILevelMap/Map_Icon_01.png", UIAPI.GetText(1000161)),
					("Res/05_Images/Sprite/UILevelMap/Map_Icon_19.png", UIAPI.GetText(1000162)),
					("Res/05_Images/Sprite/UILevelMap/Map_Icon_04.png", UIAPI.GetText(1000163)),
					("Res/05_Images/Sprite/UILevelMap/Map_Icon_08.png", UIAPI.GetText(1000164)),
					("Res/05_Images/Sprite/UILevelMap/Map_Icon_09.png", UIAPI.GetText(1000165)),
					("Res/05_Images/Sprite/UILevelMap/Map_Icon_17.png", UIAPI.GetText(1000240)),
					("Res/05_Images/Sprite/UILevelMap/Map_Icon_10.png", UIAPI.GetText(1000166)),
					("Res/05_Images/Sprite/UILevelMap/Map_Icon_11.png", UIAPI.GetText(1000167))
				};
				_localizedIconIntroduceItems = (IReadOnlyList<(string, string)>)obj;
			}
			return (IReadOnlyList<(string, string)>)obj;
		}
	}

	public static string GetEntityRelatedQuestBg(QuestType type)
	{
		if (type == QuestType.Main)
		{
			return "Res/05_Images/Sprite/UILevelMap/UILevelMap_NpcPanelQuestBG01.png";
		}
		return "Res/05_Images/Sprite/UILevelMap/UILevelMap_NpcPanelQuestBG02.png";
	}

	public static string GetRegionCollectionItemProgress(int collectedNum, int totalNum)
	{
		return $"{collectedNum}/{totalNum}";
	}

	public static string GetMapQuestTitle(QuestType questType)
	{
		return questType switch
		{
			QuestType.SignIng => UIAPI.GetText(1000168), 
			QuestType.Activity => UIAPI.GetText(1000168), 
			QuestType.Dating => UIAPI.GetText(1000168), 
			QuestType.Detective => UIAPI.GetText(1000168), 
			_ => "", 
		};
	}

	public static bool TryGetQuestRewardShowImgPath(int rewardShowType, out string path)
	{
		if (rewardShowType >= 1 && rewardShowType <= 3)
		{
			path = $"Res/05_Images/Sprite/UIQuest/Quest_SelectionType_0{rewardShowType}.png";
			return true;
		}
		path = string.Empty;
		return false;
	}

	public static string GetCollectionItemIcon(RegionEntityCollectType type)
	{
		return type switch
		{
			RegionEntityCollectType.SoulShade => "Res/05_Images/Sprite/UILevelMap/UILevelMap_BtnIcon02.png", 
			RegionEntityCollectType.Checkpoint => "Res/05_Images/Sprite/UILevelMap/PortalIcon.png", 
			RegionEntityCollectType.OneTimeChest => "Res/05_Images/Sprite/UILevelMap/Map_Icon_19.png", 
			_ => string.Empty, 
		};
	}

	public static string GetCollectionProgressText(int itemCount, int total)
	{
		string text = $"{itemCount}/{total}";
		if (itemCount == total)
		{
			return $"<color=#60F2FF>{text}</color>";
		}
		return text;
	}
}
