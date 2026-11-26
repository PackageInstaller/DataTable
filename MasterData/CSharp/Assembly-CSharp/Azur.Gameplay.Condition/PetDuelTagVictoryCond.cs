using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Condition;

public class PetDuelTagVictoryCond : WorldCondBase
{
	private int m_targetTag;

	private int m_targetSommonCount;

	private int m_sommonCount;

	protected override ECondType OnGetCondType()
	{
		return ECondType.PetDuelTagVictory;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond == null || cond.Count < 4)
		{
			MJLog.LogError("获取奇波对战召唤标签的参数缺少，需要3个参数，只给了{0}", cond?.Count ?? 0, ELogModule.Condition);
			return;
		}
		m_sommonCount = 0;
		m_targetTag = cond.get_Item(1);
		m_targetSommonCount = cond.get_Item(2);
		EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.KiBoSummon, OnKiBoSummon);
	}

	protected override bool OnCheckCond()
	{
		return m_sommonCount >= m_targetSommonCount;
	}

	protected override void OnClear()
	{
		m_sommonCount = 0;
		m_targetTag = 0;
		m_targetSommonCount = 0;
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.KiBoSummon, OnKiBoSummon);
	}

	private void OnKiBoSummon(EBattleEvents id, VarList args)
	{
		if (args.GetInt(0) != (int)KiboDuelDefine.SelfCamp)
		{
			return;
		}
		List<int> kiboDuelTag = TDBaseTable<TDPetTable, TDPet, int>.GetData(args.GetInt(1)).kiboDuelTag;
		for (int i = 0; i < kiboDuelTag.Count; i++)
		{
			if (kiboDuelTag.get_Item(i) == m_targetTag)
			{
				m_sommonCount++;
				NotifyConditionChange();
				break;
			}
		}
	}
}
