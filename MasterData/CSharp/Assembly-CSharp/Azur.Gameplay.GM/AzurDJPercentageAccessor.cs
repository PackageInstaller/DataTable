using System;
using Azur.Gameplay.GM.AzurDJ;
using Azur.Gameplay.World;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.GM;

public static class AzurDJPercentageAccessor
{
	private static float s_masterControlPercentage = 1f;

	private static Action s_onPlantPercentageChanged;

	public static void SetMasterControlValue(float pct)
	{
		s_masterControlPercentage = Mathf.Clamp01(pct);
	}

	public static float GetPercentage(EAzurDJItemType type)
	{
		return type switch
		{
			EAzurDJItemType.WorldMap_MonsterGroup => WorldMapMgr.MonsterGroupPercentage, 
			EAzurDJItemType.WorldMap_NPC => WorldMapMgr.NPCPercentage, 
			EAzurDJItemType.WorldMap_Object => WorldMapMgr.ObjectPercentage, 
			EAzurDJItemType.WorldMap_Playable => WorldMapMgr.PlayablePercentage, 
			EAzurDJItemType.WorldMap_Other => WorldMapMgr.OtherPercentage, 
			_ => 1f, 
		};
	}

	public static void SetPercentage(EAzurDJItemType type, float pct)
	{
		pct = Mathf.Clamp01(pct);
		if (type == EAzurDJItemType.MasterControl)
		{
			SetAllPercentages(pct);
			return;
		}
		SetPercentageInternal(type, pct);
		ApplySideEffects(type);
	}

	private static void SetAllPercentages(float pct)
	{
		s_masterControlPercentage = pct;
		foreach (EAzurDJItemType value in Enum.GetValues(typeof(EAzurDJItemType)))
		{
			if (value != EAzurDJItemType.MasterControl)
			{
				SetPercentageInternal(value, pct);
			}
		}
		ApplyPlantSideEffect();
		ApplyBrgSideEffect();
		ApplyWorldMapSideEffect();
	}

	private static void SetPercentageInternal(EAzurDJItemType type, float pct)
	{
		switch (type)
		{
		case EAzurDJItemType.WorldMap_MonsterGroup:
			WorldMapMgr.MonsterGroupPercentage = pct;
			break;
		case EAzurDJItemType.WorldMap_NPC:
			WorldMapMgr.NPCPercentage = pct;
			break;
		case EAzurDJItemType.WorldMap_Object:
			WorldMapMgr.ObjectPercentage = pct;
			break;
		case EAzurDJItemType.WorldMap_Playable:
			WorldMapMgr.PlayablePercentage = pct;
			break;
		case EAzurDJItemType.WorldMap_Other:
			WorldMapMgr.OtherPercentage = pct;
			break;
		}
	}

	private static void ApplySideEffects(EAzurDJItemType type)
	{
		switch (type)
		{
		case EAzurDJItemType.Plant:
			ApplyPlantSideEffect();
			break;
		case EAzurDJItemType.BRG:
		case EAzurDJItemType.HLOD:
			ApplyBrgSideEffect();
			break;
		case EAzurDJItemType.WorldMap_MonsterGroup:
		case EAzurDJItemType.WorldMap_NPC:
		case EAzurDJItemType.WorldMap_Object:
		case EAzurDJItemType.WorldMap_Playable:
		case EAzurDJItemType.WorldMap_Other:
			ApplyWorldMapSideEffect();
			break;
		}
	}

	private static void ApplyPlantSideEffect()
	{
	}

	private static void ApplyBrgSideEffect()
	{
	}

	private static void ApplyWorldMapSideEffect()
	{
		AzurWorld.WorldMapMgr?.RefreshResourceLoadPercentage();
	}

	public static void RegisterPlantPercentageChangedCallback(Action callback)
	{
		s_onPlantPercentageChanged = callback;
	}

	public static void UnregisterPlantPercentageChangedCallback()
	{
		s_onPlantPercentageChanged = null;
	}

	public static bool IsAllConsistentWithMaster()
	{
		float a = Mathf.Round(s_masterControlPercentage * 100f);
		foreach (EAzurDJItemType value in Enum.GetValues(typeof(EAzurDJItemType)))
		{
			if (value != EAzurDJItemType.MasterControl)
			{
				float b = Mathf.Round(GetPercentage(value) * 100f);
				if (!Mathf.Approximately(a, b))
				{
					return false;
				}
			}
		}
		return true;
	}

	public static string GetGroupDisplayName(EAzurDJGroupType groupType)
	{
		return groupType switch
		{
			EAzurDJGroupType.MasterControl => "总控", 
			EAzurDJGroupType.SceneStreaming => "场景流式资源", 
			EAzurDJGroupType.Navigation => "寻路", 
			EAzurDJGroupType.WorldMap => "大地图动态对象", 
			_ => groupType.ToString(), 
		};
	}
}
