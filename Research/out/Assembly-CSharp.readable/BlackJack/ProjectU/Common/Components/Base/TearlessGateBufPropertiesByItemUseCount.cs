using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufPropertiesByItemUseCount : TearlessGateBufPropertiesBase
{
	public TearlessGateBufPropertiesByItemUseCount(int p1, IGamePlayerTearlessGateEnv p2, ITearlessGateBufOwner p3)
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
		int num = Math.Min(_0024fNc(), Config.P4);
		p2 = num * Config.P3;
		return true;
	}

	protected override PropertiesId _0024eQe()
	{
		return (PropertiesId)Config.P2;
	}

	private int _0024fNc()
	{
		int num = m_env._0024Rpe();
		if (num == 0)
		{
			return 0;
		}
		return m_env._0024wpe(TearlessGateStatType.UseItem, num);
	}
}
