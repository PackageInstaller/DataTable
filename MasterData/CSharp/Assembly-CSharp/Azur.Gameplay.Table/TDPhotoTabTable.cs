using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPhotoTabTable : TDBaseTable<TDPhotoTabTable, TDPhotoTab, int>
{
	protected override string tableName => "photo_tab";

	protected override string fingerprint => "3cf1495e28e7074fd1efb66645ac501b";

	protected override TDPhotoTab OnGenData(TDPhotoTab data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(12)
		{
			{ "areaId", 0 },
			{ "sortID", 1 },
			{ "areaName", 2 },
			{ "icon", 3 },
			{ "unlockCondition", 4 },
			{ "coordinate", 5 },
			{ "mapExpand", 6 },
			{ "jumpCoordinate", 7 },
			{ "worldAreaId", 8 },
			{ "sceneId", 9 },
			{ "domainDesc", 10 },
			{ "isShowName", 11 }
		};
	}
}
