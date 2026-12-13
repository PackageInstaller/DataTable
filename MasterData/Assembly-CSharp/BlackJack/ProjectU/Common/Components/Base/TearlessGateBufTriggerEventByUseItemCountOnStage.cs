using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufTriggerEventByUseItemCountOnStage : TearlessGateBufTriggerable
{
	public TearlessGateBufTriggerEventByUseItemCountOnStage(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	public override bool _0024sIe()
	{
		if (!base._0024sIe())
		{
			return false;
		}
		if (!_0024Xkc())
		{
			return false;
		}
		int num = _0024xkc();
		if (num == 0)
		{
			return false;
		}
		return num % _0024wkc() == 0;
	}

	protected override void _0024qIe()
	{
		m_env._0024THe(_0024akc(), _0024Wkc());
	}

	private int _0024wkc()
	{
		return Config.P2;
	}

	private int _0024Wkc()
	{
		return Config.P3;
	}

	private int _0024xkc()
	{
		ConfigDataTearlessGateItemGroupInfo configDataTearlessGateItemGroupInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataTearlessGateItemGroupInfo(Config.P1);
		if (configDataTearlessGateItemGroupInfo == null)
		{
			return 0;
		}
		int num = 0;
		foreach (int item in configDataTearlessGateItemGroupInfo.Items)
		{
			num += m_env._0024vHe(TearlessGateStatType.UseItem, item);
		}
		return num;
	}

	private bool _0024Xkc()
	{
		int item = m_env._0024QHe();
		return ConfigDataHelper.ConfigDataLoader.GetConfigDataTearlessGateItemGroupInfo(Config.P1)?.Items.Contains(item) ?? false;
	}
}
