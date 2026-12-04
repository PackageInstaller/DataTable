using UnityEngine;

namespace CSnap.Client;

public class MonoRoleDetailsTagItem : UIMonoBase
{
	public UITextMeshPro txtTitle;

	public UIToggleEx toggleTag;

	public Transform transRoleDetailsItem;

	public UITextMeshPro txtDesc;

	public override void RegisterUI()
	{
		base.RegisterUI();
		toggleTag = GetUIObjectByIndex<UIToggleEx>(0);
		transRoleDetailsItem = GetUIObjectByIndex<Transform>(1);
		txtDesc = GetUIObjectByIndex<UITextMeshPro>(2);
	}
}
