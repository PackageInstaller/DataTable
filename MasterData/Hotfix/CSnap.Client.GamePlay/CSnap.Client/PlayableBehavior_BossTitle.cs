using CSnap.Core;

namespace CSnap.Client;

public class PlayableBehavior_BossTitle : PlayableBehaviorBase
{
	public PlayableAsset_BossTitle_Params Params;

	protected override void OnTrigger()
	{
		base.OnTrigger();
		BossTimelineTitlePanelData param = new BossTimelineTitlePanelData
		{
			BossNameLanguageID = Params.BossNameLanguageID,
			BossDescLanguageID = Params.BossDescLanguageID,
			TimeToShowSkip = Params.TimeToShowSkip,
			TotalTime = TotalTime
		};
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BossTimelineTitlePanelController", param);
	}

	protected override void OnFinish()
	{
		base.OnFinish();
		MonoSingleton<UIViewManager>.Instance.CloseScreen("BossTimelineTitlePanelController");
	}
}
