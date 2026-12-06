using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Data;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Conditions;

[TaskCategory("BattleOnly/Condition")]
internal class ConditionHasLevelEvent : BattleCondition
{
	public SharedListOfPropertyRole TargetList;

	public SpecialTargetTag Tag;

	private IHNKINEJEML m_BattleSpecialTargetSystem;

	public override void OnBehaviorRestart()
	{
		base.OnBehaviorRestart();
		m_BattleSpecialTargetSystem = m_Context.NKGFNBPBCGI<IHNKINEJEML>();
	}

	public override TaskStatus OnUpdate()
	{
		if (!TargetList.IsNone && TargetList.Value.Count > 0)
		{
			return TaskStatus.Failure;
		}
		KPMGCBPIFBH kPMGCBPIFBH = (TargetList.IsNone ? m_BattleOwner : GetBattleObject(TargetList.Value.get_Item(0)));
		List<NBMLPMNPIMG> PLDNADKNAIA = global::CBJBMMNFNCJ<List<NBMLPMNPIMG>>.BPNNBLKPKGL();
		PLDNADKNAIA.Clear();
		m_BattleSpecialTargetSystem.DDEJBEKOHCL((uint)kPMGCBPIFBH.MBKFGKEGDKO, kPMGCBPIFBH.HPMLIOLJFFH, Tag, ref PLDNADKNAIA);
		bool flag = false;
		foreach (NBMLPMNPIMG item in PLDNADKNAIA)
		{
			if (item.GMMDDKGEFAI > 0 && item.ODFENAKCOAF != null && item.ODFENAKCOAF.EAPJMKIJJIM == kPMGCBPIFBH.LHDLJFHBFHA.ID)
			{
				flag = true;
				break;
			}
		}
		global::CBJBMMNFNCJ<List<NBMLPMNPIMG>>.ReleaseGlobal(PLDNADKNAIA);
		if (!flag)
		{
			return TaskStatus.Failure;
		}
		return TaskStatus.Success;
	}
}
