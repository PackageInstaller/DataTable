using UnityEngine;

namespace CSnap.Client;

public class MonoActivityDaysTaskTabItem : UIMonoBase
{
	public GameObject goRootNormal;

	public UITextMeshPro txtName;

	public GameObject goRedDot;

	public GameObject goNewDot;

	public GameObject goCheck;

	public GameObject goLock;

	public GameObject goImage;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goRootNormal = GetUIObjectByIndex<Transform>(0).gameObject;
		txtName = GetUIObjectByIndex<UITextMeshPro>(1);
		goRedDot = GetUIObjectByIndex<Transform>(2).gameObject;
		goNewDot = GetUIObjectByIndex<Transform>(3).gameObject;
		goCheck = GetUIObjectByIndex<Transform>(4).gameObject;
		goLock = GetUIObjectByIndex<Transform>(5).gameObject;
		goImage = GetUIObjectByIndex<Transform>(6).gameObject;
	}
}
