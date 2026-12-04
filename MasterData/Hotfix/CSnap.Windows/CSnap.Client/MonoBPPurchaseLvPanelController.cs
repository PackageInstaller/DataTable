using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBPPurchaseLvPanelController : UIMonoBase
{
	public Transform Root;

	public Transform SimpleReturnBgBtnItem;

	public UITextMeshPro txtTitle;

	public Transform ComReturnBtnItem;

	public Image imgQualityLine;

	public GameObject goTitleDeco;

	public UIScrollView scrollLv;

	public UIScrollView scrollReward;

	public UIButton btnBuy;

	public UITextMeshPro txtEnter;

	public Transform transItemConsume;

	public Transform transResource;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		SimpleReturnBgBtnItem = GetUIObjectByIndex<Transform>(1);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(2);
		ComReturnBtnItem = GetUIObjectByIndex<Transform>(3);
		imgQualityLine = GetUIObjectByIndex<Image>(4);
		goTitleDeco = GetUIObjectByIndex<Transform>(5).gameObject;
		scrollLv = GetUIObjectByIndex<UIScrollView>(6);
		scrollReward = GetUIObjectByIndex<UIScrollView>(7);
		btnBuy = GetUIObjectByIndex<UIButton>(8);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(9);
		transItemConsume = GetUIObjectByIndex<Transform>(10);
		transResource = GetUIObjectByIndex<Transform>(14);
	}
}
