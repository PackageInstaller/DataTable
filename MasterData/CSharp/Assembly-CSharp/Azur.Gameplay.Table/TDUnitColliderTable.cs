using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDUnitColliderTable : TDBaseTable<TDUnitColliderTable, TDUnitCollider, int>
{
	protected override string tableName => "unit_collider";

	protected override string fingerprint => "13e37803bd784d7815d8185076824b9b";

	protected override void ClearExtend()
	{
	}

	protected override TDUnitCollider OnGenData(TDUnitCollider data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "colliderList", 1 }
		};
	}
}
