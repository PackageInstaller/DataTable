using CSnap.Core;

namespace CustomGamePlay;

public class RestSpawnTransformReliableMsg : BaseReliableMsg
{
	public VersionList<ResetSpawnTransformStruct> Events = new VersionList<ResetSpawnTransformStruct>();

	public override void OnReset()
	{
		Events.Clear();
	}
}
