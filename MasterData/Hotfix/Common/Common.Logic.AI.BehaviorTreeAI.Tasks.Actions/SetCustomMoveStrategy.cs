using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

internal class SetCustomMoveStrategy : BattleAction
{
	public SharedInt MoveStrategyID;

	public override TaskStatus OnUpdate()
	{
		if (m_BattleOwner.CIDMEPDFGNC(out MACPFNOHLDH AAKDAINNPBB) && AAKDAINNPBB.PLEBFMIJEPB != null)
		{
			MoveStrategyID.Value = (int)AAKDAINNPBB.PLEBFMIJEPB.NKELNFKGJMG;
		}
		else
		{
			MoveStrategyID.Value = 1;
		}
		return TaskStatus.Success;
	}
}
