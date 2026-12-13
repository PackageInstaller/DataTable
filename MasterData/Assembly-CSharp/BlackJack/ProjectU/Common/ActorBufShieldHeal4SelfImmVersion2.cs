using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufShieldHeal4SelfImmVersion2 : ActorBufShieldHeal4Self
{
	public ActorBufShieldHeal4SelfImmVersion2(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override void _0024mFC(BattleActorChar _1)
	{
		base._0024mFC(_1);
		_0024WFC();
	}

	protected override void _0024LFC()
	{
		int num = _0024xR();
		if (num != 3)
		{
			base._0024LFC();
		}
		int num2 = _0024XR();
		ActorBufTriggerHelper._0024hU(m_owner, num, num2);
	}

	public int _0024xR()
	{
		return m_confInfo.FuncParams.get_Item(10);
	}

	public int _0024XR()
	{
		return m_confInfo.FuncParams.get_Item(11);
	}
}
