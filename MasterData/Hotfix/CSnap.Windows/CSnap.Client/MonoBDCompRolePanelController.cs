using UnityEngine;

namespace CSnap.Client;

public class MonoBDCompRolePanelController : UIMonoBase
{
	public UISelectScrollView scrollList;

	public UISelectScrollView scrollTopTab;

	public UITextMeshPro txtSuitDes;

	public UISelectScrollView scrollBdSetTab;

	public UITextMeshPro txtTitleDes;

	public UISelectScrollView scrollDetails;

	public Transform BDComDetailItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		scrollList = GetUIObjectByIndex<UISelectScrollView>(0);
		scrollTopTab = GetUIObjectByIndex<UISelectScrollView>(1);
		txtSuitDes = GetUIObjectByIndex<UITextMeshPro>(2);
		scrollBdSetTab = GetUIObjectByIndex<UISelectScrollView>(3);
		txtTitleDes = GetUIObjectByIndex<UITextMeshPro>(4);
		scrollDetails = GetUIObjectByIndex<UISelectScrollView>(5);
		BDComDetailItem = GetUIObjectByIndex<Transform>(6);
	}
}
