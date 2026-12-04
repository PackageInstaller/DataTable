using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLotteryTreeTabItem : UIMonoBase
{
	public GameObject goNormalTabItem;

	public Image imgBg;

	public UITextMeshPro txtTitle;

	public GameObject goNew;

	public GameObject goSecondTabItem;

	public Image imgSecondBg;

	public UITextMeshPro txtSecondTitle;

	public GameObject goSecondNew;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goNormalTabItem = GetUIObjectByIndex<Transform>(0).gameObject;
		imgBg = GetUIObjectByIndex<Image>(1);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(2);
		goNew = GetUIObjectByIndex<Transform>(3).gameObject;
		goSecondTabItem = GetUIObjectByIndex<Transform>(4).gameObject;
		imgSecondBg = GetUIObjectByIndex<Image>(5);
		txtSecondTitle = GetUIObjectByIndex<UITextMeshPro>(6);
		goSecondNew = GetUIObjectByIndex<Transform>(7).gameObject;
	}
}
