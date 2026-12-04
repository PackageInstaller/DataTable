using UnityEngine.UI;

namespace CSnap.Client;

public class MonoAntiCheatTestPanel : UIMonoBase
{
	public Image imgLight;

	public UIButton btnCheatAbilityCd;

	public UIButton btnCheatTimer;

	public UIButton btnCheatWeapon;

	public UIButton btnCheatWeaponClip;

	public UIButton btnAntiCheatAll;

	public UIButton btnAntiCheatWeapon;

	public UIButton btnAntiCheatTransform;

	public UIButton btnAntiCheatTimer;

	public UIButton btnAntiCheatKill;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgLight = GetUIObjectByIndex<Image>(0);
		btnCheatAbilityCd = GetUIObjectByIndex<UIButton>(1);
		btnCheatTimer = GetUIObjectByIndex<UIButton>(2);
		btnCheatWeapon = GetUIObjectByIndex<UIButton>(3);
		btnCheatWeaponClip = GetUIObjectByIndex<UIButton>(4);
		btnAntiCheatAll = GetUIObjectByIndex<UIButton>(5);
		btnAntiCheatWeapon = GetUIObjectByIndex<UIButton>(6);
		btnAntiCheatTransform = GetUIObjectByIndex<UIButton>(7);
		btnAntiCheatTimer = GetUIObjectByIndex<UIButton>(8);
		btnAntiCheatKill = GetUIObjectByIndex<UIButton>(9);
	}
}
