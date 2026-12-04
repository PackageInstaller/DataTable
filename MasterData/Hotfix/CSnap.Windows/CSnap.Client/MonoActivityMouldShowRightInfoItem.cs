using UnityEngine.UI;

namespace CSnap.Client;

public class MonoActivityMouldShowRightInfoItem : UIMonoBase
{
	public UIButton btnGotoShow;

	public Image imgIcon;

	public UITextMeshPro txtSkinBeLong;

	public Image imgSkinQuality;

	public UITextMeshPro txtSkinName;

	public UITextMeshPro txtSkinDesc;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnGotoShow = GetUIObjectByIndex<UIButton>(0);
		imgIcon = GetUIObjectByIndex<Image>(1);
		txtSkinBeLong = GetUIObjectByIndex<UITextMeshPro>(2);
		imgSkinQuality = GetUIObjectByIndex<Image>(3);
		txtSkinName = GetUIObjectByIndex<UITextMeshPro>(4);
		txtSkinDesc = GetUIObjectByIndex<UITextMeshPro>(5);
	}
}
