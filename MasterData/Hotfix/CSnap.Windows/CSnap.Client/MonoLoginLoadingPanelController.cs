using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLoginLoadingPanelController : UIMonoBase
{
	public Transform content;

	public UITextMeshPro txtDes;

	public UITextMeshPro txtProgressRight;

	public Slider sliderValue;

	public UITextMeshPro txtSlider;

	public override void RegisterUI()
	{
		base.RegisterUI();
		content = GetUIObjectByIndex<Transform>(0);
		txtDes = GetUIObjectByIndex<UITextMeshPro>(1);
		txtProgressRight = GetUIObjectByIndex<UITextMeshPro>(2);
		sliderValue = GetUIObjectByIndex<Slider>(3);
		txtSlider = GetUIObjectByIndex<UITextMeshPro>(4);
	}
}
