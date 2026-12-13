using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufMonster_SummonMonsterOnStage : TearlessGateBufTriggerable
{
	public TearlessGateBufMonster_SummonMonsterOnStage(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	protected override void _0024qIe()
	{
		List<Grid2D> list = new List<Grid2D>();
		TearlessGateGridInfo[,] array = m_env._0024oie();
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
			TearlessGateGridInfo tearlessGateGridInfo2 = m_env._0024uHe(_0024Qkc(), list);
			if (tearlessGateGridInfo2 != null)
			{
				m_env._0024NHe(new TearlessGatePlaceEventEventResultInfo(Grid2D.Null, 0, tearlessGateGridInfo2));
			}
		}
	}

	private int _0024Qkc()
	{
		return Config.P1;
	}
}
