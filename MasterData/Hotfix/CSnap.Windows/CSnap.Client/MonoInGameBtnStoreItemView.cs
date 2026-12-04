using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoInGameBtnStoreItemView : UIMonoBase
{
	public Transform Root;

	public UITextMeshPro txtCurrency;

	public Image imgAddIcon;

	public UITextMeshPro txtAddNum;

	public GameObject goRedDot;

	public GameObject goQuickBuy;

	public UIButton btnRecommand;

	public Image imgQualityBg;

	public Animation aniNormal;

	public Image imgNormalQuality;

	public Animation aniSpecial;

	public Image imgSpecialQuality;

	public Image imgRecommand;

	public UITextMeshPro txtName;

	public UILayoutGroup layoutCost;

	public UITextMeshPro txtRecommand;

	public UIButton btnRefreshStore;

	public GameObject goPreorder;

	public Animation aniFxGlow02;

	public Transform FxLine;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		txtCurrency = GetUIObjectByIndex<UITextMeshPro>(1);
		imgAddIcon = GetUIObjectByIndex<Image>(2);
		txtAddNum = GetUIObjectByIndex<UITextMeshPro>(3);
		goRedDot = GetUIObjectByIndex<Transform>(4).gameObject;
		goQuickBuy = GetUIObjectByIndex<Transform>(5).gameObject;
		btnRecommand = GetUIObjectByIndex<UIButton>(6);
		imgQualityBg = GetUIObjectByIndex<Image>(7);
		aniNormal = GetUIObjectByIndex<Animation>(8);
		imgNormalQuality = GetUIObjectByIndex<Image>(9);
		aniSpecial = GetUIObjectByIndex<Animation>(10);
		imgSpecialQuality = GetUIObjectByIndex<Image>(11);
		imgRecommand = GetUIObjectByIndex<Image>(12);
		txtName = GetUIObjectByIndex<UITextMeshPro>(13);
		layoutCost = GetUIObjectByIndex<UILayoutGroup>(14);
		txtRecommand = GetUIObjectByIndex<UITextMeshPro>(15);
		btnRefreshStore = GetUIObjectByIndex<UIButton>(16);
		goPreorder = GetUIObjectByIndex<Transform>(17).gameObject;
		aniFxGlow02 = GetUIObjectByIndex<Animation>(18);
		FxLine = GetUIObjectByIndex<Transform>(19);
	}
}
