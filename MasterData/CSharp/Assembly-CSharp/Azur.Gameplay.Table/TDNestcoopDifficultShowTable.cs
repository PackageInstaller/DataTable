using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDNestcoopDifficultShowTable : TDBaseTable<TDNestcoopDifficultShowTable, TDNestcoopDifficultShow, int>
{
	protected override string tableName => "nestcoop_difficult_show";

	protected override string fingerprint => "288299fe464b10de8b9b45ec546c9530";

	protected override TDNestcoopDifficultShow OnGenData(TDNestcoopDifficultShow data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(7)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "color", 2 },
			{ "bgIcon", 3 },
			{ "rewardwords", 4 },
			{ "name2", 5 },
			{ "bossfilter", 6 }
		};
	}
}
