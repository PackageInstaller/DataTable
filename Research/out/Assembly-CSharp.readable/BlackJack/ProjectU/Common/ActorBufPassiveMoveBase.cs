using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufPassiveMoveBase(int p1, ConfigDataActorBufInfo p2, int p3, int p4) : ActorBufTriggerable(p1, p2, p3, p4)
{
	private readonly List<BattleActorBase> _0024qI = new List<BattleActorBase>();

	protected override void _0024ilC()
	{
		_0024eq();
	}

	protected override void _0024FlC()
	{
		_0024yP();
		_0024zP();
		_0024ZP();
	}

	private void _0024yP()
	{
		if (_0024cnC() != PositveMoveType.PositveMoveType_None)
		{
			if (_0024cnC() == PositveMoveType.PositveMoveType_TeleportToRandomFriendInRange)
			{
				_0024YP(_0024El(), m_owner);
				return;
			}
			ActorSkillBase activeSkill = _0024El()._0024Wed().ActiveSkill;
			_0024Cq(_0024El(), _0024cnC(), _0024CnC(), activeSkill._0024uCA(), m_owner, activeSkill);
		}
	}

	private void _0024YP(IBattleActorEnv p1, BattleActorChar p2)
	{
		List<BattleActorChar> p3 = new List<BattleActorChar>();
		BattleActorCollector._0024YCb(p1, p2, _0024CnC(), p4: false, ref p3);
		p3.RemoveAll((BattleActorChar p5) => !BattleTeamTypeRelationship._0024bYA(p2, p5));
		int index = p1._0024Rgd(p3.Count);
		BattleActorChar p4 = p3.get_Item(index);
		BattlePassiveMoveHelper._0024Fdb(p1, p2, p4);
	}

	private void _0024zP()
	{
		if (_0024RLC() != PassiveMoveType.PassiveMoveType_None && _0024qI.Count != 0)
		{
			_0024aq(_0024El(), m_owner, _0024Eq(), _0024RLC(), _0024BnC());
		}
	}

	protected override bool _0024GlC()
	{
		if (_0024qI.Count == 1)
		{
			BattleActorBase battleActorBase = _0024qI.get_Item(0);
			if (battleActorBase._0024iGC() && !_0024enC())
			{
				return false;
			}
			if (!_0024bnC() && battleActorBase == _0024El()._0024Lgd())
			{
				return false;
			}
		}
		return _0024qI.Count > 0;
	}

	protected virtual bool _0024bnC()
	{
		return false;
	}

	private void _0024ZP()
	{
		if (_0024qI.Count != 0)
		{
			_0024Dq(_0024El(), m_owner, _0024qI.get_Item(0) as BattleActorChar);
		}
	}

	protected void _0024aq(IBattleActorEnv p1, BattleActorChar p2, IEnumerable<BattleActorChar> p3, PassiveMoveType p4, int p5)
	{
		if (p2._0024iGC() && IsBreakWhenOwnerIsDead)
		{
			return;
		}
		switch (p4)
		{
		case PassiveMoveType.PassiveMoveType_PushByRemainedDistance:
		{
			ActorSkillBase activeSkill = p1._0024Wed().ActiveSkill;
			if (activeSkill != null && activeSkill._0024WtC() == p2)
			{
				ConfigDataSkillRangeInfo skillRangeInfoBySkillFormType = SkillRangeInfoHelper.GetSkillRangeInfoBySkillFormType(activeSkill._0024HEA());
				if (skillRangeInfoBySkillFormType != null && skillRangeInfoBySkillFormType.MaxSelectRange > 0)
				{
					BattlePassiveMoveHelper._0024Vdb(p1, p2, p3, p4, skillRangeInfoBySkillFormType.MaxSelectRange, _0024sLC(), null, null, this, p10: true, _0024EnC());
				}
			}
			break;
		}
		case PassiveMoveType.PassiveMoveType_Push:
		case PassiveMoveType.PassiveMoveType_Draw:
			BattlePassiveMoveHelper._0024Vdb(p1, p2, p3, p4, p5, _0024sLC(), null, null, this, p10: true, _0024EnC());
			break;
		case PassiveMoveType.PassiveMoveType_AttractNearby:
		{
			foreach (BattleActorChar item in p3)
			{
				if (item._0024hJC() && !item._0024iGC())
				{
					Grid2D? grid2D = _0024Aq(p1, p2, item, p4, p5, out var p6, out var p7);
					if (grid2D.HasValue)
					{
						p2._0024fAb(item, grid2D.Value, p4: false, 0, 0);
						p2._0024EjC(item);
					}
					if (_0024sLC().HasValue & p6)
					{
						item._0024AHC(_0024sLC().GetValueOrDefault(), 1, -1, BufSrcType.BuffApply, p2, null, null, this);
					}
					if (_0024EnC().HasValue & p7)
					{
						item._0024AHC(_0024EnC().GetValueOrDefault(), 1, -1, BufSrcType.BuffApply, p2, null, null, this);
					}
				}
			}
			break;
		}
		case PassiveMoveType.PassiveMoveType_RepulseDirectionShift:
		case PassiveMoveType.PassiveMoveType_AttractDirectionShift:
		case PassiveMoveType.PassiveMoveType_ReverseDirectionRepulseShift:
			BattlePassiveMoveHelper._0024bDb(p1, p2, p3, p4, p5, null, null, null, this);
			break;
		}
	}

	public Grid2D? _0024Aq(IBattleActorEnv p1, BattleActorChar p2, BattleActorChar p3, PassiveMoveType p4, int p5, out bool p6, out bool p7)
	{
		p6 = false;
		p7 = false;
		Grid2D? grid2D = null;
		if (p3 == p1._0024Lgd())
		{
			return null;
		}
		Grid2D grid2D2 = p3._0024GGC();
		switch (p4)
		{
		case PassiveMoveType.PassiveMoveType_Push:
			grid2D = _0024bq(p1, p2, p3, p5, out p6, out p7);
			break;
		case PassiveMoveType.PassiveMoveType_Draw:
			grid2D = _0024Bq(p1, p2, p3, p5, out p6, out p7);
			break;
		case PassiveMoveType.PassiveMoveType_AttractNearby:
			grid2D = _0024cq(p1, p2, p3);
			break;
		}
		if (grid2D.HasValue)
		{
			Grid2D? grid2D3 = grid2D;
			Grid2D p8 = grid2D2;
			if (!grid2D3.HasValue || (grid2D3.HasValue && Grid2D._0024HFb(grid2D3.GetValueOrDefault(), p8)))
			{
				BattlePassiveMoveHelper._0024Jdb(p1, p3, grid2D.Value);
			}
		}
		return grid2D;
	}

	public Grid2D? _0024bq(IBattleActorEnv p1, BattleActorChar p2, BattleActorChar p3, int p4, out bool p5, out bool p6)
	{
		p5 = false;
		p6 = false;
		if (p3._0024xhC(FightLogicFlag.FightLogicFlag_PassiveMoveImmune))
		{
			p6 = true;
			return null;
		}
		if (p2._0024GGC().m_x != p3._0024GGC().m_x && p2._0024GGC().m_y != p3._0024GGC().m_y)
		{
			return null;
		}
		Grid2D? result = null;
		List<Grid2D> list = new List<Grid2D>();
		List<BattleGrid> list2 = new List<BattleGrid>();
		if (p2._0024GGC().m_x == p3._0024GGC().m_x)
		{
			BattleDir battleDir = ((p2._0024GGC().m_y <= p3._0024GGC().m_y) ? BattleDir.BattleDir_Down : BattleDir.BattleDir_Up);
			bool flag = battleDir != BattleDir.BattleDir_Up;
			for (int i = 1; i <= p4; i++)
			{
				if (flag)
				{
					Grid2D item = new Grid2D(p3._0024GGC().m_x, p3._0024GGC().m_y + i);
					list.Add(item);
				}
				else
				{
					Grid2D item2 = new Grid2D(p3._0024GGC().m_x, p3._0024GGC().m_y - i);
					list.Add(item2);
				}
			}
		}
		else
		{
			BattleDir battleDir = ((p2._0024GGC().m_x > p3._0024GGC().m_x) ? BattleDir.BattleDir_Right : BattleDir.BattleDir_Left);
			bool flag2 = battleDir != BattleDir.BattleDir_Right;
			for (int j = 1; j <= p4; j++)
			{
				if (flag2)
				{
					Grid2D item3 = new Grid2D(p3._0024GGC().m_x + j, p3._0024GGC().m_y);
					list.Add(item3);
				}
				else
				{
					Grid2D item4 = new Grid2D(p3._0024GGC().m_x - j, p3._0024GGC().m_y);
					list.Add(item4);
				}
			}
		}
		BattleGrid item5 = p3._0024oGC();
		list2.Add(item5);
		foreach (Grid2D item6 in list)
		{
			BattleGrid battleGrid = p1._0024vFd(item6);
			if (battleGrid == null)
			{
				p5 = true;
				break;
			}
			BattleActorChar battleActorChar = battleGrid._0024JH();
			if (battleActorChar != null && !battleActorChar._0024iGC() && !battleActorChar._0024kkC())
			{
				p5 = true;
				break;
			}
			if (!battleGrid._0024FH(p3))
			{
				p5 = true;
				break;
			}
			list2.Add(battleGrid);
			result = battleGrid._0024DH();
		}
		if (result.HasValue)
		{
			((IBattleActorCompOwner)p3)._0024OtC()._0024Igd(p3, list2);
			p3._0024PGC();
			p3._0024QGC();
			p3._0024qGC();
		}
		return result;
	}

	public Grid2D? _0024Bq(IBattleActorEnv p1, BattleActorChar p2, BattleActorChar p3, int p4, out bool p5, out bool p6)
	{
		p5 = false;
		p6 = false;
		if (p3._0024xhC(FightLogicFlag.FightLogicFlag_PassiveMoveImmune))
		{
			p6 = true;
			return null;
		}
		if (p2._0024GGC().m_x != p3._0024GGC().m_x && p2._0024GGC().m_y != p3._0024GGC().m_y)
		{
			return null;
		}
		Grid2D? result = null;
		List<Grid2D> list = new List<Grid2D>();
		List<BattleGrid> list2 = new List<BattleGrid>();
		if (p2._0024GGC().m_x == p3._0024GGC().m_x)
		{
			BattleDir battleDir = ((p2._0024GGC().m_y <= p3._0024GGC().m_y) ? BattleDir.BattleDir_Down : BattleDir.BattleDir_Up);
			bool flag = battleDir == BattleDir.BattleDir_Up;
			for (int i = 1; i <= p4; i++)
			{
				if (flag)
				{
					Grid2D item = new Grid2D(p3._0024GGC().m_x, p3._0024GGC().m_y + i);
					list.Add(item);
				}
				else
				{
					Grid2D item2 = new Grid2D(p3._0024GGC().m_x, p3._0024GGC().m_y - i);
					list.Add(item2);
				}
			}
		}
		else
		{
			BattleDir battleDir = ((p2._0024GGC().m_x > p3._0024GGC().m_x) ? BattleDir.BattleDir_Right : BattleDir.BattleDir_Left);
			bool flag2 = battleDir == BattleDir.BattleDir_Right;
			for (int j = 1; j <= p4; j++)
			{
				if (flag2)
				{
					Grid2D item3 = new Grid2D(p3._0024GGC().m_x + j, p3._0024GGC().m_y);
					list.Add(item3);
				}
				else
				{
					Grid2D item4 = new Grid2D(p3._0024GGC().m_x - j, p3._0024GGC().m_y);
					list.Add(item4);
				}
			}
		}
		BattleGrid item5 = p3._0024oGC();
		list2.Add(item5);
		foreach (Grid2D item6 in list)
		{
			BattleGrid battleGrid = p1._0024vFd(item6);
			if (battleGrid == null)
			{
				p5 = true;
				break;
			}
			BattleActorChar battleActorChar = battleGrid._0024JH();
			if (battleActorChar != null && !battleActorChar._0024iGC() && !battleActorChar._0024kkC())
			{
				p5 = true;
				break;
			}
			if (!battleGrid._0024FH(p3))
			{
				p5 = true;
				break;
			}
			list2.Add(battleGrid);
			result = battleGrid._0024DH();
		}
		if (result.HasValue)
		{
			((IBattleActorCompOwner)p3)._0024OtC()._0024Igd(p3, list2);
			p3._0024PGC();
			p3._0024QGC();
			p3._0024qGC();
		}
		return result;
	}

	public Grid2D? _0024cq(IBattleActorEnv p1, BattleActorChar p2, BattleActorChar p3)
	{
		if (p3._0024xhC(FightLogicFlag.FightLogicFlag_BanTeleportNegative))
		{
			return null;
		}
		if (!BattleTeamTypeRelationship._0024bYA(p2, p3) && p3._0024xhC(FightLogicFlag.FightLogicFlag_BanEnemyTeleport))
		{
			return null;
		}
		BattleGrid[,] p4 = p1._0024ked();
		Grid2D p5 = p2._0024GGC();
		Grid2D? result = GridUtility._0024Ef(p4, p5, (BattleGrid p6) => p3._0024NI(p6), p2._0024GGC());
		if (result.HasValue)
		{
			ActorSkillBase currentContextSkill = p1._0024Wed().CurrentContextSkill;
			if (currentContextSkill != null)
			{
				p1._0024hfd(p3, result.Value);
				currentContextSkill._0024neA(p3);
			}
			else
			{
				p1._0024hfd(p3, result.Value, null, p4: true);
			}
		}
		return result;
	}

	protected void _0024Cq(IBattleActorEnv p1, PositveMoveType p2, int p3, bool p4, BattleActorChar p5, ActorSkillBase p6)
	{
		if (p5._0024iGC())
		{
			return;
		}
		BattleGrid battleGrid = p6._0024CEA();
		List<BattleGrid> list = p6._0024EEA();
		BattleGrid battleGrid2 = null;
		switch (p2)
		{
		case PositveMoveType.PositveMoveType_TeleportToFar:
			BattlePassiveMoveHelper._0024BDb(p1, p5, p6, p4, p5: false);
			break;
		case PositveMoveType.PositveMoveType_TeleportToFarWithSelect:
			BattlePassiveMoveHelper._0024iDb(p1, p5, p6);
			break;
		case PositveMoveType.PositveMoveType_MoveToFar:
		{
			if (!p4)
			{
				break;
			}
			Grid2D grid2D = Grid2D._0024KFb(battleGrid._0024DH(), m_owner._0024GGC());
			int num = int.MaxValue;
			BattleGrid battleGrid3 = null;
			for (int i = 0; i < list.Count; i++)
			{
				Grid2D grid2D2 = Grid2D._0024KFb(list.get_Item(i)._0024DH(), m_owner._0024GGC());
				if (grid2D.m_x == 0)
				{
					if (grid2D2.m_x != 0 || grid2D.m_y * grid2D2.m_y <= 0)
					{
						continue;
					}
				}
				else if (grid2D.m_y == 0 && (grid2D2.m_y != 0 || grid2D.m_x * grid2D2.m_x <= 0))
				{
					continue;
				}
				if (!list.get_Item(i)._0024FH(p5))
				{
					int num2 = Math.Abs(grid2D2.m_y) + Math.Abs(grid2D2.m_x);
					if (num2 < num)
					{
						num = num2;
						battleGrid3 = list.get_Item(i);
					}
				}
			}
			if (battleGrid3 == null || num <= 1)
			{
				break;
			}
			Grid2D grid2D3 = Grid2D._0024KFb(battleGrid3._0024DH(), p5._0024GGC());
			if (grid2D.m_x == 0)
			{
				if (grid2D.m_y > 0 && grid2D3.m_y > 1)
				{
					battleGrid2 = p1._0024eaC(p5._0024GGC().m_x, p5._0024GGC().m_y + grid2D3.m_y - 1);
				}
				else if (grid2D.m_y < 0 && grid2D3.m_y < -1)
				{
					battleGrid2 = p1._0024eaC(p5._0024GGC().m_x, p5._0024GGC().m_y + grid2D3.m_y + 1);
				}
			}
			else if (grid2D.m_y == 0)
			{
				if (grid2D.m_x > 0 && grid2D3.m_x > 1)
				{
					battleGrid2 = p1._0024eaC(p5._0024GGC().m_x + grid2D3.m_x - 1, p5._0024GGC().m_y);
				}
				else if (grid2D.m_x < 0 && grid2D3.m_x < -1)
				{
					battleGrid2 = p1._0024eaC(p5._0024GGC().m_x + grid2D3.m_x + 1, p5._0024GGC().m_y);
				}
			}
			if (battleGrid2 != null)
			{
				p1._0024hfd(p5, battleGrid2._0024DH());
				p5._0024cAb(p5, battleGrid2._0024DH(), p4: true, 0, 0);
				p5._0024EjC(p5);
			}
			break;
		}
		case PositveMoveType.PositveMoveType_ReversePush:
			_0024dq(p3, p6);
			break;
		case PositveMoveType.PositveMoveType_TeleportToRandomFriendInRange:
		case PositveMoveType.PositveMoveType_TeleportToSelectGrid:
			break;
		}
	}

	protected void _0024dq(int p1, ActorSkillBase p2)
	{
		if (_0024qI.Count == 0)
		{
			return;
		}
		BattleActorChar battleActorChar = _0024qI.get_Item(0) as BattleActorChar;
		if (_0024bnC() && battleActorChar == _0024El()._0024Lgd())
		{
			BattleGrid battleGrid = p2._0024CEA();
			if (battleGrid != null && battleGrid._0024JH() != null)
			{
				battleActorChar = battleGrid._0024JH();
			}
		}
		List<BattleActorChar> p3 = new List<BattleActorChar> { m_owner };
		BattlePassiveMoveHelper._0024Vdb(_0024El(), battleActorChar, p3, PassiveMoveType.PassiveMoveType_Push, p1, _0024DnC(), p2, null, this, p10: false, 0);
	}

	public void _0024Dq(IBattleActorEnv p1, BattleActorChar p2, BattleActorChar p3)
	{
		BattleGrid battleGrid = p2._0024oGC();
		BattleGrid battleGrid2 = p3._0024oGC();
		if (!battleGrid._0024gH(p3._0024jI()) || !battleGrid2._0024gH(p2._0024jI()))
		{
			return;
		}
		List<ActorBufTriggerable> list = p2._0024NhC<ActorBufTriggerable>(BufFuncType.BufFuncType_ExchangePosition);
		bool flag = false;
		foreach (ActorBufTriggerable item in list)
		{
			if (item._0024QlC())
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			p1._0024hfd(p2, Grid2D.Null);
			p1._0024hfd(p3, Grid2D.Null);
			p1._0024hfd(p2, battleGrid2._0024DH());
			ActorSkillBase currentContextSkill = p1._0024Wed().CurrentContextSkill;
			if (currentContextSkill != null)
			{
				p1._0024hfd(p3, battleGrid._0024DH());
				currentContextSkill._0024neA(p2);
			}
			else
			{
				p1._0024hfd(p3, battleGrid._0024DH(), null, p4: true);
			}
			p1._0024Wab(p2, battleGrid2._0024DH());
			p1._0024Wab(p3, battleGrid._0024DH());
			p1._0024hAb();
		}
	}

	private void _0024eq()
	{
		_0024qI.Clear();
		ActorSkillBase activeSkill = _0024El()._0024Wed().ActiveSkill;
		if (activeSkill == null || activeSkill._0024WtC() != m_owner)
		{
			return;
		}
		foreach (BattleActorBase item in activeSkill._0024cEA())
		{
			_0024qI.Add(item);
		}
	}

	public override List<BattleActorBase> _0024hlC()
	{
		return _0024qI;
	}

	protected IEnumerable<BattleActorChar> _0024Eq()
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorBase item2 in _0024hlC())
		{
			if (item2 is BattleActorChar item)
			{
				list.Add(item);
			}
		}
		return list;
	}

	protected int? _0024fq(int p1)
	{
		if (m_confInfo.FuncParams.Count <= p1 || m_confInfo.FuncParams.get_Item(p1) == -1 || m_confInfo.FuncParams.get_Item(p1) == 0)
		{
			return null;
		}
		return m_confInfo.FuncParams.get_Item(p1);
	}

	protected abstract PassiveMoveType _0024RLC();

	protected abstract int _0024BnC();

	protected abstract int? _0024sLC();

	protected abstract int? _0024EnC();

	protected abstract PositveMoveType _0024cnC();

	protected abstract int _0024CnC();

	protected abstract bool _0024dnC();

	protected virtual int? _0024DnC()
	{
		return null;
	}

	protected virtual bool _0024enC()
	{
		return false;
	}
}
