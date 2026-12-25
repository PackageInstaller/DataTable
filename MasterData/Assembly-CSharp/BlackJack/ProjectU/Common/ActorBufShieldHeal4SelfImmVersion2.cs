using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufShieldHeal4SelfImmVersion2 : ActorBufShieldHeal4Self
{
	public ActorBufShieldHeal4SelfImmVersion2(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		_0024QlC();
	}

	protected override void _0024FlC()
	{
		int num = _0024XR();
		if (num != 3)
		{
			base._0024FlC();
		}
		int p = _0024yR();
		ActorBufTriggerHelper._0024iU(m_owner, num, p);
	}

	public int _0024XR()
	{
		return m_confInfo.FuncParams.get_Item(10);
	}

	public int _0024yR()
	{
		return m_confInfo.FuncParams.get_Item(11);
	}
}
