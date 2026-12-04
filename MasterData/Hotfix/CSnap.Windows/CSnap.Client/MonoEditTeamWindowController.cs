using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoEditTeamWindowController : UIMonoBase
{
	public Transform groupRolelabel;

	public Transform RoleDetailsFilter;

	public Transform RoleDetailsSort;

	public UISelectScrollView scrollListRetract;

	public UIButton btnConfirm;

	public UITextMeshPro txtConfirmEnter;

	public GameObject goAlready;

	public UITextMeshPro txtFull;

	public GameObject goRole;

	public Transform transDetails;

	public UIButton btnTypeIcon;

	public Image imgTypeIcon;

	public UITextMeshPro txtName;

	public UIButton btnCheck;

	public UITextMeshPro txtEnter;

	public UITextMeshPro txtCareer;

	public Transform transComTitleBar;

	public override void RegisterUI()
	{
		base.RegisterUI();
		groupRolelabel = GetUIObjectByIndex<Transform>(0);
		RoleDetailsFilter = GetUIObjectByIndex<Transform>(1);
		RoleDetailsSort = GetUIObjectByIndex<Transform>(11);
		scrollListRetract = GetUIObjectByIndex<UISelectScrollView>(16);
		btnConfirm = GetUIObjectByIndex<UIButton>(17);
		txtConfirmEnter = GetUIObjectByIndex<UITextMeshPro>(18);
		goAlready = GetUIObjectByIndex<Transform>(19).gameObject;
		txtFull = GetUIObjectByIndex<UITextMeshPro>(20);
		goRole = GetUIObjectByIndex<Transform>(21).gameObject;
		transDetails = GetUIObjectByIndex<Transform>(22);
		btnTypeIcon = GetUIObjectByIndex<UIButton>(23);
		imgTypeIcon = GetUIObjectByIndex<Image>(24);
		txtName = GetUIObjectByIndex<UITextMeshPro>(25);
		btnCheck = GetUIObjectByIndex<UIButton>(26);
		txtEnter = UIMonoBase.FindUIObjectPath<UITextMeshPro>(transform, "#go_Role/#trans_details/grp_Btn/#btn_check/Root/#txt_Enter");
		txtCareer = GetUIObjectByIndex<UITextMeshPro>(27);
		transComTitleBar = GetUIObjectByIndex<Transform>(28);
	}
}
