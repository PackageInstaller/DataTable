using UnityEngine;

namespace CSnap.Client;

public class MonoUIBPTwoRewardItem : UIMonoBase
{
	public UITextMeshPro txtLv;

	public GameObject goNormalRewad;

	public Transform transNormalComItem;

	public GameObject goHighReward1;

	public Transform transHighComItem1;

	public GameObject goHighReward2;

	public Transform transHighComItem2;

	public GameObject goCanReceive;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtLv = GetUIObjectByIndex<UITextMeshPro>(0);
		goNormalRewad = GetUIObjectByIndex<Transform>(1).gameObject;
		transNormalComItem = GetUIObjectByIndex<Transform>(2);
		goHighReward1 = GetUIObjectByIndex<Transform>(19).gameObject;
		transHighComItem1 = GetUIObjectByIndex<Transform>(20);
		goHighReward2 = GetUIObjectByIndex<Transform>(21).gameObject;
		transHighComItem2 = GetUIObjectByIndex<Transform>(22);
		goCanReceive = GetUIObjectByIndex<Transform>(23).gameObject;
	}
}
