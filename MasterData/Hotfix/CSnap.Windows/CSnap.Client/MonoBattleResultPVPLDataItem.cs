using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBattleResultPVPLDataItem : UIMonoBase
{
	public GameObject goCommon;

	public Image imgBg;

	public GameObject goMy;

	public Transform maskRole;

	public Image imgRole;

	public Transform ComUserNameItem;

	public UITextMeshPro txtName;

	public UITextMeshPro txtKda;

	public Transform grpTitle;

	public Image imgWarning;

	public Image imgMvp;

	public UITextMeshPro txtMvp;

	public GameObject goSelect;

	public GameObject goPlayerData;

	public UIButton btnInteract;

	public Image imgBgDone;

	public Image imgBgNormal;

	public UITextMeshPro txtThumsUp;

	public GameObject goThumsUp;

	public GameObject goAddFriend;

	public GameObject goReport;

	public UITextMeshPro txtKNum;

	public UITextMeshPro txtDNum;

	public UITextMeshPro txtANum;

	public UITextMeshPro txtCoin;

	public UITextMeshPro txtPushTime;

	public GameObject goBDData;

	public UIList_New listNormalBD;

	public UIButton btnRoleBD;

	public Image imgEmpty;

	public GameObject goRoleBD;

	public Image imgQuality;

	public Image imgQuality2;

	public Image imgRoleBdIcon;

	public UIList_New listNormalBDSmal;

	public GameObject goAdvanceData;

	public Slider sliderAttack;

	public UITextMeshPro txtAttack;

	public UITextMeshPro txtAttackPer;

	public Slider sliderBearDamage;

	public UITextMeshPro txtBearDamage;

	public UITextMeshPro txtBearDamagePer;

	public Slider sliderRescue;

	public UITextMeshPro txtRescue;

	public UITextMeshPro txtRescuePer;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goCommon = GetUIObjectByIndex<Transform>(0).gameObject;
		imgBg = GetUIObjectByIndex<Image>(1);
		goMy = GetUIObjectByIndex<Transform>(2).gameObject;
		maskRole = GetUIObjectByIndex<Transform>(3);
		imgRole = GetUIObjectByIndex<Image>(4);
		ComUserNameItem = GetUIObjectByIndex<Transform>(5);
		txtName = GetUIObjectByIndex<UITextMeshPro>(9);
		txtKda = GetUIObjectByIndex<UITextMeshPro>(10);
		grpTitle = GetUIObjectByIndex<Transform>(11);
		imgWarning = GetUIObjectByIndex<Image>(12);
		imgMvp = GetUIObjectByIndex<Image>(13);
		txtMvp = GetUIObjectByIndex<UITextMeshPro>(14);
		goSelect = GetUIObjectByIndex<Transform>(15).gameObject;
		goPlayerData = GetUIObjectByIndex<Transform>(16).gameObject;
		btnInteract = GetUIObjectByIndex<UIButton>(17);
		imgBgDone = GetUIObjectByIndex<Image>(18);
		imgBgNormal = GetUIObjectByIndex<Image>(19);
		txtThumsUp = GetUIObjectByIndex<UITextMeshPro>(20);
		goThumsUp = GetUIObjectByIndex<Transform>(21).gameObject;
		goAddFriend = GetUIObjectByIndex<Transform>(22).gameObject;
		goReport = GetUIObjectByIndex<Transform>(23).gameObject;
		txtKNum = GetUIObjectByIndex<UITextMeshPro>(24);
		txtDNum = GetUIObjectByIndex<UITextMeshPro>(25);
		txtANum = GetUIObjectByIndex<UITextMeshPro>(26);
		txtCoin = GetUIObjectByIndex<UITextMeshPro>(27);
		txtPushTime = GetUIObjectByIndex<UITextMeshPro>(28);
		goBDData = GetUIObjectByIndex<Transform>(29).gameObject;
		listNormalBD = GetUIObjectByIndex<UIList_New>(30);
		btnRoleBD = GetUIObjectByIndex<UIButton>(36);
		imgEmpty = GetUIObjectByIndex<Image>(37);
		goRoleBD = GetUIObjectByIndex<Transform>(38).gameObject;
		imgQuality = UIMonoBase.FindUIObjectPath<Image>(transform, "Root/#go_BDData/#btn_roleBD/Root/#go_roleBD/#img_quality");
		imgQuality2 = GetUIObjectByIndex<Image>(39);
		imgRoleBdIcon = GetUIObjectByIndex<Image>(40);
		listNormalBDSmal = GetUIObjectByIndex<UIList_New>(41);
		goAdvanceData = GetUIObjectByIndex<Transform>(42).gameObject;
		sliderAttack = GetUIObjectByIndex<Slider>(43);
		txtAttack = GetUIObjectByIndex<UITextMeshPro>(44);
		txtAttackPer = GetUIObjectByIndex<UITextMeshPro>(45);
		sliderBearDamage = GetUIObjectByIndex<Slider>(46);
		txtBearDamage = GetUIObjectByIndex<UITextMeshPro>(47);
		txtBearDamagePer = GetUIObjectByIndex<UITextMeshPro>(48);
		sliderRescue = GetUIObjectByIndex<Slider>(49);
		txtRescue = GetUIObjectByIndex<UITextMeshPro>(50);
		txtRescuePer = GetUIObjectByIndex<UITextMeshPro>(51);
	}
}
