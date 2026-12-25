using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufConPassiveMoveAfterCastSkill : ActorBufPassiveMoveOnStageBase
{
	public ActorBufConPassiveMoveAfterCastSkill(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		if (m_owner._0024iGC() && IsBreakWhenOwnerIsDead)
		{
			return;
		}
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorBase item in _0024hlC())
		{
			if (item is BattleActorChar battleActorChar)
			{
				BattleGrid p = battleActorChar._0024oGC();
				if (_0024vm(p))
				{
					list.Add(battleActorChar);
				}
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		BattlePassiveMoveHelper._0024udb(list, m_owner._0024GGC());
		IBattleActorEnv p2 = _0024El();
		int p3 = _0024Sm();
		int val = _0024tm();
		foreach (BattleActorChar item2 in list)
		{
			List<BattleActorChar> p4 = new List<BattleActorChar> { item2 };
			int num = _0024um(m_owner, item2);
			if (num != 0)
			{
				Grid2D p5 = item2._0024GGC();
				BattlePassiveMoveHelper._0024Vdb(p2, m_owner, p4, _0024RLC(), num, _0024sLC(), null, null, this, p10: true, 0);
				Grid2D p6 = item2._0024GGC();
				int num2 = Grid2D._0024gFb(p5, p6);
				if (num2 > 0)
				{
					int p7 = Math.Min(num2, val);
					item2._0024AHC(p3, p7, -1, BufSrcType.BuffApply, m_owner, null, null, this);
				}
			}
		}
	}

	protected override PassiveMoveType _0024RLC()
	{
		return PassiveMoveType.PassiveMoveType_Push;
	}

	protected override int? _0024sLC()
	{
		return _0024fq(0);
	}

	protected int _0024Sm()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024tm()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected bool _0024Tm(int p1)
	{
		for (int i = 3; i < m_confInfo.FuncParams.Count; i++)
		{
			if (m_confInfo.FuncParams.get_Item(i) == p1)
			{
				return true;
			}
		}
		return false;
	}

	protected int _0024um(BattleActorBase p1, BattleActorBase p2)
	{
		Grid2D grid2D = p1._0024GGC();
		if (grid2D.m_x != p2._0024GGC().m_x && grid2D.m_y != p2._0024GGC().m_y)
		{
			return 0;
		}
		int num = 1;
		IBattleActorEnv p3 = _0024El();
		Grid2D grid2D2 = p2._0024GGC();
		if (grid2D.m_x == p2._0024GGC().m_x)
		{
			bool flag = ((grid2D.m_y <= p2._0024GGC().m_y) ? true : false);
			int num2 = 1;
			while (true)
			{
				Grid2D p4 = (flag ? new Grid2D(grid2D2.m_x, grid2D2.m_y + num2) : new Grid2D(grid2D2.m_x, grid2D2.m_y - num2));
				if (!_0024Um(p3, p4))
				{
					break;
				}
				num++;
				num2++;
			}
		}
		else
		{
			bool flag = ((grid2D.m_x <= p2._0024GGC().m_x) ? true : false);
			int num3 = 1;
			while (true)
			{
				Grid2D p5 = (flag ? new Grid2D(grid2D2.m_x + num3, grid2D2.m_y) : new Grid2D(grid2D2.m_x - num3, grid2D2.m_y));
				if (!_0024Um(p3, p5))
				{
					break;
				}
				num++;
				num3++;
			}
		}
		return num;
	}

	protected bool _0024Um(IBattleActorEnv p1, Grid2D p2)
	{
		BattleGrid battleGrid = p1._0024vFd(p2);
		if (battleGrid == null)
		{
			return false;
		}
		return _0024vm(battleGrid);
	}

	protected bool _0024vm(BattleGrid p1)
	{
		BattleActorGroundBuf battleActorGroundBuf = p1._0024OH();
		if (battleActorGroundBuf != null)
		{
			return _0024Tm(battleActorGroundBuf.Config.ID);
		}
		return false;
	}
}
