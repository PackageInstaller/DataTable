using UnityEngine;

namespace CSnap.Client;

public class MonoUserSkinShowWindowController : UIMonoBase
{
	public ComTitleBar ComTitleBar;

	public UISelectScrollView scrollFoldList;

	public UIButton btnAscending;

	public UIButton btnDescending;

	public GameObject goColorSkin;

	public UISelectScrollView scrollSkinColorList;

	public UISelectScrollView scrollCircleTab;

	public UISelectScrollView scrollListRoleSkin;

	public UISelectScrollView scrollListWeaponSkin;

	public GameObject goTrialCard;

	public Transform transObtainTxt;

	public UITextMeshPro txtExpiredTime;

	public GameObject goObtainImg;

	public GameObject goEquip;

	public UIButton btnEquip;

	public UITextMeshPro txtEnterEquip;

	public GameObject goReplace;

	public UIButton btnReplace;

	public UITextMeshPro txtEnterReplace;

	public GameObject goGoToObtain;

	public UITextMeshPro txtMeans;

	public UIButton btnGoToObtain;

	public UITextMeshPro txtEnterObtain;

	public GameObject goEquiped;

	public UITextMeshPro txtEquiped;

	public GameObject goCondition;

	public UITextMeshPro txtCondition;

	public GameObject goGoShopByRole;

	public UIButton btnGoShopByRole;

	public UITextMeshPro txtEnter;

	public Transform SubpackageProgress;

	public override void RegisterUI()
	{
		base.RegisterUI();
		ComTitleBar = GetUIObjectByIndex<ComTitleBar>(0);
		scrollFoldList = GetUIObjectByIndex<UISelectScrollView>(11);
		btnAscending = GetUIObjectByIndex<UIButton>(12);
		btnDescending = GetUIObjectByIndex<UIButton>(13);
		goColorSkin = GetUIObjectByIndex<Transform>(14).gameObject;
		scrollSkinColorList = GetUIObjectByIndex<UISelectScrollView>(15);
		scrollCircleTab = GetUIObjectByIndex<UISelectScrollView>(16);
		scrollListRoleSkin = GetUIObjectByIndex<UISelectScrollView>(17);
		scrollListWeaponSkin = GetUIObjectByIndex<UISelectScrollView>(18);
		goTrialCard = GetUIObjectByIndex<Transform>(19).gameObject;
		transObtainTxt = GetUIObjectByIndex<Transform>(20);
		txtExpiredTime = GetUIObjectByIndex<UITextMeshPro>(21);
		goObtainImg = GetUIObjectByIndex<Transform>(22).gameObject;
		goEquip = GetUIObjectByIndex<Transform>(23).gameObject;
		btnEquip = GetUIObjectByIndex<UIButton>(24);
		txtEnterEquip = GetUIObjectByIndex<UITextMeshPro>(25);
		goReplace = GetUIObjectByIndex<Transform>(26).gameObject;
		btnReplace = GetUIObjectByIndex<UIButton>(27);
		txtEnterReplace = GetUIObjectByIndex<UITextMeshPro>(28);
		goGoToObtain = GetUIObjectByIndex<Transform>(29).gameObject;
		txtMeans = GetUIObjectByIndex<UITextMeshPro>(30);
		btnGoToObtain = GetUIObjectByIndex<UIButton>(31);
		txtEnterObtain = GetUIObjectByIndex<UITextMeshPro>(32);
		goEquiped = GetUIObjectByIndex<Transform>(33).gameObject;
		txtEquiped = GetUIObjectByIndex<UITextMeshPro>(34);
		goCondition = GetUIObjectByIndex<Transform>(35).gameObject;
		txtCondition = GetUIObjectByIndex<UITextMeshPro>(36);
		goGoShopByRole = GetUIObjectByIndex<Transform>(37).gameObject;
		btnGoShopByRole = GetUIObjectByIndex<UIButton>(38);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(39);
		SubpackageProgress = GetUIObjectByIndex<Transform>(40);
	}
}
