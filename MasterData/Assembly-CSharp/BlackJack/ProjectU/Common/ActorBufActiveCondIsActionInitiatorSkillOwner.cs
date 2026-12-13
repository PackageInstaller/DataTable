using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondIsActionInitiatorSkillOwner : ActorBufActiveCondWithActionCtx
{
	public ActorBufActiveCondIsActionInitiatorSkillOwner(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		if (!base._0024EkC(_1))
		{
			return false;
		}
		ActorSkillBase actionInitiatorActiveSkill = _0024tj().ActionInitiatorActiveSkill;
		if (actionInitiatorActiveSkill != null)
		{
			return actionInitiatorActiveSkill._0024ysC() == _1._0024al();
		}
		return false;
	}
}
