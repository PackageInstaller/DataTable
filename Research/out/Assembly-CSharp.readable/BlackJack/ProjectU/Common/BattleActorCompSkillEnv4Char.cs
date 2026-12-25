namespace BlackJack.ProjectU.Common;

public class BattleActorCompSkillEnv4Char : BattleActorCompSkillEnv, IBattleActorCompSkillEnv4Char, IBattleActorCompSkillEnv, ISkillEnv, IBattleActorComp, ICommonActorComp
{
	private IBattleActorCompSkill4Char _0024Nn;

	public BattleActorCompSkillEnv4Char(IBattleActorCompOwner p1)
		: base(p1)
	{
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		_0024Nn = ((IBattleActorCharCompOwner)m_owner)._0024ltC();
		return true;
	}
}
