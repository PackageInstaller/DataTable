using UnityEngine;

namespace CSnap.Client;

public class MonoComDropdownItem : UIMonoBase
{
	public UITextMeshPro txtTitle;

	public GameObject goUp;

	public GameObject goArrow;

	public Transform transOptions;

	public UIList_New listBox;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(0);
		goUp = GetUIObjectByIndex<Transform>(1).gameObject;
		goArrow = GetUIObjectByIndex<Transform>(2).gameObject;
		transOptions = GetUIObjectByIndex<Transform>(3);
		listBox = GetUIObjectByIndex<UIList_New>(4);
	}
}
