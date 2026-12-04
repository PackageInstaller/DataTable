using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBattleResultMainWindowController : UIMonoBase
{
	public RawImage rawImgBg;

	public Transform content;

	public Transform grpTop;

	public UITextMeshPro txtBattleRes;

	public Transform grpPvpRes;

	public UITextMeshPro txtBattleResPvp;

	public UITextMeshPro txtBattleResOwner;

	public UITextMeshPro txtBattleResSuffix;

	public UITextMeshPro txtBattleResEnemy;

	public UITextMeshPro txtMode;

	public UITextMeshPro txtMapName;

	public UITextMeshPro txtMapSuffix;

	public UITextMeshPro txtMapTime;

	public UIToggleEx toggleDefaultData;

	public UIButton btnShare;

	public UIButton btnNext;

	public UITextMeshPro txtNext;

	public UIButton btnContinue;

	public UITextMeshPro txtContinue;

	public override void RegisterUI()
	{
		base.RegisterUI();
		rawImgBg = GetUIObjectByIndex<RawImage>(0);
		content = GetUIObjectByIndex<Transform>(1);
		grpTop = GetUIObjectByIndex<Transform>(2);
		txtBattleRes = GetUIObjectByIndex<UITextMeshPro>(3);
		grpPvpRes = GetUIObjectByIndex<Transform>(4);
		txtBattleResPvp = GetUIObjectByIndex<UITextMeshPro>(5);
		txtBattleResOwner = GetUIObjectByIndex<UITextMeshPro>(6);
		txtBattleResSuffix = GetUIObjectByIndex<UITextMeshPro>(7);
		txtBattleResEnemy = GetUIObjectByIndex<UITextMeshPro>(8);
		txtMode = GetUIObjectByIndex<UITextMeshPro>(9);
		txtMapName = GetUIObjectByIndex<UITextMeshPro>(10);
		txtMapSuffix = GetUIObjectByIndex<UITextMeshPro>(11);
		txtMapTime = GetUIObjectByIndex<UITextMeshPro>(12);
		toggleDefaultData = GetUIObjectByIndex<UIToggleEx>(13);
		btnShare = GetUIObjectByIndex<UIButton>(14);
		btnNext = GetUIObjectByIndex<UIButton>(15);
		txtNext = GetUIObjectByIndex<UITextMeshPro>(16);
		btnContinue = GetUIObjectByIndex<UIButton>(17);
		txtContinue = GetUIObjectByIndex<UITextMeshPro>(18);
	}
}
