using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCrosshairPanel_point : UIMonoBase
{
	public Image imgmid;

	public Image imgprohibit;

	public Image imgdistance;

	public UITextMeshPro txtdistance;

	public Slider sliderammunitionalone;

	public Slider sliderammunitioncontinuity;

	public UITextMeshPro txtammunition;

	public Image imgammocount;

	public RectTransform hitFeedback;

	public Image imghit1;

	public Image imghit2;

	public Image imghit3;

	public Image imghit4;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgmid = GetUIObjectByIndex<Image>(0);
		imgprohibit = GetUIObjectByIndex<Image>(1);
		imgdistance = GetUIObjectByIndex<Image>(2);
		txtdistance = GetUIObjectByIndex<UITextMeshPro>(3);
		sliderammunitionalone = GetUIObjectByIndex<Slider>(4);
		sliderammunitioncontinuity = GetUIObjectByIndex<Slider>(5);
		txtammunition = GetUIObjectByIndex<UITextMeshPro>(6);
		imgammocount = GetUIObjectByIndex<Image>(7);
	}
}
