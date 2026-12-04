using UnityEngine.UI;

namespace CSnap.Client;

public class MonoOthersRequestResurrectionPanelController : UIMonoBase
{
	public Slider sliderTimeLine;

	public UITextMeshPro txtDec;

	public UIButton btnCancel;

	public UITextMeshPro txtEnter;

	public UIButton btnAgree;

	public Image imgConsumeIcon;

	public UITextMeshPro txtConsumeNumber;

	public override void RegisterUI()
	{
		base.RegisterUI();
		sliderTimeLine = GetUIObjectByIndex<Slider>(0);
		txtDec = GetUIObjectByIndex<UITextMeshPro>(1);
		btnCancel = GetUIObjectByIndex<UIButton>(2);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(3);
		btnAgree = GetUIObjectByIndex<UIButton>(4);
		imgConsumeIcon = GetUIObjectByIndex<Image>(5);
		txtConsumeNumber = GetUIObjectByIndex<UITextMeshPro>(6);
	}
}
