using CSnap.Core;

namespace CustomGamePlay;

public class OccupyModeDataReliableMsg : BaseReliableMsg
{
	public int OwnedTeamGroupId = -1;

	public int CompeteTeamGroupId = -1;

	public float ProgressUnlockTimeStamp;

	public float ProgressRollbackTimeStamp;

	public float NeedOverTime;

	public float StartOverTime;

	public float TeamVictoryProgress1;

	public float TeamVictoryProgress2;

	public override void OnReset()
	{
		OwnedTeamGroupId = -1;
		CompeteTeamGroupId = -1;
		ProgressUnlockTimeStamp = 0f;
		ProgressRollbackTimeStamp = 0f;
		NeedOverTime = 0f;
		StartOverTime = 0f;
		TeamVictoryProgress1 = 0f;
		TeamVictoryProgress2 = 0f;
	}
}
