using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCrosshairPanel_cross : UIMonoBase
{
	public Image imgmid;

	public Image imgtop;

	public Image imgbot;

	public Image imgleft;

	public Image imgright;

	public Image imgprohibit;

	public Image imgdistance;

	public UITextMeshPro txtdistance;

	public Slider sliderammunitionalone;

	public Slider sliderammunitioncontinuity;

	public UITextMeshPro txtammunition;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgmid = GetUIObjectByIndex<Image>(0);
		imgtop = GetUIObjectByIndex<Image>(1);
		imgbot = GetUIObjectByIndex<Image>(2);
		imgleft = GetUIObjectByIndex<Image>(3);
		imgright = GetUIObjectByIndex<Image>(4);
		imgprohibit = GetUIObjectByIndex<Image>(5);
		imgdistance = GetUIObjectByIndex<Image>(6);
		txtdistance = GetUIObjectByIndex<UITextMeshPro>(7);
		sliderammunitionalone = GetUIObjectByIndex<Slider>(8);
		sliderammunitioncontinuity = GetUIObjectByIndex<Slider>(9);
		txtammunition = GetUIObjectByIndex<UITextMeshPro>(10);
	}
}
