using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("检查据点状态", 0)]
[Category("关卡Trigger")]
public class Flow_Condition_CheckStrongHoldState : Flow_Condition_Base
{
	[Header("据点表ID")]
	public int StrongHoldId;

	[Header("据点状态")]
	public FlowEnum_StrongHoldState TargetState = FlowEnum_StrongHoldState.Active;

	public override string name => $"检查据点{StrongHoldId}切换到状态{TargetState}";
}
