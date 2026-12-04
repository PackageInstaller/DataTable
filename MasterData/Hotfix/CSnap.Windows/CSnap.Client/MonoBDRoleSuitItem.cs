using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBDRoleSuitItem : UIMonoBase
{
	public RawImage rawimgRole;

	public UITextMeshPro txtRoleName;

	public override void RegisterUI()
	{
		base.RegisterUI();
		rawimgRole = GetUIObjectByIndex<RawImage>(0);
		txtRoleName = GetUIObjectByIndex<UITextMeshPro>(1);
	}
}
