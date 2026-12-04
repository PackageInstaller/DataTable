namespace CSnap.Client;

public class MonoStoreLotteryRewardQualityItem : UIMonoBase
{
	public UITextMeshPro txtQualityDesc;

	public UIScrollView scrollReward;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtQualityDesc = GetUIObjectByIndex<UITextMeshPro>(0);
		scrollReward = GetUIObjectByIndex<UIScrollView>(1);
	}
}
