using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Azur.VersionCheck;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.Guide;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleMountRideBtnMobile : UIModule
{
	protected const string ON_CLICK_RIDE = "ON_CLICK_Ride";

	protected const string ACTIVE_DOWN = "Active_down";

	protected const string ACTIVE_UP = "Active_up";

	protected const string ACTIVE_SELF = "active_self";

	protected const string ON_LONGPRESS_RIDE = "ON_LONGPRESS_Ride";

	protected LButtonBinderWrap<UnityAction> m_onClickRide;

	protected GameObjectBinderWrapBool m_activeDown;

	protected GameObjectBinderWrapBool m_activeUp;

	protected GameObjectBinderWrapBool m_activeSelf;

	protected LButtonBinderWrap<UnityAction> m_onLongpressRide;

	protected const string BTN_MOUNT_RIDE = "btnMountRide";

	protected RectTransform m_btnMountRide;

	private bool needShowMount = true;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnMountRide = bind.GetComponent<RectTransform>("btnMountRide");
		m_onClickRide = new LButtonBinderWrap<UnityAction>("ON_CLICK_Ride", bind);
		m_activeDown = new GameObjectBinderWrapBool("Active_down", bind);
		m_activeUp = new GameObjectBinderWrapBool("Active_up", bind);
		m_activeSelf = new GameObjectBinderWrapBool("active_self", bind);
		m_onLongpressRide = new LButtonBinderWrap<UnityAction>("ON_LONGPRESS_Ride", bind);
	}

	public override void Created()
	{
		m_onClickRide.Add = MountClick;
		m_onLongpressRide.Add = MountLongPress;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RegisterListeners();
		InfoRefresh();
		if (AppConfigManager.IsMobilePlatformForUI && m_btnMountRide != null && GuideConst.InputKey2ActionMap.TryGetValue(EInputKeyType.EMainCallMount, out var value))
		{
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, value, LuaShitManager.LuaConst.Get<LuaTable>("AnchorType").Get<int>("Bottom"), m_btnMountRide, new Vector2(0f, 0f), LuaCallMode.Self);
		}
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
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
	}

	private void RegisterListeners()
	{
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.EPlayerMountStateChangeEvent, RefreshMountState);
		AzurWorld.mountMgr.RegisterEvent(EMountEvent.EMountChangeMount, OnInfoRefresh);
		AzurWorld.mountMgr.RegisterEvent(EMountEvent.ESyncMountRouletteServerData, OnInfoRefresh);
		LuaShitManager.L_PlayerStore.DoStoreListenCallFunc("playerStore_refreshPlayerStatus", InfoRefresh);
		LuaShitManager.PlayerManager.DoMgrAddListenerFunc("setMainControl", InfoRefresh);
		EventAdapter<ESystemUnlockEvent>.instance?.Listen(ESystemUnlockEvent.UpdateSystem, RefreshSystemWrapper);
		LuaShitManager.L_BattleManager.DoMgrAddListenerFunc("exitBattle", InfoRefresh);
		LuaShitManager.BattleDataManager.DoMgrAddListenerFunc("canMountStatusChange", InfoRefresh);
		LuaShitManager.BattleDataManager.DoMgrAddListenerFunc("playerFightStateChange", InfoRefresh);
		AzurWorld.PetCatchManagerMgr?.RegisterEvent(EPetCatchEvent.EnterRealTimeCatch, OnRealTimeCatchStateChanged);
		AzurWorld.PetCatchManagerMgr?.RegisterEvent(EPetCatchEvent.ExitRealTimeCatch, OnRealTimeCatchStateChanged);
	}

	private void RemoveListeners()
	{
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.EPlayerMountStateChangeEvent, RefreshMountState);
		AzurWorld.mountMgr.UnregisterEvent(EMountEvent.EMountChangeMount, OnInfoRefresh);
		AzurWorld.mountMgr.UnregisterEvent(EMountEvent.ESyncMountRouletteServerData, OnInfoRefresh);
		LuaShitManager.L_PlayerStore.DoStoreUnListenCallFunc("playerStore_refreshPlayerStatus", InfoRefresh);
		LuaShitManager.PlayerManager.DoMgrRemoveListenerFunc("setMainControl", InfoRefresh);
		EventAdapter<ESystemUnlockEvent>.instance?.Cancel(ESystemUnlockEvent.UpdateSystem, RefreshSystemWrapper);
		LuaShitManager.L_BattleManager.DoMgrRemoveListenerFunc("exitBattle", InfoRefresh);
		LuaShitManager.BattleDataManager.DoMgrRemoveListenerFunc("canMountStatusChange", InfoRefresh);
		LuaShitManager.BattleDataManager.DoMgrRemoveListenerFunc("playerFightStateChange", InfoRefresh);
		AzurWorld.PetCatchManagerMgr?.UnregisterEvent(EPetCatchEvent.EnterRealTimeCatch, OnRealTimeCatchStateChanged);
		AzurWorld.PetCatchManagerMgr?.UnregisterEvent(EPetCatchEvent.ExitRealTimeCatch, OnRealTimeCatchStateChanged);
	}

	private void OnRealTimeCatchStateChanged(EPetCatchEvent id, VarList args)
	{
		InfoRefresh();
	}

	private void OnInfoRefresh(EMountEvent id, VarList arg)
	{
		InfoRefresh();
	}

	private void RefreshSystem(int id)
	{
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
		bool flag = AzurWorld.mountMgr.IsRidingAnyMount();
		m_activeDown.Value = flag;
		m_activeUp.Value = !flag;
		if (VersionCheckHelper.IsInLineReviewState())
		{
			needShowMount = AzurWorld.PetCatchManagerMgr == null || !AzurWorld.PetCatchManagerMgr.IsRealTimePetCatchActive;
		}
		else
		{
			needShowMount = MountManager.NeedShowMount();
		}
		m_activeSelf.Value = needShowMount;
	}

	private void RefreshMountState(EPlayerEvent id, VarList args)
	{
		m_activeDown.Value = args.GetBool(0);
		m_activeUp.Value = !args.GetBool(0);
	}

	private void MountClick()
	{
		if (!needShowMount)
		{
			return;
		}
		if (LuaShitManager.L_PlayerStore.DoFunc<bool>("playerInMountStatus"))
		{
			if (Macro.NotAllowMount)
			{
				return;
			}
			AzurWorld.mountMgr.ReqLeaveMount();
		}
		else
		{
			AzurWorld.mountMgr.ReqRideMountFromUI(StoreManager.GetStore<MountStore>().RealRideMountId);
		}
		AudioManager.Play("Play_SFX_System_UI_MountRoulette_Mount");
	}

	private bool ShouldHideMountInLockedFlyGlideAir()
	{
		if (Macro.NotAllowMountRoulette)
		{
			return true;
		}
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

	private void MountLongPress()
	{
		bool isPcPlatformForUI = AppConfigManager.IsPcPlatformForUI;
		_ = AzurWorld.Instance.CurWorldId;
		EWorldType? eWorldType = AzurWorld.proxyCenter?.curProxy?.proxyType;
		if (!isPcPlatformForUI)
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_FunctionPanel_Click_Mobile");
		}
		if (!needShowMount)
		{
			if (eWorldType != EWorldType.Dungeon && eWorldType != EWorldType.MultiDungeon)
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
