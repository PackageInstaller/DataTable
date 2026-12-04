using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBattleResultScorePanelController : UIMonoBase
{
	public Transform Root;

	public GameObject goTitle;

	public UITextMeshPro txtTitle;

	public Transform transBlueTeam;

	public GameObject goBlueTeamRoot;

	public Image imgBgGlowWinB;

	public GameObject goBlueWin;

	public UITextMeshPro txtBlueScore;

	public UIList_New listBlueScoreItem;

	public Transform transRedTeam;

	public GameObject goRedTeamRoot;

	public Image imgBgGlowWinR;

	public GameObject goRedWin;

	public UITextMeshPro txtRedScore;

	public UIList_New listRedScoreItem;

	public GameObject goBg;

	public Transform grpRoundHint;

	public GameObject goBlueReward;

	public UITextMeshPro txtBlueScoreNum;

	public Transform uilistHintText;

	public UITextMeshPro txtHintDesc1;

	public UITextMeshPro txtHintDesc2;

	public UITextMeshPro txtHintDesc3;

	public GameObject goRedReward;

	public UITextMeshPro txtRedScoreNum;

	public Transform fxGlowB;

	public Transform fxGlowR;

	public GameObject goFxB;

	public GameObject goFxR;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		goTitle = GetUIObjectByIndex<Transform>(1).gameObject;
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(2);
		transBlueTeam = GetUIObjectByIndex<Transform>(3);
		goBlueTeamRoot = GetUIObjectByIndex<Transform>(4).gameObject;
		imgBgGlowWinB = GetUIObjectByIndex<Image>(5);
		goBlueWin = GetUIObjectByIndex<Transform>(6).gameObject;
		txtBlueScore = GetUIObjectByIndex<UITextMeshPro>(7);
		listBlueScoreItem = GetUIObjectByIndex<UIList_New>(8);
		transRedTeam = GetUIObjectByIndex<Transform>(12);
		goRedTeamRoot = GetUIObjectByIndex<Transform>(13).gameObject;
		imgBgGlowWinR = GetUIObjectByIndex<Image>(14);
		goRedWin = GetUIObjectByIndex<Transform>(15).gameObject;
		txtRedScore = GetUIObjectByIndex<UITextMeshPro>(16);
		listRedScoreItem = GetUIObjectByIndex<UIList_New>(17);
		goBg = GetUIObjectByIndex<Transform>(18).gameObject;
		grpRoundHint = GetUIObjectByIndex<Transform>(19);
		goBlueReward = GetUIObjectByIndex<Transform>(20).gameObject;
		txtBlueScoreNum = GetUIObjectByIndex<UITextMeshPro>(21);
		uilistHintText = GetUIObjectByIndex<Transform>(22);
		txtHintDesc1 = GetUIObjectByIndex<UITextMeshPro>(23);
		txtHintDesc2 = GetUIObjectByIndex<UITextMeshPro>(24);
		txtHintDesc3 = GetUIObjectByIndex<UITextMeshPro>(25);
		goRedReward = GetUIObjectByIndex<Transform>(26).gameObject;
		txtRedScoreNum = GetUIObjectByIndex<UITextMeshPro>(27);
		fxGlowB = GetUIObjectByIndex<Transform>(28);
		fxGlowR = GetUIObjectByIndex<Transform>(29);
		goFxB = GetUIObjectByIndex<Transform>(30).gameObject;
		goFxR = GetUIObjectByIndex<Transform>(31).gameObject;
	}
}
