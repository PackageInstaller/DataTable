using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufRetreatOnTwoStage(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufTriggerable(_1, _1, _1, _1)
{
	protected readonly List<BattleActorChar> m_retreatActorList = new List<BattleActorChar>();

	protected override void _0024ikC()
	{
		FightCtx fightCtx = _0024El()._0024Udd();
		if (fightCtx.CurStage == BattleActionStage.BeforeCastSkill)
		{
			_0024MR();
		}
		else if (fightCtx.CurStage == BattleActionStage.AfterCastSkill)
		{
			_0024NR();
		}
	}

	protected void _0024MR()
	{
		m_retreatActorList.Clear();
		foreach (BattleGrid item in _0024El()._0024Udd().ActiveSkill._0024aEA())
		{
			_0024nR(item._0024JH());
			_0024nR(item._0024oH());
		}
	}

	protected void _0024nR(BattleActorChar _1)
	{
		if (_1 != null && !m_retreatActorList.Contains(_1) && _1 != m_owner && !_1._0024ojC())
		{
			_1._0024OjC();
			m_retreatActorList.Add(_1);
		}
	}

	protected void _0024NR()
	{
		int num = _0024OR();
		int num2 = _0024oR();
		foreach (BattleActorChar retreatActor in m_retreatActorList)
		{
			retreatActor._0024Pab(retreatActor, num > 0, num);
			if (num2 > 0)
			{
				_0024El()._0024wfd(retreatActor._0024MIC(), retreatActor._0024AFC(), num2, 1);
			}
		}
	}

	protected int _0024oR()
	{
		if (m_confInfo.FuncParams.Count > 0)
		{
			return m_confInfo.FuncParams.get_Item(0);
		}
		return 0;
	}

	protected int _0024OR()
	{
		if (m_confInfo.FuncParams.Count > 1)
		{
			return m_confInfo.FuncParams.get_Item(1);
		}
		return 0;
	}
}
