using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoActivityTaskCellIItem : UIMonoBase
{
	public GameObject goDoing;

	public RawImage rawimgDoingBg;

	public Image imgTitleBg;

	public GameObject goComplete;

	public RawImage rawimgCompleteBg;

	public GameObject goReceive;

	public UITextMeshPro txtTitle;

	public UIScrollView scrollItem;

	public GameObject goGoto;

	public UITextMeshPro txtGotoProgress;

	public UIButton btnGoto;

	public Image imgGoto;

	public UIButton btnRecive;

	public Image imgRecive;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goDoing = GetUIObjectByIndex<Transform>(0).gameObject;
		rawimgDoingBg = GetUIObjectByIndex<RawImage>(1);
		imgTitleBg = GetUIObjectByIndex<Image>(2);
		goComplete = GetUIObjectByIndex<Transform>(3).gameObject;
		rawimgCompleteBg = GetUIObjectByIndex<RawImage>(4);
		goReceive = GetUIObjectByIndex<Transform>(5).gameObject;
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(6);
		scrollItem = GetUIObjectByIndex<UIScrollView>(7);
		goGoto = GetUIObjectByIndex<Transform>(8).gameObject;
		txtGotoProgress = GetUIObjectByIndex<UITextMeshPro>(9);
		btnGoto = GetUIObjectByIndex<UIButton>(10);
		imgGoto = GetUIObjectByIndex<Image>(11);
		btnRecive = GetUIObjectByIndex<UIButton>(12);
		imgRecive = GetUIObjectByIndex<Image>(13);
	}
}
