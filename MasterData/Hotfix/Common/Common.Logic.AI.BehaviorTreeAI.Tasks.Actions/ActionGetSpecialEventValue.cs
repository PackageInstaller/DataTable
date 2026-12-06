using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Utils;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;
using GF2.Data;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
internal class ActionGetSpecialEventValue : FilterPropertyRoleAction
{
	public SpecialTargetTag Tag;

	public SharedStageSide StageSide;

	public SharedListOfGrid OutputGrid;

	public SharedListOfPropertyRole OutputRole;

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
		StageSide eCPLMNIMDGH = (StageSide.IsNone ? m_BattleOwner.HPMLIOLJFFH : StageSide.Value);
		List<NBMLPMNPIMG> PLDNADKNAIA = global::CBJBMMNFNCJ<List<NBMLPMNPIMG>>.BPNNBLKPKGL();
		m_BattleSpecialTargetSystem.DDEJBEKOHCL(BattleBtUtils.GetGroupId(m_BattleOwner), eCPLMNIMDGH, Tag, ref PLDNADKNAIA);
		GetAndCache(ref OutputGrid, out var t);
		GetAndCache(ref OutputRole, out var t2);
		foreach (NBMLPMNPIMG item in PLDNADKNAIA)
		{
			if (item.BMNIEEOHEIA == NBMLPMNPIMG.CAMKOECMOKG.NPCEnemyGroupTarget)
			{
				OutputRole.Value.Add(Unique.MEKONCAOKFG(item.ODFENAKCOAF.EAPJMKIJJIM));
			}
			else if (item.NCNLJOAEJGK != 0)
			{
				OutputGrid.Value.Add((uint)item.NCNLJOAEJGK);
			}
		}
		int result = ((ReturnAndGetResult(ref OutputGrid, t) != TaskStatus.Success && ReturnAndGetResult(ref OutputRole, t2) != TaskStatus.Success) ? 1 : 2);
		PLDNADKNAIA.Clear();
		global::CBJBMMNFNCJ<List<NBMLPMNPIMG>>.ReleaseGlobal(PLDNADKNAIA);
		return (TaskStatus)result;
	}

	public ActionGetSpecialEventValue()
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
