using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class ActorBufAddEnergy4MyFaBaoSkillImm : ActorBufTriggerable
{
	public ActorBufAddEnergy4MyFaBaoSkillImm(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024LFC()
	{
		BattleTeamBase battleTeamBase = m_owner._0024KbC();
		int num = _0024kJ();
		if (num > 0)
		{
			battleTeamBase._0024XPC(num);
		}
		else
		{
			battleTeamBase._0024WPC(-num);
		}
	}

	public override void _0024mFC(BattleActorChar _1)
	{
		base._0024mFC(_1);
		_0024WFC();
	}

	private int _0024kJ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
