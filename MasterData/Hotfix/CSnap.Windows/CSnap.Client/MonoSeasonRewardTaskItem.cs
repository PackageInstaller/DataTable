using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoSeasonRewardTaskItem : UIMonoBase
{
	public Transform grpNml;

	public UITextMeshPro txtDone;

	public GameObject goCurRank;

	public UIButton btnReceive;

	public UITextMeshPro txtEnter;

	public GameObject goReceived;

	public Image imgIcon;

	public UITextMeshPro txtScore;

	public Transform grpTextLayout;

	public UITextMeshPro txtProgress;

	public UIList_New listReward;

	public override void RegisterUI()
	{
		base.RegisterUI();
		grpNml = GetUIObjectByIndex<Transform>(0);
		txtDone = GetUIObjectByIndex<UITextMeshPro>(1);
		goCurRank = GetUIObjectByIndex<Transform>(2).gameObject;
		btnReceive = GetUIObjectByIndex<UIButton>(3);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(4);
		goReceived = GetUIObjectByIndex<Transform>(5).gameObject;
		imgIcon = GetUIObjectByIndex<Image>(6);
		txtScore = GetUIObjectByIndex<UITextMeshPro>(7);
		grpTextLayout = GetUIObjectByIndex<Transform>(8);
		txtProgress = GetUIObjectByIndex<UITextMeshPro>(9);
		listReward = GetUIObjectByIndex<UIList_New>(10);
	}
}
