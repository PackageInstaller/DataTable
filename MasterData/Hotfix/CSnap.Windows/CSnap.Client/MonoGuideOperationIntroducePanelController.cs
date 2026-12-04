using UnityEngine.UI;

namespace CSnap.Client;

public class MonoGuideOperationIntroducePanelController : UIMonoBase
{
	public Image imgGaussianBlur;

	public UIButton btnClose;

	public RawImage rawimgOperationIcon;

	public UITextMeshPro txtTitle;

	public UITextMeshPro txtTips;

	public UITextMeshPro txtHint;

	public UITextMeshPro txtHintDelay;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgGaussianBlur = GetUIObjectByIndex<Image>(0);
		btnClose = GetUIObjectByIndex<UIButton>(1);
		rawimgOperationIcon = GetUIObjectByIndex<RawImage>(2);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(3);
		txtTips = GetUIObjectByIndex<UITextMeshPro>(4);
		txtHint = GetUIObjectByIndex<UITextMeshPro>(5);
		txtHintDelay = GetUIObjectByIndex<UITextMeshPro>(6);
	}
}
