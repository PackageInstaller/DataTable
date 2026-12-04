using UnityEngine;

namespace CSnap.Client;

public class MonoRoleDetailsTabListToggle : UIMonoBase
{
	public UITextMeshPro txtName;

	public Transform transNone;

	public Transform transComFrmRedDotItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtName = GetUIObjectByIndex<UITextMeshPro>(0);
		transNone = GetUIObjectByIndex<Transform>(1);
		transComFrmRedDotItem = GetUIObjectByIndex<Transform>(2);
	}
}
