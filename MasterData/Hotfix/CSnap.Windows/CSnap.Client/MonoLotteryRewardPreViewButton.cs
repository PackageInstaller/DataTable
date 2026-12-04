using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLotteryRewardPreViewButton : UIMonoBase
{
	public Image imgBg;

	public GameObject goHaveDone;

	public Image imgDoneIcon;

	public GameObject goGotoShow;

	public Image imgCheck;

	public UITextMeshPro txtRewardName;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgBg = GetUIObjectByIndex<Image>(0);
		goHaveDone = GetUIObjectByIndex<Transform>(1).gameObject;
		imgDoneIcon = GetUIObjectByIndex<Image>(2);
		goGotoShow = GetUIObjectByIndex<Transform>(3).gameObject;
		imgCheck = GetUIObjectByIndex<Image>(4);
		txtRewardName = GetUIObjectByIndex<UITextMeshPro>(5);
	}
}
