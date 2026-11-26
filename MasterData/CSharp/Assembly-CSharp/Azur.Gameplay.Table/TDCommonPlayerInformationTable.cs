using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDCommonPlayerInformationTable : TDBaseTable<TDCommonPlayerInformationTable, TDCommonPlayerInformation, int>
{
	protected override string tableName => "common_player_information";

	protected override string fingerprint => "46cd31578549f05653594f26ef1fe2cb";

	protected override TDCommonPlayerInformation OnGenData(TDCommonPlayerInformation data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "type", 2 },
			{ "show", 3 }
		};
	}
}
