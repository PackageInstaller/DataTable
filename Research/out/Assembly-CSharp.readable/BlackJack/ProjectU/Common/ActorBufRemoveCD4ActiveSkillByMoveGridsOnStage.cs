using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufRemoveCD4ActiveSkillByMoveGridsOnStage : ActorBufRemoveCD4ActiveSkillBySkillTypeVersion2
{
	public ActorBufRemoveCD4ActiveSkillByMoveGridsOnStage(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public override int _0024IlC()
	{
		return m_owner._0024AkC();
	}
}
