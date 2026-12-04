using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoActivityLimitedDropPanelTemplateController : UIMonoBase
{
	public Transform imgRewardBG;

	public UITextMeshPro txtTaskDesc;

	public UITextMeshPro txtProgress;

	public UIScrollView scrollReward;

	public GameObject goComplete;

	public Transform imgCompleteIcon;

	public UIButton btnGoto;

	public Image imgTimeBg;

	public UITextMeshPro txtTime;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgRewardBG = GetUIObjectByIndex<Transform>(0);
		txtTaskDesc = GetUIObjectByIndex<UITextMeshPro>(1);
		txtProgress = GetUIObjectByIndex<UITextMeshPro>(2);
		scrollReward = GetUIObjectByIndex<UIScrollView>(3);
		goComplete = GetUIObjectByIndex<Transform>(4).gameObject;
		imgCompleteIcon = GetUIObjectByIndex<Transform>(5);
		btnGoto = GetUIObjectByIndex<UIButton>(6);
		imgTimeBg = GetUIObjectByIndex<Image>(7);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(8);
	}
}
