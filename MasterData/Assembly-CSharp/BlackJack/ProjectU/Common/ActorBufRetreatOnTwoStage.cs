using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufRetreatOnTwoStage(int p1, ConfigDataActorBufInfo p2, int p3, int p4) : ActorBufTriggerable(p1, p2, p3, p4)
{
	protected readonly List<BattleActorChar> m_retreatActorList = new List<BattleActorChar>();

	protected override void _0024FlC()
	{
		FightCtx fightCtx = _0024El()._0024Wed();
		if (fightCtx.CurStage == BattleActionStage.BeforeCastSkill)
		{
			_0024NR();
		}
		else if (fightCtx.CurStage == BattleActionStage.AfterCastSkill)
		{
			_0024OR();
		}
	}

	protected void _0024NR()
	{
		m_retreatActorList.Clear();
		foreach (BattleGrid item in _0024El()._0024Wed().ActiveSkill._0024EEA())
		{
			_0024oR(item._0024JH());
			_0024oR(item._0024oH());
		}
	}

	protected void _0024oR(BattleActorChar p1)
	{
		if (p1 != null && !m_retreatActorList.Contains(p1) && p1 != m_owner && !p1._0024kkC())
		{
			p1._0024KkC();
			m_retreatActorList.Add(p1);
		}
	}

	protected void _0024OR()
	{
		int num = _0024PR();
		int num2 = _0024pR();
		foreach (BattleActorChar retreatActor in m_retreatActorList)
		{
			retreatActor._0024uAb(retreatActor, num > 0, num);
			if (num2 > 0)
			{
				_0024El()._0024ygd(retreatActor._0024IJC(), retreatActor._0024wgC(), num2, 1);
			}
		}
	}

	protected int _0024pR()
	{
		if (m_confInfo.FuncParams.Count > 0)
		{
			return m_confInfo.FuncParams.get_Item(0);
		}
		return 0;
	}

	protected int _0024PR()
	{
		if (m_confInfo.FuncParams.Count > 1)
		{
			return m_confInfo.FuncParams.get_Item(1);
		}
		return 0;
	}
}
