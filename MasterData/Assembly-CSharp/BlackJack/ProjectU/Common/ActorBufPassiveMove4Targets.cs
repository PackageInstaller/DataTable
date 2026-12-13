using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufPassiveMove4Targets : ActorBufTriggerable, IBattleMapChangeObserver
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected BattleActorChar m_passiveMoveCenterActor;

	protected BattleGrid m_passiveMoveCenterGrid;

	protected ActorBufPassiveMove4Targets(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		base._0024HkC();
		_0024El()._0024uEd(this);
	}

	public override void _0024LkC()
	{
		base._0024LkC();
		_0024El()._0024UEd(this);
	}

	public void _0024dEC(int _1)
	{
		if (m_owner._0024MFC())
		{
			_0024El()._0024UEd(this);
		}
		else
		{
			_0024ZLC();
		}
	}

	protected abstract void _0024ZLC();

	protected override void _0024KkC()
	{
		m_bufEffectTargetsCollector._0024RkC();
		m_bufEffectTargetsCollector._0024UlC();
	}

	protected override bool _0024jkC()
	{
		if (_0024JkC().Count == 0)
		{
			return false;
		}
		if (_0024amC() == PassiveMoveType.PassiveMoveType_RandomShift)
		{
			return m_passiveMoveCenterGrid != null;
		}
		return m_passiveMoveCenterActor != null;
	}

	protected override void _0024ikC()
	{
		switch (_0024amC())
		{
		case PassiveMoveType.PassiveMoveType_Push:
		case PassiveMoveType.PassiveMoveType_Draw:
			_0024PP(_0024amC());
			break;
		case PassiveMoveType.PassiveMoveType_AttractNearby:
			_0024qP();
			break;
		case PassiveMoveType.PassiveMoveType_RandomShift:
			_0024QP();
			break;
		case PassiveMoveType.PassiveMoveType_PushByGuardAttack:
			_0024rP();
			break;
		case PassiveMoveType.PassiveMoveType_PushBySkillDirection:
			_0024RP();
			break;
		case PassiveMoveType.PassiveMoveType_RepulseDirectionShift:
		case PassiveMoveType.PassiveMoveType_AttractDirectionShift:
		case PassiveMoveType.PassiveMoveType_ReverseDirectionRepulseShift:
			_0024sP(_0024amC());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		case PassiveMoveType.PassiveMoveType_None:
			break;
		}
	}

	private void _0024PP(PassiveMoveType _1)
	{
		List<BattleActorChar> list = _0024SP();
		if (list == null || list.Count == 0)
		{
			return;
		}
		if (m_passiveMoveCenterActor._0024LI())
		{
			BattlePassiveMoveHelper._0024QCb(_0024tP(), m_passiveMoveCenterActor, list, _1, _0024AmC(), _0024BmC(), null, null, this, _1: true, _0024cmC(), _0024CmC());
			return;
		}
		Grid2D centerLocation = m_passiveMoveCenterActor._0024lFC();
		List<BattleActorChar> list2 = list.FindAll((BattleActorChar battleActorChar) => battleActorChar._0024lFC().m_y > centerLocation.m_y && battleActorChar._0024lFC().m_x == centerLocation.m_x);
		BattlePassiveMoveHelper._0024QCb(_0024tP(), m_passiveMoveCenterActor, list2, _1, _0024AmC(), _0024BmC(), null, null, this, _1: true, _0024cmC(), _0024CmC());
		List<BattleActorChar> list3 = list.FindAll((BattleActorChar battleActorChar) => battleActorChar._0024lFC().m_y < centerLocation.m_y && battleActorChar._0024lFC().m_x == centerLocation.m_x);
		BattlePassiveMoveHelper._0024QCb(_0024tP(), m_passiveMoveCenterActor, list3, _1, _0024AmC(), _0024BmC(), null, null, this, _1: true, _0024cmC(), _0024CmC());
		List<BattleActorChar> list4 = list.FindAll((BattleActorChar battleActorChar) => battleActorChar._0024lFC().m_x < centerLocation.m_x && battleActorChar._0024lFC().m_y == centerLocation.m_y);
		BattlePassiveMoveHelper._0024QCb(_0024tP(), m_passiveMoveCenterActor, list4, _1, _0024AmC(), _0024BmC(), null, null, this, _1: true, _0024cmC(), _0024CmC());
		List<BattleActorChar> list5 = list.FindAll((BattleActorChar battleActorChar) => battleActorChar._0024lFC().m_x > centerLocation.m_x && battleActorChar._0024lFC().m_y == centerLocation.m_y);
		BattlePassiveMoveHelper._0024QCb(_0024tP(), m_passiveMoveCenterActor, list5, _1, _0024AmC(), _0024BmC(), null, null, this, _1: true, _0024cmC(), _0024CmC());
	}

	private void _0024qP()
	{
		List<BattleActorChar> list = _0024SP();
		BattlePassiveMoveHelper._0024BCb(_0024tP(), m_passiveMoveCenterActor, list, null, null, null, this, null);
	}

	private void _0024QP()
	{
		BattlePassiveMoveHelper._0024aCb(_0024El(), m_passiveMoveCenterGrid, BattleDir.BattleDir_Up, _0024JkC(), _0024bmC(), _0024uP(), _0024UP(), m_owner);
	}

	private void _0024rP()
	{
		List<BattleActorChar> list = _0024SP();
		BattlePassiveMoveHelper._0024CCb(_0024tP(), m_passiveMoveCenterActor, list, null, null, null, this, _0024AmC(), null);
	}

	private void _0024RP()
	{
		if (m_srcSkill != null)
		{
			Grid2D? grid2D = m_srcSkill._0024NeA();
			if (!grid2D.HasValue || (grid2D.Value.m_x == 0 && grid2D.Value.m_y == 0))
			{
				_0024PP(PassiveMoveType.PassiveMoveType_Push);
				return;
			}
			List<BattleActorChar> list = _0024SP();
			BattlePassiveMoveHelper._0024rCb(_0024tP(), m_owner, list, _0024amC(), _0024AmC(), _0024BmC(), m_srcSkill, null, null, _0024cmC());
		}
	}

	private void _0024sP(PassiveMoveType _1)
	{
		List<BattleActorChar> list = _0024SP();
		BattlePassiveMoveHelper._0024wCb(_0024tP(), m_passiveMoveCenterActor, list, _1, _0024AmC(), null, null, null, this);
	}

	private List<BattleActorChar> _0024SP()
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

	public override List<BattleActorBase> _0024JkC()
	{
		return m_bufEffectTargetsCollector._0024vlC();
	}

	private IBattleActorEnv _0024tP()
	{
		return ((IBattleActorCompOwner)m_owner)._0024qsC();
	}

	protected int _0024TP()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024uP()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024UP()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected virtual PassiveMoveType _0024amC()
	{
		return (PassiveMoveType)m_confInfo.FuncParams.get_Item(3);
	}

	protected virtual int _0024AmC()
	{
		if (m_confInfo.FuncParams.Count < 5)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected virtual int _0024bmC()
	{
		if (m_confInfo.FuncParams.Count < 6)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(5);
	}

	protected virtual int? _0024BmC()
	{
		return _0024vP(6);
	}

	protected int? _0024vP(int _1)
	{
		if (m_confInfo.FuncParams.Count <= _1 || m_confInfo.FuncParams.get_Item(_1) == -1 || m_confInfo.FuncParams.get_Item(_1) == 0)
		{
			return null;
		}
		return m_confInfo.FuncParams.get_Item(_1);
	}

	protected virtual int? _0024cmC()
	{
		return _0024vP(8);
	}

	protected virtual bool _0024CmC()
	{
		return false;
	}
}
