using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRoleSuitHeadItem : UIMonoBase
{
	public Image imgRole;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgRole = GetUIObjectByIndex<Image>(0);
	}
}
