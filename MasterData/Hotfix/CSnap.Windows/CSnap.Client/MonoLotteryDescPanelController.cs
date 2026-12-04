using UnityEngine;

namespace CSnap.Client;

public class MonoLotteryDescPanelController : UIMonoBase
{
	public Transform SimpleReturnBgBtnItem;

	public UITextMeshPro txtTitle;

	public Transform ComReturnBtnItem;

	public GameObject goTopTab;

	public UISelectScrollView scrollTopTab;

	public UIScrollView scrollProbability;

	public GameObject goScrollDesc;

	public UITextMeshPro txtContent;

	public override void RegisterUI()
	{
		base.RegisterUI();
		SimpleReturnBgBtnItem = GetUIObjectByIndex<Transform>(0);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(1);
		ComReturnBtnItem = GetUIObjectByIndex<Transform>(2);
		goTopTab = GetUIObjectByIndex<Transform>(3).gameObject;
		scrollTopTab = GetUIObjectByIndex<UISelectScrollView>(4);
		scrollProbability = GetUIObjectByIndex<UIScrollView>(5);
		goScrollDesc = GetUIObjectByIndex<Transform>(6).gameObject;
		txtContent = GetUIObjectByIndex<UITextMeshPro>(7);
	}
}
