using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using GF2.Battle.Meta;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Conditions;

[TaskDescription("检查AI角色是否载了上车单位，且上车单位是否为人形")]
[TaskCategory("BattleOnly/Condition")]
internal class ConditionHasPlayerOnAboard : BattleCondition
{
	public override TaskStatus OnUpdate()
	{
		IReadOnlyList<NDNCLKONPHL> readOnlyList = mBattleField.IDHPIPJFOED.DEOEEOELGGA<FBOIALFIDIK>();
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			FBOIALFIDIK fBOIALFIDIK = (FBOIALFIDIK)readOnlyList.get_Item(i);
			if (Unique.DPCKPIFHMEG(fBOIALFIDIK.HFEIPAIKHKJ, m_BattleOwner.LHDLJFHBFHA))
			{
				KPMGCBPIFBH kPMGCBPIFBH = fBOIALFIDIK.MCJPFDOOONA;
				if (kPMGCBPIFBH != null && kPMGCBPIFBH.HDAEKGAKDGL && kPMGCBPIFBH.OCKGAKBIJOF<JHPMCBGCEDG>())
				{
					return TaskStatus.Success;
				}
			}
		}
		return TaskStatus.Failure;
	}
}
