using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDBattleBehaviortreeMessageTable : TDBaseTable<TDBattleBehaviortreeMessageTable, TDBattleBehaviortreeMessage, int>
{
	protected override string tableName => "battle_behaviortree_message";

	protected override string fingerprint => "7aaab6fec930ce0ee50aa0f9c89c9a12";

	protected override TDBattleBehaviortreeMessage OnGenData(TDBattleBehaviortreeMessage data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(1) { { "id", 0 } };
	}
}
