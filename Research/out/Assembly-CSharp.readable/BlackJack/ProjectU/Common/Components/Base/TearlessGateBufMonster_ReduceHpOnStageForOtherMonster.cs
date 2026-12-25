using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufMonster_ReduceHpOnStageForOtherMonster : TearlessGateBufTriggerable
{
	public TearlessGateBufMonster_ReduceHpOnStageForOtherMonster(int p1, IGamePlayerTearlessGateEnv p2, ITearlessGateBufOwner p3)
		: base(p1, p2, p3)
	{
	}

	protected override void _0024rqe()
	{
		List<Grid2D> list = null;
		Grid2D p = _0024Nnc();
		TearlessGateGridInfo[,] array = m_env._0024pPe();
		foreach (TearlessGateGridInfo tearlessGateGridInfo in array)
		{
			if (tearlessGateGridInfo.GridState == TearlessGateGridState.Reveal && tearlessGateGridInfo is TearlessGateBattleGridInfo tearlessGateBattleGridInfo && !tearlessGateBattleGridInfo._0024Hnb() && !Grid2D._0024hFb(tearlessGateBattleGridInfo.Pos, p))
			{
				if (list == null)
				{
					list = new List<Grid2D>();
				}
				list.Add(tearlessGateGridInfo.Pos);
			}
		}
		if (list != null)
		{
			int p2 = (_0024DNc() ? _0024dNc() : 0);
			m_env._0024nPe(_0024dNc(), p2, list);
		}
	}

	private int _0024dNc()
	{
		return Config.P1;
	}

	private bool _0024DNc()
	{
		return Config.P2 != 0;
	}
}
