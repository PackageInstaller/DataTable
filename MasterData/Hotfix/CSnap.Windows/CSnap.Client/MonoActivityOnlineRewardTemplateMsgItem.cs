using UnityEngine.UI;

namespace CSnap.Client;

public class MonoActivityOnlineRewardTemplateMsgItem : UIMonoBase
{
	public UITextMeshPro txtTitle;

	public UIButton btnHint;

	public Image imgIcon;

	public UITextMeshPro txtTime;

	public UITextMeshPro txtSubTitle;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(0);
		btnHint = GetUIObjectByIndex<UIButton>(1);
		imgIcon = GetUIObjectByIndex<Image>(2);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(3);
		txtSubTitle = GetUIObjectByIndex<UITextMeshPro>(4);
	}
}
