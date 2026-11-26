using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDDomainTable : TDBaseTable<TDDomainTable, TDDomain, int>
{
	protected override string tableName => "domain";

	protected override string fingerprint => "c8572cffdf8b58afff66763780cef3fc";

	protected override TDDomain OnGenData(TDDomain data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(13)
		{
			{ "domainId", 0 },
			{ "domainName", 1 },
			{ "areaId", 2 },
			{ "worldAreaId", 3 },
			{ "focusPoint", 4 },
			{ "sceneId", 5 },
			{ "unlockCondition", 6 },
			{ "coordinate", 7 },
			{ "teleportation", 8 },
			{ "domainDesc", 9 },
			{ "domainIcon", 10 },
			{ "domainMap", 11 },
			{ "domainMapPoint", 12 }
		};
	}
}
