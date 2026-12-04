using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBackpackHudPanelController : UIMonoBase
{
	public UIButton btnBackpack;

	public Transform SliderBD;

	public Image imgSliderBD;

	public Transform panelRotaitionBD;

	public UITextMeshPro txtLevel;

	public Slider sliderLevel;

	public UIList_New listModule;

	public UIList_New listModuleR;

	public Transform contentLayout;

	public Transform aniCardGroupItemL;

	public UIButton btnMainL;

	public Transform BuildDeckCardIconItemL;

	public Image imgIconL;

	public UITextMeshPro txtBDNameL;

	public Transform aniCardGroupItemR;

	public UIButton btnMainR;

	public Transform BuildDeckCardIconItemR;

	public Image imgIconR;

	public UITextMeshPro txtBDNameR;

	public UIButton btnSpTrigger;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnBackpack = GetUIObjectByIndex<UIButton>(0);
		SliderBD = GetUIObjectByIndex<Transform>(1);
		imgSliderBD = GetUIObjectByIndex<Image>(2);
		panelRotaitionBD = GetUIObjectByIndex<Transform>(3);
		txtLevel = GetUIObjectByIndex<UITextMeshPro>(4);
		sliderLevel = GetUIObjectByIndex<Slider>(5);
		listModule = GetUIObjectByIndex<UIList_New>(7);
		listModuleR = GetUIObjectByIndex<UIList_New>(8);
		contentLayout = GetUIObjectByIndex<Transform>(9);
		aniCardGroupItemL = GetUIObjectByIndex<Transform>(10);
		btnMainL = GetUIObjectByIndex<UIButton>(11);
		BuildDeckCardIconItemL = GetUIObjectByIndex<Transform>(12);
		imgIconL = GetUIObjectByIndex<Image>(13);
		txtBDNameL = GetUIObjectByIndex<UITextMeshPro>(14);
		aniCardGroupItemR = GetUIObjectByIndex<Transform>(15);
		btnMainR = GetUIObjectByIndex<UIButton>(16);
		BuildDeckCardIconItemR = GetUIObjectByIndex<Transform>(17);
		imgIconR = GetUIObjectByIndex<Image>(18);
		txtBDNameR = GetUIObjectByIndex<UITextMeshPro>(19);
		btnSpTrigger = GetUIObjectByIndex<UIButton>(20);
	}
}
