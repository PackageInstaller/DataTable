using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class SelectorSelf : FilterPropertyRoleAction
{
	public SharedLong Self;

	public override TaskStatus OnUpdate()
	{
		TaskStatus taskStatus = base.OnUpdate();
		if (taskStatus != TaskStatus.Success)
		{
			return taskStatus;
		}
		Self.Value = m_BattleOwner.LHDLJFHBFHA;
		return TaskStatus.Success;
	}

	public SelectorSelf()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (checked(/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/) < /*Error near IL_0003: ldloc 53 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
