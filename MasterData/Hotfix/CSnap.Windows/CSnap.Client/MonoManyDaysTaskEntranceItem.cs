using UnityEngine;

namespace CSnap.Client;

public class MonoManyDaysTaskEntranceItem : UIMonoBase
{
	public UITextMeshPro txtTitle;

	public GameObject goRedDot;

	public GameObject goNew;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(0);
		goRedDot = GetUIObjectByIndex<Transform>(1).gameObject;
		goNew = GetUIObjectByIndex<Transform>(2).gameObject;
	}
}
