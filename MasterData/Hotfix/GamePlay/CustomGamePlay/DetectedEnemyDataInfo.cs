using Entitas;

namespace CustomGamePlay;

public class DetectedEnemyDataInfo : IResetable
{
	public uint CasterId;

	public float TimePassed;

	public float Duration;

	public bool bIsNeedRemove;

	public void Reset()
	{
		CasterId = 0u;
		TimePassed = 0f;
		Duration = 0f;
		bIsNeedRemove = false;
	}
}
