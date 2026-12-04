using UnityEngine;

namespace CSnap.Client;

public class MonoFiringRangeSwitchRolePanelController : UIMonoBase
{
	public Transform RoleDetailsFilter;

	public Transform RoleDetailsSort;

	public UISelectScrollView scrollListRetract;

	public UIButton btnConfirm;

	public UITextMeshPro txtEnter;

	public override void RegisterUI()
	{
		base.RegisterUI();
		RoleDetailsFilter = GetUIObjectByIndex<Transform>(0);
		RoleDetailsSort = GetUIObjectByIndex<Transform>(10);
		scrollListRetract = GetUIObjectByIndex<UISelectScrollView>(15);
		btnConfirm = GetUIObjectByIndex<UIButton>(41);
		txtEnter = UIMonoBase.FindUIObjectPath<UITextMeshPro>(transform, "Root/grpScroll/grpBtn/#btn_confirm/root/#txt_Enter");
	}
}
