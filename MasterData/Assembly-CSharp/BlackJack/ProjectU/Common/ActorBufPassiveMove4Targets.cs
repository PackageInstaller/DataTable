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

	protected override void _0024lFC()
	{
		base._0024lFC();
		_0024El()._0024sad(this);
	}

	public override void _0024pFC()
	{
		base._0024pFC();
		_0024El()._0024Sad(this);
	}

	public void _0024HaC(int _1)
	{
		if (m_owner._0024QbC())
		{
			_0024El()._0024Sad(this);
		}
		else
		{
			_0024dHC();
		}
	}

	protected abstract void _0024dHC();

	protected override void _0024oFC()
	{
		m_bufEffectTargetsCollector._0024vFC();
		m_bufEffectTargetsCollector._0024yGC();
	}

	protected override bool _0024MFC()
	{
		if (_0024nFC().Count == 0)
		{
			return false;
		}
		if (_0024DHC() == PassiveMoveType.PassiveMoveType_RandomShift)
		{
			return m_passiveMoveCenterGrid != null;
		}
		return m_passiveMoveCenterActor != null;
	}

	protected override void _0024LFC()
	{
		switch (_0024DHC())
		{
		case PassiveMoveType.PassiveMoveType_Push:
		case PassiveMoveType.PassiveMoveType_Draw:
			_0024PP(_0024DHC());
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
			_0024sP(_0024DHC());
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
			BattlePassiveMoveHelper._0024pCb(_0024tP(), m_passiveMoveCenterActor, list, _1, _0024eHC(), _0024fHC(), null, null, this, _1: true, _0024FHC(), _0024gHC());
			return;
		}
		Grid2D centerLocation = m_passiveMoveCenterActor._0024pbC();
		List<BattleActorChar> list2 = list.FindAll((BattleActorChar battleActorChar) => battleActorChar._0024pbC().m_y > centerLocation.m_y && battleActorChar._0024pbC().m_x == centerLocation.m_x);
		BattlePassiveMoveHelper._0024pCb(_0024tP(), m_passiveMoveCenterActor, list2, _1, _0024eHC(), _0024fHC(), null, null, this, _1: true, _0024FHC(), _0024gHC());
		List<BattleActorChar> list3 = list.FindAll((BattleActorChar battleActorChar) => battleActorChar._0024pbC().m_y < centerLocation.m_y && battleActorChar._0024pbC().m_x == centerLocation.m_x);
		BattlePassiveMoveHelper._0024pCb(_0024tP(), m_passiveMoveCenterActor, list3, _1, _0024eHC(), _0024fHC(), null, null, this, _1: true, _0024FHC(), _0024gHC());
		List<BattleActorChar> list4 = list.FindAll((BattleActorChar battleActorChar) => battleActorChar._0024pbC().m_x < centerLocation.m_x && battleActorChar._0024pbC().m_y == centerLocation.m_y);
		BattlePassiveMoveHelper._0024pCb(_0024tP(), m_passiveMoveCenterActor, list4, _1, _0024eHC(), _0024fHC(), null, null, this, _1: true, _0024FHC(), _0024gHC());
		List<BattleActorChar> list5 = list.FindAll((BattleActorChar battleActorChar) => battleActorChar._0024pbC().m_x > centerLocation.m_x && battleActorChar._0024pbC().m_y == centerLocation.m_y);
		BattlePassiveMoveHelper._0024pCb(_0024tP(), m_passiveMoveCenterActor, list5, _1, _0024eHC(), _0024fHC(), null, null, this, _1: true, _0024FHC(), _0024gHC());
	}

	private void _0024qP()
	{
		List<BattleActorChar> list = _0024SP();
		BattlePassiveMoveHelper._0024aCb(_0024tP(), m_passiveMoveCenterActor, list, null, null, null, this, null);
	}

	private void _0024QP()
	{
		BattlePassiveMoveHelper._0024Ycb(_0024El(), m_passiveMoveCenterGrid, BattleDir.BattleDir_Up, _0024nFC(), _0024EHC(), _0024uP(), _0024UP(), m_owner);
	}

	private void _0024rP()
	{
		List<BattleActorChar> list = _0024SP();
		BattlePassiveMoveHelper._0024bCb(_0024tP(), m_passiveMoveCenterActor, list, null, null, null, this, _0024eHC(), null);
	}

	private void _0024RP()
	{
		if (m_srcSkill != null)
		{
			Grid2D? grid2D = m_srcSkill._0024PeA();
			if (!grid2D.HasValue || (grid2D.Value.m_x == 0 && grid2D.Value.m_y == 0))
			{
				_0024PP(PassiveMoveType.PassiveMoveType_Push);
				return;
			}
			List<BattleActorChar> list = _0024SP();
			BattlePassiveMoveHelper._0024PCb(_0024tP(), m_owner, list, _0024DHC(), _0024eHC(), _0024fHC(), m_srcSkill, null, null, _0024FHC());
		}
	}

	private void _0024sP(PassiveMoveType _1)
	{
		List<BattleActorChar> list = _0024SP();
		BattlePassiveMoveHelper._0024UCb(_0024tP(), m_passiveMoveCenterActor, list, _1, _0024eHC(), null, null, null, this);
	}

	private List<BattleActorChar> _0024SP()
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

	public override List<BattleActorBase> _0024nFC()
	{
		return m_bufEffectTargetsCollector._0024YGC();
	}

	private IBattleActorEnv _0024tP()
	{
		return ((IBattleActorCompOwner)m_owner)._0024tNC();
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

	protected virtual PassiveMoveType _0024DHC()
	{
		return (PassiveMoveType)m_confInfo.FuncParams.get_Item(3);
	}

	protected virtual int _0024eHC()
	{
		if (m_confInfo.FuncParams.Count < 5)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected virtual int _0024EHC()
	{
		if (m_confInfo.FuncParams.Count < 6)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(5);
	}

	protected virtual int? _0024fHC()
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

	protected virtual int? _0024FHC()
	{
		return _0024vP(8);
	}

	protected virtual bool _0024gHC()
	{
		return false;
	}
}
