using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Utils;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Conditions;

[TaskCategory("BattleOnly/Condition")]
internal class ConditionHasSpecialTargetEvent : BattleAction
{
	public SharedSpecialTargetTag Tag;

	public SharedStageSide StageSide;

	private List<NBMLPMNPIMG> result = new List<NBMLPMNPIMG>();

	private IHNKINEJEML m_BattleSpecialTargetSystem
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: ldarg 2 (out-of-bounds)*/;
			/*Error near IL_0003: Read out of bounds.*/;
		}
	}

	public override TaskStatus OnUpdate()
	{
		result.Clear();
		StageSide eCPLMNIMDGH = (StageSide.IsNone ? m_BattleOwner.HPMLIOLJFFH : StageSide.Value);
		m_BattleSpecialTargetSystem.DDEJBEKOHCL(BattleBtUtils.GetGroupId(m_BattleOwner), eCPLMNIMDGH, Tag.Value, ref result);
		if (result.Count <= 0)
		{
			return TaskStatus.Failure;
		}
		return TaskStatus.Success;
	}
}
