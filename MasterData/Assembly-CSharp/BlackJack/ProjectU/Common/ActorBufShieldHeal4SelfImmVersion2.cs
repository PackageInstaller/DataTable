using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufShieldHeal4SelfImmVersion2 : ActorBufShieldHeal4Self
{
	public ActorBufShieldHeal4SelfImmVersion2(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override void _0024IkC(BattleActorChar _1)
	{
		base._0024IkC(_1);
		_0024tkC();
	}

	protected override void _0024ikC()
	{
		int num = _0024WR();
		if (num != 3)
		{
			base._0024ikC();
		}
		int num2 = _0024xR();
		ActorBufTriggerHelper._0024GU(m_owner, num, num2);
	}

	public int _0024WR()
	{
		return m_confInfo.FuncParams.get_Item(10);
	}

	public int _0024xR()
	{
		return m_confInfo.FuncParams.get_Item(11);
	}
}
