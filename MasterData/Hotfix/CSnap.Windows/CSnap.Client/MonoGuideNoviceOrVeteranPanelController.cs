using UnityEngine.UI;

namespace CSnap.Client;

public class MonoGuideNoviceOrVeteranPanelController : UIMonoBase
{
	public Image imgGaussianBlur;

	public UIToggleEx toggleInfo1;

	public UITextMeshPro txtTitle2;

	public UITextMeshPro txtDes2;

	public UIToggleEx toggleInfo2;

	public UIButton btnConfirm;

	public UITextMeshPro txtEnter;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgGaussianBlur = GetUIObjectByIndex<Image>(0);
		toggleInfo1 = GetUIObjectByIndex<UIToggleEx>(1);
		txtTitle2 = UIMonoBase.FindUIObjectPath<UITextMeshPro>(transform, "Root/grp_Main/#toggle_Info1/#txt_title2");
		txtDes2 = UIMonoBase.FindUIObjectPath<UITextMeshPro>(transform, "Root/grp_Main/#toggle_Info1/#txt_des2");
		toggleInfo2 = GetUIObjectByIndex<UIToggleEx>(2);
		btnConfirm = GetUIObjectByIndex<UIButton>(3);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(4);
	}
}
