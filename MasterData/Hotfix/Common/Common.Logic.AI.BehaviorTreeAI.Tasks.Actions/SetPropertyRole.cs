using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskDescription("Sets a target Role value")]
[TaskCategory("Math/BattleOnly")]
internal class SetPropertyRole : Action
{
	public SharedListOfPropertyRole InputRole;

	public SharedLong OutPutRole;

	public override TaskStatus OnUpdate()
	{
		if (InputRole.IsNone)
		{
			return TaskStatus.Failure;
		}
		OutPutRole.Value = ((InputRole.Value.Count > 0) ? InputRole.Value.get_Item(0) : default(Unique));
		return TaskStatus.Success;
	}
}
