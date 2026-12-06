using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("Math/BattleOnly")]
[TaskDescription("Sets a grid value")]
internal class SetGrid : Action
{
	public SharedListOfGrid InputGrid;

	public SharedUInt OutputGrid;

	public override TaskStatus OnUpdate()
	{
		if (InputGrid.IsNone)
		{
			return TaskStatus.Failure;
		}
		OutputGrid.Value = ((InputGrid.Value.Count > 0) ? InputGrid.Value.get_Item(0) : 0u);
		return TaskStatus.Success;
	}
}
