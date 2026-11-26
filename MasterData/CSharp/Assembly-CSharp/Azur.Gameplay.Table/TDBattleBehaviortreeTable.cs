using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDBattleBehaviortreeTable : TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>
{
	public enum MBattleBehaviorTreeResourceType
	{
		BattleBehaviorTree
	}

	protected override string tableName => "battle_behaviortree";

	protected override string fingerprint => "bd58defef284af922953d8bfa7268a29";

	protected override void ClearExtend()
	{
	}

	protected override TDBattleBehaviortree OnGenData(TDBattleBehaviortree data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(9)
		{
			{ "id", 0 },
			{ "kiboBehaviorTree", 1 },
			{ "behaviorTree", 2 },
			{ "kiboArenaBehaviorTree", 3 },
			{ "subTrees", 4 },
			{ "paramFloat", 5 },
			{ "paramStr", 6 },
			{ "paramInt", 7 },
			{ "paramBool", 8 }
		};
	}
}
