using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class SkillSequence : Sequence
{
	public SharedInt Priority;

	public override int GetPriority()
	{
		return Priority.Value;
	}
}
