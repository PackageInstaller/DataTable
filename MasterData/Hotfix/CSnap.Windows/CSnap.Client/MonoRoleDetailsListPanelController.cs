using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRoleDetailsListPanelController : UIMonoBase
{
	public UIButton btnCard;

	public Image imgBdRedPoint;

	public UITextMeshPro txtBtnBD;

	public UITextMeshPro txtWeaponType;

	public UIButton btnWeaponIcon;

	public Transform Root;

	public Image imgIcon;

	public UITextMeshPro txtRoleName;

	public UITextMeshPro txtLv;

	public UIButton btnCheck;

	public UIList_New listRoleTag;

	public GameObject goAttr;

	public UIScrollView scrollAttrShort;

	public UIToggleEx toggleAttrExpand;

	public UIScrollView scrollAttr;

	public GameObject goSkill;

	public UIList_New listSkillIcon;

	public UIButton btnDeco;

	public UIList_New listDeco;

	public UIButton btnRoleSkin;

	public RawImage rawImgRoleSkinIcon;

	public UITextMeshPro txtRoleSkin;

	public Image imgRedRoleSkin;

	public UIButton btnWeaponSkin;

	public Image imgWeaponSkinIcon;

	public UITextMeshPro txtWeaponSkin;

	public Image imgRedWeaponSkin;

	public UIButton btnRewardInfo;

	public UIButton btnBgBtn;

	public Transform transRootWorking;

	public Image imgArrowWorking;

	public UITextMeshPro txtRewardTitle;

	public UITextMeshPro txtRewardContent;

	public GameObject goComItem;

	public Transform contentPromoteGrade;

	public UIButton btnPromoteGrade;

	public UITextMeshPro txtEnterGrade;

	public GameObject goComFrmRedDotItem;

	public Transform contentGoToObtain;

	public GameObject goObtainWay;

	public Transform transObtainTxt;

	public UITextMeshPro txtMeans;

	public GameObject goObtainImg;

	public UIButton btnGoToObtain;

	public UITextMeshPro txtEnterObtain;

	public Transform transFullGrade;

	public UITextMeshPro txtFull;

	public Transform transCondition;

	public UITextMeshPro txtCondition;

	public GameObject goTroop;

	public UIButton btnSendTroop;

	public GameObject goIsTroop;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnCard = GetUIObjectByIndex<UIButton>(0);
		imgBdRedPoint = GetUIObjectByIndex<Image>(1);
		txtBtnBD = GetUIObjectByIndex<UITextMeshPro>(2);
		txtWeaponType = GetUIObjectByIndex<UITextMeshPro>(3);
		btnWeaponIcon = GetUIObjectByIndex<UIButton>(4);
		Root = GetUIObjectByIndex<Transform>(5);
		imgIcon = GetUIObjectByIndex<Image>(6);
		txtRoleName = GetUIObjectByIndex<UITextMeshPro>(7);
		txtLv = GetUIObjectByIndex<UITextMeshPro>(8);
		btnCheck = GetUIObjectByIndex<UIButton>(9);
		listRoleTag = GetUIObjectByIndex<UIList_New>(10);
		goAttr = GetUIObjectByIndex<Transform>(11).gameObject;
		scrollAttrShort = GetUIObjectByIndex<UIScrollView>(12);
		toggleAttrExpand = GetUIObjectByIndex<UIToggleEx>(13);
		scrollAttr = GetUIObjectByIndex<UIScrollView>(14);
		goSkill = GetUIObjectByIndex<Transform>(15).gameObject;
		listSkillIcon = GetUIObjectByIndex<UIList_New>(16);
		btnDeco = GetUIObjectByIndex<UIButton>(24);
		listDeco = GetUIObjectByIndex<UIList_New>(25);
		btnRoleSkin = GetUIObjectByIndex<UIButton>(27);
		rawImgRoleSkinIcon = GetUIObjectByIndex<RawImage>(28);
		txtRoleSkin = GetUIObjectByIndex<UITextMeshPro>(29);
		imgRedRoleSkin = GetUIObjectByIndex<Image>(30);
		btnWeaponSkin = GetUIObjectByIndex<UIButton>(31);
		imgWeaponSkinIcon = GetUIObjectByIndex<Image>(32);
		txtWeaponSkin = GetUIObjectByIndex<UITextMeshPro>(33);
		imgRedWeaponSkin = GetUIObjectByIndex<Image>(34);
		btnRewardInfo = GetUIObjectByIndex<UIButton>(35);
		btnBgBtn = GetUIObjectByIndex<UIButton>(36);
		transRootWorking = GetUIObjectByIndex<Transform>(37);
		imgArrowWorking = GetUIObjectByIndex<Image>(38);
		txtRewardTitle = GetUIObjectByIndex<UITextMeshPro>(39);
		txtRewardContent = GetUIObjectByIndex<UITextMeshPro>(40);
		goComItem = GetUIObjectByIndex<Transform>(41).gameObject;
		contentPromoteGrade = GetUIObjectByIndex<Transform>(57);
		btnPromoteGrade = GetUIObjectByIndex<UIButton>(58);
		txtEnterGrade = GetUIObjectByIndex<UITextMeshPro>(59);
		goComFrmRedDotItem = GetUIObjectByIndex<Transform>(60).gameObject;
		contentGoToObtain = GetUIObjectByIndex<Transform>(61);
		goObtainWay = GetUIObjectByIndex<Transform>(62).gameObject;
		transObtainTxt = GetUIObjectByIndex<Transform>(63);
		txtMeans = GetUIObjectByIndex<UITextMeshPro>(64);
		goObtainImg = GetUIObjectByIndex<Transform>(65).gameObject;
		btnGoToObtain = GetUIObjectByIndex<UIButton>(66);
		txtEnterObtain = GetUIObjectByIndex<UITextMeshPro>(67);
		transFullGrade = GetUIObjectByIndex<Transform>(68);
		txtFull = GetUIObjectByIndex<UITextMeshPro>(69);
		transCondition = GetUIObjectByIndex<Transform>(70);
		txtCondition = GetUIObjectByIndex<UITextMeshPro>(71);
		goTroop = GetUIObjectByIndex<Transform>(72).gameObject;
		btnSendTroop = GetUIObjectByIndex<UIButton>(73);
		goIsTroop = GetUIObjectByIndex<Transform>(74).gameObject;
	}
}
