using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoActivityTowerRankPlayerScoreShowItem : UIMonoBase
{
	public GameObject goPlayerData;

	public Transform UserHeadItemView;

	public Transform ComUserTitleItem;

	public UITextMeshPro txtPlayerName;

	public GameObject goWinNum;

	public UITextMeshPro txtPlayerScore;

	public GameObject goEmpty;

	public UIButton btnReward;

	public Transform Root;

	public UITextMeshPro txtRewardNum;

	public Image imgRewardIcon;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goPlayerData = GetUIObjectByIndex<Transform>(0).gameObject;
		UserHeadItemView = GetUIObjectByIndex<Transform>(1);
		ComUserTitleItem = GetUIObjectByIndex<Transform>(2);
		txtPlayerName = GetUIObjectByIndex<UITextMeshPro>(6);
		goWinNum = GetUIObjectByIndex<Transform>(7).gameObject;
		txtPlayerScore = GetUIObjectByIndex<UITextMeshPro>(8);
		goEmpty = UIMonoBase.FindUIObjectPath<Transform>(transform, "content/#go_Empty").gameObject;
		btnReward = GetUIObjectByIndex<UIButton>(9);
		Root = GetUIObjectByIndex<Transform>(10);
		txtRewardNum = GetUIObjectByIndex<UITextMeshPro>(11);
		imgRewardIcon = GetUIObjectByIndex<Image>(12);
	}
}
