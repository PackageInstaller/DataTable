using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoSettingTopTipPanelController : UIMonoBase
{
	public Transform content;

	public UIButton btnCollapse;

	public Transform transArrowDown;

	public Transform transArrowUp;

	public Transform transContent;

	public Slider sliderScale;

	public UITextMeshPro txtScale;

	public Slider sliderAlpha;

	public UITextMeshPro txtAlpha;

	public UIButton btnTop;

	public UIButton btnDown;

	public UIButton btnLeft;

	public UIButton btnRight;

	public UIButton btnExit;

	public UITextMeshPro txtEnter;

	public UIButton btnReset;

	public UIButton btnSave;

	public override void RegisterUI()
	{
		base.RegisterUI();
		content = GetUIObjectByIndex<Transform>(0);
		btnCollapse = GetUIObjectByIndex<UIButton>(1);
		transArrowDown = GetUIObjectByIndex<Transform>(2);
		transArrowUp = GetUIObjectByIndex<Transform>(3);
		transContent = GetUIObjectByIndex<Transform>(4);
		sliderScale = GetUIObjectByIndex<Slider>(5);
		txtScale = GetUIObjectByIndex<UITextMeshPro>(6);
		sliderAlpha = GetUIObjectByIndex<Slider>(7);
		txtAlpha = GetUIObjectByIndex<UITextMeshPro>(8);
		btnTop = GetUIObjectByIndex<UIButton>(9);
		btnDown = GetUIObjectByIndex<UIButton>(10);
		btnLeft = GetUIObjectByIndex<UIButton>(11);
		btnRight = GetUIObjectByIndex<UIButton>(12);
		btnExit = GetUIObjectByIndex<UIButton>(13);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(14);
		btnReset = GetUIObjectByIndex<UIButton>(15);
		btnSave = GetUIObjectByIndex<UIButton>(16);
	}
}
