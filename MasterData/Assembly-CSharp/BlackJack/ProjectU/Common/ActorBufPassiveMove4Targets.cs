using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufPassiveMove4Targets : ActorBufTriggerable, IBattleMapChangeObserver
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected BattleActorChar m_passiveMoveCenterActor;

	protected BattleGrid m_passiveMoveCenterGrid;

	protected ActorBufPassiveMove4Targets(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		base._0024flC();
		_0024El()._0024wFd(this);
	}

	public override void _0024jlC()
	{
		base._0024jlC();
		_0024El()._0024WFd(this);
	}

	public void _0024YfC(int p1)
	{
		if (m_owner._0024iGC())
		{
			_0024El()._0024WFd(this);
		}
		else
		{
			_0024xMC();
		}
	}

	protected abstract void _0024xMC();

	protected override void _0024ilC()
	{
		m_bufEffectTargetsCollector._0024plC();
		m_bufEffectTargetsCollector._0024smC();
	}

	protected override bool _0024GlC()
	{
		if (_0024hlC().Count == 0)
		{
			return false;
		}
		if (_0024XMC() == PassiveMoveType.PassiveMoveType_RandomShift)
		{
			return m_passiveMoveCenterGrid != null;
		}
		return m_passiveMoveCenterActor != null;
	}

	protected override void _0024FlC()
	{
		switch (_0024XMC())
		{
		case PassiveMoveType.PassiveMoveType_Push:
		case PassiveMoveType.PassiveMoveType_Draw:
			_0024PP(_0024XMC());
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
		case PassiveMoveType.PassiveMoveType_PushByVerticalDirectionVersion2:
			_0024sP();
			break;
		case PassiveMoveType.PassiveMoveType_RepulseDirectionShift:
		case PassiveMoveType.PassiveMoveType_AttractDirectionShift:
		case PassiveMoveType.PassiveMoveType_ReverseDirectionRepulseShift:
			_0024SP(_0024XMC());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		case PassiveMoveType.PassiveMoveType_None:
			break;
		}
	}

	private void _0024PP(PassiveMoveType p1)
	{
		List<BattleActorChar> list = _0024tP();
		if (list == null || list.Count == 0)
		{
			return;
		}
		if (m_passiveMoveCenterActor._0024LI())
		{
			BattlePassiveMoveHelper._0024Vdb(_0024TP(), m_passiveMoveCenterActor, list, p1, _0024yMC(), _0024zMC(), null, null, this, p10: true, _0024ZMC(), _0024anC());
			return;
		}
		Grid2D centerLocation = m_passiveMoveCenterActor._0024GGC();
		List<BattleActorChar> p2 = list.FindAll((BattleActorChar battleActorChar) => battleActorChar._0024GGC().m_y > centerLocation.m_y && battleActorChar._0024GGC().m_x == centerLocation.m_x);
		BattlePassiveMoveHelper._0024Vdb(_0024TP(), m_passiveMoveCenterActor, p2, p1, _0024yMC(), _0024zMC(), null, null, this, p10: true, _0024ZMC(), _0024anC());
		List<BattleActorChar> p3 = list.FindAll((BattleActorChar battleActorChar) => battleActorChar._0024GGC().m_y < centerLocation.m_y && battleActorChar._0024GGC().m_x == centerLocation.m_x);
		BattlePassiveMoveHelper._0024Vdb(_0024TP(), m_passiveMoveCenterActor, p3, p1, _0024yMC(), _0024zMC(), null, null, this, p10: true, _0024ZMC(), _0024anC());
		List<BattleActorChar> p4 = list.FindAll((BattleActorChar battleActorChar) => battleActorChar._0024GGC().m_x < centerLocation.m_x && battleActorChar._0024GGC().m_y == centerLocation.m_y);
		BattlePassiveMoveHelper._0024Vdb(_0024TP(), m_passiveMoveCenterActor, p4, p1, _0024yMC(), _0024zMC(), null, null, this, p10: true, _0024ZMC(), _0024anC());
		List<BattleActorChar> p5 = list.FindAll((BattleActorChar battleActorChar) => battleActorChar._0024GGC().m_x > centerLocation.m_x && battleActorChar._0024GGC().m_y == centerLocation.m_y);
		BattlePassiveMoveHelper._0024Vdb(_0024TP(), m_passiveMoveCenterActor, p5, p1, _0024yMC(), _0024zMC(), null, null, this, p10: true, _0024ZMC(), _0024anC());
	}

	private void _0024qP()
	{
		List<BattleActorChar> p = _0024tP();
		BattlePassiveMoveHelper._0024Gdb(_0024TP(), m_passiveMoveCenterActor, p, null, null, null, this, null);
	}

	private void _0024QP()
	{
		BattlePassiveMoveHelper._0024fdb(_0024El(), m_passiveMoveCenterGrid, BattleDir.BattleDir_Up, _0024hlC(), _0024YMC(), _0024UP(), _0024vP(), m_owner);
	}

	private void _0024rP()
	{
		List<BattleActorChar> p = _0024tP();
		BattlePassiveMoveHelper._0024Hdb(_0024TP(), m_passiveMoveCenterActor, p, null, null, null, this, _0024yMC(), null);
	}

	private void _0024RP()
	{
		if (m_srcSkill != null)
		{
			Grid2D? grid2D = m_srcSkill._0024seA();
			if (!grid2D.HasValue || (grid2D.Value.m_x == 0 && grid2D.Value.m_y == 0))
			{
				_0024PP(PassiveMoveType.PassiveMoveType_Push);
				return;
			}
			List<BattleActorChar> p = _0024tP();
			BattlePassiveMoveHelper._0024wdb(_0024TP(), m_owner, p, _0024XMC(), _0024yMC(), _0024zMC(), m_srcSkill, null, null, _0024ZMC());
		}
	}

	private void _0024sP()
	{
		if (m_srcSkill != null)
		{
			List<BattleActorChar> p = _0024tP();
			BattlePassiveMoveHelper._0024Ydb(_0024TP(), m_passiveMoveCenterActor, p, PassiveMoveType.PassiveMoveType_PushByVerticalDirectionVersion2, _0024yMC(), _0024zMC(), m_srcSkill, null, this, _0024ZMC());
		}
	}

	private void _0024SP(PassiveMoveType p1)
	{
		List<BattleActorChar> p2 = _0024tP();
		BattlePassiveMoveHelper._0024bDb(_0024TP(), m_passiveMoveCenterActor, p2, p1, _0024yMC(), null, null, null, this);
	}

	private List<BattleActorChar> _0024tP()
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

	public override List<BattleActorBase> _0024hlC()
	{
		return m_bufEffectTargetsCollector._0024SmC();
	}

	private IBattleActorEnv _0024TP()
	{
		return ((IBattleActorCompOwner)m_owner)._0024OtC();
	}

	protected int _0024uP()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024UP()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024vP()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected virtual PassiveMoveType _0024XMC()
	{
		return (PassiveMoveType)m_confInfo.FuncParams.get_Item(3);
	}

	protected virtual int _0024yMC()
	{
		if (m_confInfo.FuncParams.Count < 5)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected virtual int _0024YMC()
	{
		if (m_confInfo.FuncParams.Count < 6)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(5);
	}

	protected virtual int? _0024zMC()
	{
		return _0024VP(6);
	}

	protected int? _0024VP(int p1)
	{
		if (m_confInfo.FuncParams.Count <= p1 || m_confInfo.FuncParams.get_Item(p1) == -1 || m_confInfo.FuncParams.get_Item(p1) == 0)
		{
			return null;
		}
		return m_confInfo.FuncParams.get_Item(p1);
	}

	protected virtual int? _0024ZMC()
	{
		return _0024VP(8);
	}

	protected virtual bool _0024anC()
	{
		return false;
	}
}
