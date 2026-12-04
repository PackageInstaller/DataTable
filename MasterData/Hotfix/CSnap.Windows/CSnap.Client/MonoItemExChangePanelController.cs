using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoItemExChangePanelController : UIMonoBase
{
	public Transform Root;

	public Transform SimpleReturnBgBtnItem;

	public UITextMeshPro txtTitle;

	public Transform ComReturnBtnItem;

	public UITextMeshPro txtItemNameLeft;

	public Transform ComItemLeft;

	public UITextMeshPro txtItemNameRight;

	public Transform ComItemRight;

	public GameObject goQuantitySelectorItem;

	public Transform QuantitySelectorItem;

	public UIButton btnCancel;

	public UITextMeshPro txtEnter;

	public Image imgIcon;

	public UIButton btnConfirm;

	public Transform transResource;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		SimpleReturnBgBtnItem = GetUIObjectByIndex<Transform>(1);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(2);
		ComReturnBtnItem = GetUIObjectByIndex<Transform>(3);
		txtItemNameLeft = GetUIObjectByIndex<UITextMeshPro>(4);
		ComItemLeft = GetUIObjectByIndex<Transform>(5);
		txtItemNameRight = GetUIObjectByIndex<UITextMeshPro>(20);
		ComItemRight = GetUIObjectByIndex<Transform>(21);
		goQuantitySelectorItem = GetUIObjectByIndex<Transform>(22).gameObject;
		QuantitySelectorItem = GetUIObjectByIndex<Transform>(23);
		btnCancel = GetUIObjectByIndex<UIButton>(29);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(30);
		imgIcon = GetUIObjectByIndex<Image>(31);
		btnConfirm = GetUIObjectByIndex<UIButton>(32);
		transResource = GetUIObjectByIndex<Transform>(33);
	}
}
