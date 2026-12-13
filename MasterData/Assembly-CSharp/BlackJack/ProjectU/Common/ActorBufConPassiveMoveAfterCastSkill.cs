using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufConPassiveMoveAfterCastSkill : ActorBufPassiveMoveOnStageBase
{
	public ActorBufConPassiveMoveAfterCastSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024ikC()
	{
		if (m_owner._0024MFC() && IsBreakWhenOwnerIsDead)
		{
			return;
		}
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorBase item in _0024JkC())
		{
			if (item is BattleActorChar battleActorChar)
			{
				BattleGrid battleGrid = battleActorChar._0024SFC();
				if (_0024vm(battleGrid))
				{
					list.Add(battleActorChar);
				}
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		BattlePassiveMoveHelper._0024pCb(list, m_owner._0024lFC());
		IBattleActorEnv battleActorEnv = _0024El();
		int num = _0024Sm();
		int val = _0024tm();
		foreach (BattleActorChar item2 in list)
		{
			List<BattleActorChar> list2 = new List<BattleActorChar> { item2 };
			int num2 = _0024um(m_owner, item2);
			if (num2 != 0)
			{
				Grid2D grid2D = item2._0024lFC();
				BattlePassiveMoveHelper._0024QCb(battleActorEnv, m_owner, list2, _0024uKC(), num2, _0024UKC(), null, null, this, _1: true, 0);
				Grid2D grid2D2 = item2._0024lFC();
				int num3 = Grid2D._0024afb(grid2D, grid2D2);
				if (num3 > 0)
				{
					int num4 = Math.Min(num3, val);
					item2._0024EGC(num, num4, -1, BufSrcType.BuffApply, m_owner, null, null, this);
				}
			}
		}
	}

	protected override PassiveMoveType _0024uKC()
	{
		return PassiveMoveType.PassiveMoveType_Push;
	}

	protected override int? _0024UKC()
	{
		return _0024Eq(0);
	}

	protected int _0024Sm()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024tm()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected bool _0024Tm(int _1)
	{
		for (int i = 3; i < m_confInfo.FuncParams.Count; i++)
		{
			if (m_confInfo.FuncParams.get_Item(i) == _1)
			{
				return true;
			}
		}
		return false;
	}

	protected int _0024um(BattleActorBase _1, BattleActorBase _1)
	{
		Grid2D grid2D = _1._0024lFC();
		if (grid2D.m_x != _1._0024lFC().m_x && grid2D.m_y != _1._0024lFC().m_y)
		{
			return 0;
		}
		int num = 1;
		IBattleActorEnv battleActorEnv = _0024El();
		Grid2D grid2D2 = _1._0024lFC();
		if (grid2D.m_x == _1._0024lFC().m_x)
		{
			bool flag = ((grid2D.m_y <= _1._0024lFC().m_y) ? true : false);
			int num2 = 1;
			while (true)
			{
				Grid2D grid2D3 = (flag ? new Grid2D(grid2D2.m_x, grid2D2.m_y + num2) : new Grid2D(grid2D2.m_x, grid2D2.m_y - num2));
				if (!_0024Um(battleActorEnv, grid2D3))
				{
					break;
				}
				num++;
				num2++;
			}
		}
		else
		{
			bool flag = ((grid2D.m_x <= _1._0024lFC().m_x) ? true : false);
			int num3 = 1;
			while (true)
			{
				Grid2D grid2D4 = (flag ? new Grid2D(grid2D2.m_x + num3, grid2D2.m_y) : new Grid2D(grid2D2.m_x - num3, grid2D2.m_y));
				if (!_0024Um(battleActorEnv, grid2D4))
				{
					break;
				}
				num++;
				num3++;
			}
		}
		return num;
	}

	protected bool _0024Um(IBattleActorEnv _1, Grid2D _1)
	{
		BattleGrid battleGrid = _1._0024tEd(_1);
		if (battleGrid == null)
		{
			return false;
		}
		return _0024vm(battleGrid);
	}

	protected bool _0024vm(BattleGrid _1)
	{
		BattleActorGroundBuf battleActorGroundBuf = _1._0024OH();
		if (battleActorGroundBuf != null)
		{
			return _0024Tm(battleActorGroundBuf.Config.ID);
		}
		return false;
	}
}
