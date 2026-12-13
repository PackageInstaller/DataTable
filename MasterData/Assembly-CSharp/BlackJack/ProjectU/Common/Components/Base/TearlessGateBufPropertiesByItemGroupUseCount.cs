using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufPropertiesByItemGroupUseCount : TearlessGateBufPropertiesBase
{
	public TearlessGateBufPropertiesByItemGroupUseCount(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	protected override bool _0024Fpe(PropertiesId _1, out int _1)
	{
		_1 = 0;
		if (_0024ppe() != _1)
		{
			return false;
		}
		int num = _0024sMc() / Config.P1;
		_1 = num * Config.P4;
		return true;
	}

	protected override PropertiesId _0024ppe()
	{
		return (PropertiesId)Config.P3;
	}

	private int _0024sMc()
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
			num += m_env._0024Hoe(TearlessGateStatType.UseItem, item);
		}
		return num;
	}
}
