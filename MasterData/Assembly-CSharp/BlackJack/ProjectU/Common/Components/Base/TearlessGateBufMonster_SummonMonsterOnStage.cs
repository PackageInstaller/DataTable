using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufMonster_SummonMonsterOnStage : TearlessGateBufTriggerable
{
	public TearlessGateBufMonster_SummonMonsterOnStage(int p1, IGamePlayerTearlessGateEnv p2, ITearlessGateBufOwner p3)
		: base(p1, p2, p3)
	{
	}

	protected override void _0024rqe()
	{
		List<Grid2D> list = new List<Grid2D>();
		TearlessGateGridInfo[,] array = m_env._0024pPe();
		foreach (TearlessGateGridInfo tearlessGateGridInfo in array)
		{
			if (tearlessGateGridInfo.GridState == TearlessGateGridState.Reveal && tearlessGateGridInfo.GridType == TearlessGateGridType.Empty)
			{
				list.Add(tearlessGateGridInfo.Pos);
			}
			if (tearlessGateGridInfo.GridState == TearlessGateGridState.Complete)
			{
				list.Add(tearlessGateGridInfo.Pos);
			}
		}
		if (list.Count != 0)
		{
			TearlessGateGridInfo tearlessGateGridInfo2 = m_env._0024vpe(_0024eNc(), list);
			if (tearlessGateGridInfo2 != null)
			{
				m_env._0024Ope(new TearlessGatePlaceEventEventResultInfo(Grid2D.Null, 0, tearlessGateGridInfo2));
			}
		}
	}

	private int _0024eNc()
	{
		return Config.P1;
	}
}
