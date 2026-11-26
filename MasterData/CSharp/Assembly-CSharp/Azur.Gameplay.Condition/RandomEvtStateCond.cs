using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Condition;

public class RandomEvtStateCond : WorldCondBase
{
	private int m_EvtId;

	private int m_Step;

	protected override ECondType OnGetCondType()
	{
		return ECondType.RandomEvtState;
	}

	protected override void OnInit(List<int> cond)
	{
		m_EvtId = cond.SafeGetData(1);
		m_Step = cond.SafeGetData(2);
	}

	protected override bool OnCheckCond()
	{
		int num = AzurWorld.RandomEvtMgr.TryGetEvtStep(m_EvtId);
		return m_Step == num;
	}

	protected override void OnClear()
	{
		m_EvtId = 0;
		m_Step = 0;
	}
}
