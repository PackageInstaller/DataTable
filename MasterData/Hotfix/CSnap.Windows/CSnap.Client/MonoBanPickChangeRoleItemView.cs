namespace CSnap.Client;

public class MonoBanPickChangeRoleItemView : UIMonoBase
{
	public UIList_New listBanPickWeaponTypeMenuItem;

	public UIScrollView scrollCharacter;

	public override void RegisterUI()
	{
		base.RegisterUI();
		listBanPickWeaponTypeMenuItem = GetUIObjectByIndex<UIList_New>(4);
		scrollCharacter = GetUIObjectByIndex<UIScrollView>(5);
	}
}
