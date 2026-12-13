using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufMonster_ReduceHpOnStageForOtherMonster : TearlessGateBufTriggerable
{
	public TearlessGateBufMonster_ReduceHpOnStageForOtherMonster(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	protected override void _0024cpe()
	{
		List<Grid2D> list = null;
		Grid2D grid2D = _0024Zmc();
		TearlessGateGridInfo[,] array = m_env._0024aOe();
		foreach (TearlessGateGridInfo tearlessGateGridInfo in array)
		{
			if (tearlessGateGridInfo.GridState == TearlessGateGridState.Reveal && tearlessGateGridInfo is TearlessGateBattleGridInfo tearlessGateBattleGridInfo && !tearlessGateBattleGridInfo._0024BMb() && !Grid2D._0024bfb(tearlessGateBattleGridInfo.Pos, grid2D))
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
			int num = (_0024PMc() ? _0024pMc() : 0);
			m_env._0024yoe(_0024pMc(), num, list);
		}
	}

	private int _0024pMc()
	{
		return Config.P1;
	}

	private bool _0024PMc()
	{
		return Config.P2 != 0;
	}
}
