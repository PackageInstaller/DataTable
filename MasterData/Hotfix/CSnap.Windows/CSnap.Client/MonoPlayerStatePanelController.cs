using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoPlayerStatePanelController : UIMonoBase
{
	public Transform imgHpBg;

	public Image imgHpLastHit;

	public Image imgHpTemp;

	public Image imgHpCurrent;

	public Slider sliderHpeffct;

	public Transform transFxLight;

	public Transform imgArmorBg;

	public Image imgArmorLastHit;

	public Image imgArmorValue;

	public Slider sliderArmoreffect;

	public Transform transCanvasgroup;

	public Animation animationHeadhp;

	public Slider sliderHpDelay;

	public Slider sliderHpTrue;

	public Animation animationArmor;

	public Slider sliderArmorDelay;

	public Slider sliderArmorTrue;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgHpBg = GetUIObjectByIndex<Transform>(0);
		imgHpLastHit = GetUIObjectByIndex<Image>(1);
		imgHpTemp = GetUIObjectByIndex<Image>(2);
		imgHpCurrent = GetUIObjectByIndex<Image>(3);
		sliderHpeffct = GetUIObjectByIndex<Slider>(4);
		transFxLight = GetUIObjectByIndex<Transform>(5);
		imgArmorBg = GetUIObjectByIndex<Transform>(6);
		imgArmorLastHit = GetUIObjectByIndex<Image>(7);
		imgArmorValue = GetUIObjectByIndex<Image>(8);
		sliderArmoreffect = GetUIObjectByIndex<Slider>(9);
		transCanvasgroup = GetUIObjectByIndex<Transform>(10);
		animationHeadhp = GetUIObjectByIndex<Animation>(11);
		sliderHpDelay = GetUIObjectByIndex<Slider>(12);
		sliderHpTrue = GetUIObjectByIndex<Slider>(13);
		animationArmor = GetUIObjectByIndex<Animation>(14);
		sliderArmorDelay = GetUIObjectByIndex<Slider>(15);
		sliderArmorTrue = GetUIObjectByIndex<Slider>(16);
	}
}
