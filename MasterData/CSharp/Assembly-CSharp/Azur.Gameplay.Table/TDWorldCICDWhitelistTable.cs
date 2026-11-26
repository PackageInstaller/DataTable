using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldCICDWhitelistTable : TDBaseTable<TDWorldCICDWhitelistTable, TDWorldCICDWhitelist, int>
{
	protected override string tableName => "world_CICD_Whitelist";

	protected override string fingerprint => "880cd7cc99dab85b4778dbb71b67046d";

	protected override TDWorldCICDWhitelist OnGenData(TDWorldCICDWhitelist data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "desc", 1 }
		};
	}
}
