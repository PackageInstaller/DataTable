using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleMountEditBtnMobile : UIModule
{
	private const string ON_CLICK_EDIT = "ON_CLICK_Edit";

	private const string ACTIVE_SELF = "active_self";

	private bool needShowMount = true;

	public override void Created()
	{
		bind.GetComponent<LButton>("btnEdit").onClick.AddListener(MountClick);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RegisterListeners();
		LuaShitManager.L_ReddotManager.DoAction("registerReddot", bind.GetComponent<RectTransform>("reddotSmall"), "Mount");
		bind.GetComponent<RectTransform>("active_self").gameObject.SetActive(StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(10));
	}

	public override void OnShow()
	{
		base.OnShow();
		InfoRefresh();
	}

	public override void OnHide()
	{
		base.OnHide();
		LuaShitManager.BattleDataManager.DoAction("sendEvent", "refreshPageMainLeftBottomLayout");
	}

	public override void OnClose()
	{
		RemoveListeners();
		base.OnClose();
		LuaShitManager.BattleDataManager.DoAction("sendEvent", "refreshPageMainLeftBottomLayout");
	}

	private void RegisterListeners()
	{
		AzurWorld.mountMgr.RegisterEvent(EMountEvent.ESyncMountRouletteServerData, OnInfoRefresh);
		LuaShitManager.L_PlayerStore.DoStoreListenCallFunc("playerStore_refreshPlayerStatus", InfoRefresh);
		LuaShitManager.PlayerManager.DoMgrAddListenerFunc("setMainControl", InfoRefresh);
		EventAdapter<ESystemUnlockEvent>.instance?.Listen(ESystemUnlockEvent.UpdateSystem, RefreshSystemWrapper);
		LuaShitManager.L_BattleManager.DoMgrAddListenerFunc("exitBattle", InfoRefresh);
		LuaShitManager.BattleDataManager.DoMgrAddListenerFunc("canMountStatusChange", InfoRefresh);
		LuaShitManager.BattleDataManager.DoMgrAddListenerFunc("playerFightStateChange", InfoRefresh);
	}

	private void RemoveListeners()
	{
		AzurWorld.mountMgr.UnregisterEvent(EMountEvent.ESyncMountRouletteServerData, OnInfoRefresh);
		LuaShitManager.L_PlayerStore.DoStoreUnListenCallFunc("playerStore_refreshPlayerStatus", InfoRefresh);
		LuaShitManager.PlayerManager.DoMgrRemoveListenerFunc("setMainControl", InfoRefresh);
		EventAdapter<ESystemUnlockEvent>.instance?.Cancel(ESystemUnlockEvent.UpdateSystem, RefreshSystemWrapper);
		LuaShitManager.L_BattleManager.DoMgrRemoveListenerFunc("exitBattle", InfoRefresh);
		LuaShitManager.BattleDataManager.DoMgrRemoveListenerFunc("canMountStatusChange", InfoRefresh);
		LuaShitManager.BattleDataManager.DoMgrRemoveListenerFunc("playerFightStateChange", InfoRefresh);
	}

	private void OnInfoRefresh(EMountEvent id, VarList arg)
	{
		InfoRefresh();
	}

	private void RefreshSystem(int id)
	{
		bind.GetComponent<RectTransform>("active_self").gameObject.SetActive(StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(10));
		LuaShitManager.BattleDataManager.DoAction("sendEvent", "refreshPageMainLeftBottomLayout");
		InfoRefresh();
	}

	private void RefreshSystemWrapper(ESystemUnlockEvent id, VarList args)
	{
		int id2 = args.GetInt(0);
		RefreshSystem(id2);
	}

	private void InfoRefresh()
	{
		bool systemIsOpen = StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(10);
		bool flag = MountUtil.CheckSceneCanMount();
		bool flag2 = LuaShitManager.L_BattleStore.DoFunc<bool>("getIsInBattle") && EntityManager.HasBoss();
		bool flag3 = LuaShitManager.BattleDataManager.DoFunc<bool>("getIsCanMount");
		needShowMount = (systemIsOpen & flag) && (!flag2 || flag3);
		bind.SetBool("active_self", needShowMount);
	}

	private bool ShouldHideMountInLockedFlyGlideAir()
	{
		if (!WorldHelper.IsInFlyForbidArea())
		{
			return false;
		}
		if (!AzurWorld.playerMgr.myPlayerData.GetPlayerIsRidingMount())
		{
			return false;
		}
		MountEntity mountEntity = EntityManager.ControllingEntity?.GetEntity<MountEntity>();
		if (mountEntity == null)
		{
			return false;
		}
		if (mountEntity.data.mountStatus == WorldMapPlayerMountStatusType.WmpmstGlide)
		{
			return MountUtil.IsMoveTypeInAir(mountEntity.data.controlProperty.currentMoveType);
		}
		return false;
	}

	private void MountClick()
	{
		if (!AppConfigManager.IsPcPlatformForUI)
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_FunctionPanel_Click_Mobile");
		}
		if (!needShowMount)
		{
			if (MountUtil.CheckSceneCanMount())
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_mount_unable_scene"));
			}
			else
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_mount_notAvailable"));
			}
		}
		else if (AzurWorld.MultiPlayerCityMgr.IsInMultiPlayerCity())
		{
			WorldAdapter.ShowFlyMsgChangeClear(TDWordsTable.GetValue("ui_multimaincity_ridetip"));
		}
		else if (!ShouldHideMountInLockedFlyGlideAir())
		{
			UIManager.Open("pageMountRoulette");
		}
	}
}
