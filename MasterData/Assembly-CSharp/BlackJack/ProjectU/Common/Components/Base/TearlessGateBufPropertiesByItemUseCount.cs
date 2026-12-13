using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufPropertiesByItemUseCount : TearlessGateBufPropertiesBase
{
	public TearlessGateBufPropertiesByItemUseCount(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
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
		int num = Math.Min(_0024Rkc(), Config.P4);
		_1 = num * Config.P3;
		return true;
	}

	protected override PropertiesId _0024dje()
	{
		return (PropertiesId)Config.P2;
	}

	private int _0024Rkc()
	{
		int num = m_env._0024QHe();
		if (num == 0)
		{
			return 0;
		}
		return m_env._0024vHe(TearlessGateStatType.UseItem, num);
	}
}
