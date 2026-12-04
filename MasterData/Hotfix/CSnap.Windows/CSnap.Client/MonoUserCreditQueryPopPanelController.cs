using UnityEngine;

namespace CSnap.Client;

public class MonoUserCreditQueryPopPanelController : UIMonoBase
{
	public Transform SimpleReturnBgBtnItem;

	public UITextMeshPro txtTitle;

	public Transform ComReturnBtnItem;

	public GameObject goCreditChange;

	public UIScrollView scrollList;

	public GameObject goEmpty;

	public override void RegisterUI()
	{
		base.RegisterUI();
		SimpleReturnBgBtnItem = GetUIObjectByIndex<Transform>(0);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(1);
		ComReturnBtnItem = GetUIObjectByIndex<Transform>(2);
		goCreditChange = GetUIObjectByIndex<Transform>(3).gameObject;
		scrollList = GetUIObjectByIndex<UIScrollView>(4);
		goEmpty = GetUIObjectByIndex<Transform>(5).gameObject;
	}
}
