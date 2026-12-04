using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRescueInProgressPanelController : UIMonoBase
{
	public Slider sliderTime;

	public UITextMeshPro txtTime;

	public override void RegisterUI()
	{
		base.RegisterUI();
		sliderTime = GetUIObjectByIndex<Slider>(0);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(1);
	}
}
