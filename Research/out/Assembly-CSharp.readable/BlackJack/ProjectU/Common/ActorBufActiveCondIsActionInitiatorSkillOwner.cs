using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondIsActionInitiatorSkillOwner : ActorBufActiveCondWithActionCtx
{
	public ActorBufActiveCondIsActionInitiatorSkillOwner(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (!base._0024clC(p1))
		{
			return false;
		}
		ActorSkillBase actionInitiatorActiveSkill = _0024tj().ActionInitiatorActiveSkill;
		if (actionInitiatorActiveSkill != null)
		{
			return actionInitiatorActiveSkill._0024WtC() == p1._0024al();
		}
		return false;
	}
}
