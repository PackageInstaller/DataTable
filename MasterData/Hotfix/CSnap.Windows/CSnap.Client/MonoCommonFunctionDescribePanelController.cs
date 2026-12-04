using UnityEngine;

namespace CSnap.Client;

public class MonoCommonFunctionDescribePanelController : UIMonoBase
{
	public Transform Root;

	public Transform SimpleReturnBgBtnItem;

	public UITextMeshPro txtTitle;

	public Transform ComReturnBtnItem;

	public GameObject goTopTab;

	public UISelectScrollView scrollTopTab;

	public Transform transUIScrollView;

	public UITextMeshPro txtContent;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		SimpleReturnBgBtnItem = GetUIObjectByIndex<Transform>(1);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(2);
		ComReturnBtnItem = GetUIObjectByIndex<Transform>(3);
		goTopTab = GetUIObjectByIndex<Transform>(4).gameObject;
		scrollTopTab = GetUIObjectByIndex<UISelectScrollView>(5);
		transUIScrollView = GetUIObjectByIndex<Transform>(6);
		txtContent = GetUIObjectByIndex<UITextMeshPro>(7);
	}
}
