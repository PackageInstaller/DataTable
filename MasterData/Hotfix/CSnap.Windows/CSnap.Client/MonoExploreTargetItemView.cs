using UnityEngine.UI;

namespace CSnap.Client;

public class MonoExploreTargetItemView : UIMonoBase
{
	public UIButton btnBgBtn;

	public UITextMeshPro txtExploreLevel;

	public Slider sliderProgress;

	public UITextMeshPro txtLevel;

	public UITextMeshPro txtRomaLevel;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnBgBtn = GetUIObjectByIndex<UIButton>(0);
		txtExploreLevel = GetUIObjectByIndex<UITextMeshPro>(1);
		sliderProgress = GetUIObjectByIndex<Slider>(2);
		txtLevel = GetUIObjectByIndex<UITextMeshPro>(3);
		txtRomaLevel = GetUIObjectByIndex<UITextMeshPro>(4);
	}
}
