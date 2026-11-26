using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDFormationTable : TDBaseTable<TDFormationTable, TDFormation, int>
{
	protected override string tableName => "formation";

	protected override string fingerprint => "b47890e350fe85f941eeef601891d866";

	protected override TDFormation OnGenData(TDFormation data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "unitID", 0 },
			{ "formationScale", 1 },
			{ "formationPositionOffset", 2 },
			{ "formationRotation", 3 },
			{ "formationCollider", 4 }
		};
	}
}
