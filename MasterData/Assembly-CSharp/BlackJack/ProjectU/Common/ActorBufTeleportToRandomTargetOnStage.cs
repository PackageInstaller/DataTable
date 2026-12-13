using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufTeleportToRandomTargetOnStage : ActorBufTeleportToRandomTargetBase
{
	public ActorBufTeleportToRandomTargetOnStage(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override bool _0024pKC()
	{
		if (m_confInfo.ActiveBattleStageType == BattleStageType.BattleStageType_AfterActionExec)
		{
			return true;
		}
		return false;
	}
}
