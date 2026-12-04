using UnityEngine;

namespace CSnap.Client;

public class MonoLaunchActivityCardCollectUnFoldPanelController : UIMonoBase
{
	public UIButton btnSimpleclose;

	public GameObject goLeft;

	public UISelectScrollView scrollLeftTab;

	public UIButton btnClose;

	public UITextMeshPro txtTitle;

	public GameObject goEmpty;

	public UITextMeshPro txtEmpty;

	public UIScrollView scrollList;

	public GameObject goListBtn;

	public GameObject goCardBag;

	public UITextMeshPro txtPackageNum;

	public UITextMeshPro txtEndHint;

	public GameObject goCardBag1;

	public UITextMeshPro txtRewardNum;

	public UITextMeshPro txtExchangeHint;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnSimpleclose = GetUIObjectByIndex<UIButton>(0);
		goLeft = GetUIObjectByIndex<Transform>(1).gameObject;
		scrollLeftTab = GetUIObjectByIndex<UISelectScrollView>(2);
		btnClose = GetUIObjectByIndex<UIButton>(4);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(5);
		goEmpty = GetUIObjectByIndex<Transform>(6).gameObject;
		txtEmpty = GetUIObjectByIndex<UITextMeshPro>(7);
		scrollList = GetUIObjectByIndex<UIScrollView>(8);
		goListBtn = GetUIObjectByIndex<Transform>(9).gameObject;
		goCardBag = GetUIObjectByIndex<Transform>(10).gameObject;
		txtPackageNum = GetUIObjectByIndex<UITextMeshPro>(11);
		txtEndHint = GetUIObjectByIndex<UITextMeshPro>(12);
		goCardBag1 = GetUIObjectByIndex<Transform>(13).gameObject;
		txtRewardNum = GetUIObjectByIndex<UITextMeshPro>(14);
		txtExchangeHint = GetUIObjectByIndex<UITextMeshPro>(15);
	}
}
