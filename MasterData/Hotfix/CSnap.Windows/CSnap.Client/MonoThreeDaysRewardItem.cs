using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoThreeDaysRewardItem : UIMonoBase
{
	public GameObject goComItem;

	public UITextMeshPro txtItemName;

	public UITextMeshPro txtItemStatus;

	public UIButton btnReceiveReward;

	public UITextMeshPro txtItemBtn;

	public Image imgReceivedMask;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goComItem = GetUIObjectByIndex<Transform>(0).gameObject;
		txtItemName = GetUIObjectByIndex<UITextMeshPro>(15);
		txtItemStatus = GetUIObjectByIndex<UITextMeshPro>(16);
		btnReceiveReward = GetUIObjectByIndex<UIButton>(17);
		txtItemBtn = GetUIObjectByIndex<UITextMeshPro>(18);
		imgReceivedMask = GetUIObjectByIndex<Image>(19);
	}
}
