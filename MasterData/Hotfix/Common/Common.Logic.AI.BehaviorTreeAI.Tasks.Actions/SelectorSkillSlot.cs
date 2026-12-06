using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskCategory("BattleOnly/Action")]
[TaskDescription("获取mould29技能槽位")]
internal class SelectorSkillSlot : FilterAction
{
	public SharedSkillID InputSkillId;

	public SharedInt OutputSlot;

	public override TaskStatus OnUpdate()
	{
		OutputSlot.Value = -1;
		if (InputSkillId.IsNone)
		{
			return TaskStatus.Failure;
		}
		HOOKCBGHHLC hOOKCBGHHLC = LKPKEOCIFAI.FHDAGNCLMFK(InputSkillId.Value, GCKPICGHAPN: true);
		if (hOOKCBGHHLC == null || hOOKCBGHHLC.IJIKJPIEEGG != BNHJPKNHGOC.OTS14NormalCharge)
		{
			return TaskStatus.Failure;
		}
		if (mBattleField.AGPDMHOLDNP.BNIEOMPKDJC(m_BattleOwner.LHDLJFHBFHA, out var FMKBILJJCMO))
		{
			foreach (LAJBEAPJFHK item in FMKBILJJCMO)
			{
				if (!(item is PJALHDDHCMK pJALHDDHCMK))
				{
					continue;
				}
				foreach (PJALHDDHCMK.JPOKIKCLOCC item2 in pJALHDDHCMK.DCONBBAEJGO)
				{
					if (item2.DNKINNAGKKE > 0)
					{
						OutputSlot.Value = item2.JGHOMMNALCB;
						return TaskStatus.Success;
					}
				}
			}
		}
		return TaskStatus.Failure;
	}
}
