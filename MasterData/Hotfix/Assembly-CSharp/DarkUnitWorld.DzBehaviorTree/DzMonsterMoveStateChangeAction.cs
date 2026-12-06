using BehaviorDesigner.Runtime.Tasks;
using DarkSpace;

namespace DarkUnitWorld.DzBehaviorTree;

[TaskCategory("DzGameOnly")]
[TaskDescription("触发怪物的移动动画类型")]
public class DzMonsterMoveStateChangeAction : DzWaitAction
{
	[Tooltip("移动基本动画类型")]
	public SharedDzMonsterMoveState moveState = DZMonsterMoveAniState.None;

	public override void OnStart()
	{
		base.OnStart();
		DZMonsterMoveAniState value = moveState.Value;
		dzUnitBridge?.ExecuteMoveAniState(value);
	}
}
