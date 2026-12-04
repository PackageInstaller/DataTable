using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBattleStoreMainPanelController : UIMonoBase
{
	public UIButton btnClick;

	public Transform Root;

	public Transform contentTop;

	public Animation aniLevel;

	public Image imgCurrency;

	public UITextMeshPro txtCurrency;

	public Transform txtQuickBuy;

	public UIButton btnInfo;

	public Transform transToggleGroup;

	public UIToggleEx toggleQuickBuyOff;

	public UIToggleEx toggleQuickBuyOn;

	public Transform txtOn;

	public UIButton btnQuickBuy;

	public GameObject goClose;

	public GameObject goOpen;

	public Transform transTips;

	public GameObject goLeveltxt;

	public UITextMeshPro txtLvTitle;

	public UITextMeshPro txtLevel;

	public GameObject goLevelMax;

	public UITextMeshPro txtExpTip;

	public Slider sliderExpShadow;

	public GameObject goStoreExpFull;

	public Slider sliderExp;

	public UIButton btnRefresh;

	public Image imgRefreshBg;

	public RectTransform rectRefreshMain;

	public Image imgRefreshIcon;

	public GameObject goRefreshCost;

	public Image imgRefreshCost;

	public UITextMeshPro txtRefreshCost;

	public GameObject goRefreshFree;

	public UITextMeshPro txtRefreshFree;

	public UILayoutGroup layoutRefreshTimes;

	public UITextMeshPro txtTimes;

	public UITextMeshPro txtTimesLimit;

	public UISlider sliderRefresh;

	public GameObject goFillFull;

	public Image imgFill;

	public Animation aniFxGlow02;

	public Animation aniFxGlow01;

	public Transform contentRoleBd;

	public UITextMeshPro txtRoleNum;

	public RawImage rawImgRole;

	public UIButton btnRoleBdSlot;

	public UIList_New listRoleTag;

	public Image imgNone;

	public GameObject goNml;

	public Image imgQuality2;

	public Image imgRoleBdQuality;

	public Image imgRoleBdIcon;

	public Image imgRoleQuality3;

	public UITextMeshPro txtRoleBdName;

	public GameObject goRoleBDSlot;

	public Transform transRoleBD;

	public GameObject goRoleBDGoodsItem1;

	public GameObject goRoleBDGoodsItem2;

	public GameObject goRoleBDGoodsItem3;

	public UILayoutGroup layoutRoleLimit;

	public UITextMeshPro txtRoleLimit;

	public GameObject goRoleRecommand;

	public Animation aniRoleRecommand;

	public Transform contentReplaceTip;

	public UITextMeshPro txtReplaceTip;

	public Transform grpDown;

	public Transform contentNmlBd;

	public UITextMeshPro txtNormalNum;

	public UILayoutGroup layoutNormalLimit;

	public UITextMeshPro txtNormalLimit;

	public UIList_New listNormalBDSlot;

	public Transform transNormalBD;

	public GameObject goNormalBDGoodsItem1;

	public GameObject goNormalBDGoodsItem2;

	public GameObject goNormalBDGoodsItem3;

	public GameObject goNmlRecommand1;

	public Animation aniNmlRecommand;

	public GameObject goNmlRecommand2;

	public GameObject goNmlRecommand3;

	public Transform contentReplace;

	public UIList_New listGroovyBD;

	public Transform transSwitchSelectAni;

	public GameObject goReplaceCard;

	public UIButton btnCancelReplace;

	public GameObject goBgNormal;

	public Image imgBgCancel;

	public GameObject goDetail;

	public GameObject goNoSelect;

	public GameObject goSelectDetail;

	public Image imgIconBg;

	public Image imgIcon;

	public UILayoutGroup layoutName;

	public UITextMeshPro txtName;

	public UILayoutGroup layoutSuit;

	public UITextMeshPro txtSuit;

	public UILayoutGroup layoutState;

	public UITextMeshPro txtState;

	public UIList_New listBdTags;

	public UITextMeshPro txtDesc;

	public Transform fxGlow02;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnClick = GetUIObjectByIndex<UIButton>(0);
		Root = GetUIObjectByIndex<Transform>(1);
		contentTop = GetUIObjectByIndex<Transform>(2);
		aniLevel = GetUIObjectByIndex<Animation>(3);
		imgCurrency = GetUIObjectByIndex<Image>(4);
		txtCurrency = GetUIObjectByIndex<UITextMeshPro>(5);
		txtQuickBuy = GetUIObjectByIndex<Transform>(6);
		btnInfo = GetUIObjectByIndex<UIButton>(7);
		transToggleGroup = GetUIObjectByIndex<Transform>(8);
		toggleQuickBuyOff = GetUIObjectByIndex<UIToggleEx>(9);
		toggleQuickBuyOn = GetUIObjectByIndex<UIToggleEx>(10);
		txtOn = UIMonoBase.FindUIObjectPath<Transform>(transform, "#Root/#content_top/#ani_level/#txtQuickBuy/#trans_toggleGroup/#toggle_quickBuyOn/groupOn/#txtOn");
		btnQuickBuy = GetUIObjectByIndex<UIButton>(11);
		goClose = GetUIObjectByIndex<Transform>(12).gameObject;
		goOpen = GetUIObjectByIndex<Transform>(13).gameObject;
		transTips = GetUIObjectByIndex<Transform>(14);
		goLeveltxt = GetUIObjectByIndex<Transform>(15).gameObject;
		txtLvTitle = GetUIObjectByIndex<UITextMeshPro>(16);
		txtLevel = GetUIObjectByIndex<UITextMeshPro>(17);
		goLevelMax = GetUIObjectByIndex<Transform>(18).gameObject;
		txtExpTip = GetUIObjectByIndex<UITextMeshPro>(19);
		sliderExpShadow = GetUIObjectByIndex<Slider>(20);
		goStoreExpFull = GetUIObjectByIndex<Transform>(21).gameObject;
		sliderExp = GetUIObjectByIndex<Slider>(22);
		btnRefresh = GetUIObjectByIndex<UIButton>(23);
		imgRefreshBg = GetUIObjectByIndex<Image>(24);
		rectRefreshMain = GetUIObjectByIndex<RectTransform>(25);
		imgRefreshIcon = GetUIObjectByIndex<Image>(26);
		goRefreshCost = GetUIObjectByIndex<Transform>(27).gameObject;
		imgRefreshCost = GetUIObjectByIndex<Image>(28);
		txtRefreshCost = GetUIObjectByIndex<UITextMeshPro>(29);
		goRefreshFree = GetUIObjectByIndex<Transform>(30).gameObject;
		txtRefreshFree = GetUIObjectByIndex<UITextMeshPro>(31);
		layoutRefreshTimes = GetUIObjectByIndex<UILayoutGroup>(32);
		txtTimes = GetUIObjectByIndex<UITextMeshPro>(33);
		txtTimesLimit = GetUIObjectByIndex<UITextMeshPro>(34);
		sliderRefresh = GetUIObjectByIndex<UISlider>(35);
		goFillFull = GetUIObjectByIndex<Transform>(36).gameObject;
		imgFill = GetUIObjectByIndex<Image>(37);
		aniFxGlow02 = GetUIObjectByIndex<Animation>(38);
		aniFxGlow01 = GetUIObjectByIndex<Animation>(39);
		contentRoleBd = GetUIObjectByIndex<Transform>(40);
		txtRoleNum = GetUIObjectByIndex<UITextMeshPro>(41);
		rawImgRole = GetUIObjectByIndex<RawImage>(42);
		btnRoleBdSlot = GetUIObjectByIndex<UIButton>(43);
		listRoleTag = GetUIObjectByIndex<UIList_New>(44);
		imgNone = GetUIObjectByIndex<Image>(50);
		goNml = GetUIObjectByIndex<Transform>(51).gameObject;
		imgQuality2 = GetUIObjectByIndex<Image>(52);
		imgRoleBdQuality = GetUIObjectByIndex<Image>(53);
		imgRoleBdIcon = GetUIObjectByIndex<Image>(54);
		imgRoleQuality3 = GetUIObjectByIndex<Image>(55);
		txtRoleBdName = GetUIObjectByIndex<UITextMeshPro>(56);
		goRoleBDSlot = GetUIObjectByIndex<Transform>(57).gameObject;
		transRoleBD = GetUIObjectByIndex<Transform>(58);
		goRoleBDGoodsItem1 = GetUIObjectByIndex<Transform>(59).gameObject;
		goRoleBDGoodsItem2 = GetUIObjectByIndex<Transform>(81).gameObject;
		goRoleBDGoodsItem3 = GetUIObjectByIndex<Transform>(82).gameObject;
		layoutRoleLimit = GetUIObjectByIndex<UILayoutGroup>(83);
		txtRoleLimit = GetUIObjectByIndex<UITextMeshPro>(84);
		goRoleRecommand = GetUIObjectByIndex<Transform>(85).gameObject;
		aniRoleRecommand = GetUIObjectByIndex<Animation>(86);
		contentReplaceTip = GetUIObjectByIndex<Transform>(87);
		txtReplaceTip = GetUIObjectByIndex<UITextMeshPro>(88);
		grpDown = GetUIObjectByIndex<Transform>(89);
		contentNmlBd = GetUIObjectByIndex<Transform>(90);
		txtNormalNum = GetUIObjectByIndex<UITextMeshPro>(91);
		layoutNormalLimit = GetUIObjectByIndex<UILayoutGroup>(92);
		txtNormalLimit = GetUIObjectByIndex<UITextMeshPro>(93);
		listNormalBDSlot = GetUIObjectByIndex<UIList_New>(94);
		transNormalBD = GetUIObjectByIndex<Transform>(104);
		goNormalBDGoodsItem1 = GetUIObjectByIndex<Transform>(105).gameObject;
		goNormalBDGoodsItem2 = GetUIObjectByIndex<Transform>(110).gameObject;
		goNormalBDGoodsItem3 = GetUIObjectByIndex<Transform>(111).gameObject;
		goNmlRecommand1 = GetUIObjectByIndex<Transform>(112).gameObject;
		aniNmlRecommand = GetUIObjectByIndex<Animation>(113);
		goNmlRecommand2 = GetUIObjectByIndex<Transform>(114).gameObject;
		goNmlRecommand3 = GetUIObjectByIndex<Transform>(115).gameObject;
		contentReplace = GetUIObjectByIndex<Transform>(116);
		listGroovyBD = GetUIObjectByIndex<UIList_New>(117);
		transSwitchSelectAni = GetUIObjectByIndex<Transform>(120);
		goReplaceCard = GetUIObjectByIndex<Transform>(121).gameObject;
		btnCancelReplace = GetUIObjectByIndex<UIButton>(122);
		goBgNormal = UIMonoBase.FindUIObjectPath<Transform>(transform, "#Root/#grp_down/#content_replace/grp_List/#btn_cancelReplace/#Root/#go_bg_normal").gameObject;
		imgBgCancel = UIMonoBase.FindUIObjectPath<Image>(transform, "#Root/#grp_down/#content_replace/grp_List/#btn_cancelReplace/#Root/#go_bg_normal/#img_bg_cancel");
		goDetail = GetUIObjectByIndex<Transform>(123).gameObject;
		goNoSelect = GetUIObjectByIndex<Transform>(124).gameObject;
		goSelectDetail = GetUIObjectByIndex<Transform>(125).gameObject;
		imgIconBg = UIMonoBase.FindUIObjectPath<Image>(transform, "#Root/#grp_down/#go_Detail/#go_selectDetail/#img_IconBg");
		imgIcon = UIMonoBase.FindUIObjectPath<Image>(transform, "#Root/#grp_down/#go_Detail/#go_selectDetail/#img_IconBg/#img_Icon");
		layoutName = GetUIObjectByIndex<UILayoutGroup>(126);
		txtName = UIMonoBase.FindUIObjectPath<UITextMeshPro>(transform, "#Root/#grp_down/#go_Detail/#go_selectDetail/#layout_Name/#txt_name");
		layoutSuit = GetUIObjectByIndex<UILayoutGroup>(127);
		txtSuit = GetUIObjectByIndex<UITextMeshPro>(128);
		layoutState = GetUIObjectByIndex<UILayoutGroup>(129);
		txtState = GetUIObjectByIndex<UITextMeshPro>(130);
		listBdTags = GetUIObjectByIndex<UIList_New>(131);
		txtDesc = GetUIObjectByIndex<UITextMeshPro>(132);
		fxGlow02 = GetUIObjectByIndex<Transform>(133);
	}
}
