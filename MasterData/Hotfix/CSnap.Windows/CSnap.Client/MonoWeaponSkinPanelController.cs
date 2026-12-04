using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoWeaponSkinPanelController : UIMonoBase
{
	public UIButton btnDoubleClick;

	public UIButton btnAtr;

	public Transform Root;

	public UITextMeshPro txtBtnAtr;

	public Transform transSkinInfo;

	public UITextMeshPro txtSkinName;

	public GameObject goRoleName;

	public UITextMeshPro txtRoleName;

	public GameObject goSkinDesc;

	public UITextMeshPro txtSkinDes;

	public Transform SkinAttrItemView;

	public GameObject goSkinKillDesc;

	public UITextMeshPro txtKillDesc;

	public Transform contentRight;

	public Transform SkinScrollView;

	public UISelectScrollView scrollListWeaponSkin;

	public GameObject goTrialCard;

	public Transform transObtainTxt;

	public UITextMeshPro txtExpiredTime;

	public GameObject goObtainImg;

	public GameObject goMeansBg;

	public UITextMeshPro txtMeans;

	public Transform contentExperience;

	public Image imgTimeBg;

	public UITextMeshPro txtRemainTime;

	public UIButton btnGoShopByRole;

	public UITextMeshPro txtEnter;

	public UIButton btnGoShopBySkin;

	public UITextMeshPro txtBuySkin;

	public Transform transItemConsume;

	public UIButton btnSynthesis;

	public UIButton btnExperienceWear;

	public Transform transCondition;

	public Transform transWearing;

	public UIButton btnShare;

	public Transform transColorSkin;

	public UISelectScrollView scrollSkinColorList;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnDoubleClick = GetUIObjectByIndex<UIButton>(0);
		btnAtr = GetUIObjectByIndex<UIButton>(1);
		Root = GetUIObjectByIndex<Transform>(2);
		txtBtnAtr = GetUIObjectByIndex<UITextMeshPro>(3);
		transSkinInfo = GetUIObjectByIndex<Transform>(4);
		txtSkinName = GetUIObjectByIndex<UITextMeshPro>(5);
		goRoleName = GetUIObjectByIndex<Transform>(6).gameObject;
		txtRoleName = GetUIObjectByIndex<UITextMeshPro>(7);
		goSkinDesc = GetUIObjectByIndex<Transform>(8).gameObject;
		txtSkinDes = GetUIObjectByIndex<UITextMeshPro>(9);
		SkinAttrItemView = GetUIObjectByIndex<Transform>(10);
		goSkinKillDesc = GetUIObjectByIndex<Transform>(18).gameObject;
		txtKillDesc = GetUIObjectByIndex<UITextMeshPro>(19);
		contentRight = GetUIObjectByIndex<Transform>(20);
		SkinScrollView = GetUIObjectByIndex<Transform>(21);
		scrollListWeaponSkin = GetUIObjectByIndex<UISelectScrollView>(22);
		goTrialCard = GetUIObjectByIndex<Transform>(23).gameObject;
		transObtainTxt = GetUIObjectByIndex<Transform>(24);
		txtExpiredTime = GetUIObjectByIndex<UITextMeshPro>(25);
		goObtainImg = GetUIObjectByIndex<Transform>(26).gameObject;
		goMeansBg = GetUIObjectByIndex<Transform>(27).gameObject;
		txtMeans = GetUIObjectByIndex<UITextMeshPro>(28);
		contentExperience = GetUIObjectByIndex<Transform>(29);
		imgTimeBg = GetUIObjectByIndex<Image>(30);
		txtRemainTime = GetUIObjectByIndex<UITextMeshPro>(31);
		btnGoShopByRole = GetUIObjectByIndex<UIButton>(32);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(33);
		btnGoShopBySkin = GetUIObjectByIndex<UIButton>(34);
		txtBuySkin = GetUIObjectByIndex<UITextMeshPro>(35);
		transItemConsume = GetUIObjectByIndex<Transform>(36);
		btnSynthesis = GetUIObjectByIndex<UIButton>(40);
		btnExperienceWear = GetUIObjectByIndex<UIButton>(41);
		transCondition = GetUIObjectByIndex<Transform>(47);
		transWearing = GetUIObjectByIndex<Transform>(48);
		btnShare = GetUIObjectByIndex<UIButton>(49);
		transColorSkin = GetUIObjectByIndex<Transform>(50);
		scrollSkinColorList = GetUIObjectByIndex<UISelectScrollView>(51);
	}
}
