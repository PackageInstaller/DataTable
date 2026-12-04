using UnityEngine.UI;

namespace CSnap.Client;

public class MonoActiveRewardItem : UIMonoBase
{
	public Image imgBg;

	public Image imgHeadIcon;

	public UITextMeshPro txtNumSequence;

	public UITextMeshPro txtTargetDescript;

	public UITextMeshPro txtComplete;

	public UIList_New listReward;

	public UIButton btnReceive;

	public Image imgReceiveBg;

	public UITextMeshPro txtReceive;

	public Image imgNumBg;

	public Image imgNumBgDot;

	public UITextMeshPro txtTarget;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgBg = GetUIObjectByIndex<Image>(0);
		imgHeadIcon = GetUIObjectByIndex<Image>(1);
		txtNumSequence = GetUIObjectByIndex<UITextMeshPro>(2);
		txtTargetDescript = GetUIObjectByIndex<UITextMeshPro>(3);
		txtComplete = GetUIObjectByIndex<UITextMeshPro>(4);
		listReward = GetUIObjectByIndex<UIList_New>(5);
		btnReceive = GetUIObjectByIndex<UIButton>(21);
		imgReceiveBg = GetUIObjectByIndex<Image>(22);
		txtReceive = GetUIObjectByIndex<UITextMeshPro>(23);
		imgNumBg = GetUIObjectByIndex<Image>(24);
		imgNumBgDot = GetUIObjectByIndex<Image>(25);
		txtTarget = GetUIObjectByIndex<UITextMeshPro>(26);
	}
}
