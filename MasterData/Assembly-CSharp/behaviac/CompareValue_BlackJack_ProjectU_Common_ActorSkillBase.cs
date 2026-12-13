using BlackJack.ProjectU.Common;

namespace behaviac;

public class CompareValue_BlackJack_ProjectU_Common_ActorSkillBase : ICompareValue<ActorSkillBase>
{
	public override bool _0024HTc(ActorSkillBase _1, ActorSkillBase _1)
	{
		return _1 == _1;
	}

	public override bool _0024iTc(ActorSkillBase _1, ActorSkillBase _1)
	{
		return !_0024HTc(_1, _1);
	}
}
