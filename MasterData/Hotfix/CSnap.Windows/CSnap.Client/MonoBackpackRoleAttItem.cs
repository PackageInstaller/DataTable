using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBackpackRoleAttItem : UIMonoBase
{
	public Image imgAtt;

	public UITextMeshPro txtAttNumber;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgAtt = GetUIObjectByIndex<Image>(0);
		txtAttNumber = GetUIObjectByIndex<UITextMeshPro>(1);
	}
}
