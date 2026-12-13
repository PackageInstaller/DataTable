using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufPropertiesByItemGroupItemCount : TearlessGateBufPropertiesBase
{
	public TearlessGateBufPropertiesByItemGroupItemCount(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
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
		int num = _0024tkc() / Config.P1;
		_1 = Math.Min(num * Config.P4, Config.P5);
		return true;
	}

	protected override PropertiesId _0024dje()
	{
		return (PropertiesId)Config.P3;
	}

	private int _0024tkc()
	{
		int p = Config.P2;
		ConfigDataTearlessGateItemGroupInfo configDataTearlessGateItemGroupInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemGroupInfo(p);
		if (configDataTearlessGateItemGroupInfo == null)
		{
			return 0;
		}
		int num = 0;
		foreach (int item in configDataTearlessGateItemGroupInfo.Items)
		{
			num += m_env._0024qie(item);
		}
		return num;
	}
}
