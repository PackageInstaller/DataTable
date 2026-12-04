using CfgTable;

namespace IQIGame.Onigao.GamePlay;

public static class ConfigTableExtends
{
	public static bool IsCollectValid(this CfgRegionInstance cfgRegion, RegionEntityCollectType type)
	{
		if (cfgRegion.EntityCollectItemNum.Count > (int)type)
		{
			return cfgRegion.EntityCollectItemNum.get_Item((int)type) > 0;
		}
		return false;
	}
}
