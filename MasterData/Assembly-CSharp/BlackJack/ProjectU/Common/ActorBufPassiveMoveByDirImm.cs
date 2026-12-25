using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufPassiveMoveByDirImm : ActorBufTriggerable, IActorBufWithDir
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	private BattleDir? _0024QI;

	public ActorBufPassiveMoveByDirImm(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024Gq(), _0024hq(), _0024Hq());
	}

	public override bool _0024MLC()
	{
		return true;
	}

	public override List<BattleActorBase> _0024hlC()
	{
		return m_bufEffectTargetsCollector._0024SmC();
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
		List<BattleActorChar> list = _0024jq();
		if (list != null && list.Any())
		{
			BattleDir? battleDir = _0024gmC();
			if (battleDir.HasValue)
			{
				BattleActorChar owner = m_owner;
				m_owner._0024hAb();
				BattlePassiveMoveHelper._0024xdb(((IBattleActorCompOwner)owner)._0024OtC(), battleDir.Value, list, _0024fnC(), _0024FnC(), _0024iq(), m_srcSkill, null, null, _0024gnC());
				m_owner._0024hAb();
			}
		}
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		if (_0024gmC().HasValue)
		{
			_0024QlC();
		}
	}

	public void _0024UlC(BattleDir p1)
	{
		_0024QI = p1;
		_0024QlC();
	}

	protected int _0024Gq()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024hq()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024Hq()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected virtual PassiveMoveType _0024fnC()
	{
		return (PassiveMoveType)m_confInfo.FuncParams.get_Item(3);
	}

	protected virtual int _0024FnC()
	{
		if (m_confInfo.FuncParams.Count < 5)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected int? _0024iq()
	{
		return _0024Iq(5);
	}

	public BattleDir? _0024gmC()
	{
		if (_0024QI.HasValue)
		{
			return _0024QI;
		}
		if (m_confInfo.FuncParams.Count >= 7 && Enum.IsDefined(typeof(BattleDir), m_confInfo.FuncParams.get_Item(6)))
		{
			_0024QI = (BattleDir)m_confInfo.FuncParams.get_Item(6);
			return _0024QI;
		}
		return null;
	}

	protected int? _0024Iq(int p1)
	{
		if (m_confInfo.FuncParams.Count <= p1 || m_confInfo.FuncParams.get_Item(p1) == -1 || m_confInfo.FuncParams.get_Item(p1) == 0)
		{
			return null;
		}
		return m_confInfo.FuncParams.get_Item(p1);
	}

	protected virtual int? _0024gnC()
	{
		return _0024Iq(7);
	}

	private List<BattleActorChar> _0024jq()
	{
		List<BattleActorChar> list = new List<BattleActorChar>(_0024hlC().Count);
		foreach (BattleActorBase item2 in _0024hlC())
		{
			if (item2 is BattleActorChar item)
			{
				list.Add(item);
			}
		}
		return list;
	}
}
