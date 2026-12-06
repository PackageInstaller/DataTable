using System.Collections.Generic;

public class PreviewAttackPerformParam : IParam
{
	public int TargetId;

	public int AttackerId;

	public int DamageChangePercent;

	public bool IsImmune;

	public bool IsDodge;

	public bool IgnoreDodge;

	public bool Interrupt;

	public List<BattleStateTypeData> InsertState = new List<BattleStateTypeData>();

	public BattleStateTypeData InterruptState;

	public Dictionary<AttributeType, int> AttributeChange = new Dictionary<AttributeType, int>();
}
