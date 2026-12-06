using BehaviorDesigner.Runtime.Tasks;
using DarkSpace;

namespace DarkUnitWorld.DzBehaviorTree;

[TaskCategory("DzGameOnly")]
[TaskDescription("触发怪物的Idle动画类型")]
public class DzMonsterIdleStateChangeAction : DzWaitAction
{
	[Tooltip("站立基本动画类型")]
	public SharedDzMonsterIdleState idleState = DZMonsterIdleAniState.None;

	public override void OnStart()
	{
		base.OnStart();
		DZMonsterIdleAniState value = idleState.Value;
		dzUnitBridge?.ExecuteIdleAniState(value);
	}
}
