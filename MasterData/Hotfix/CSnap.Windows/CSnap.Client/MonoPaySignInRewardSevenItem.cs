using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoPaySignInRewardSevenItem : UIMonoBase
{
	public GameObject goCanGet;

	public Image imgIcon;

	public UITextMeshPro txtDaySeven02;

	public UITextMeshPro txtDaySeven01;

	public UITextMeshPro txtItemName;

	public GameObject goLock;

	public GameObject goGetDone;

	public GameObject goTomorrowGet;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goCanGet = GetUIObjectByIndex<Transform>(0).gameObject;
		imgIcon = GetUIObjectByIndex<Image>(1);
		txtDaySeven02 = GetUIObjectByIndex<UITextMeshPro>(2);
		txtDaySeven01 = GetUIObjectByIndex<UITextMeshPro>(3);
		txtItemName = GetUIObjectByIndex<UITextMeshPro>(4);
		goLock = GetUIObjectByIndex<Transform>(5).gameObject;
		goGetDone = GetUIObjectByIndex<Transform>(6).gameObject;
		goTomorrowGet = GetUIObjectByIndex<Transform>(7).gameObject;
	}
}
