using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoPerformanceHistoryPanelController : UIMonoBase
{
	public GameObject goShowPerformance;

	public GameObject goContentInfo;

	public UITextMeshPro txtGameResult;

	public UITextMeshPro txtTroopInfo;

	public UITextMeshPro txtScore;

	public Image imgKill;

	public Image imgDeath;

	public Image imgAssist;

	public Image imgGold;

	public UITextMeshPro txtRank;

	public UIScrollView scrollPerformanceHistory;

	public Transform Content;

	public UIToggleEx toggleShowHistory;

	public UISelectScrollView scrollLeftTab;

	public GameObject goNoData;

	public GameObject goHideData;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goShowPerformance = GetUIObjectByIndex<Transform>(0).gameObject;
		goContentInfo = GetUIObjectByIndex<Transform>(1).gameObject;
		txtGameResult = GetUIObjectByIndex<UITextMeshPro>(2);
		txtTroopInfo = GetUIObjectByIndex<UITextMeshPro>(3);
		txtScore = GetUIObjectByIndex<UITextMeshPro>(4);
		imgKill = GetUIObjectByIndex<Image>(5);
		imgDeath = GetUIObjectByIndex<Image>(6);
		imgAssist = GetUIObjectByIndex<Image>(7);
		imgGold = GetUIObjectByIndex<Image>(8);
		txtRank = GetUIObjectByIndex<UITextMeshPro>(9);
		scrollPerformanceHistory = GetUIObjectByIndex<UIScrollView>(10);
		Content = GetUIObjectByIndex<Transform>(11);
		toggleShowHistory = GetUIObjectByIndex<UIToggleEx>(12);
		scrollLeftTab = GetUIObjectByIndex<UISelectScrollView>(13);
		goNoData = GetUIObjectByIndex<Transform>(14).gameObject;
		goHideData = GetUIObjectByIndex<Transform>(15).gameObject;
	}
}
