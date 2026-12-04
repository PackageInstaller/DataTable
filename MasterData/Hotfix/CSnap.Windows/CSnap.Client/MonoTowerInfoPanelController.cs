using UnityEngine;

namespace CSnap.Client;

public class MonoTowerInfoPanelController : UIMonoBase
{
	public Transform Root;

	public Transform SimpleReturnBgBtnItem;

	public UITextMeshPro txtTitle;

	public Transform ComReturnBtnItem;

	public UISelectScrollView scrollLeftTab;

	public UISelectScrollView scrollTopTab;

	public GameObject goGradeReward;

	public UIScrollView scrollScoreRewardInfo;

	public GameObject goBossReward;

	public UIScrollView scrollBossReward;

	public GameObject goMapInfo;

	public UIScrollView scrollMapInfo;

	public GameObject goMonsterInfo;

	public UIList_New listBoss;

	public UIList_New listMonster;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		SimpleReturnBgBtnItem = GetUIObjectByIndex<Transform>(1);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(2);
		ComReturnBtnItem = GetUIObjectByIndex<Transform>(3);
		scrollLeftTab = GetUIObjectByIndex<UISelectScrollView>(4);
		scrollTopTab = GetUIObjectByIndex<UISelectScrollView>(5);
		goGradeReward = GetUIObjectByIndex<Transform>(6).gameObject;
		scrollScoreRewardInfo = GetUIObjectByIndex<UIScrollView>(7);
		goBossReward = GetUIObjectByIndex<Transform>(8).gameObject;
		scrollBossReward = GetUIObjectByIndex<UIScrollView>(9);
		goMapInfo = GetUIObjectByIndex<Transform>(10).gameObject;
		scrollMapInfo = GetUIObjectByIndex<UIScrollView>(11);
		goMonsterInfo = GetUIObjectByIndex<Transform>(12).gameObject;
		listBoss = GetUIObjectByIndex<UIList_New>(13);
		listMonster = GetUIObjectByIndex<UIList_New>(21);
	}
}
