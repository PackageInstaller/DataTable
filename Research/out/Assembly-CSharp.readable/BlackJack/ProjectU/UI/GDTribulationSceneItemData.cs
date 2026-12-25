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

	public bool ContainsLevel(int p1)
	{
		if (SceneItemConfig != null)
		{
			return SceneItemConfig.LevelIds.Contains(p1);
		}
		return false;
	}

	public static GDTribulationSceneItemData Create(int p1, ConfigDataGDTribulation3DSceneItemInfo p2)
	{
		GDTribulationSceneItemData gDTribulationSceneItemData = new GDTribulationSceneItemData
		{
			EntryId = p1,
			RootName = p2.RootName,
			SceneItemConfig = p2
		};
		gDTribulationSceneItemData.IsUnlock = GameStaticVar.gamePlayer._0024cQD(p2.UnlockCond, out var p3);
		gDTribulationSceneItemData.IsComplete = gDTribulationSceneItemData.IsUnlock && GameStaticVar.gamePlayer._0024cQD(p2.CompleteCond, out p3);
		bool flag = GameStaticVar.gamePlayer._0024cQD(p2.NextLevelCompeletCond, out p3);
		bool p4 = gDTribulationSceneItemData.IsUnlock;
		bool p5 = gDTribulationSceneItemData.IsComplete;
		if (!flag)
		{
			GDTribulationMainUtil.Get3DSceneItemLocalState(p2.GroupId, p2.ID, out p4, out p5);
		}
		gDTribulationSceneItemData.IsLocalUnlock = p4;
		gDTribulationSceneItemData.IsLocalComplete = p5;
		return gDTribulationSceneItemData;
	}
}
