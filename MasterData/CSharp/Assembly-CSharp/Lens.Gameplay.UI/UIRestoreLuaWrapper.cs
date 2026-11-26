using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

public class UIRestoreLuaWrapper
{
	public static void TagUIRestoreData(string uiName)
	{
		AzurWorld.UIRestoreMgr.TagUIRestoreData(uiName);
	}

	public static void TagUIRestoreData(string uiName, UIOptions uiData)
	{
		AzurWorld.UIRestoreMgr.TagUIRestoreData(uiName, uiData);
	}

	public static bool HasRestoreUI()
	{
		return AzurWorld.UIRestoreMgr.HasRestoreUI();
	}

	public static void AddTagCount()
	{
		AzurWorld.UIRestoreMgr.AddTagCount();
	}

	public static bool IsRestoring()
	{
		return AzurWorld.UIRestoreMgr.IsRestoring;
	}

	public static void ClearOriginByWordId(int wordId)
	{
		AzurWorld.UIRestoreMgr.ClearOriginByWordId(wordId);
	}

	public static void TagUIRestoreDataByWorldId(string uiName, int worldId, UIOptions uiOptions)
	{
		AzurWorld.UIRestoreMgr.TagUIRestoreDataByWorldId(uiName, worldId, uiOptions);
	}

	public static void TagUIRestoreData(string uiName, int worldId)
	{
		AzurWorld.UIRestoreMgr.TagUIRestoreDataByWorldId(uiName, worldId);
	}
}
