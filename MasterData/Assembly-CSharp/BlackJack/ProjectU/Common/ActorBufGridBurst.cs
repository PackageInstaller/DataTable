using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufGridBurst : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected ActorBufGridBurst(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelfOnlyGroundBuf(this, _0024dp());
	}

	public override List<BattleActorBase> _0024nFC()
	{
		return m_bufEffectTargetsCollector._0024YGC();
	}

	protected override List<Grid2D> _0024NFC()
	{
		return m_bufEffectTargetsCollector._0024dgC();
	}

	protected override void _0024oFC()
	{
		m_bufEffectTargetsCollector._0024vFC();
		m_bufEffectTargetsCollector._0024yGC();
	}

	protected override bool _0024MFC()
	{
		return _0024nFC().Count > 0;
	}

	protected override void _0024LFC()
	{
		int num = _0024Dp();
		int num2 = _0024Ep();
		List<BattleActorBase> list = new List<BattleActorBase>();
		List<BattleActorBase> list2 = new List<BattleActorBase>();
		foreach (BattleActorBase item in _0024nFC())
		{
			if (item is BattleActorGroundBuf battleActorGroundBuf && (num != 0 || BattleTeamTypeRelationship._0024FyA(m_owner, battleActorGroundBuf)) && (num != 1 || !BattleTeamTypeRelationship._0024FyA(m_owner, battleActorGroundBuf)) && _0024Fp(battleActorGroundBuf.Config.ID, out var _))
			{
				BattleActorChar battleActorChar = battleActorGroundBuf._0024WbC()._0024jH();
				if (battleActorChar != null && (num2 < 0 || ActorBufTargetFilter._0024VT(m_owner, battleActorChar, num2, this)))
				{
					list2.Add(battleActorGroundBuf);
				}
				else if (num2 < 0)
				{
					list.Add(battleActorGroundBuf);
				}
			}
		}
		int num3 = _0024ep();
		List<BattleActorBase> list3 = new List<BattleActorBase>();
		if (list2.Count > 0)
		{
			if (list2.Count <= num3)
			{
				list3.AddRange(list2);
			}
			else
			{
				BattleActorCollector._0024Scb(null, _0024El(), list2, 0, num3);
				list3.AddRange(list2.GetRange(0, num3));
			}
		}
		num3 -= list3.Count;
		if (num3 > 0 && list.Count > 0)
		{
			if (list.Count <= num3)
			{
				list3.AddRange(list);
			}
			else
			{
				BattleActorCollector._0024Scb(null, _0024El(), list, 0, num3);
				list3.AddRange(list.GetRange(0, num3));
			}
		}
		int num4 = _0024fp();
		int num5 = num4;
		int num6 = 0;
		m_owner._0024bab();
		foreach (BattleActorBase item2 in list3)
		{
			if (item2 is BattleActorGroundBuf battleActorGroundBuf2)
			{
				battleActorGroundBuf2._0024SEC();
				if (_0024Fp(battleActorGroundBuf2.Config.ID, out var _2))
				{
					battleActorGroundBuf2._0024WbC()._0024jH()._0024jcC(_2, 1, -1, BufSrcType.BuffApply, m_owner, null, null, this);
				}
				battleActorGroundBuf2._0024oab(battleActorGroundBuf2, false);
				if (num4 > 0)
				{
					battleActorGroundBuf2._0024jAb(battleActorGroundBuf2._0024pbC(), num4, num5, 0.5f);
					num5++;
					num6++;
				}
			}
		}
		m_owner._0024bab();
	}

	protected int _0024dp()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024Dp()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024ep()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected int _0024Ep()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected int _0024fp()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected bool _0024Fp(int _1, out int _1)
	{
		_1 = -1;
		for (int i = 5; i < m_confInfo.FuncParams.Count - 1; i += 2)
		{
			if (m_confInfo.FuncParams.get_Item(i) == _1)
			{
				_1 = m_confInfo.FuncParams.get_Item(i + 1);
				return true;
			}
		}
		return false;
	}
}
