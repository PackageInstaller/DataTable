using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufPassiveMoveByDirImm : ActorBufTriggerable, IActorBufWithDir
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	private BattleDir? _0024qI;

	public ActorBufPassiveMoveByDirImm(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024gq(), _0024Gq(), _0024hq());
	}

	public override bool _0024pKC()
	{
		return true;
	}

	public override List<BattleActorBase> _0024JkC()
	{
		return m_bufEffectTargetsCollector._0024vlC();
	}

	protected override void _0024KkC()
	{
		m_bufEffectTargetsCollector._0024RkC();
		m_bufEffectTargetsCollector._0024UlC();
	}

	protected override bool _0024jkC()
	{
		return _0024JkC().Count > 0;
	}

	protected override void _0024ikC()
	{
		List<BattleActorChar> list = _0024Iq();
		if (list != null && list.Any())
		{
			BattleDir? battleDir = _0024IlC();
			if (battleDir.HasValue)
			{
				BattleActorChar owner = m_owner;
				m_owner._0024Cab();
				BattlePassiveMoveHelper._0024sCb(((IBattleActorCompOwner)owner)._0024qsC(), battleDir.Value, list, _0024HmC(), _0024imC(), _0024Hq(), m_srcSkill, null, null, _0024ImC());
				m_owner._0024Cab();
			}
		}
	}

	public override void _0024IkC(BattleActorChar _1)
	{
		base._0024IkC(_1);
		if (_0024IlC().HasValue)
		{
			_0024tkC();
		}
	}

	public void _0024xkC(BattleDir _1)
	{
		_0024qI = _1;
		_0024tkC();
	}

	protected int _0024gq()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024Gq()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024hq()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected virtual PassiveMoveType _0024HmC()
	{
		return (PassiveMoveType)m_confInfo.FuncParams.get_Item(3);
	}

	protected virtual int _0024imC()
	{
		if (m_confInfo.FuncParams.Count < 5)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected int? _0024Hq()
	{
		return _0024iq(5);
	}

	public BattleDir? _0024IlC()
	{
		if (_0024qI.HasValue)
		{
			return _0024qI;
		}
		if (m_confInfo.FuncParams.Count >= 7 && Enum.IsDefined(typeof(BattleDir), m_confInfo.FuncParams.get_Item(6)))
		{
			_0024qI = (BattleDir)m_confInfo.FuncParams.get_Item(6);
			return _0024qI;
		}
		return null;
	}

	protected int? _0024iq(int _1)
	{
		if (m_confInfo.FuncParams.Count <= _1 || m_confInfo.FuncParams.get_Item(_1) == -1 || m_confInfo.FuncParams.get_Item(_1) == 0)
		{
			return null;
		}
		return m_confInfo.FuncParams.get_Item(_1);
	}

	protected virtual int? _0024ImC()
	{
		return _0024iq(7);
	}

	private List<BattleActorChar> _0024Iq()
	{
		List<BattleActorChar> list = new List<BattleActorChar>(_0024JkC().Count);
		foreach (BattleActorBase item2 in _0024JkC())
		{
			if (item2 is BattleActorChar item)
			{
				list.Add(item);
			}
		}
		return list;
	}
}
