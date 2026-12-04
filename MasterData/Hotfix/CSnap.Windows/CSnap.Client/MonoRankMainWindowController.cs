using TMPro;
using UnityEngine;

namespace CSnap.Client;

public class MonoRankMainWindowController : UIMonoBase
{
	public GameObject goBtnSecTypeSel;

	public UIButton btnSecTypeSel;

	public TextMeshProUGUI txtSecNameSel;

	public GameObject goPVPHint;

	public TextMeshProUGUI txtLevel;

	public GameObject goLoadingT;

	public UIScrollView scrollRankList;

	public GameObject goLoadingB;

	public GameObject goEmpty;

	public GameObject goSecTypeList;

	public UIScrollView scrollSecType;

	public Transform RankListPlayerInfoItem;

	public ComTitleBar ComTitleBar;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goBtnSecTypeSel = GetUIObjectByIndex<Transform>(0).gameObject;
		btnSecTypeSel = GetUIObjectByIndex<UIButton>(1);
		txtSecNameSel = GetUIObjectByIndex<TextMeshProUGUI>(2);
		goPVPHint = GetUIObjectByIndex<Transform>(3).gameObject;
		txtLevel = GetUIObjectByIndex<TextMeshProUGUI>(4);
		goLoadingT = GetUIObjectByIndex<Transform>(5).gameObject;
		scrollRankList = GetUIObjectByIndex<UIScrollView>(6);
		goLoadingB = GetUIObjectByIndex<Transform>(7).gameObject;
		goEmpty = GetUIObjectByIndex<Transform>(8).gameObject;
		goSecTypeList = GetUIObjectByIndex<Transform>(9).gameObject;
		scrollSecType = GetUIObjectByIndex<UIScrollView>(10);
		RankListPlayerInfoItem = GetUIObjectByIndex<Transform>(11);
		ComTitleBar = GetUIObjectByIndex<ComTitleBar>(31);
	}
}
