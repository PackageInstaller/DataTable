using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoMatchSwitchModePanelController : UIMonoBase
{
	public Button btnBg;

	public UIButton btnBack;

	public UIDropDown dropdownFilterType;

	public Transform contentLayoutGroup;

	public UISelectScrollView scrollList;

	public Transform transCondition;

	public UIButton btnConfirm;

	public UITextMeshPro txtEnter;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnBg = GetUIObjectByIndex<Button>(0);
		btnBack = GetUIObjectByIndex<UIButton>(1);
		dropdownFilterType = GetUIObjectByIndex<UIDropDown>(2);
		contentLayoutGroup = GetUIObjectByIndex<Transform>(3);
		scrollList = GetUIObjectByIndex<UISelectScrollView>(4);
		transCondition = GetUIObjectByIndex<Transform>(5);
		btnConfirm = GetUIObjectByIndex<UIButton>(6);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(7);
	}
}
