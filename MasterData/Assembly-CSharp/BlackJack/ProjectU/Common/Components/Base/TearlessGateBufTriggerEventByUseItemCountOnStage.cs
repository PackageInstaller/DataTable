using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufTriggerEventByUseItemCountOnStage : TearlessGateBufTriggerable
{
	public TearlessGateBufTriggerEventByUseItemCountOnStage(int _1, IGamePlayerTearlessGateEnv _1, ITearlessGateBufOwner _1)
		: base(_1, _1, _1)
	{
	}

	public override bool _0024epe()
	{
		if (!base._0024epe())
		{
			return false;
		}
		if (!_0024xMc())
		{
			return false;
		}
		int num = _0024WMc();
		if (num == 0)
		{
			return false;
		}
		return num % _0024VMc() == 0;
	}

	protected override void _0024cpe()
	{
		m_env._0024Foe(_0024Zmc(), _0024wMc());
	}

	private int _0024VMc()
	{
		return Config.P2;
	}

	private int _0024wMc()
	{
		return Config.P3;
	}

	private int _0024WMc()
	{
		ConfigDataTearlessGateItemGroupInfo configDataTearlessGateItemGroupInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataTearlessGateItemGroupInfo(Config.P1);
		if (configDataTearlessGateItemGroupInfo == null)
		{
			return 0;
		}
		int num = 0;
		foreach (int item in configDataTearlessGateItemGroupInfo.Items)
		{
			num += m_env._0024hoe(TearlessGateStatType.UseItem, item);
		}
		return num;
	}

	private bool _0024xMc()
	{
		int item = m_env._0024Coe();
		return ConfigDataHelper.ConfigDataLoader.GetConfigDataTearlessGateItemGroupInfo(Config.P1)?.Items.Contains(item) ?? false;
	}
}
