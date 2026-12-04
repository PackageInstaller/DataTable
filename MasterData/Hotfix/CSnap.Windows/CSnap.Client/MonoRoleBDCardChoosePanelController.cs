using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRoleBDCardChoosePanelController : UIMonoBase
{
	public UIButton btnClose;

	public RawImage rawimgRole;

	public UIList_New listBdCard;

	public Transform contentBtn;

	public Image imgLine1;

	public Image imgLine2;

	public UIButton btnConfirm;

	public GameObject goSwitch;

	public GameObject goEquip;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnClose = GetUIObjectByIndex<UIButton>(0);
		rawimgRole = GetUIObjectByIndex<RawImage>(1);
		listBdCard = GetUIObjectByIndex<UIList_New>(2);
		contentBtn = GetUIObjectByIndex<Transform>(11);
		imgLine1 = GetUIObjectByIndex<Image>(12);
		imgLine2 = GetUIObjectByIndex<Image>(13);
		btnConfirm = GetUIObjectByIndex<UIButton>(14);
		goSwitch = GetUIObjectByIndex<Transform>(15).gameObject;
		goEquip = GetUIObjectByIndex<Transform>(16).gameObject;
	}
}
