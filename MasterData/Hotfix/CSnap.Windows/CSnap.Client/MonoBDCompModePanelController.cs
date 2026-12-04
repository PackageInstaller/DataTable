using UnityEngine;

namespace CSnap.Client;

public class MonoBDCompModePanelController : UIMonoBase
{
	public UISelectScrollView scrollList;

	public GameObject goSuitCore;

	public UIButton btnDetail;

	public UIList_New listRoleSuit;

	public UIButton btnSuitPlan;

	public UIButton btnFilter;

	public UITextMeshPro txtEnter;

	public UISelectScrollView scrollDetails;

	public Transform transSelectDetail;

	public override void RegisterUI()
	{
		base.RegisterUI();
		scrollList = GetUIObjectByIndex<UISelectScrollView>(0);
		goSuitCore = GetUIObjectByIndex<Transform>(1).gameObject;
		btnDetail = GetUIObjectByIndex<UIButton>(2);
		listRoleSuit = GetUIObjectByIndex<UIList_New>(3);
		btnSuitPlan = GetUIObjectByIndex<UIButton>(5);
		btnFilter = GetUIObjectByIndex<UIButton>(6);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(7);
		scrollDetails = GetUIObjectByIndex<UISelectScrollView>(8);
		transSelectDetail = GetUIObjectByIndex<Transform>(9);
	}
}
