using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBattleResultPVEDataItem : UIMonoBase
{
	public GameObject goCommon;

	public Image imgBg;

	public Transform ComUserNameItem;

	public UITextMeshPro txtName;

	public Transform maskRole;

	public Image imgRole;

	public GameObject goPlayerData;

	public UIButton btnInteract;

	public GameObject goThumsUp;

	public UITextMeshPro txtThumsUp;

	public GameObject goAddFriend;

	public GameObject goReport;

	public UITextMeshPro txtKNum;

	public UITextMeshPro txtDNum;

	public UITextMeshPro txtANum;

	public UITextMeshPro txtGrade;

	public Image imgMvp;

	public UITextMeshPro txtMvp;

	public GameObject goBDData;

	public UIList_New listNormalBD;

	public UIButton btnRoleBD;

	public Image imgEmpty;

	public GameObject goRoleBD;

	public Image imgQuality;

	public Image imgQuality2;

	public Image imgRoleBdIcon;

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
		maskRole = GetUIObjectByIndex<Transform>(7);
		imgRole = GetUIObjectByIndex<Image>(8);
		goPlayerData = GetUIObjectByIndex<Transform>(9).gameObject;
		btnInteract = GetUIObjectByIndex<UIButton>(10);
		goThumsUp = GetUIObjectByIndex<Transform>(11).gameObject;
		txtThumsUp = GetUIObjectByIndex<UITextMeshPro>(12);
		goAddFriend = GetUIObjectByIndex<Transform>(13).gameObject;
		goReport = GetUIObjectByIndex<Transform>(14).gameObject;
		txtKNum = GetUIObjectByIndex<UITextMeshPro>(15);
		txtDNum = GetUIObjectByIndex<UITextMeshPro>(16);
		txtANum = GetUIObjectByIndex<UITextMeshPro>(17);
		txtGrade = GetUIObjectByIndex<UITextMeshPro>(18);
		imgMvp = GetUIObjectByIndex<Image>(19);
		txtMvp = GetUIObjectByIndex<UITextMeshPro>(20);
		goBDData = GetUIObjectByIndex<Transform>(21).gameObject;
		listNormalBD = GetUIObjectByIndex<UIList_New>(22);
		btnRoleBD = GetUIObjectByIndex<UIButton>(27);
		imgEmpty = GetUIObjectByIndex<Image>(28);
		goRoleBD = GetUIObjectByIndex<Transform>(29).gameObject;
		imgQuality = UIMonoBase.FindUIObjectPath<Image>(transform, "Root/#go_BDData/#btn_roleBD/Root/#go_roleBD/#img_quality");
		imgQuality2 = GetUIObjectByIndex<Image>(30);
		imgRoleBdIcon = GetUIObjectByIndex<Image>(31);
		goAdvanceData = GetUIObjectByIndex<Transform>(32).gameObject;
		sliderAttack = GetUIObjectByIndex<Slider>(33);
		txtAttack = GetUIObjectByIndex<UITextMeshPro>(34);
		txtAttackPer = GetUIObjectByIndex<UITextMeshPro>(35);
		sliderBearDamage = GetUIObjectByIndex<Slider>(36);
		txtBearDamage = GetUIObjectByIndex<UITextMeshPro>(37);
		txtBearDamagePer = GetUIObjectByIndex<UITextMeshPro>(38);
		sliderRescue = GetUIObjectByIndex<Slider>(39);
		txtRescue = GetUIObjectByIndex<UITextMeshPro>(40);
		txtRescuePer = GetUIObjectByIndex<UITextMeshPro>(41);
	}
}
