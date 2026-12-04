using UnityEngine.UI;

namespace CSnap.Client;

public class MonoThreeDaysRewardNewItem : UIMonoBase
{
	public UIScrollView scrollReward;

	public UITextMeshPro txtItemStatus;

	public UIButton btnReceiveReward;

	public UITextMeshPro txtItemBtn;

	public Image imgReceivedMask;

	public override void RegisterUI()
	{
		base.RegisterUI();
		scrollReward = GetUIObjectByIndex<UIScrollView>(0);
		txtItemStatus = GetUIObjectByIndex<UITextMeshPro>(1);
		btnReceiveReward = GetUIObjectByIndex<UIButton>(2);
		txtItemBtn = GetUIObjectByIndex<UITextMeshPro>(3);
		imgReceivedMask = GetUIObjectByIndex<Image>(4);
	}
}
