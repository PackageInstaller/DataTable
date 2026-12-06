using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

internal class GetSkillType : BattleAction
{
	public List<SharedSkillID> Skills;

	public override TaskStatus OnUpdate()
	{
		m_BattleOwner.CIDMEPDFGNC(out IKEHNJBMBPO AAKDAINNPBB);
		IReadOnlyList<CGDNCFOLPIG> readOnlyList = AAKDAINNPBB.EPBFGENJKFI;
		if (readOnlyList != null)
		{
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				CGDNCFOLPIG cGDNCFOLPIG = readOnlyList.get_Item(i);
				int num = cGDNCFOLPIG.OHJJNCNJCCN.CJKKIJMKKHP;
				if (num < Skills.Count && !Skills.get_Item(num).IsNone)
				{
					Skills.get_Item(num).Value = ((cGDNCFOLPIG.OHJJNCNJCCN.BDEOAKEOHGH != 0) ? LKPKEOCIFAI.JAMACLKOLKN.GetDataById(cGDNCFOLPIG.OHJJNCNJCCN.BDEOAKEOHGH).AALMFKDECGJ : cGDNCFOLPIG.OHJJNCNJCCN.BJHIGAPDGBP);
				}
			}
		}
		return TaskStatus.Success;
	}
}
