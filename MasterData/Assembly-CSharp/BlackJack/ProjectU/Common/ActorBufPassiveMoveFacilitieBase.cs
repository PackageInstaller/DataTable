using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufPassiveMoveFacilitieBase(int p1, ConfigDataActorBufInfo p2, int p3, int p4) : ActorBufTriggerable(p1, p2, p3, p4)
{
	private readonly List<BattleActorFacilitie> _0024rI = new List<BattleActorFacilitie>();

	private readonly List<BattleActorBase> _0024RI = new List<BattleActorBase>();

	protected override bool _0024GlC()
	{
		_0024Lq();
		return _0024rI.Count > 0;
	}

	protected override void _0024FlC()
	{
		ActorSkillBase actorSkillBase = _0024Pq();
		if (actorSkillBase == null)
		{
			_0024rI.Clear();
			return;
		}
		_0024nq(actorSkillBase);
		foreach (BattleActorFacilitie item in _0024rI)
		{
			_0024Nq(actorSkillBase, item, out var p, out var p2);
			if (p)
			{
				_0024pq(item, _0024Sq());
			}
			if (p2)
			{
				_0024pq(item, _0024tq());
			}
		}
		_0024rI.Clear();
	}

	public override List<BattleActorBase> _0024hlC()
	{
		_0024RI.Clear();
		_0024RI.AddRange(_0024rI);
		return _0024RI;
	}

	private void _0024Lq()
	{
		_0024rI.Clear();
		IEnumerable<BattleGrid> enumerable = _0024mq();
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
			BattleActorFacilitie battleActorFacilitie = item._0024oH();
			if (_0024Mq(battleActorFacilitie))
			{
				_0024rI.Add(battleActorFacilitie);
				if (_0024rq() > 0 && _0024rI.Count >= _0024rq())
				{
					break;
				}
			}
		}
	}

	private IEnumerable<BattleGrid> _0024mq()
	{
		if (_0024qq() == -2)
		{
			return _0024Pq()?._0024EEA();
		}
		return SkillFormHelper._0024Cy(_0024El(), m_owner._0024oGC(), m_owner._0024hGC(), _0024qq());
	}

	private bool _0024Mq(BattleActorFacilitie p1)
	{
		if (p1 == null || _0024rI.Contains(p1))
		{
			return false;
		}
		if (p1._0024iGC() || p1._0024kkC())
		{
			return false;
		}
		if (p1._0024AcA())
		{
			return false;
		}
		int num = _0024Qq();
		if (num != 0 && !ActorBufTargetFilter._0024vx(m_owner, p1, num, this))
		{
			return false;
		}
		return true;
	}

	private void _0024nq(ActorSkillBase p1)
	{
		Grid2D? grid2D = _0024Oq(p1);
		if (!grid2D.HasValue)
		{
			return;
		}
		Grid2D dir = grid2D.Value;
		_0024rI.Sort((BattleActorFacilitie battleActorFacilitie, BattleActorFacilitie battleActorFacilitie2) =>
		{
			Grid2D grid2D2 = battleActorFacilitie._0024GGC();
			Grid2D grid2D3 = battleActorFacilitie2._0024GGC();
			int num = grid2D2.m_x * dir.m_x + grid2D2.m_y * dir.m_y;
			int num2 = grid2D3.m_x * dir.m_x + grid2D3.m_y * dir.m_y;
			if (num > num2)
			{
				return -1;
			}
			return (num < num2) ? 1 : (grid2D2._0024eFb() - grid2D3._0024eFb());
		});
	}

	private bool _0024Nq(ActorSkillBase p1, BattleActorFacilitie p2, out bool p3, out bool p4)
	{
		p3 = false;
		p4 = false;
		Grid2D? grid2D = _0024Oq(p1);
		if (!grid2D.HasValue)
		{
			return false;
		}
		if (p2._0024xhC(FightLogicFlag.FightLogicFlag_PassiveMoveImmune))
		{
			p4 = true;
			return false;
		}
		BattleGrid battleGrid = _0024oq(p2, grid2D.Value, out p3);
		if (battleGrid == null)
		{
			return false;
		}
		_0024El()._0024hfd(p2, battleGrid._0024DH(), null, p4: true);
		p2._0024tBA(battleGrid);
		p2._0024cAb(p2, battleGrid._0024DH(), p4: true, 0, 0);
		p2._0024EjC(p2);
		return true;
	}

	private BattleGrid _0024oq(BattleActorFacilitie p1, Grid2D p2, out bool p3)
	{
		p3 = false;
		BattleGrid result = null;
		IBattleCompOwner battleCompOwner = (IBattleCompOwner)_0024El();
		for (int i = 1; i <= _0024sq(); i++)
		{
			Grid2D p4 = new Grid2D(p1._0024GGC().m_x + p2.m_x * i, p1._0024GGC().m_y + p2.m_y * i);
			BattleGrid battleGrid = _0024El()._0024vFd(p4);
			if (battleGrid == null)
			{
				p3 = true;
				break;
			}
			BattleActorChar battleActorChar = battleGrid._0024JH();
			if (battleActorChar != null && !battleActorChar._0024kkC())
			{
				p3 = true;
				break;
			}
			if (BattleCompActorContainer._0024ujA(BattleDir.BattleDir_Up, battleGrid._0024DH(), p1.Config, null, battleCompOwner._0024SDd(), null, p1._0024vgC(), p1.Master))
			{
				result = battleGrid;
				continue;
			}
			p3 = true;
			break;
		}
		return result;
	}

	private Grid2D? _0024Oq(ActorSkillBase p1)
	{
		Grid2D? grid2D = p1._0024seA();
		if (!grid2D.HasValue)
		{
			return null;
		}
		switch (_0024Rq())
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

	private void _0024pq(BattleActorFacilitie p1, int? p2)
	{
		if (p2.HasValue && p2 != 0 && p2 != -1)
		{
			p1._0024AHC(p2.Value, 1, -1, BufSrcType.BuffApply, m_owner, null, null, this);
		}
	}

	private ActorSkillBase _0024Pq()
	{
		FightCtx fightCtx = _0024El()._0024Wed();
		if (fightCtx.ActionInitiatorActiveSkill != null)
		{
			return fightCtx.ActionInitiatorActiveSkill;
		}
		return fightCtx.ActiveSkill;
	}

	private int _0024qq()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024Qq()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024rq()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private PassiveMoveType _0024Rq()
	{
		return (PassiveMoveType)m_confInfo.FuncParams.get_Item(3);
	}

	private int _0024sq()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	private int? _0024Sq()
	{
		return _0024Tq(5);
	}

	private int? _0024tq()
	{
		return _0024Tq(6);
	}

	private int? _0024Tq(int p1)
	{
		if (m_confInfo.FuncParams.Count <= p1 || m_confInfo.FuncParams.get_Item(p1) == -1 || m_confInfo.FuncParams.get_Item(p1) == 0)
		{
			return null;
		}
		return m_confInfo.FuncParams.get_Item(p1);
	}
}
