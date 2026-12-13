namespace BlackJack.ProjectU.Common;

public class BattleActorCompSkillEnv4Char : BattleActorCompSkillEnv, IBattleActorCompSkillEnv4Char, IBattleActorCompSkillEnv, ISkillEnv, IBattleActorComp, ICommonActorComp
{
	private IBattleActorCompSkill4Char _0024In;

	public BattleActorCompSkillEnv4Char(IBattleActorCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		_0024In = ((IBattleActorCharCompOwner)m_owner)._0024MsC();
		return true;
	}
}
