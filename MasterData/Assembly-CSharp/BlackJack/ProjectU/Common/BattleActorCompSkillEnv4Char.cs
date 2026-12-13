namespace BlackJack.ProjectU.Common;

public class BattleActorCompSkillEnv4Char : BattleActorCompSkillEnv, IBattleActorCompSkillEnv4Char, IBattleActorCompSkillEnv, ISkillEnv, IBattleActorComp, ICommonActorComp
{
	private IBattleActorCompSkill4Char _0024nn;

	public BattleActorCompSkillEnv4Char(IBattleActorCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		_0024nn = ((IBattleActorCharCompOwner)m_owner)._0024PNC();
		return true;
	}
}
