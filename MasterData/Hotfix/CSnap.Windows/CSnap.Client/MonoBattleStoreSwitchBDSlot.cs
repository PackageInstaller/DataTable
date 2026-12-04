using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBattleStoreSwitchBDSlot : UIMonoBase
{
	public GameObject goBd;

	public Transform Root;

	public Image imgQualityBg;

	public Image imgQuality;

	public Image imgIcon;

	public Image imgBg;

	public UITextMeshPro txtName;

	public GameObject goSelect;

	public UIList_New listTag;

	public UIButton btnSwitch;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goBd = GetUIObjectByIndex<Transform>(0).gameObject;
		Root = GetUIObjectByIndex<Transform>(1);
		imgQualityBg = GetUIObjectByIndex<Image>(2);
		imgQuality = GetUIObjectByIndex<Image>(3);
		imgIcon = GetUIObjectByIndex<Image>(4);
		imgBg = GetUIObjectByIndex<Image>(5);
		txtName = GetUIObjectByIndex<UITextMeshPro>(6);
		goSelect = GetUIObjectByIndex<Transform>(7).gameObject;
		listTag = GetUIObjectByIndex<UIList_New>(8);
		btnSwitch = GetUIObjectByIndex<UIButton>(9);
	}
}
