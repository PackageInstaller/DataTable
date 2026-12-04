using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoPackageDownloadWindowController : UIMonoBase
{
	public GameObject goGrpProgress;

	public Slider sliderValue;

	public UITextMeshPro txtSlider;

	public UITextMeshPro txtProgressRight;

	public UITextMeshPro speed;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goGrpProgress = GetUIObjectByIndex<Transform>(0).gameObject;
		sliderValue = GetUIObjectByIndex<Slider>(1);
		txtSlider = GetUIObjectByIndex<UITextMeshPro>(2);
		txtProgressRight = GetUIObjectByIndex<UITextMeshPro>(3);
	}
}
