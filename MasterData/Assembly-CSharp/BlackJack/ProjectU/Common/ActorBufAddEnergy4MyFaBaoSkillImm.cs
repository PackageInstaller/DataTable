using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class ActorBufAddEnergy4MyFaBaoSkillImm : ActorBufTriggerable
{
	public ActorBufAddEnergy4MyFaBaoSkillImm(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024ikC()
	{
		BattleTeamBase battleTeamBase = m_owner._0024GFC();
		int num = _0024kJ();
		if (num > 0)
		{
			battleTeamBase._0024vuC(num);
		}
		else
		{
			battleTeamBase._0024uuC(-num);
		}
	}

	public override void _0024IkC(BattleActorChar _1)
	{
		base._0024IkC(_1);
		_0024tkC();
	}

	private int _0024kJ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
