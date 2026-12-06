using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_EquipView : UIBase
{
	private static readonly string WEAPON_CARD_PATH = "WeaponCard";

	[Header("珖影图片")]
	public UITexture uiTexture_core;

	private Ctrl_EquipView _ctrl;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipView_RefreshCoreCard>(CallBack_RefreshCoreCard);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_EquipView>();
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestData();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipView_RefreshCoreCard>(CallBack_RefreshCoreCard);
	}

	private void CallBack_RefreshCoreCard(GameData_Item itemData)
	{
		if (itemData != null)
		{
			uiTexture_core.mainTexture = GLMisc.LoadUITexture(itemData.icon, WEAPON_CARD_PATH);
		}
		else
		{
			uiTexture_core.mainTexture = null;
		}
	}
}
