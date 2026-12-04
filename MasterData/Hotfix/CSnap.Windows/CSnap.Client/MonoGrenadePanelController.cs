using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoGrenadePanelController : UIMonoBase
{
	public Transform content;

	public Slider sliderTime;

	public UITextMeshPro txtTime;

	public override void RegisterUI()
	{
		base.RegisterUI();
		content = GetUIObjectByIndex<Transform>(0);
		sliderTime = GetUIObjectByIndex<Slider>(1);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(2);
	}
}
