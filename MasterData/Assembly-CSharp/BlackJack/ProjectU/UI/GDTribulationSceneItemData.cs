using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class GDTribulationSceneItemData
{
	public int EntryId;

	public string RootName;

	public ConfigDataGDTribulation3DSceneItemInfo SceneItemConfig;

	public bool IsUnlock { get; private set; }

	public bool IsComplete { get; private set; }

	public bool IsLocalUnlock { get; private set; }

	public bool IsLocalComplete { get; private set; }

	public bool ShowCompleteActiveState()
	{
		if (IsComplete)
		{
			return IsComplete != IsLocalComplete;
		}
		return false;
	}

	public bool ShowUnlockActiveState()
	{
		if (IsUnlock)
		{
			return IsUnlock != IsLocalUnlock;
		}
		return false;
	}

	public void FreshServerToLocal()
	{
		IsLocalComplete = IsComplete;
		IsLocalUnlock = IsUnlock;
	}

	public bool ContainsLevel(int _1)
	{
		if (SceneItemConfig != null)
		{
			return SceneItemConfig.LevelIds.Contains(_1);
		}
		return false;
	}

	public static GDTribulationSceneItemData Create(int _1, ConfigDataGDTribulation3DSceneItemInfo _1)
	{
		GDTribulationSceneItemData gDTribulationSceneItemData = new GDTribulationSceneItemData
		{
			EntryId = _1,
			RootName = _1.RootName,
			SceneItemConfig = _1
		};
		gDTribulationSceneItemData.IsUnlock = GameStaticVar.gamePlayer._0024aPD(_1.UnlockCond, out var _2);
		gDTribulationSceneItemData.IsComplete = gDTribulationSceneItemData.IsUnlock && GameStaticVar.gamePlayer._0024aPD(_1.CompleteCond, out _2);
		bool flag = GameStaticVar.gamePlayer._0024aPD(_1.NextLevelCompeletCond, out _2);
		bool _3 = gDTribulationSceneItemData.IsUnlock;
		bool _4 = gDTribulationSceneItemData.IsComplete;
		if (!flag)
		{
			GDTribulationMainUtil.Get3DSceneItemLocalState(_1.GroupId, _1.ID, out _3, out _4);
		}
		gDTribulationSceneItemData.IsLocalUnlock = _3;
		gDTribulationSceneItemData.IsLocalComplete = _4;
		return gDTribulationSceneItemData;
	}
}
