using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRoleSkinPanelController : UIMonoBase
{
	public UIButton btnDoubleClick;

	public UIButton btnAtr;

	public Transform Root;

	public Transform transSkinInfo;

	public UITextMeshPro txtSkinName;

	public GameObject goRoleName;

	public UITextMeshPro txtRoleName;

	public GameObject goSkinDesc;

	public UITextMeshPro txtSkinDes;

	public Transform SkinAttrItemView;

	public Transform contentRight;

	public Transform SkinScrollView;

	public UISelectScrollView scrollListRoleSkin;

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

	public UIButton btnChangeLoad;

	public UITextMeshPro txtCurMode;

	public Transform SubpackageProgress;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnDoubleClick = GetUIObjectByIndex<UIButton>(0);
		btnAtr = GetUIObjectByIndex<UIButton>(1);
		Root = GetUIObjectByIndex<Transform>(2);
		transSkinInfo = GetUIObjectByIndex<Transform>(3);
		txtSkinName = GetUIObjectByIndex<UITextMeshPro>(4);
		goRoleName = GetUIObjectByIndex<Transform>(5).gameObject;
		txtRoleName = GetUIObjectByIndex<UITextMeshPro>(6);
		goSkinDesc = GetUIObjectByIndex<Transform>(7).gameObject;
		txtSkinDes = GetUIObjectByIndex<UITextMeshPro>(8);
		SkinAttrItemView = GetUIObjectByIndex<Transform>(9);
		contentRight = GetUIObjectByIndex<Transform>(17);
		SkinScrollView = GetUIObjectByIndex<Transform>(18);
		scrollListRoleSkin = GetUIObjectByIndex<UISelectScrollView>(19);
		goTrialCard = GetUIObjectByIndex<Transform>(20).gameObject;
		transObtainTxt = GetUIObjectByIndex<Transform>(21);
		txtExpiredTime = GetUIObjectByIndex<UITextMeshPro>(22);
		goObtainImg = GetUIObjectByIndex<Transform>(23).gameObject;
		goMeansBg = GetUIObjectByIndex<Transform>(24).gameObject;
		txtMeans = GetUIObjectByIndex<UITextMeshPro>(25);
		contentExperience = GetUIObjectByIndex<Transform>(26);
		imgTimeBg = GetUIObjectByIndex<Image>(27);
		txtRemainTime = GetUIObjectByIndex<UITextMeshPro>(28);
		btnGoShopByRole = GetUIObjectByIndex<UIButton>(29);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(30);
		btnGoShopBySkin = GetUIObjectByIndex<UIButton>(31);
		txtBuySkin = GetUIObjectByIndex<UITextMeshPro>(32);
		transItemConsume = GetUIObjectByIndex<Transform>(33);
		btnSynthesis = GetUIObjectByIndex<UIButton>(37);
		btnExperienceWear = GetUIObjectByIndex<UIButton>(38);
		transCondition = GetUIObjectByIndex<Transform>(44);
		transWearing = GetUIObjectByIndex<Transform>(45);
		btnShare = GetUIObjectByIndex<UIButton>(46);
		btnChangeLoad = GetUIObjectByIndex<UIButton>(47);
		txtCurMode = GetUIObjectByIndex<UITextMeshPro>(48);
		SubpackageProgress = GetUIObjectByIndex<Transform>(49);
	}
}
