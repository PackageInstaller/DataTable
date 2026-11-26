using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDNpcGroupAcitonTable : TDBaseTable<TDNpcGroupAcitonTable, TDNpcGroupAciton, int>
{
	protected override string tableName => "npc_group_aciton";

	protected override string fingerprint => "03bbcc9e8efb9f108c58e1ba375825aa";

	protected override void ClearExtend()
	{
	}

	protected override TDNpcGroupAciton OnGenData(TDNpcGroupAciton data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "performType", 1 },
			{ "npcList", 2 },
			{ "paramList", 3 }
		};
	}
}
