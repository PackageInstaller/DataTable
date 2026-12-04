using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoPaySignInRewardItem : UIMonoBase
{
	public GameObject goCanGet;

	public UITextMeshPro txtDay;

	public Image imgIcon;

	public UITextMeshPro txtItemNum;

	public UITextMeshPro txtItemName;

	public GameObject goGetHint;

	public GameObject goLock;

	public GameObject goGetDone;

	public GameObject goTomorrowGet;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goCanGet = GetUIObjectByIndex<Transform>(0).gameObject;
		txtDay = GetUIObjectByIndex<UITextMeshPro>(1);
		imgIcon = GetUIObjectByIndex<Image>(2);
		txtItemNum = GetUIObjectByIndex<UITextMeshPro>(3);
		txtItemName = GetUIObjectByIndex<UITextMeshPro>(4);
		goGetHint = GetUIObjectByIndex<Transform>(5).gameObject;
		goLock = GetUIObjectByIndex<Transform>(6).gameObject;
		goGetDone = GetUIObjectByIndex<Transform>(7).gameObject;
		goTomorrowGet = GetUIObjectByIndex<Transform>(8).gameObject;
	}
}
