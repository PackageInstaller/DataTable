using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoUserCreditItem : UIMonoBase
{
	public Image imgLine;

	public GameObject goLevelLow;

	public UITextMeshPro txtLevelLow;

	public GameObject goLevelGood;

	public UITextMeshPro txtLevelGood;

	public Transform transRewardItemList;

	public Transform transComItem;

	public GameObject goLow;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgLine = GetUIObjectByIndex<Image>(0);
		goLevelLow = GetUIObjectByIndex<Transform>(1).gameObject;
		txtLevelLow = GetUIObjectByIndex<UITextMeshPro>(2);
		goLevelGood = GetUIObjectByIndex<Transform>(3).gameObject;
		txtLevelGood = GetUIObjectByIndex<UITextMeshPro>(4);
		transRewardItemList = GetUIObjectByIndex<Transform>(5);
		transComItem = GetUIObjectByIndex<Transform>(6);
		goLow = GetUIObjectByIndex<Transform>(25).gameObject;
	}
}
