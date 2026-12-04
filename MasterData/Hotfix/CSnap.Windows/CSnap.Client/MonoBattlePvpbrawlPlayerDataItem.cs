using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBattlePvpbrawlPlayerDataItem : UIMonoBase
{
	public GameObject goBattleRecordAvatarHeadItem;

	public Image imgAvatar;

	public GameObject goReport;

	public UIButton btnReport;

	public GameObject goEmpty;

	public GameObject goSelect;

	public Image imgBgLine;

	public GameObject goDeathTime;

	public UITextMeshPro txtDeathTime;

	public GameObject goName;

	public UITextMeshPro txtName;

	public GameObject goKDA;

	public UITextMeshPro txtKNum;

	public UITextMeshPro txtDNum;

	public UITextMeshPro txtANum;

	public UITextMeshPro txtGoldNum;

	public UITextMeshPro txtPushDuration;

	public UIList_New listBD;

	public GameObject goBullet;

	public GameObject goBulletEmpty;

	public UIButton btnBullet;

	public Image imgBulletIcon;

	public Image imgBulletFrm;

	public GameObject goBounty;

	public UITextMeshPro txtBounty;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goBattleRecordAvatarHeadItem = GetUIObjectByIndex<Transform>(0).gameObject;
		imgAvatar = GetUIObjectByIndex<Image>(1);
		goReport = GetUIObjectByIndex<Transform>(2).gameObject;
		btnReport = GetUIObjectByIndex<UIButton>(3);
		goEmpty = GetUIObjectByIndex<Transform>(4).gameObject;
		goSelect = GetUIObjectByIndex<Transform>(5).gameObject;
		imgBgLine = GetUIObjectByIndex<Image>(6);
		goDeathTime = GetUIObjectByIndex<Transform>(7).gameObject;
		txtDeathTime = GetUIObjectByIndex<UITextMeshPro>(8);
		goName = GetUIObjectByIndex<Transform>(9).gameObject;
		txtName = GetUIObjectByIndex<UITextMeshPro>(10);
		goKDA = GetUIObjectByIndex<Transform>(11).gameObject;
		txtKNum = GetUIObjectByIndex<UITextMeshPro>(12);
		txtDNum = GetUIObjectByIndex<UITextMeshPro>(13);
		txtANum = GetUIObjectByIndex<UITextMeshPro>(14);
		txtGoldNum = GetUIObjectByIndex<UITextMeshPro>(15);
		txtPushDuration = GetUIObjectByIndex<UITextMeshPro>(16);
		listBD = GetUIObjectByIndex<UIList_New>(17);
		goBullet = GetUIObjectByIndex<Transform>(23).gameObject;
		goBulletEmpty = GetUIObjectByIndex<Transform>(24).gameObject;
		btnBullet = GetUIObjectByIndex<UIButton>(25);
		imgBulletIcon = GetUIObjectByIndex<Image>(26);
		imgBulletFrm = GetUIObjectByIndex<Image>(27);
		goBounty = GetUIObjectByIndex<Transform>(28).gameObject;
		txtBounty = GetUIObjectByIndex<UITextMeshPro>(29);
	}
}
