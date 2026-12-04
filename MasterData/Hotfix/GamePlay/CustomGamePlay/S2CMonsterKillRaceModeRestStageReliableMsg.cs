using CSnap.Core;

namespace CustomGamePlay;

public class S2CMonsterKillRaceModeRestStageReliableMsg : BaseReliableMsg
{
	public float CurrentUseTime;

	public float TotalTime;

	public float RestTimeInterval;

	public float FinishTime;

	public override void OnReset()
	{
		CurrentUseTime = 0f;
		TotalTime = 0f;
		RestTimeInterval = 0f;
		FinishTime = 0f;
	}
}
