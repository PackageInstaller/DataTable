using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoSprintPanelController : UIMonoBase
{
	public Animation animationCD;

	public UISelectable selectableContent;

	public Image imgIcon;

	public Transform recttransImage;

	public Slider sliderTime;

	public UITextMeshPro txtTime;

	public UIList_New listNum;

	public Image imgForbiden;

	public Transform animationFxBtnLight;

	public override void RegisterUI()
	{
		base.RegisterUI();
		animationCD = GetUIObjectByIndex<Animation>(0);
		selectableContent = GetUIObjectByIndex<UISelectable>(1);
		imgIcon = GetUIObjectByIndex<Image>(2);
		recttransImage = GetUIObjectByIndex<Transform>(3);
		sliderTime = GetUIObjectByIndex<Slider>(4);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(5);
		listNum = GetUIObjectByIndex<UIList_New>(6);
		imgForbiden = GetUIObjectByIndex<Image>(8);
		animationFxBtnLight = GetUIObjectByIndex<Transform>(9);
	}
}
