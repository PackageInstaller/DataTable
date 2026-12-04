using CSnap.Core;

namespace CustomGamePlay;

public class DriftPlatformEventReliable : BaseReliableMsg
{
	public uint DpEntityId;

	public uint RoleEntityId;

	public EDriftPlatformEventNotifyType EventType;

	public override void OnReset()
	{
		DpEntityId = 0u;
		RoleEntityId = 0u;
		EventType = EDriftPlatformEventNotifyType.None;
	}
}
