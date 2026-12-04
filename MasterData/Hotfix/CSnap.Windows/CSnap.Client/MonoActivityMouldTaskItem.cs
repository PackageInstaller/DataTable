using UnityEngine;

namespace CSnap.Client;

public class MonoActivityMouldTaskItem : UIMonoBase
{
	public GameObject goEmpty;

	public UITextMeshPro txtTime;

	public UIList_New listTaskGroup;

	public UIScrollView scrollTaskList;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goEmpty = GetUIObjectByIndex<Transform>(0).gameObject;
		txtTime = GetUIObjectByIndex<UITextMeshPro>(1);
		listTaskGroup = GetUIObjectByIndex<UIList_New>(2);
		scrollTaskList = GetUIObjectByIndex<UIScrollView>(6);
	}
}
