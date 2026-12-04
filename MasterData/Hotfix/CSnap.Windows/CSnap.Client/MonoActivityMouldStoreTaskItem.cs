using UnityEngine;

namespace CSnap.Client;

public class MonoActivityMouldStoreTaskItem : UIMonoBase
{
	public UIList_New listTaskGroup;

	public GameObject goTask;

	public UIScrollView scrollTask;

	public GameObject goStore;

	public UIScrollView scrollStore;

	public override void RegisterUI()
	{
		base.RegisterUI();
		listTaskGroup = GetUIObjectByIndex<UIList_New>(0);
		goTask = GetUIObjectByIndex<Transform>(4).gameObject;
		scrollTask = GetUIObjectByIndex<UIScrollView>(5);
		goStore = GetUIObjectByIndex<Transform>(6).gameObject;
		scrollStore = GetUIObjectByIndex<UIScrollView>(7);
	}
}
