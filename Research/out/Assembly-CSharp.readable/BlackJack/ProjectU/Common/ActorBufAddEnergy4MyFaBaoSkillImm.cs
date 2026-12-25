using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class ActorBufAddEnergy4MyFaBaoSkillImm : ActorBufTriggerable
{
	public ActorBufAddEnergy4MyFaBaoSkillImm(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		BattleTeamBase battleTeamBase = m_owner._0024cGC();
		int num = _0024kJ();
		if (num > 0)
		{
			battleTeamBase._0024VvC(num);
		}
		else
		{
			battleTeamBase._0024UvC(-num);
		}
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		_0024QlC();
	}

	private int _0024kJ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
