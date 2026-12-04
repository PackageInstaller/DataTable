using CSnap.Core;

namespace CustomGamePlay;

public class GuideNotifyReliable : BaseReliableMsg
{
	public ETeam TeamGroupId;

	public int GuideId;

	public int GuideStepId;

	public uint PlayerId;

	public override void OnReset()
	{
		TeamGroupId = ETeam.NoTeam;
		GuideId = 0;
		GuideStepId = 0;
		PlayerId = 0u;
	}
}
