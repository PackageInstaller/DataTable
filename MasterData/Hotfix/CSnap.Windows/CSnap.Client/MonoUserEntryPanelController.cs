using UnityEngine;

namespace CSnap.Client;

public class MonoUserEntryPanelController : UIMonoBase
{
	public UISelectScrollView scrollEntry;

	public Transform transEntryCont;

	public GameObject goComUserEntryItem;

	public UITextMeshPro txtUserName;

	public Transform transAccountBtnItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		scrollEntry = GetUIObjectByIndex<UISelectScrollView>(0);
		transEntryCont = GetUIObjectByIndex<Transform>(1);
		goComUserEntryItem = GetUIObjectByIndex<Transform>(2).gameObject;
		txtUserName = GetUIObjectByIndex<UITextMeshPro>(5);
		transAccountBtnItem = GetUIObjectByIndex<Transform>(6);
	}
}
