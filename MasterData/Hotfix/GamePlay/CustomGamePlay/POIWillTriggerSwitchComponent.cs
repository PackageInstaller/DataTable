using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class POIWillTriggerSwitchComponent : BaseComponent
{
	public bool isSwitchPOI;

	public uint willTriggerPOIID;

	public uint willExtendModeID;

	public uint OldPOIID;

	public uint OldExtendModeID;

	public override void OnReset()
	{
		isSwitchPOI = false;
		willTriggerPOIID = 0u;
		willExtendModeID = 0u;
		OldPOIID = 0u;
		OldExtendModeID = 0u;
	}
}
