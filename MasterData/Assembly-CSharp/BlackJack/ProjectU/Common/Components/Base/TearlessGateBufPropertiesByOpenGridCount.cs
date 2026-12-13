using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufPropertiesByOpenGridCount : TearlessGateBufPropertiesBase
{
	public TearlessGateBufPropertiesByOpenGridCount(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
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
		int num = m_env._0024nHe() / Config.P1;
		_1 = Math.Min(num * Config.P3, Config.P4);
		return true;
	}

	protected override PropertiesId _0024dje()
	{
		return (PropertiesId)Config.P2;
	}
}
