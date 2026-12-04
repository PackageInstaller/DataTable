using Entitas;

namespace CustomGamePlay;

public class LevelSpawnerDynamicData : IResetable
{
	public int ForceSetInstanceId = -1;

	public bool AutoActive;

	public float TransCostTime = -1f;

	public ECamp Camp = ECamp.kNeutral;

	public uint TeamId;

	public void Reset()
	{
		ForceSetInstanceId = -1;
		AutoActive = false;
		TransCostTime = -1f;
		Camp = ECamp.kNeutral;
		TeamId = 0u;
	}
}
