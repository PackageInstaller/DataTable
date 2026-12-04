using CSnap.Core;

namespace CustomGamePlay;

public class S2CMonsterKillRaceModeBattleStageReliableMsg : BaseReliableMsg
{
	public int CurrentRound;

	public long LevelMissionId;

	public float StartTime;

	public float FinishTime;

	public override void OnReset()
	{
		CurrentRound = 0;
		LevelMissionId = 0L;
		StartTime = 0f;
		FinishTime = 0f;
	}
}
