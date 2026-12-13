using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondIsInSkillCopyProcess : ActorBufActiveCondBase
{
	public ActorBufActiveCondIsInSkillCopyProcess(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		return _1._0024al()._0024SjC();
	}
}
