using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufDropByItemGroupItemCount : TearlessGateBufTriggerable
{
	public TearlessGateBufDropByItemGroupItemCount(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	protected override void _0024cpe()
	{
		int num = _0024BMc() / Config.P1;
		m_env._0024Doe(Config.ID, Config.P3, num);
	}

	private int _0024BMc()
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
			num += m_env._0024cOe(item);
		}
		return num;
	}
}
