using CSnap.Core;

namespace CustomGamePlay;

public class BoundaryListenerChangeS2CReliable : BaseReliableMsg
{
	public EInBoundaryListenerTeam InBoundaryTeamType;

	public VersionList<uint> InBoundaryChangeList = new VersionList<uint>();

	public override void OnReset()
	{
		InBoundaryChangeList.Clear();
	}
}
