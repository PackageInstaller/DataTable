using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoItemConvertPanelController : UIMonoBase
{
	public Transform Root;

	public Transform SimpleReturnBgBtnItem;

	public UITextMeshPro txtTitle;

	public Transform ComReturnBtnItem;

	public ScrollRect scrollRewardList1;

	public Transform contentBeConvert;

	public ScrollRect scrollRewardList2;

	public Transform contenrConvert;

	public UIButton btnOK;

	public UITextMeshPro txtEnter;

	public Transform contentItemTemp;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		SimpleReturnBgBtnItem = GetUIObjectByIndex<Transform>(1);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(2);
		ComReturnBtnItem = GetUIObjectByIndex<Transform>(3);
		scrollRewardList1 = GetUIObjectByIndex<ScrollRect>(4);
		contentBeConvert = GetUIObjectByIndex<Transform>(5);
		scrollRewardList2 = GetUIObjectByIndex<ScrollRect>(6);
		contenrConvert = GetUIObjectByIndex<Transform>(7);
		btnOK = GetUIObjectByIndex<UIButton>(8);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(9);
		contentItemTemp = GetUIObjectByIndex<Transform>(10);
	}
}
