using BlackJack.ProjectU.Common;

namespace behaviac;

public class CompareValue_BlackJack_ProjectU_Common_ActorSkillBase : ICompareValue<ActorSkillBase>
{
	public override bool _0024YYc(ActorSkillBase p1, ActorSkillBase p2)
	{
		return p1 == p2;
	}

	public override bool _0024zYc(ActorSkillBase p1, ActorSkillBase p2)
	{
		return !_0024YYc(p1, p2);
	}
}
