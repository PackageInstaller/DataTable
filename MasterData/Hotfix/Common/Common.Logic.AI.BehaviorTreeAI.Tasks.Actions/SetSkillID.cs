using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("Math")]
[TaskDescription("Sets an uint value")]
internal class SetSkillID : Action
{
	[Tooltip("The uint value to set")]
	public SharedUInt skillValue1;

	[Tooltip("The uint value to set")]
	public SharedSkillID skillValue2;

	[Tooltip("The variable to store the result")]
	public SharedSkillID storeResult;

	public override TaskStatus OnUpdate()
	{
		if (!skillValue1.IsNone && !skillValue2.IsNone)
		{
			return TaskStatus.Failure;
		}
		storeResult.Value = (skillValue1.IsNone ? skillValue2.Value : skillValue1.Value);
		return TaskStatus.Success;
	}

	public override void OnReset()
	{
		skillValue1.Value = 0u;
		skillValue2.Value = 0u;
		storeResult.Value = 0u;
	}
}
