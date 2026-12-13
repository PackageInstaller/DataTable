using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufRetreatOnTwoStage(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufTriggerable(_1, _1, _1, _1)
{
	protected readonly List<BattleActorChar> m_retreatActorList = new List<BattleActorChar>();

	protected override void _0024LFC()
	{
		FightCtx fightCtx = _0024El()._0024SYC();
		if (fightCtx.CurStage == BattleActionStage.BeforeCastSkill)
		{
			_0024nR();
		}
		else if (fightCtx.CurStage == BattleActionStage.AfterCastSkill)
		{
			_0024oR();
		}
	}

	protected void _0024nR()
	{
		m_retreatActorList.Clear();
		foreach (BattleGrid item in _0024El()._0024SYC().ActiveSkill._0024cEA())
		{
			_0024NR(item._0024jH());
			_0024NR(item._0024NH());
		}
	}

	protected void _0024NR(BattleActorChar _1)
	{
		if (_1 != null && !m_retreatActorList.Contains(_1) && _1 != m_owner && !_1._0024sEC())
		{
			_1._0024SEC();
			m_retreatActorList.Add(_1);
		}
	}

	protected void _0024oR()
	{
		int num = _0024pR();
		int num2 = _0024OR();
		foreach (BattleActorChar retreatActor in m_retreatActorList)
		{
			retreatActor._0024oab(retreatActor, num > 0, num);
			if (num2 > 0)
			{
				_0024El()._0024uAd(retreatActor._0024QeC(), retreatActor._0024EbC(), num2, 1);
			}
		}
	}

	protected int _0024OR()
	{
		if (m_confInfo.FuncParams.Count > 0)
		{
			return m_confInfo.FuncParams.get_Item(0);
		}
		return 0;
	}

	protected int _0024pR()
	{
		if (m_confInfo.FuncParams.Count > 1)
		{
			return m_confInfo.FuncParams.get_Item(1);
		}
		return 0;
	}
}
