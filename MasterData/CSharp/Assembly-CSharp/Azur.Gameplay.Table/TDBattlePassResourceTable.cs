using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDBattlePassResourceTable : TDBaseTable<TDBattlePassResourceTable, TDBattlePassResource, int>
{
	protected override string tableName => "battle_pass_resource";

	protected override string fingerprint => "9dccef8c8baeb780e60cf7cc00b86cce";

	protected override TDBattlePassResource OnGenData(TDBattlePassResource data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(9)
		{
			{ "id", 0 },
			{ "groupId", 1 },
			{ "backgroundPic", 2 },
			{ "backgroundSPPic", 3 },
			{ "notselectPic", 4 },
			{ "selectPic", 5 },
			{ "optionPic", 6 },
			{ "soulessenceId", 7 },
			{ "Isdark", 8 }
		};
	}
}
