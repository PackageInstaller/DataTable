using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufPropertiesByMonsterCount : TearlessGateBufPropertiesBase
{
	public TearlessGateBufPropertiesByMonsterCount(int p1, IGamePlayerTearlessGateEnv p2, ITearlessGateBufOwner p3)
		: base(p1, p2, p3)
	{
	}

	protected override bool _0024Uqe(PropertiesId p1, out int p2)
	{
		p2 = 0;
		if (_0024eQe() != p1)
		{
			return false;
		}
		int num = _0024FNc() / Config.P1;
		p2 = num * Config.P3;
		return true;
	}

	protected override PropertiesId _0024eQe()
	{
		return (PropertiesId)Config.P2;
	}

	private int _0024FNc()
	{
		int num = 0;
		TearlessGateGridInfo[,] array = m_env._0024pPe();
		foreach (TearlessGateGridInfo tearlessGateGridInfo in array)
		{
			if (tearlessGateGridInfo.GridState == TearlessGateGridState.Reveal && tearlessGateGridInfo is TearlessGateBattleGridInfo tearlessGateBattleGridInfo && !tearlessGateBattleGridInfo._0024Hnb())
			{
				num++;
			}
		}
		return num;
	}
}
