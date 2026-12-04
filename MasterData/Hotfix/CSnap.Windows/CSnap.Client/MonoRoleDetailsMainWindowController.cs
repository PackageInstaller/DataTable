using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRoleDetailsMainWindowController : UIMonoBase
{
	public Transform transComTitleBar;

	public UIToggleEx toggleShowDetails;

	public GameObject goSelect;

	public UIButton btnGunView;

	public Transform Root;

	public Image imgGunIcon;

	public UITextMeshPro txtName;

	public TextMeshProUGUI txtGunType;

	public UITextMeshPro txtRoleName;

	public GameObject goRoleDetail;

	public UIList_New listTagList;

	public Transform grpSkill;

	public GameObject goSkill;

	public GameObject goSkillSelect;

	public GameObject goSkillDesc;

	public UITextMeshPro txtSkillTag;

	public UITextMeshPro txtSkillDesc;

	public Image imgSkillIcon;

	public UITextMeshPro txtSkillName;

	public UITextMeshPro txtSkillLv;

	public UIButton btnCard;

	public Image imgCardRedPoint;

	public GameObject goBDTitle;

	public UIList_New listCoreSuit;

	public GameObject goBDBg;

	public UIButton btnShow;

	public GameObject goFold;

	public UITextMeshPro txtExpandNum;

	public GameObject goAttrDetail;

	public Transform transScrollContent;

	public UIList_New listTagDetailList;

	public GameObject goAttrTitle;

	public UIList_New listAttrDetailList;

	public UIButton btnSkinInfo;

	public GameObject goRoleSkin;

	public UITextMeshPro txtRoleSkinPercent;

	public UIImageSlider sliderRoleSkinSlider;

	public GameObject goWeaponSkin;

	public UITextMeshPro txtWeaponSkinPercent;

	public UIImageSlider sliderWeaponSkinSlider;

	public Transform transCondition;

	public UITextMeshPro txtCondition;

	public GameObject goEntrance;

	public UIButton btnEntrance;

	public Image imgEntranceRedPoint;

	public Transform contentGoToObtain;

	public GameObject goProductPrice;

	public UIButton btnGoToObtain;

	public UITextMeshPro txtEnterObtain;

	public GameObject goTroop;

	public UIButton btnSendTroop;

	public Transform transSendTroop;

	public GameObject goObtainWay;

	public Transform transObtainTxt;

	public UITextMeshPro txtMeans;

	public GameObject goObtainImg;

	public GameObject goIsTroop;

	public GameObject goGradeInfo;

	public Image imgGradeRedPoint;

	public Transform transRoleDetailsScrollListItem;

	public UIButton btnTipsClose;

	public Transform transMain;

	public UITextMeshPro txtItemName;

	public UIList_New listSkinInfo;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transComTitleBar = GetUIObjectByIndex<Transform>(0);
		toggleShowDetails = GetUIObjectByIndex<UIToggleEx>(11);
		goSelect = UIMonoBase.FindUIObjectPath<Transform>(transform, "Root/grp_Left/grp_RoleInfo/#toggle_ShowDetails/Root/#go_Select").gameObject;
		btnGunView = GetUIObjectByIndex<UIButton>(12);
		Root = GetUIObjectByIndex<Transform>(13);
		imgGunIcon = GetUIObjectByIndex<Image>(14);
		txtName = GetUIObjectByIndex<UITextMeshPro>(15);
		txtGunType = GetUIObjectByIndex<TextMeshProUGUI>(16);
		txtRoleName = GetUIObjectByIndex<UITextMeshPro>(17);
		goRoleDetail = GetUIObjectByIndex<Transform>(18).gameObject;
		listTagList = GetUIObjectByIndex<UIList_New>(19);
		grpSkill = GetUIObjectByIndex<Transform>(21);
		goSkill = GetUIObjectByIndex<Transform>(22).gameObject;
		goSkillSelect = GetUIObjectByIndex<Transform>(23).gameObject;
		goSkillDesc = GetUIObjectByIndex<Transform>(24).gameObject;
		txtSkillTag = GetUIObjectByIndex<UITextMeshPro>(25);
		txtSkillDesc = GetUIObjectByIndex<UITextMeshPro>(26);
		imgSkillIcon = GetUIObjectByIndex<Image>(27);
		txtSkillName = GetUIObjectByIndex<UITextMeshPro>(28);
		txtSkillLv = GetUIObjectByIndex<UITextMeshPro>(29);
		btnCard = GetUIObjectByIndex<UIButton>(30);
		imgCardRedPoint = GetUIObjectByIndex<Image>(31);
		goBDTitle = GetUIObjectByIndex<Transform>(32).gameObject;
		listCoreSuit = GetUIObjectByIndex<UIList_New>(33);
		goBDBg = GetUIObjectByIndex<Transform>(34).gameObject;
		btnShow = GetUIObjectByIndex<UIButton>(37);
		goFold = GetUIObjectByIndex<Transform>(38).gameObject;
		txtExpandNum = GetUIObjectByIndex<UITextMeshPro>(39);
		goAttrDetail = GetUIObjectByIndex<Transform>(40).gameObject;
		transScrollContent = GetUIObjectByIndex<Transform>(41);
		listTagDetailList = GetUIObjectByIndex<UIList_New>(42);
		goAttrTitle = GetUIObjectByIndex<Transform>(48).gameObject;
		listAttrDetailList = GetUIObjectByIndex<UIList_New>(49);
		btnSkinInfo = GetUIObjectByIndex<UIButton>(60);
		goRoleSkin = GetUIObjectByIndex<Transform>(61).gameObject;
		txtRoleSkinPercent = GetUIObjectByIndex<UITextMeshPro>(62);
		sliderRoleSkinSlider = GetUIObjectByIndex<UIImageSlider>(63);
		goWeaponSkin = GetUIObjectByIndex<Transform>(64).gameObject;
		txtWeaponSkinPercent = GetUIObjectByIndex<UITextMeshPro>(65);
		sliderWeaponSkinSlider = GetUIObjectByIndex<UIImageSlider>(66);
		transCondition = GetUIObjectByIndex<Transform>(67);
		txtCondition = GetUIObjectByIndex<UITextMeshPro>(68);
		goEntrance = GetUIObjectByIndex<Transform>(69).gameObject;
		btnEntrance = GetUIObjectByIndex<UIButton>(70);
		imgEntranceRedPoint = GetUIObjectByIndex<Image>(71);
		contentGoToObtain = GetUIObjectByIndex<Transform>(72);
		goProductPrice = GetUIObjectByIndex<Transform>(73).gameObject;
		btnGoToObtain = GetUIObjectByIndex<UIButton>(80);
		txtEnterObtain = GetUIObjectByIndex<UITextMeshPro>(81);
		goTroop = GetUIObjectByIndex<Transform>(82).gameObject;
		btnSendTroop = GetUIObjectByIndex<UIButton>(83);
		transSendTroop = GetUIObjectByIndex<Transform>(84);
		goObtainWay = GetUIObjectByIndex<Transform>(85).gameObject;
		transObtainTxt = GetUIObjectByIndex<Transform>(86);
		txtMeans = GetUIObjectByIndex<UITextMeshPro>(87);
		goObtainImg = GetUIObjectByIndex<Transform>(88).gameObject;
		goIsTroop = GetUIObjectByIndex<Transform>(89).gameObject;
		goGradeInfo = GetUIObjectByIndex<Transform>(90).gameObject;
		imgGradeRedPoint = GetUIObjectByIndex<Image>(104);
		transRoleDetailsScrollListItem = GetUIObjectByIndex<Transform>(105);
		btnTipsClose = GetUIObjectByIndex<UIButton>(131);
		transMain = GetUIObjectByIndex<Transform>(132);
		txtItemName = GetUIObjectByIndex<UITextMeshPro>(133);
		listSkinInfo = GetUIObjectByIndex<UIList_New>(134);
	}
}
