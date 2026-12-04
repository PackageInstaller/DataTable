using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLotteryTabItem : UIMonoBase
{
	public Image imgBg;

	public UITextMeshPro txtTitle;

	public GameObject goNew;

	public GameObject goNormal;

	public GameObject goSelect;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgBg = GetUIObjectByIndex<Image>(0);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(1);
		goNew = GetUIObjectByIndex<Transform>(2).gameObject;
	}
}
