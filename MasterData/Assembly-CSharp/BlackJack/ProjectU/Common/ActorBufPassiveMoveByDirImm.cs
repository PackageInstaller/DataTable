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

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024gq(), _0024Gq(), _0024hq());
	}

	public override bool _0024SgC()
	{
		return true;
	}

	public override List<BattleActorBase> _0024nFC()
	{
		return m_bufEffectTargetsCollector._0024YGC();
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
		List<BattleActorChar> list = _0024Iq();
		if (list != null && list.Any())
		{
			BattleDir? battleDir = _0024mGC();
			if (battleDir.HasValue)
			{
				BattleActorChar owner = m_owner;
				m_owner._0024bab();
				BattlePassiveMoveHelper._0024QCb(((IBattleActorCompOwner)owner)._0024tNC(), battleDir.Value, list, _0024lHC(), _0024LHC(), _0024Hq(), m_srcSkill, null, null, _0024mHC());
				m_owner._0024bab();
			}
		}
	}

	public override void _0024mFC(BattleActorChar _1)
	{
		base._0024mFC(_1);
		if (_0024mGC().HasValue)
		{
			_0024WFC();
		}
	}

	public void _0024AgC(BattleDir _1)
	{
		_0024qI = _1;
		_0024WFC();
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

	protected virtual PassiveMoveType _0024lHC()
	{
		return (PassiveMoveType)m_confInfo.FuncParams.get_Item(3);
	}

	protected virtual int _0024LHC()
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

	public BattleDir? _0024mGC()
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

	protected virtual int? _0024mHC()
	{
		return _0024iq(7);
	}

	private List<BattleActorChar> _0024Iq()
	{
		List<BattleActorChar> list = new List<BattleActorChar>(_0024nFC().Count);
		foreach (BattleActorBase item2 in _0024nFC())
		{
			if (item2 is BattleActorChar item)
			{
				list.Add(item);
			}
		}
		return list;
	}
}
