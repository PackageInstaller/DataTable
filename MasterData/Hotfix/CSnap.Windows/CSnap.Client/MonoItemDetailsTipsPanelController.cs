using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoItemDetailsTipsPanelController : UIMonoBase
{
	public UIButton btnBg;

	public Transform transMain;

	public UITextMeshPro txtItemName;

	public GameObject goExDesc;

	public UITextMeshPro txtNumber;

	public UIButton btnGotoShow;

	public Image imgIcon;

	public GameObject goTitleItem;

	public UITextMeshPro txtBigDes;

	public UITextMeshPro txtItemDes;

	public GameObject goLine;

	public UIList_New listItemDetailsSourceItem;

	public UITextMeshPro txtDesc;

	public RectTransform rectTarget;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnBg = GetUIObjectByIndex<UIButton>(0);
		transMain = GetUIObjectByIndex<Transform>(1);
		txtItemName = GetUIObjectByIndex<UITextMeshPro>(2);
		goExDesc = GetUIObjectByIndex<Transform>(3).gameObject;
		txtNumber = GetUIObjectByIndex<UITextMeshPro>(4);
		btnGotoShow = GetUIObjectByIndex<UIButton>(5);
		imgIcon = GetUIObjectByIndex<Image>(6);
		goTitleItem = GetUIObjectByIndex<Transform>(7).gameObject;
		txtBigDes = GetUIObjectByIndex<UITextMeshPro>(11);
		txtItemDes = GetUIObjectByIndex<UITextMeshPro>(12);
		goLine = GetUIObjectByIndex<Transform>(13).gameObject;
		listItemDetailsSourceItem = GetUIObjectByIndex<UIList_New>(14);
		txtDesc = GetUIObjectByIndex<UITextMeshPro>(15);
		rectTarget = GetUIObjectByIndex<RectTransform>(23);
	}
}
