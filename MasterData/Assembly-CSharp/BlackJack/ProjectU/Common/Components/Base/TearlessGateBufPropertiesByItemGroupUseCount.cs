using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufPropertiesByItemGroupUseCount : TearlessGateBufPropertiesBase
{
	public TearlessGateBufPropertiesByItemGroupUseCount(int p1, IGamePlayerTearlessGateEnv p2, ITearlessGateBufOwner p3)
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
		int num = _0024gNc() / Config.P1;
		p2 = num * Config.P4;
		return true;
	}

	protected override PropertiesId _0024eQe()
	{
		return (PropertiesId)Config.P3;
	}

	private int _0024gNc()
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
			num += m_env._0024Wpe(TearlessGateStatType.UseItem, item);
		}
		return num;
	}
}
