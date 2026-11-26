using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDBattleDamagetextTable : TDBaseTable<TDBattleDamagetextTable, TDBattleDamagetext, int>
{
	protected override string tableName => "battle_damagetext";

	protected override string fingerprint => "05117b7322ff3d034c6bae4b9f3c5481";

	protected override void ClearExtend()
	{
	}

	protected override TDBattleDamagetext OnGenData(TDBattleDamagetext data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "type", 1 },
			{ "element", 2 },
			{ "overdrive", 3 }
		};
	}
}
