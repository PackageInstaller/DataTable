using UnityEngine.UI;

namespace CSnap.Client;

public class MonoComBtnV2ItemConsumeItem : UIMonoBase
{
	public Image imgConsumeIcon;

	public UITextMeshPro txtNumber;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgConsumeIcon = GetUIObjectByIndex<Image>(0);
		txtNumber = GetUIObjectByIndex<UITextMeshPro>(1);
	}
}
