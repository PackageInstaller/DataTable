using CSnap.Core;

namespace CustomGamePlay;

public class SendGuideTriggerIdReliable : BaseReliableMsg
{
	public int GuideId;

	public int GuideStepId;

	public VersionList<int> GuideDataList = new VersionList<int>();

	public override void OnReset()
	{
		GuideId = 0;
		GuideStepId = 0;
		GuideDataList.Clear();
	}
}
