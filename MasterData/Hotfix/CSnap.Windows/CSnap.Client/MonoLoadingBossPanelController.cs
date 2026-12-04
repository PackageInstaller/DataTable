using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLoadingBossPanelController : UIMonoBase
{
	public Button btnBg;

	public UITextMeshPro txtSlider;

	public Slider sliderValue;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnBg = GetUIObjectByIndex<Button>(0);
		txtSlider = GetUIObjectByIndex<UITextMeshPro>(1);
		sliderValue = GetUIObjectByIndex<Slider>(2);
	}
}
