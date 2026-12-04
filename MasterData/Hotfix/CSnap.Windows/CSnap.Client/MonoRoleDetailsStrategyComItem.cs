using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRoleDetailsStrategyComItem : UIMonoBase
{
	public Transform ComItem;

	public Image imgQualityBg;

	public Image imgItem;

	public GameObject goNum;

	public UITextMeshPro txtNumber;

	public GameObject goFavorTag;

	public GameObject goLocked;

	public GameObject goSelecting;

	public GameObject goSelect;

	public UITextMeshPro txtSelectNum;

	public UIButton btnRemove;

	public GameObject goRemoveLocked;

	public UIButton btnAdd;

	public GameObject goAddLocked;

	public override void RegisterUI()
	{
		base.RegisterUI();
		ComItem = GetUIObjectByIndex<Transform>(0);
		imgQualityBg = GetUIObjectByIndex<Image>(1);
		imgItem = GetUIObjectByIndex<Image>(2);
		goNum = GetUIObjectByIndex<Transform>(3).gameObject;
		txtNumber = GetUIObjectByIndex<UITextMeshPro>(4);
		goFavorTag = GetUIObjectByIndex<Transform>(5).gameObject;
		goLocked = GetUIObjectByIndex<Transform>(6).gameObject;
		goSelecting = GetUIObjectByIndex<Transform>(7).gameObject;
		goSelect = GetUIObjectByIndex<Transform>(8).gameObject;
		txtSelectNum = GetUIObjectByIndex<UITextMeshPro>(9);
		btnRemove = GetUIObjectByIndex<UIButton>(10);
		goRemoveLocked = GetUIObjectByIndex<Transform>(11).gameObject;
		btnAdd = GetUIObjectByIndex<UIButton>(12);
		goAddLocked = GetUIObjectByIndex<Transform>(13).gameObject;
	}
}
