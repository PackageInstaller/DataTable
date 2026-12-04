using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRoleAvatarDecorationPanelController : UIMonoBase
{
	public Transform grpRoleInfo;

	public UISelectScrollView scrollDecorationType;

	public UISelectScrollView scrollListLocation;

	public Image imgQuility;

	public UITextMeshPro txtPart;

	public UITextMeshPro txtDecorateName;

	public UISelectScrollView scrollListDecoration;

	public UISelectScrollView scrollListTrailing;

	public UIToggleEx toggleApplyAllRole;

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

	public UIButton btnSpeedy;

	public Image imgAttr;

	public MonoSubpackageProgress SubpackageProgress;

	public override void RegisterUI()
	{
		base.RegisterUI();
		grpRoleInfo = GetUIObjectByIndex<Transform>(0);
		scrollDecorationType = GetUIObjectByIndex<UISelectScrollView>(4);
		scrollListLocation = GetUIObjectByIndex<UISelectScrollView>(5);
		imgQuility = GetUIObjectByIndex<Image>(6);
		txtPart = GetUIObjectByIndex<UITextMeshPro>(7);
		txtDecorateName = GetUIObjectByIndex<UITextMeshPro>(8);
		scrollListDecoration = GetUIObjectByIndex<UISelectScrollView>(9);
		scrollListTrailing = GetUIObjectByIndex<UISelectScrollView>(10);
		toggleApplyAllRole = GetUIObjectByIndex<UIToggleEx>(11);
		goTrialCard = GetUIObjectByIndex<Transform>(12).gameObject;
		transObtainTxt = GetUIObjectByIndex<Transform>(13);
		txtExpiredTime = GetUIObjectByIndex<UITextMeshPro>(14);
		goObtainImg = GetUIObjectByIndex<Transform>(15).gameObject;
		goEquip = GetUIObjectByIndex<Transform>(16).gameObject;
		btnEquip = GetUIObjectByIndex<UIButton>(17);
		txtEnterEquip = GetUIObjectByIndex<UITextMeshPro>(18);
		goReplace = GetUIObjectByIndex<Transform>(19).gameObject;
		btnReplace = GetUIObjectByIndex<UIButton>(20);
		txtEnterReplace = GetUIObjectByIndex<UITextMeshPro>(21);
		goGoToObtain = GetUIObjectByIndex<Transform>(22).gameObject;
		txtMeans = GetUIObjectByIndex<UITextMeshPro>(23);
		btnGoToObtain = GetUIObjectByIndex<UIButton>(24);
		txtEnterObtain = GetUIObjectByIndex<UITextMeshPro>(25);
		goEquiped = GetUIObjectByIndex<Transform>(26).gameObject;
		txtEquiped = GetUIObjectByIndex<UITextMeshPro>(27);
		goCondition = GetUIObjectByIndex<Transform>(28).gameObject;
		txtCondition = GetUIObjectByIndex<UITextMeshPro>(29);
		goGoShopByRole = GetUIObjectByIndex<Transform>(30).gameObject;
		btnGoShopByRole = GetUIObjectByIndex<UIButton>(31);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(32);
		btnSpeedy = GetUIObjectByIndex<UIButton>(33);
		imgAttr = GetUIObjectByIndex<Image>(34);
		SubpackageProgress = GetUIObjectByIndex<MonoSubpackageProgress>(35);
	}
}
