using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCrosshairPanel_circle : UIMonoBase
{
	public Image imgbot;

	public Image imgtop;

	public Image imgleft;

	public Image imgright;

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
		imgbot = GetUIObjectByIndex<Image>(0);
		imgtop = GetUIObjectByIndex<Image>(1);
		imgleft = GetUIObjectByIndex<Image>(2);
		imgright = GetUIObjectByIndex<Image>(3);
		imgprohibit = GetUIObjectByIndex<Image>(4);
		imgdistance = GetUIObjectByIndex<Image>(5);
		txtdistance = GetUIObjectByIndex<UITextMeshPro>(6);
		sliderammunitionalone = GetUIObjectByIndex<Slider>(7);
		sliderammunitioncontinuity = GetUIObjectByIndex<Slider>(8);
		txtammunition = GetUIObjectByIndex<UITextMeshPro>(9);
		imgammocount = GetUIObjectByIndex<Image>(10);
	}
}
