using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoQuantitySliderSelectorItem : UIMonoBase
{
	public UIButton btnAdd;

	public Image imgIcon;

	public UIButton btnLose;

	public GameObject goAddGary;

	public GameObject goLoseGary;

	public UITextMeshPro txtMaxNum;

	public UITextMeshPro txtMinNum;

	public Slider sliderQuantity;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnAdd = GetUIObjectByIndex<UIButton>(0);
		imgIcon = GetUIObjectByIndex<Image>(1);
		btnLose = GetUIObjectByIndex<UIButton>(2);
		goAddGary = GetUIObjectByIndex<Transform>(3).gameObject;
		goLoseGary = GetUIObjectByIndex<Transform>(4).gameObject;
		txtMaxNum = GetUIObjectByIndex<UITextMeshPro>(5);
		txtMinNum = GetUIObjectByIndex<UITextMeshPro>(6);
		sliderQuantity = GetUIObjectByIndex<Slider>(7);
	}
}
