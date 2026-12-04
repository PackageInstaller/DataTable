using CSnap.Core;

namespace CustomGamePlay;

public class RequestSwitchPOIReliable : BaseReliableMsg
{
	public uint triggerPOIID;

	public uint triggerExtendModeID;

	public int triggerMapGroupID;

	public uint curPOIID;

	public uint curExtendModeID;

	public override void OnReset()
	{
		triggerPOIID = 0u;
		triggerExtendModeID = 0u;
		triggerMapGroupID = 0;
		curPOIID = 0u;
		curExtendModeID = 0u;
	}
}
