using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufGridBurst : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected ActorBufGridBurst(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelfOnlyGroundBuf(this, _0024dp());
	}

	public override List<BattleActorBase> _0024hlC()
	{
		return m_bufEffectTargetsCollector._0024SmC();
	}

	protected override List<Grid2D> _0024HlC()
	{
		return m_bufEffectTargetsCollector._0024xlC();
	}

	protected override void _0024ilC()
	{
		m_bufEffectTargetsCollector._0024plC();
		m_bufEffectTargetsCollector._0024smC();
	}

	protected override bool _0024GlC()
	{
		return _0024hlC().Count > 0;
	}

	protected override void _0024FlC()
	{
		int num = _0024Dp();
		int num2 = _0024Ep();
		List<BattleActorBase> list = new List<BattleActorBase>();
		List<BattleActorBase> list2 = new List<BattleActorBase>();
		foreach (BattleActorBase item in _0024hlC())
		{
			if (item is BattleActorGroundBuf battleActorGroundBuf && (num != 0 || BattleTeamTypeRelationship._0024bYA(m_owner, battleActorGroundBuf)) && (num != 1 || !BattleTeamTypeRelationship._0024bYA(m_owner, battleActorGroundBuf)) && _0024Fp(battleActorGroundBuf.Config.ID, out var _))
			{
				BattleActorChar battleActorChar = battleActorGroundBuf._0024oGC()._0024JH();
				if (battleActorChar != null && (num2 < 0 || ActorBufTargetFilter._0024vx(m_owner, battleActorChar, num2, this)))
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
				BattleActorCollector._0024zCb(null, _0024El(), list2, 0, num3);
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
				BattleActorCollector._0024zCb(null, _0024El(), list, 0, num3);
				list3.AddRange(list.GetRange(0, num3));
			}
		}
		int num4 = _0024fp();
		int num5 = num4;
		int num6 = 0;
		m_owner._0024hAb();
		foreach (BattleActorBase item2 in list3)
		{
			if (item2 is BattleActorGroundBuf battleActorGroundBuf2)
			{
				battleActorGroundBuf2._0024KkC();
				if (_0024Fp(battleActorGroundBuf2.Config.ID, out var p2))
				{
					battleActorGroundBuf2._0024oGC()._0024JH()._0024AHC(p2, 1, -1, BufSrcType.BuffApply, m_owner, null, null, this);
				}
				battleActorGroundBuf2._0024uAb(battleActorGroundBuf2, p3: false);
				if (num4 > 0)
				{
					battleActorGroundBuf2._0024Pbb(battleActorGroundBuf2._0024GGC(), num4, num5, 0.5f);
					num5++;
					num6++;
				}
			}
		}
		m_owner._0024hAb();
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

	protected bool _0024Fp(int p1, out int p2)
	{
		p2 = -1;
		for (int i = 5; i < m_confInfo.FuncParams.Count - 1; i += 2)
		{
			if (m_confInfo.FuncParams.get_Item(i) == p1)
			{
				p2 = m_confInfo.FuncParams.get_Item(i + 1);
				return true;
			}
		}
		return false;
	}
}
