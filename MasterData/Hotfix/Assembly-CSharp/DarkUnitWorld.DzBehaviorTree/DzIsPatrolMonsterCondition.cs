using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

namespace DarkUnitWorld.DzBehaviorTree;

[TaskDescription("判定是否是巡逻怪")]
[TaskCategory("DzGameOnly")]
public class DzIsPatrolMonsterCondition : DzBTConditionBase
{
	[Tooltip("判定是否是巡逻怪")]
	public SharedBool isPatrolMonster;

	private bool lastIsIn;

	public override TaskStatus OnUpdate()
	{
		bool flag = IsPatrolMonster();
		if (lastIsIn != flag)
		{
			lastIsIn = flag;
		}
		if (isPatrolMonster.Value != flag)
		{
			return TaskStatus.Failure;
		}
		return TaskStatus.Success;
	}

	private bool IsPatrolMonster()
	{
		if (dzUnitBridge == null)
		{
			return false;
		}
		return dzUnitBridge.IsPatrolMonster();
	}

	public override void OnReset()
	{
	}
}
