using UnityEngine;

namespace CSnap.Client;

public class MonoActivityMouldStoreTaskIItem : UIMonoBase
{
	public GameObject goEmpty;

	public UITextMeshPro txtTime;

	public Transform UIListViewTaskGroup;

	public GameObject goStore;

	public UIScrollView scrollStore;

	public GameObject goTask;

	public UIScrollView scrollTaskList;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goEmpty = GetUIObjectByIndex<Transform>(0).gameObject;
		txtTime = GetUIObjectByIndex<UITextMeshPro>(1);
		UIListViewTaskGroup = GetUIObjectByIndex<Transform>(2);
		goStore = GetUIObjectByIndex<Transform>(8).gameObject;
		scrollStore = GetUIObjectByIndex<UIScrollView>(9);
		goTask = GetUIObjectByIndex<Transform>(10).gameObject;
		scrollTaskList = GetUIObjectByIndex<UIScrollView>(11);
	}
}
