using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoGuideOperation1PanelController : UIMonoBase
{
	public GameObject goRoot;

	public Image imgGaussianBlur;

	public UIButton btnClose;

	public GameObject goEffctL;

	public GameObject goEffctR;

	public GameObject goHighCircleL;

	public GameObject goHighCircleR;

	public UITextMeshPro txtTitle;

	public UITextMeshPro txtTips;

	public UITextMeshPro txtHint;

	public UITextMeshPro txtHintDelay;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goRoot = GetUIObjectByIndex<Transform>(0).gameObject;
		imgGaussianBlur = GetUIObjectByIndex<Image>(1);
		btnClose = GetUIObjectByIndex<UIButton>(2);
		goEffctL = GetUIObjectByIndex<Transform>(3).gameObject;
		goEffctR = GetUIObjectByIndex<Transform>(4).gameObject;
		goHighCircleL = GetUIObjectByIndex<Transform>(5).gameObject;
		goHighCircleR = GetUIObjectByIndex<Transform>(6).gameObject;
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(7);
		txtTips = GetUIObjectByIndex<UITextMeshPro>(8);
		txtHint = GetUIObjectByIndex<UITextMeshPro>(9);
		txtHintDelay = GetUIObjectByIndex<UITextMeshPro>(10);
	}
}
