using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufMonster_HealHpOnStageForOtherMonster : TearlessGateBufTriggerable
{
	public TearlessGateBufMonster_HealHpOnStageForOtherMonster(int p1, IGamePlayerTearlessGateEnv p2, ITearlessGateBufOwner p3)
		: base(p1, p2, p3)
	{
	}

	protected override void _0024rqe()
	{
		List<Grid2D> list = null;
		Grid2D grid2D = _0024Nnc();
		TearlessGateGridInfo[,] array = m_env._0024pPe();
		foreach (TearlessGateGridInfo tearlessGateGridInfo in array)
		{
			if (tearlessGateGridInfo.GridState == TearlessGateGridState.Reveal && tearlessGateGridInfo is TearlessGateBattleGridInfo tearlessGateBattleGridInfo && !tearlessGateBattleGridInfo._0024Hnb() && !Grid2D._0024hFb(tearlessGateBattleGridInfo.Pos, grid2D))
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
			int p = (_0024aNc() ? _0024Znc() : 0);
			m_env._0024NPe(_0024Znc(), p, list, grid2D);
		}
	}

	private int _0024Znc()
	{
		return Config.P1;
	}

	private bool _0024aNc()
	{
		return Config.P2 != 0;
	}
}
