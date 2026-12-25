using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class SummonProcessAdapter : WrapProcessAdapter
{
	public override ProcessType closeType => ProcessType.ProcessType_SummonOnceEnd;

	protected override void OnClose()
	{
		SingleBlockProcessAdapter singleBlockProcessAdapter = null;
		for (int i = 0; i < childList.Count; i++)
		{
			if (childList.get_Item(i) is SingleBlockProcessAdapter { processType: ProcessType.ProcessType_Summon } singleBlockProcessAdapter2)
			{
				singleBlockProcessAdapter = singleBlockProcessAdapter2;
				break;
			}
		}
		if (singleBlockProcessAdapter != null)
		{
			childList.Remove(singleBlockProcessAdapter);
			childList.Insert(0, singleBlockProcessAdapter);
			ActionProcessSummon actionProcessSummon = (ActionProcessSummon)singleBlockProcessAdapter.process;
			SingleBlockProcessAdapter singleBlockProcessAdapter3 = FindSummonProjectileAdapter(actionProcessSummon.m_actor._0024wgC());
			if (singleBlockProcessAdapter3 != null)
			{
				childList.Remove(singleBlockProcessAdapter3);
				childList.Insert(0, singleBlockProcessAdapter3);
			}
		}
	}

	public override void TransferActionProcessByProcessType(ProcessType p1, List<ActionProcess> p2, bool p3 = false, bool p4 = false)
	{
		if (p1 == ProcessType.ProcessType_Summon)
		{
			ActionProcessSummon actionProcessSummon = FindActionProcess<ActionProcessSummon>();
			if (actionProcessSummon != null && FindSummonProjectileAdapter(actionProcessSummon.m_actor._0024wgC()) != null)
			{
				return;
			}
		}
		base.TransferActionProcessByProcessType(p1, p2, p3, p4);
	}

	private SingleBlockProcessAdapter FindSummonProjectileAdapter(int p1)
	{
		for (int i = 0; i < childList.Count; i++)
		{
			SingleBlockProcessAdapter singleBlockProcessAdapter = childList.get_Item(i) as SingleBlockProcessAdapter;
			ActionProcessProjectile actionProcessProjectile = ((singleBlockProcessAdapter != null) ? (singleBlockProcessAdapter.process as ActionProcessProjectile) : null);
			if (actionProcessProjectile != null && actionProcessProjectile.m_targetActorId == p1)
			{
				return singleBlockProcessAdapter;
			}
		}
		return null;
	}
}
