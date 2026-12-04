using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoPoiOpenTimePanelController : UIMonoBase
{
	public Transform animContent;

	public UITextMeshPro txtTime;

	public UITextMeshPro txtCountdown;

	public UITextMeshPro txtAddTime;

	public UIButton btnButton;

	public Slider sliderPOICD;

	public UITextMeshPro txtCountdownBtn;

	public override void RegisterUI()
	{
		base.RegisterUI();
		animContent = GetUIObjectByIndex<Transform>(0);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(1);
		txtCountdown = GetUIObjectByIndex<UITextMeshPro>(2);
		txtAddTime = GetUIObjectByIndex<UITextMeshPro>(3);
		btnButton = GetUIObjectByIndex<UIButton>(4);
		sliderPOICD = GetUIObjectByIndex<Slider>(5);
		txtCountdownBtn = GetUIObjectByIndex<UITextMeshPro>(6);
	}
}
