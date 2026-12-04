namespace CSnap.Client;

public class MonoMatchPhaseTimePanelController : UIMonoBase
{
	public UIImageSlider sliderPOICD;

	public UITextMeshPro txtTime;

	public override void RegisterUI()
	{
		base.RegisterUI();
		sliderPOICD = GetUIObjectByIndex<UIImageSlider>(0);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(1);
	}
}
