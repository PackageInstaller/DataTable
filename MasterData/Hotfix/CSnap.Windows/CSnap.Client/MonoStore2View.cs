using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoStore2View : UIMonoBase
{
	public GameObject goMain;

	public GameObject goEmptyTab;

	public UIScrollView scrollList;

	public GameObject goRefresh;

	public UITextMeshPro txtTime;

	public GameObject goAutoRefreshDesc;

	public UIButton btnFree;

	public UITextMeshPro txtFreeRefreshDesc;

	public UIButton btnRefresh;

	public GameObject goDiscount;

	public UITextMeshPro txtDiscount;

	public GameObject goText;

	public Image imgRefreshIcon;

	public UITextMeshPro txtRefreshNum1;

	public UITextMeshPro txtNum2;

	public UITextMeshPro txtEnter;

	public UIButton btnRefreshEnd;

	public GameObject goEmpty;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goMain = GetUIObjectByIndex<Transform>(0).gameObject;
		goEmptyTab = GetUIObjectByIndex<Transform>(1).gameObject;
		scrollList = GetUIObjectByIndex<UIScrollView>(2);
		goRefresh = GetUIObjectByIndex<Transform>(3).gameObject;
		txtTime = GetUIObjectByIndex<UITextMeshPro>(4);
		goAutoRefreshDesc = GetUIObjectByIndex<Transform>(5).gameObject;
		btnFree = GetUIObjectByIndex<UIButton>(6);
		txtFreeRefreshDesc = GetUIObjectByIndex<UITextMeshPro>(7);
		btnRefresh = GetUIObjectByIndex<UIButton>(8);
		goDiscount = GetUIObjectByIndex<Transform>(9).gameObject;
		txtDiscount = GetUIObjectByIndex<UITextMeshPro>(10);
		goText = GetUIObjectByIndex<Transform>(11).gameObject;
		imgRefreshIcon = GetUIObjectByIndex<Image>(12);
		txtRefreshNum1 = GetUIObjectByIndex<UITextMeshPro>(13);
		txtNum2 = GetUIObjectByIndex<UITextMeshPro>(14);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(15);
		btnRefreshEnd = GetUIObjectByIndex<UIButton>(16);
		goEmpty = GetUIObjectByIndex<Transform>(17).gameObject;
	}
}
