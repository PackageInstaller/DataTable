using Azur.Gameplay.Table;

namespace Azur.Gameplay.World;

public static class WorldMapDataHelper
{
	public static TDWorldArea GetWorldArea(int cityId, int worldMapId)
	{
		TDWorldmap data = TDWorldmapTable.GetData(worldMapId, cityId);
		if (!(data != null))
		{
			return default;
		}
		return TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(data.AreaId);
	}
}
