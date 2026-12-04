using CSnap.UIFramework;

namespace CSnap.Client;

public class SettingPageTipsItem : AUIItemView
{
	public UITextMeshPro txtTipsDes;

	public void SetText(ulong des)
	{
		txtTipsDes.SetText(des);
	}
}
