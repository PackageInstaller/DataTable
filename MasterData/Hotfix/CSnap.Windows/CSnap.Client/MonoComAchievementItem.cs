using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoComAchievementItem : UIMonoBase
{
	public UITextMeshPro txtTitle;

	public UITextMeshPro txtDes;

	public Slider sliderProgress;

	public UIScrollView scrollReward;

	public Transform transNotComplete;

	public UIButton btnRecive;

	public Transform transRecived;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(0);
		txtDes = GetUIObjectByIndex<UITextMeshPro>(1);
		sliderProgress = GetUIObjectByIndex<Slider>(2);
		scrollReward = GetUIObjectByIndex<UIScrollView>(3);
		transNotComplete = GetUIObjectByIndex<Transform>(4);
		btnRecive = GetUIObjectByIndex<UIButton>(5);
		transRecived = GetUIObjectByIndex<Transform>(6);
	}
}
