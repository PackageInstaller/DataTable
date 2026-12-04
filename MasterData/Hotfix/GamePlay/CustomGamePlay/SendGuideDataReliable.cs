using CSnap.Core;

namespace CustomGamePlay;

public class SendGuideDataReliable : BaseReliableMsg
{
	public int CurrentGuideId;

	public VersionList<int> GuideCompleteList = new VersionList<int>();

	public override void OnReset()
	{
		CurrentGuideId = 0;
		GuideCompleteList.Clear();
	}
}
