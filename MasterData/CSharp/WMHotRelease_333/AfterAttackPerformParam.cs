using System.Collections.Generic;

public class AfterAttackPerformParam : IParam
{
	public int TargetId;

	public int AttackerId;

	public List<BattleStateTypeData> InsertState = new List<BattleStateTypeData>();

	public BattleStateTypeData InterruptState;
}
