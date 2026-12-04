using UnityEngine.UI;

namespace CSnap.Client;

public class MonoGuideSettingAimSupPanelController : UIMonoBase
{
	public Image imgGaussianBlur;

	public UIToggleEx toggleInfo1;

	public UITextMeshPro txtTitle1;

	public UITextMeshPro txtTitleOn1;

	public RawImage rawimgIcon1;

	public Image imgChoose1;

	public UITextMeshPro txtDes1;

	public UIToggleEx toggleInfo2;

	public UITextMeshPro txtTitle2;

	public UITextMeshPro txtTitleOn2;

	public RawImage rawimgIcon2;

	public Image imgChoose2;

	public UITextMeshPro txtDes2;

	public UIButton btnConfirm;

	public UITextMeshPro txtEnter;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgGaussianBlur = GetUIObjectByIndex<Image>(0);
		toggleInfo1 = GetUIObjectByIndex<UIToggleEx>(1);
		txtTitle1 = UIMonoBase.FindUIObjectPath<UITextMeshPro>(transform, "Root/grp_Main/#toggle_Info1/img_Normal/#txt_title1");
		txtTitleOn1 = UIMonoBase.FindUIObjectPath<UITextMeshPro>(transform, "Root/grp_Main/#toggle_Info1/img_LineBottom/#txt_title_on1");
		rawimgIcon1 = UIMonoBase.FindUIObjectPath<RawImage>(transform, "Root/grp_Main/#toggle_Info1/#rawimg_Icon1");
		imgChoose1 = UIMonoBase.FindUIObjectPath<Image>(transform, "Root/grp_Main/#toggle_Info1/#img_choose1");
		txtDes1 = UIMonoBase.FindUIObjectPath<UITextMeshPro>(transform, "Root/grp_Main/#toggle_Info1/#txt_des1");
		toggleInfo2 = GetUIObjectByIndex<UIToggleEx>(2);
		txtTitle2 = UIMonoBase.FindUIObjectPath<UITextMeshPro>(transform, "Root/grp_Main/#toggle_Info2/img_Normal/#txt_title2");
		txtTitleOn2 = UIMonoBase.FindUIObjectPath<UITextMeshPro>(transform, "Root/grp_Main/#toggle_Info2/img_LineBottom/#txt_title_on2");
		rawimgIcon2 = UIMonoBase.FindUIObjectPath<RawImage>(transform, "Root/grp_Main/#toggle_Info2/#rawimg_Icon2");
		imgChoose2 = UIMonoBase.FindUIObjectPath<Image>(transform, "Root/grp_Main/#toggle_Info2/#img_choose2");
		txtDes2 = UIMonoBase.FindUIObjectPath<UITextMeshPro>(transform, "Root/grp_Main/#toggle_Info2/#txt_des2");
		btnConfirm = GetUIObjectByIndex<UIButton>(3);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(4);
	}
}
