using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufPassiveMoveFacilitieBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufTriggerable(_1, _1, _1, _1)
{
	private readonly List<BattleActorFacilitie> _0024QI = new List<BattleActorFacilitie>();

	private readonly List<BattleActorBase> _0024rI = new List<BattleActorBase>();

	protected override bool _0024MFC()
	{
		_0024lq();
		return _0024QI.Count > 0;
	}

	protected override void _0024LFC()
	{
		ActorSkillBase actorSkillBase = _0024pq();
		if (actorSkillBase == null)
		{
			_0024QI.Clear();
			return;
		}
		_0024Mq(actorSkillBase);
		foreach (BattleActorFacilitie item in _0024QI)
		{
			_0024nq(actorSkillBase, item, out var , out var _2);
			if ()
			{
				_0024Oq(item, _0024sq());
			}
			if (_2)
			{
				_0024Oq(item, _0024Sq());
			}
		}
		_0024QI.Clear();
	}

	public override List<BattleActorBase> _0024nFC()
	{
		_0024rI.Clear();
		_0024rI.AddRange(_0024QI);
		return _0024rI;
	}

	private void _0024lq()
	{
		_0024QI.Clear();
		IEnumerable<BattleGrid> enumerable = _0024Lq();
		if (enumerable == null)
		{
			return;
		}
		foreach (BattleGrid item in enumerable)
		{
			if (item == null)
			{
				continue;
			}
			BattleActorFacilitie battleActorFacilitie = item._0024NH();
			if (_0024mq(battleActorFacilitie))
			{
				_0024QI.Add(battleActorFacilitie);
				if (_0024Qq() > 0 && _0024QI.Count >= _0024Qq())
				{
					break;
				}
			}
		}
	}

	private IEnumerable<BattleGrid> _0024Lq()
	{
		if (_0024Pq() == -2)
		{
			return _0024pq()?._0024cEA();
		}
		return SkillFormHelper._0024Ay(_0024El(), m_owner._0024WbC(), m_owner._0024PbC(), _0024Pq());
	}

	private bool _0024mq(BattleActorFacilitie _1)
	{
		if (_1 == null || _0024QI.Contains(_1))
		{
			return false;
		}
		if (_1._0024QbC() || _1._0024sEC())
		{
			return false;
		}
		if (_1._0024yBA())
		{
			return false;
		}
		int num = _0024qq();
		if (num != 0 && !ActorBufTargetFilter._0024VT(m_owner, _1, num, this))
		{
			return false;
		}
		return true;
	}

	private void _0024Mq(ActorSkillBase _1)
	{
		Grid2D? grid2D = _0024oq(_1);
		if (!grid2D.HasValue)
		{
			return;
		}
		Grid2D dir = grid2D.Value;
		_0024QI.Sort((BattleActorFacilitie battleActorFacilitie, BattleActorFacilitie battleActorFacilitie2) =>
		{
			Grid2D grid2D2 = battleActorFacilitie._0024pbC();
			Grid2D grid2D3 = battleActorFacilitie2._0024pbC();
			int num = grid2D2.m_x * dir.m_x + grid2D2.m_y * dir.m_y;
			int num2 = grid2D3.m_x * dir.m_x + grid2D3.m_y * dir.m_y;
			if (num > num2)
			{
				return -1;
			}
			return (num < num2) ? 1 : (grid2D2._0024WEb() - grid2D3._0024WEb());
		});
	}

	private bool _0024nq(ActorSkillBase _1, BattleActorFacilitie _1, out bool _1, out bool _1)
	{
		_1 = false;
		_1 = false;
		Grid2D? grid2D = _0024oq(_1);
		if (!grid2D.HasValue)
		{
			return false;
		}
		if (_1._0024FcC(FightLogicFlag.FightLogicFlag_PassiveMoveImmune))
		{
			_1 = true;
			return false;
		}
		BattleGrid battleGrid = _0024Nq(_1, grid2D.Value, out _1);
		if (battleGrid == null)
		{
			return false;
		}
		_0024El()._0024dZC(_1, battleGrid._0024dH(), null, _1: true);
		_1._0024QBA(battleGrid);
		_1._0024wZA(_1, battleGrid._0024dH(), _1: true, 0, 0);
		_1._0024nDC(_1);
		return true;
	}

	private BattleGrid _0024Nq(BattleActorFacilitie _1, Grid2D _1, out bool _1)
	{
		_1 = false;
		BattleGrid result = null;
		IBattleCompOwner battleCompOwner = (IBattleCompOwner)_0024El();
		for (int i = 1; i <= _0024Rq(); i++)
		{
			Grid2D grid2D = new Grid2D(_1._0024pbC().m_x + _1.m_x * i, _1._0024pbC().m_y + _1.m_y * i);
			BattleGrid battleGrid = _0024El()._0024rad(grid2D);
			if (battleGrid == null)
			{
				_1 = true;
				break;
			}
			BattleActorChar battleActorChar = battleGrid._0024jH();
			if (battleActorChar != null && !battleActorChar._0024sEC())
			{
				_1 = true;
				break;
			}
			if (BattleCompActorContainer._0024ZIA(BattleDir.BattleDir_Up, battleGrid._0024dH(), _1.Config, null, battleCompOwner._0024OyC(), null, _1._0024DbC(), _1.Master))
			{
				result = battleGrid;
				continue;
			}
			_1 = true;
			break;
		}
		return result;
	}

	private Grid2D? _0024oq(ActorSkillBase _1)
	{
		Grid2D? grid2D = _1._0024PeA();
		if (!grid2D.HasValue)
		{
			return null;
		}
		switch (_0024rq())
		{
		case PassiveMoveType.PassiveMoveType_Push:
		case PassiveMoveType.PassiveMoveType_PushBySkillDirection:
			return grid2D.Value;
		case PassiveMoveType.PassiveMoveType_DrawBySkillDirection:
			return new Grid2D(-grid2D.Value.m_x, -grid2D.Value.m_y);
		default:
			return null;
		}
	}

	private void _0024Oq(BattleActorFacilitie _1, int? _1)
	{
		if (_1.HasValue && _1 != 0 && _1 != -1)
		{
			_1._0024jcC(_1.Value, 1, -1, BufSrcType.BuffApply, m_owner, null, null, this);
		}
	}

	private ActorSkillBase _0024pq()
	{
		FightCtx fightCtx = _0024El()._0024SYC();
		if (fightCtx.ActionInitiatorActiveSkill != null)
		{
			return fightCtx.ActionInitiatorActiveSkill;
		}
		return fightCtx.ActiveSkill;
	}

	private int _0024Pq()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024qq()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024Qq()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private PassiveMoveType _0024rq()
	{
		return (PassiveMoveType)m_confInfo.FuncParams.get_Item(3);
	}

	private int _0024Rq()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	private int? _0024sq()
	{
		return _0024tq(5);
	}

	private int? _0024Sq()
	{
		return _0024tq(6);
	}

	private int? _0024tq(int _1)
	{
		if (m_confInfo.FuncParams.Count <= _1 || m_confInfo.FuncParams.get_Item(_1) == -1 || m_confInfo.FuncParams.get_Item(_1) == 0)
		{
			return null;
		}
		return m_confInfo.FuncParams.get_Item(_1);
	}
}
