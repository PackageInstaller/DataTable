using UnityEngine;

namespace CSnap.Client;

public class MonoRoleDetailsScrollListItem : UIMonoBase
{
	public GameObject goFold;

	public UISelectScrollView scrollFoldList;

	public GameObject goExpand;

	public UISelectScrollView scrollExpandList;

	public UITextMeshPro txtListEmpty;

	public Transform transRoleDetailsFilter;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goFold = GetUIObjectByIndex<Transform>(0).gameObject;
		scrollFoldList = GetUIObjectByIndex<UISelectScrollView>(1);
		goExpand = GetUIObjectByIndex<Transform>(2).gameObject;
		scrollExpandList = GetUIObjectByIndex<UISelectScrollView>(3);
		txtListEmpty = GetUIObjectByIndex<UITextMeshPro>(4);
		transRoleDetailsFilter = GetUIObjectByIndex<Transform>(5);
	}
}
