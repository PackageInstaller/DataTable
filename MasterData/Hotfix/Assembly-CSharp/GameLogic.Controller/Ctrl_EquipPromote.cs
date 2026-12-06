using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Model;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

namespace GameLogic.Controller;

public class Ctrl_EquipPromote : UIController<PromoteModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__EquipUpgrade_Upgrade>(CallBack_RefreshLevel);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__EquipUpgrade_Upgrade>(CallBack_RefreshLevel);
	}

	private void CallBack_RefreshLevel()
	{
		ProtoData_Item current = GetBindModel().current;
		Singleton<EquipManager>.Get().GetEquipAwakeProcess(current.itemId, out var _);
	}

	public void RP_GetEquipData()
	{
		FlushData_RefreshDetail();
	}

	public void RP_SetLockState()
	{
		PromoteModel bindModel = GetBindModel();
		ProtoData_Item equip = bindModel.current;
		if (equip == null)
		{
			return;
		}
		if (equip.locked == 1)
		{
			Singleton<EquipManager>.Get().UnlockEquip(equip.itemId, () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_Weapon_UpdateLockState>()?.Invoke(equip.locked == 1);
			}, () =>
			{
				UnityEngine.Debug.LogError($"Unlock Equip Fail :: Item --> {equip.itemId}");
			});
		}
		else
		{
			Singleton<EquipManager>.Get().LockEquip(equip.itemId, () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_Weapon_UpdateLockState>()?.Invoke(equip.locked == 1);
			}, () =>
			{
				UnityEngine.Debug.LogError($"Lock Suit Fail :: Item --> {equip.itemId}");
			});
		}
	}

	public void RP_GotoPromote()
	{
		if (GetBindModel().current != null)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_EquipUpgrade });
		}
	}

	public void RP_GotoAwake()
	{
		PromoteModel bindModel = GetBindModel();
		if (bindModel.current != null)
		{
			if (bindModel.current.awake >= GlobalConfig.WEAPON_AWAKE_MAX)
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
				{
					Name_FloatText.AwakeMax,
					string.Empty
				});
			}
			else
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_EquipAwake });
			}
		}
	}

	private void FlushData_RefreshDetail()
	{
	}
}
