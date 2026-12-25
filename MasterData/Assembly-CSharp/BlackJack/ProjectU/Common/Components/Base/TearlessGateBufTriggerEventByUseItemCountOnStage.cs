using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class TearlessGateBufTriggerEventByUseItemCountOnStage : TearlessGateBufTriggerable
{
	public TearlessGateBufTriggerEventByUseItemCountOnStage(int p1, IGamePlayerTearlessGateEnv p2, ITearlessGateBufOwner p3)
		: base(p1, p2, p3)
	{
	}

	public override bool _0024tqe()
	{
		if (!base._0024tqe())
		{
			return false;
		}
		if (!_0024lNc())
		{
			return false;
		}
		int num = _0024KNc();
		if (num == 0)
		{
			return false;
		}
		return num % _0024JNc() == 0;
	}

	protected override void _0024rqe()
	{
		m_env._0024Upe(_0024Nnc(), _0024kNc());
	}

	private int _0024JNc()
	{
		return Config.P2;
	}

	private int _0024kNc()
	{
		return Config.P3;
	}

	private int _0024KNc()
	{
		ConfigDataTearlessGateItemGroupInfo configDataTearlessGateItemGroupInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataTearlessGateItemGroupInfo(Config.P1);
		if (configDataTearlessGateItemGroupInfo == null)
		{
			return 0;
		}
		int num = 0;
		foreach (int item in configDataTearlessGateItemGroupInfo.Items)
		{
			num += m_env._0024wpe(TearlessGateStatType.UseItem, item);
		}
		return num;
	}

	private bool _0024lNc()
	{
		int item = m_env._0024Rpe();
		return ConfigDataHelper.ConfigDataLoader.GetConfigDataTearlessGateItemGroupInfo(Config.P1)?.Items.Contains(item) ?? false;
	}
}
