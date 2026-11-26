using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Condition;

public class RandomEvtGroupStateCond : WorldCondBase
{
	private int m_Step;

	private int m_EvtGroup;

	protected override ECondType OnGetCondType()
	{
		return ECondType.RandomEvtGroupState;
	}

	protected override void OnInit(List<int> cond)
	{
		m_EvtGroup = cond.SafeGetData(1);
		m_Step = cond.SafeGetData(2);
	}

	protected override bool OnCheckCond()
	{
		int num = AzurWorld.RandomEvtMgr.TryGetEvtGroupStep(m_EvtGroup);
		return m_Step == num;
	}

	protected override void OnClear()
	{
		m_Step = 0;
		m_EvtGroup = 0;
	}
}
