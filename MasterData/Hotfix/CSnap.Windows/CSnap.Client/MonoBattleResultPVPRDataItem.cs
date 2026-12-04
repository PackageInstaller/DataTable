using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBattleResultPVPRDataItem : UIMonoBase
{
	public GameObject goCommon;

	public Image imgBg;

	public Transform ComUserNameItem;

	public UITextMeshPro txtName;

	public UITextMeshPro txtKda;

	public Transform grpTitle;

	public Image imgMvp;

	public UITextMeshPro txtMvp;

	public Image imgWarning;

	public Transform maskRole;

	public Image imgRole;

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
		ComUserNameItem = GetUIObjectByIndex<Transform>(2);
		txtName = GetUIObjectByIndex<UITextMeshPro>(6);
		txtKda = GetUIObjectByIndex<UITextMeshPro>(7);
		grpTitle = GetUIObjectByIndex<Transform>(8);
		imgMvp = GetUIObjectByIndex<Image>(9);
		txtMvp = GetUIObjectByIndex<UITextMeshPro>(10);
		imgWarning = GetUIObjectByIndex<Image>(11);
		maskRole = GetUIObjectByIndex<Transform>(12);
		imgRole = GetUIObjectByIndex<Image>(13);
		goSelect = GetUIObjectByIndex<Transform>(14).gameObject;
		goPlayerData = GetUIObjectByIndex<Transform>(15).gameObject;
		btnInteract = GetUIObjectByIndex<UIButton>(16);
		imgBgDone = GetUIObjectByIndex<Image>(17);
		imgBgNormal = GetUIObjectByIndex<Image>(18);
		txtThumsUp = GetUIObjectByIndex<UITextMeshPro>(19);
		goThumsUp = GetUIObjectByIndex<Transform>(20).gameObject;
		goAddFriend = GetUIObjectByIndex<Transform>(21).gameObject;
		goReport = GetUIObjectByIndex<Transform>(22).gameObject;
		txtKNum = GetUIObjectByIndex<UITextMeshPro>(23);
		txtDNum = GetUIObjectByIndex<UITextMeshPro>(24);
		txtANum = GetUIObjectByIndex<UITextMeshPro>(25);
		txtCoin = GetUIObjectByIndex<UITextMeshPro>(26);
		txtPushTime = GetUIObjectByIndex<UITextMeshPro>(27);
		goBDData = GetUIObjectByIndex<Transform>(28).gameObject;
		listNormalBD = GetUIObjectByIndex<UIList_New>(29);
		btnRoleBD = GetUIObjectByIndex<UIButton>(35);
		imgEmpty = GetUIObjectByIndex<Image>(36);
		goRoleBD = GetUIObjectByIndex<Transform>(37).gameObject;
		imgQuality = UIMonoBase.FindUIObjectPath<Image>(transform, "Root/#go_BDData/#btn_roleBD/Root/#go_roleBD/#img_quality");
		imgQuality2 = GetUIObjectByIndex<Image>(38);
		imgRoleBdIcon = GetUIObjectByIndex<Image>(39);
		listNormalBDSmal = GetUIObjectByIndex<UIList_New>(40);
		goAdvanceData = GetUIObjectByIndex<Transform>(41).gameObject;
		sliderAttack = GetUIObjectByIndex<Slider>(42);
		txtAttack = GetUIObjectByIndex<UITextMeshPro>(43);
		txtAttackPer = GetUIObjectByIndex<UITextMeshPro>(44);
		sliderBearDamage = GetUIObjectByIndex<Slider>(45);
		txtBearDamage = GetUIObjectByIndex<UITextMeshPro>(46);
		txtBearDamagePer = GetUIObjectByIndex<UITextMeshPro>(47);
		sliderRescue = GetUIObjectByIndex<Slider>(48);
		txtRescue = GetUIObjectByIndex<UITextMeshPro>(49);
		txtRescuePer = GetUIObjectByIndex<UITextMeshPro>(50);
	}
}
