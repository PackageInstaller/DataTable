using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

[TaskDescription("获取斩域技能Id")]
[TaskCategory("BattleOnly/Support")]
internal class ActionGetSwordSkillId : BattleAction
{
	public SharedSkillID OutputSkillId;

	public override TaskStatus OnUpdate()
	{
		if (m_BattleOwner.CIDMEPDFGNC(out IKEHNJBMBPO AAKDAINNPBB))
		{
			IReadOnlyList<CGDNCFOLPIG> readOnlyList = AAKDAINNPBB.EPBFGENJKFI;
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				CGDNCFOLPIG cGDNCFOLPIG = readOnlyList.get_Item(i);
				if (cGDNCFOLPIG.OHJJNCNJCCN.JBIKOJNGKIP == 70)
				{
					OutputSkillId.Value = cGDNCFOLPIG.OHJJNCNJCCN.BJHIGAPDGBP;
					return TaskStatus.Success;
				}
			}
		}
		return TaskStatus.Failure;
	}
}
