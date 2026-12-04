using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBattleResultWindowController : UIMonoBase
{
	public Transform content;

	public RawImage rawimgBg;

	public Transform contentShowResult;

	public UITextMeshPro txtVictory;

	public Button btnShare;

	public Button btnReport;

	public Button btnAddFriend;

	public Button btnContinue;

	public Button btnChangeInfo;

	public UITextMeshPro txtDesFunc;

	public Button btnShowInfoSel;

	public GameObject goIsShowInfo;

	public Transform transSign1;

	public Transform transSign2;

	public Transform transSign3;

	public override void RegisterUI()
	{
		base.RegisterUI();
		content = GetUIObjectByIndex<Transform>(0);
		rawimgBg = GetUIObjectByIndex<RawImage>(1);
		contentShowResult = GetUIObjectByIndex<Transform>(2);
		txtVictory = GetUIObjectByIndex<UITextMeshPro>(3);
		btnShare = GetUIObjectByIndex<Button>(4);
		btnReport = GetUIObjectByIndex<Button>(5);
		btnAddFriend = GetUIObjectByIndex<Button>(6);
		btnContinue = GetUIObjectByIndex<Button>(7);
		btnChangeInfo = GetUIObjectByIndex<Button>(8);
		txtDesFunc = GetUIObjectByIndex<UITextMeshPro>(9);
		btnShowInfoSel = GetUIObjectByIndex<Button>(10);
		goIsShowInfo = GetUIObjectByIndex<Transform>(11).gameObject;
		transSign1 = GetUIObjectByIndex<Transform>(12);
		transSign2 = GetUIObjectByIndex<Transform>(13);
		transSign3 = GetUIObjectByIndex<Transform>(14);
	}
}
