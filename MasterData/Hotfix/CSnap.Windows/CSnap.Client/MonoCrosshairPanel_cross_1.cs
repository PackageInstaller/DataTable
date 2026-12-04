using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCrosshairPanel_cross_1 : UIMonoBase
{
	public Image imgmid;

	public Image imgtop;

	public Image imgbot;

	public Image imgleft;

	public Image imgright;

	public Image imgprohibit;

	public Image imghit1;

	public Image imghit2;

	public Image imghit3;

	public Image imghit4;

	public Image imgdistance;

	public UITextMeshPro txtdistance;

	public Slider sliderammunitionalone;

	public Slider sliderammunitioncontinuity;

	public UITextMeshPro txtammunition;

	public Image imgammocount;

	public RectTransform hitFeedback;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgmid = GetUIObjectByIndex<Image>(0);
		imgtop = GetUIObjectByIndex<Image>(1);
		imgbot = GetUIObjectByIndex<Image>(2);
		imgleft = GetUIObjectByIndex<Image>(3);
		imgright = GetUIObjectByIndex<Image>(4);
		imgprohibit = GetUIObjectByIndex<Image>(5);
		imghit1 = GetUIObjectByIndex<Image>(6);
		imghit2 = GetUIObjectByIndex<Image>(7);
		imghit3 = GetUIObjectByIndex<Image>(8);
		imghit4 = GetUIObjectByIndex<Image>(9);
		imgdistance = GetUIObjectByIndex<Image>(10);
		txtdistance = GetUIObjectByIndex<UITextMeshPro>(11);
		sliderammunitionalone = GetUIObjectByIndex<Slider>(12);
		sliderammunitioncontinuity = GetUIObjectByIndex<Slider>(13);
		txtammunition = GetUIObjectByIndex<UITextMeshPro>(14);
		imgammocount = GetUIObjectByIndex<Image>(15);
	}
}
