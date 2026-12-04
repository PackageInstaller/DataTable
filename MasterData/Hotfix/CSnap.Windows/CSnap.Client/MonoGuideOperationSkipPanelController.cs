using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoGuideOperationSkipPanelController : UIMonoBase
{
	public RawImage rawimgSkipPic;

	public UILayoutGroup layoutButton;

	public UIButton btnDontSkip;

	public UITextMeshPro txtDontSkip;

	public UIButton btnNext;

	public UITextMeshPro txtNext;

	public UITextMeshPro txtTitle;

	public Transform content;

	public override void RegisterUI()
	{
		base.RegisterUI();
		rawimgSkipPic = GetUIObjectByIndex<RawImage>(0);
		layoutButton = GetUIObjectByIndex<UILayoutGroup>(1);
		btnDontSkip = GetUIObjectByIndex<UIButton>(2);
		txtDontSkip = GetUIObjectByIndex<UITextMeshPro>(3);
		btnNext = GetUIObjectByIndex<UIButton>(4);
		txtNext = GetUIObjectByIndex<UITextMeshPro>(5);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(6);
		content = GetUIObjectByIndex<Transform>(7);
	}
}
