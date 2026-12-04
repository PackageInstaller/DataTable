using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoActivityBattleTaskCellItem : UIMonoBase
{
	public GameObject goDoing;

	public Image imgDecoD;

	public GameObject goComplete;

	public Image imgBg;

	public Image imgGradient;

	public Image imgDecoC;

	public GameObject goReceive;

	public Image imgDecoR;

	public UITextMeshPro txtTitle;

	public UIScrollView scrollItem;

	public GameObject goGoto;

	public UITextMeshPro txtGotoProgress;

	public UIButton btnGoto;

	public UIButton btnRecive;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goDoing = GetUIObjectByIndex<Transform>(0).gameObject;
		imgDecoD = GetUIObjectByIndex<Image>(1);
		goComplete = GetUIObjectByIndex<Transform>(2).gameObject;
		imgBg = GetUIObjectByIndex<Image>(3);
		imgGradient = GetUIObjectByIndex<Image>(4);
		imgDecoC = GetUIObjectByIndex<Image>(5);
		goReceive = GetUIObjectByIndex<Transform>(6).gameObject;
		imgDecoR = GetUIObjectByIndex<Image>(7);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(8);
		scrollItem = GetUIObjectByIndex<UIScrollView>(9);
		goGoto = GetUIObjectByIndex<Transform>(10).gameObject;
		txtGotoProgress = GetUIObjectByIndex<UITextMeshPro>(11);
		btnGoto = GetUIObjectByIndex<UIButton>(12);
		btnRecive = GetUIObjectByIndex<UIButton>(13);
	}
}
