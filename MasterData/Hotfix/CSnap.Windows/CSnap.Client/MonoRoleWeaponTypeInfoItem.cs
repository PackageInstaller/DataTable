using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRoleWeaponTypeInfoItem : UIMonoBase
{
	public Image imgWeaponIcon;

	public UITextMeshPro txtName;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgWeaponIcon = GetUIObjectByIndex<Image>(0);
		txtName = GetUIObjectByIndex<UITextMeshPro>(1);
	}
}
