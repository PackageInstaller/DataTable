using UnityEngine;

namespace CSnap.Client;

public class MonoStoreLotteryRulePanelController : UIMonoBase
{
	public Transform Root;

	public Transform SimpleReturnBgBtnItem;

	public UITextMeshPro txtTitle;

	public Transform ComReturnBtnItem;

	public GameObject goTopTab;

	public UISelectScrollView scrollTopTab;

	public GameObject goProbability;

	public UITextMeshPro txtProbability;

	public GameObject goDescribe;

	public UITextMeshPro txtDescribe;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		SimpleReturnBgBtnItem = GetUIObjectByIndex<Transform>(1);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(2);
		ComReturnBtnItem = GetUIObjectByIndex<Transform>(3);
		goTopTab = GetUIObjectByIndex<Transform>(4).gameObject;
		scrollTopTab = GetUIObjectByIndex<UISelectScrollView>(5);
		goProbability = GetUIObjectByIndex<Transform>(6).gameObject;
		txtProbability = GetUIObjectByIndex<UITextMeshPro>(7);
		goDescribe = GetUIObjectByIndex<Transform>(8).gameObject;
		txtDescribe = GetUIObjectByIndex<UITextMeshPro>(9);
	}
}
