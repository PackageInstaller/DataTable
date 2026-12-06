using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_EquipAwakeResult : UIBase
{
	private static readonly string WEAPON_CARD_PATH = "WeaponCard";

	[Header("珖影图片")]
	public UITexture uiTexture_core;

	[Header("觉醒等级")]
	public UILabel label_awkenLevel;

	public UILabel label_max;

	[Header("Collider")]
	public BoxCollider bc_quit;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_EquipAwakeResult_Refresh>(CallBack_RefreshData);
		bc_quit.enabled = false;
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_EquipAwakeResult_Refresh>(CallBack_RefreshData);
	}

	public void CB_Close()
	{
		closeMe();
	}

	private void CallBack_RefreshData(CompWeaponData weaponData)
	{
		if (!weaponData.Valid())
		{
			return;
		}
		uiTexture_core.mainTexture = GLMisc.LoadUITexture(weaponData.Item.icon, WEAPON_CARD_PATH);
		GLMisc.SetText(label_awkenLevel, "Green" + (weaponData.Proto.awake + 1));
		GLMisc.SetActive(label_max, weaponData.Proto.awake == GlobalConfig.WEAPON_AWAKE_MAX);
		DelayInvoke(1f, null, () =>
		{
			if (bc_quit != null)
			{
				bc_quit.enabled = true;
			}
		});
	}
}
