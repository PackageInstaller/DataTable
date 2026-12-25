using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufExtraActive2Other : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufExtraActive2Other(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024oO(), _0024OO(), _0024pO());
	}

	protected override void _0024ilC()
	{
		m_bufEffectTargetsCollector._0024plC();
		m_bufEffectTargetsCollector._0024smC();
	}

	protected override bool _0024GlC()
	{
		if (_0024nO() && base._0024GlC())
		{
			return _0024hlC().Count > 0;
		}
		return false;
	}

	public override List<BattleActorBase> _0024hlC()
	{
		return m_bufEffectTargetsCollector._0024SmC();
	}

	protected override List<Grid2D> _0024HlC()
	{
		return m_bufEffectTargetsCollector._0024xlC();
	}

	protected override void _0024FlC()
	{
		List<BattleActorBase> list = new List<BattleActorBase>();
		foreach (BattleActorBase item in _0024hlC())
		{
			BattleActorChar battleActorChar = item as BattleActorChar;
			if (_0024NO(battleActorChar))
			{
				if (item._0024xhC(FightLogicFlag.FightLogicFlag_BanBeExtraActive))
				{
					_0024El()._0024oAb(item, ProcessImmuneType.ExtraActive);
					continue;
				}
				list.Add(item);
				battleActorChar._0024qI(_0024PO(), m_owner);
			}
		}
		m_owner._0024hAb();
		int p = 0;
		foreach (BattleActorBase item2 in list)
		{
			m_owner._0024DAb(m_owner, item2 as BattleActorChar, p, 0);
		}
		m_owner._0024hAb();
	}

	private bool _0024nO()
	{
		foreach (BattleActorBase item in _0024hlC())
		{
			BattleActorChar p = item as BattleActorChar;
			if (_0024NO(p))
			{
				return true;
			}
		}
		return false;
	}

	private bool _0024NO(BattleActorChar p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1._0024HkC())
		{
			return true;
		}
		if (_0024El()._0024Wed().ActionInitiator == p1)
		{
			return !p1._0024dGC();
		}
		return false;
	}

	private int _0024oO()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024OO()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024pO()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private bool _0024PO()
	{
		if (m_confInfo.FuncParams.Count > 3)
		{
			return m_confInfo.FuncParams.get_Item(3) > 0;
		}
		return false;
	}
}
