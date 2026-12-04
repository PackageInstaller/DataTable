using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBattleStoreNormalBDSlotItem : UIMonoBase
{
	public GameObject goEmpty;

	public Image imgEmpyIconBg;

	public GameObject goNormal;

	public Image imgQualityBg;

	public Image imgQuality;

	public Image imgIcon;

	public Image imgBg;

	public UITextMeshPro txtName;

	public CanvasGroup canvasGroupSelect;

	public Transform FxGroup;

	public Transform FxGroupDisappear;

	public GameObject goBuy;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goEmpty = GetUIObjectByIndex<Transform>(0).gameObject;
		imgEmpyIconBg = GetUIObjectByIndex<Image>(1);
		goNormal = GetUIObjectByIndex<Transform>(2).gameObject;
		imgQualityBg = GetUIObjectByIndex<Image>(3);
		imgQuality = GetUIObjectByIndex<Image>(4);
		imgIcon = GetUIObjectByIndex<Image>(5);
		imgBg = GetUIObjectByIndex<Image>(6);
		txtName = GetUIObjectByIndex<UITextMeshPro>(7);
		canvasGroupSelect = GetUIObjectByIndex<CanvasGroup>(8);
		FxGroup = GetUIObjectByIndex<Transform>(9);
		FxGroupDisappear = GetUIObjectByIndex<Transform>(10);
		goBuy = GetUIObjectByIndex<Transform>(11).gameObject;
	}
}
