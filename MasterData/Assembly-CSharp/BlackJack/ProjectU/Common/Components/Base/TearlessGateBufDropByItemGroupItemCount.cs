using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufDropByItemGroupItemCount : TearlessGateBufTriggerable
{
	public TearlessGateBufDropByItemGroupItemCount(int p1, IGamePlayerTearlessGateEnv p2, ITearlessGateBufOwner p3)
		: base(p1, p2, p3)
	{
	}

	protected override void _0024rqe()
	{
		int p = _0024Pnc() / Config.P1;
		m_env._0024Spe(Config.ID, Config.P3, p);
	}

	private int _0024Pnc()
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
			num += m_env._0024rPe(item);
		}
		return num;
	}
}
