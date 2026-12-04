using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoPVPActiveTargetItemView : UIMonoBase
{
	public UIButton btnRoot;

	public Transform transRootComplete;

	public Transform transRootWorking;

	public Image imgIcon;

	public UIImageSlider sliderProgressBg;

	public UITextMeshPro txtNextTargetCount;

	public UIButton btnView;

	public UITextMeshPro txtNextReward;

	public UITextMeshPro txtScoreAchieved;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnRoot = GetUIObjectByIndex<UIButton>(0);
		transRootComplete = GetUIObjectByIndex<Transform>(1);
		transRootWorking = GetUIObjectByIndex<Transform>(2);
		imgIcon = GetUIObjectByIndex<Image>(3);
		sliderProgressBg = GetUIObjectByIndex<UIImageSlider>(4);
		txtNextTargetCount = GetUIObjectByIndex<UITextMeshPro>(5);
		btnView = GetUIObjectByIndex<UIButton>(6);
		txtNextReward = GetUIObjectByIndex<UITextMeshPro>(7);
		txtScoreAchieved = GetUIObjectByIndex<UITextMeshPro>(8);
	}
}
