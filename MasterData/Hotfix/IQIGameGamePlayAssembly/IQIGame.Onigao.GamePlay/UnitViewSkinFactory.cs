using System.Collections.Generic;
using CfgTable;

namespace IQIGame.Onigao.GamePlay;

public static class UnitViewSkinFactory
{
	private static Dictionary<int, Dictionary<string, string>> mSkinDict = new Dictionary<int, Dictionary<string, string>>();

	public static string GetSkin(int curSkinID, string targetRes)
	{
		if (mSkinDict.Count <= 0)
		{
			IReadOnlyList<CfgBattleMorphs> dataList = TableCenter.battleMorphs.DataList;
			for (int i = 0; i < dataList.Count; i++)
			{
				CfgBattleMorphs cfgBattleMorphs = dataList.get_Item(i);
				if (!mSkinDict.TryGetValue(cfgBattleMorphs.CurHeroSkin, out var value))
				{
					value = new Dictionary<string, string>();
					mSkinDict.set_Item(cfgBattleMorphs.CurHeroSkin, value);
				}
				value.set_Item(cfgBattleMorphs.DesEntityAsset, cfgBattleMorphs.MorEntityAsset);
			}
		}
		if (mSkinDict.TryGetValue(curSkinID, out var value2) && value2.TryGetValue(targetRes, out var value3))
		{
			return value3;
		}
		return targetRes;
	}
}
