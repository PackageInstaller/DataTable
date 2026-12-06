using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FacilityLVInfoPanelCtrl : WMBaseDialog
{
	public Text EgTitle;

	public Text Title;

	public GameObject ItemGroup;

	public Dictionary<PlatformType, string> EngLishPlatDic = new Dictionary<PlatformType, string>
	{
		{
			PlatformType.Refinery,
			"REFINING PLATFORM"
		},
		{
			PlatformType.Mining,
			"MINING PLATFORM"
		},
		{
			PlatformType.Control,
			"CONTROL PLATFORM"
		},
		{
			PlatformType.Transport,
			"TRANSPORT PLATFORM"
		},
		{
			PlatformType.Dormitory,
			"RESIDENT PLATFORM"
		},
		{
			PlatformType.Power,
			"POWER PLATFORM"
		}
	};

	public Dictionary<PlatformType, string> ChinPlatDic = new Dictionary<PlatformType, string>
	{
		{
			PlatformType.Refinery,
			HotBehaviour.LANG("1078")
		},
		{
			PlatformType.Mining,
			HotBehaviour.LANG("908")
		},
		{
			PlatformType.Control,
			HotBehaviour.LANG("904")
		},
		{
			PlatformType.Transport,
			HotBehaviour.LANG("1249")
		},
		{
			PlatformType.Dormitory,
			HotBehaviour.LANG("906")
		},
		{
			PlatformType.Power,
			HotBehaviour.LANG("909")
		}
	};

	public static FacilityLVInfoPanelCtrl GetDialog()
	{
		return LogicUtils.AddChild<FacilityLVInfoPanelCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/Infrastructure/FacilityLVInfoPanel.prefab", -1, string.Empty);
	}

	public void Init(PlatformType platformType)
	{
		EgTitle.text = EngLishPlatDic.get_Item(platformType);
		Title.text = string.Format(HotBehaviour.LANG("1434"), ChinPlatDic.get_Item(platformType));
		IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> platformDicsByType = LogicCache.GetPlatformDicsByType(platformType);
		int count = platformDicsByType.Count;
		for (int i = 1; i <= count; i++)
		{
			FacilityLVInfoItemCtrl item = FacilityLVInfoItemCtrl.GetItem(ItemGroup);
			item.Show(platformDicsByType, i, platformType);
		}
	}

	public void OnClickClose()
	{
		HideDialog();
	}
}
