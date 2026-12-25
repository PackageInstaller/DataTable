using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufPropertiesByFishCoinCount : TearlessGateBufPropertiesBase
{
	public TearlessGateBufPropertiesByFishCoinCount(int p1, IGamePlayerTearlessGateEnv p2, ITearlessGateBufOwner p3)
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
		int num = m_env._0024RPe() / Config.P1;
		p2 = Math.Min(num * Config.P3, Config.P4);
		return true;
	}

	protected override PropertiesId _0024eQe()
	{
		return (PropertiesId)Config.P2;
	}
}
