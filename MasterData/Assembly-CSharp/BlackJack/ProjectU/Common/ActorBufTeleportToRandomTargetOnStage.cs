using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufTeleportToRandomTargetOnStage : ActorBufTeleportToRandomTargetBase
{
	public ActorBufTeleportToRandomTargetOnStage(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public override bool _0024MLC()
	{
		if (m_confInfo.ActiveBattleStageType == BattleStageType.BattleStageType_AfterActionExec)
		{
			return true;
		}
		return false;
	}
}
