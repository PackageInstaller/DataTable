using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBDRoleInfoCoreSuitTagItem : UIMonoBase
{
	public Image imgSuitBg;

	public UITextMeshPro txtSuitName;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgSuitBg = GetUIObjectByIndex<Image>(0);
		txtSuitName = GetUIObjectByIndex<UITextMeshPro>(1);
	}
}
