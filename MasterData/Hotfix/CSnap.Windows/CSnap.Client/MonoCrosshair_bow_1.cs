using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCrosshair_bow_1 : UIMonoBase
{
	public Image imgprohibit;

	public Image imgdistance;

	public UITextMeshPro txtdistance;

	public Slider sliderammunitionalone;

	public Slider sliderammunitioncontinuity;

	public UITextMeshPro txtammunition;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgprohibit = GetUIObjectByIndex<Image>(0);
		imgdistance = GetUIObjectByIndex<Image>(1);
		txtdistance = GetUIObjectByIndex<UITextMeshPro>(2);
		sliderammunitionalone = GetUIObjectByIndex<Slider>(3);
		sliderammunitioncontinuity = GetUIObjectByIndex<Slider>(4);
		txtammunition = GetUIObjectByIndex<UITextMeshPro>(5);
	}
}
