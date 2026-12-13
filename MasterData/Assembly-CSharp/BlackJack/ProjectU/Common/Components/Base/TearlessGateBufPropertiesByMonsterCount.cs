using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufPropertiesByMonsterCount : TearlessGateBufPropertiesBase
{
	public TearlessGateBufPropertiesByMonsterCount(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	protected override bool _0024TIe(PropertiesId _1, out int _1)
	{
		_1 = 0;
		if (_0024dje() != _1)
		{
			return false;
		}
		int num = _0024skc() / Config.P1;
		_1 = num * Config.P3;
		return true;
	}

	protected override PropertiesId _0024dje()
	{
		return (PropertiesId)Config.P2;
	}

	private int _0024skc()
	{
		int num = 0;
		TearlessGateGridInfo[,] array = m_env._0024oie();
		foreach (TearlessGateGridInfo tearlessGateGridInfo in array)
		{
			if (tearlessGateGridInfo.GridState == TearlessGateGridState.Reveal && tearlessGateGridInfo is TearlessGateBattleGridInfo tearlessGateBattleGridInfo && !tearlessGateBattleGridInfo._0024ymb())
			{
				num++;
			}
		}
		return num;
	}
}
