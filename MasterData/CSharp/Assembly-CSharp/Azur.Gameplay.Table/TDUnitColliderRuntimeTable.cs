using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDUnitColliderRuntimeTable : TDBaseTable<TDUnitColliderRuntimeTable, TDUnitColliderRuntime, int>
{
	protected override string tableName => "unit_collider_runtime";

	protected override string fingerprint => "767345e3c6b940081ccd8c31cf04f8bc";

	protected override TDUnitColliderRuntime OnGenData(TDUnitColliderRuntime data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "colliderList", 1 },
			{ "kiboColliderList", 2 },
			{ "mountColliderList", 3 }
		};
	}
}
