using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufExtraActive2Other : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufExtraActive2Other(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024oO(), _0024OO(), _0024pO());
	}

	protected override void _0024oFC()
	{
		m_bufEffectTargetsCollector._0024vFC();
		m_bufEffectTargetsCollector._0024yGC();
	}

	protected override bool _0024MFC()
	{
		if (_0024nO() && base._0024MFC())
		{
			return _0024nFC().Count > 0;
		}
		return false;
	}

	public override List<BattleActorBase> _0024nFC()
	{
		return m_bufEffectTargetsCollector._0024YGC();
	}

	protected override List<Grid2D> _0024NFC()
	{
		return m_bufEffectTargetsCollector._0024dgC();
	}

	protected override void _0024LFC()
	{
		List<BattleActorBase> list = new List<BattleActorBase>();
		foreach (BattleActorBase item in _0024nFC())
		{
			BattleActorChar battleActorChar = item as BattleActorChar;
			if (_0024NO(battleActorChar))
			{
				if (item._0024FcC(FightLogicFlag.FightLogicFlag_BanBeExtraActive))
				{
					_0024El()._0024iab(item, ProcessImmuneType.ExtraActive);
					continue;
				}
				list.Add(item);
				battleActorChar._0024qI(_0024PO(), m_owner);
			}
		}
		m_owner._0024bab();
		int num = 0;
		foreach (BattleActorBase item2 in list)
		{
			m_owner._0024XZA(m_owner, item2 as BattleActorChar, num, 0);
		}
		m_owner._0024bab();
	}

	private bool _0024nO()
	{
		foreach (BattleActorBase item in _0024nFC())
		{
			BattleActorChar battleActorChar = item as BattleActorChar;
			if (_0024NO(battleActorChar))
			{
				return true;
			}
		}
		return false;
	}

	private bool _0024NO(BattleActorChar _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1._0024PEC())
		{
			return true;
		}
		if (_0024El()._0024SYC().ActionInitiator == _1)
		{
			return !_1._0024LbC();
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
