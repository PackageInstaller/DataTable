using Entitas;

namespace CustomGamePlay;

public struct AbilityTriggerInfo(uint targetEntityID, FAbilityActiveReasonParam param) : IResetable
{
	public uint TargetEntityID = targetEntityID;

	public FAbilityActiveReasonParam? ReasonParam = param;

	public void Reset()
	{
		TargetEntityID = 0u;
		ReasonParam = null;
	}
}
