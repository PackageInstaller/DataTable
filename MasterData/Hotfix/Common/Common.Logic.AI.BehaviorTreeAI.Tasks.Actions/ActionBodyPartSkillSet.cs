using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Utils;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

internal class ActionBodyPartSkillSet : FilterAction
{
	public SharedSkillID ParentSkillId;

	public SharedListOfPropertyRole PartRoleId;

	public SharedSkillID PartSkillId;

	public SharedUInt PartCfgId;

	public override TaskStatus OnUpdate()
	{
		m_SubstituteOwner.Value = null;
		if (!m_BattleRole.CIDMEPDFGNC(out KLKCECHCDCL AAKDAINNPBB))
		{
			return TaskStatus.Failure;
		}
		Owner.GetVariable<SharedSkillID>("c_sharedMultiParentSkillId").Value = ParentSkillId.Value;
		IKEHNJBMBPO iKEHNJBMBPO = AAKDAINNPBB.PJPEHLOMEIM<IKEHNJBMBPO>();
		GetAndCache(ref PartRoleId, out var t);
		CGDNCFOLPIG cGDNCFOLPIG = iKEHNJBMBPO.KDDGBCHFDKJ(ParentSkillId.Value);
		if (cGDNCFOLPIG != null)
		{
			var (value, value2, kPMGCBPIFBH) = BattleBtUtils.ParseResultForPartUseSkill(m_BattleRole, cGDNCFOLPIG);
			if (kPMGCBPIFBH != null)
			{
				m_SubstituteOwner.Value = kPMGCBPIFBH;
				PartRoleId.Value.Add(kPMGCBPIFBH.LHDLJFHBFHA);
				PartSkillId.Value = value2;
				PartCfgId.Value = value;
			}
		}
		return ReturnAndGetResult(ref PartRoleId, t);
	}
}
