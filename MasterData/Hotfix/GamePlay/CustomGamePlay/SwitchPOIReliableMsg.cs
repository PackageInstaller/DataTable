using CSnap.Core;

namespace CustomGamePlay;

public class SwitchPOIReliableMsg : BaseReliableMsg
{
	public uint POIId;

	public uint ExtendModeId;

	public uint OldPOIId;

	public uint OldExtendModeId;

	public override void OnReset()
	{
		POIId = 0u;
		ExtendModeId = 0u;
		OldPOIId = 0u;
		ExtendModeId = 0u;
	}
}
