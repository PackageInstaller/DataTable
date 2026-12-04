using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoExchangeGotoRechargePanelController : UIMonoBase
{
	public Transform Root;

	public Transform SimpleReturnBgBtnItem;

	public UITextMeshPro txtTitle;

	public Transform ComReturnBtnItem;

	public UITextMeshPro txtContent;

	public Transform ComPayItem;

	public UIButton btnCancel;

	public UITextMeshPro txtEnter;

	public Image imgIcon;

	public UIButton btnConfirm;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		SimpleReturnBgBtnItem = GetUIObjectByIndex<Transform>(1);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(2);
		ComReturnBtnItem = GetUIObjectByIndex<Transform>(3);
		txtContent = GetUIObjectByIndex<UITextMeshPro>(4);
		ComPayItem = GetUIObjectByIndex<Transform>(5);
		btnCancel = GetUIObjectByIndex<UIButton>(26);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(27);
		imgIcon = GetUIObjectByIndex<Image>(28);
		btnConfirm = GetUIObjectByIndex<UIButton>(29);
	}
}
