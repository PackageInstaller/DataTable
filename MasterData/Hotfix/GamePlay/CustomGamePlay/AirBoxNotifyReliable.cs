using CSnap.Core;

namespace CustomGamePlay;

public class AirBoxNotifyReliable : BaseReliableMsg
{
	public EAirBoxNotifyType NotifyType;

	public int GroupId;

	public VersionList<ForceAirBoxData> ForceDatalist = new VersionList<ForceAirBoxData>();

	public override void OnReset()
	{
		GroupId = 0;
		NotifyType = EAirBoxNotifyType.None;
		ForceDatalist.Clear();
	}
}
