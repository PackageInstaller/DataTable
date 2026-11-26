using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellCapturePet : UIModule
{
	private enum EAniState
	{
		None,
		Normal,
		Catching,
		Active
	}

	protected const string ICON = "icon";

	protected const string PET_CATCH_BTN = "pet_catch_btn";

	protected const string TXT_NUM = "txt_num";

	protected const string PC_ICON = "pcIcon";

	protected const string CATCH_DOWN = "catchDown";

	protected const string CATCH_UP = "catchUp";

	protected const string NUM_GO = "numGo";

	protected const string RECT_BGKEY = "rect_BgKey";

	protected LImageBinderWrap<string> m_icon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNum;

	protected GameObjectBinderWrapBool m_pcIcon;

	protected LButtonBinderWrap<UnityAction> m_catchDown;

	protected LButtonBinderWrap<UnityAction> m_catchUp;

	protected GameObjectBinderWrapBool m_numGo;

	protected RectTransform m_rectBgKey;

	protected const string TRANS_CANCEL = "trans_cancel";

	protected RectTransform m_transCancel;

	protected LButton m_petCatchBtn;

	private SystemUnlockStore _systemUnlockStore;

	private bool PcShow;

	private Animator m_Ani;

	private EAniState m_State;

	private bool BossCanCatch;

	private EntityHandle _bossEntityHandle;

	private TimerComponent m_timer;

	private bool _isMountRealTimeCatch;

	private bool _isRealTimeCatch;

	public override void BindComponent()
	{
		base.BindComponent();
		m_transCancel = bind.GetComponent<RectTransform>("trans_cancel");
		m_icon = new LImageBinderWrap<string>("icon", bind);
		m_petCatchBtn = bind.GetComponent<LButton>("pet_catch_btn");
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txt_num", bind);
		m_pcIcon = new GameObjectBinderWrapBool("pcIcon", bind);
		m_catchDown = new LButtonBinderWrap<UnityAction>("catchDown", bind);
		m_catchUp = new LButtonBinderWrap<UnityAction>("catchUp", bind);
		m_numGo = new GameObjectBinderWrapBool("numGo", bind);
		m_rectBgKey = bind.GetComponent<RectTransform>("rect_BgKey");
	}

	public void SetPcShow(bool pcCanShow)
	{
		PcShow = pcCanShow;
		m_pcIcon.Value = pcCanShow;
	}

	public void SetMountRealTimeCatchState(bool isActive)
	{
		_isMountRealTimeCatch = isActive;
		m_numGo.Value = !isActive;
		if (!isActive)
		{
			TickAniState(force: true);
		}
	}

	public override void Created()
	{
		_systemUnlockStore = StoreManager.GetStore<SystemUnlockStore>();
		bind.SetAction("catchDown", OnDown_PetCatch);
		bind.SetAction("catchUp", OnUp_PetCatch);
		m_Ani = gameObject.GetComponent<Animator>();
		m_timer = AddComponent<TimerComponent>();
	}

	private void TickAniState(bool force = false)
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null || controllingEntity.entity == null || controllingEntity.entity.state == null)
		{
			return;
		}
		EAniState eAniState = ((_isRealTimeCatch || controllingEntity.entity.state.IsKiboCatchAim()) ? EAniState.Catching : ((!BossCanCatch) ? EAniState.Normal : EAniState.Active));
		if ((eAniState != m_State) | force)
		{
			m_State = eAniState;
			if (eAniState == EAniState.Catching)
			{
				m_Ani.SetBool("Active", value: false);
				m_Ani.SetBool("Cancel", value: true);
				m_numGo.Value = false;
			}
			else
			{
				m_Ani.SetBool("Active", BossCanCatch);
				m_Ani.SetBool("Cancel", value: false);
				m_numGo.Value = !_isMountRealTimeCatch;
			}
		}
	}

	private void OnDown_PetCatch()
	{
	}

	private void OnUp_PetCatch()
	{
		RealTimePetCatchInstance realTimePetCatchInstance = AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance();
		if (_isMountRealTimeCatch)
		{
			if (realTimePetCatchInstance != null && realTimePetCatchInstance.IsActive)
			{
				realTimePetCatchInstance.Exit();
			}
		}
		else
		{
			InputManager.OnUITriggerKey(EInputKeyType.EMainPetCatch, isPress: false);
		}
	}

	public override void OnOpen()
	{
		EventAdapter<ESystemUnlockEvent>.instance?.Listen(ESystemUnlockEvent.UpdateSystem, OnSystemUnlockUpdate);
		EventAdapter<ESystemUnlockEvent>.instance?.Listen(ESystemUnlockEvent.OnBanChange, OnSystemUnlockUpdate);
		AzurWorld.PetCatchManagerMgr.RegisterEvent(EPetCatchEvent.CatchBallChangeRealTime, OnCatchBallChange);
		AzurWorld.PetCatchManagerMgr.RegisterEvent(EPetCatchEvent.EnterRealTimeCatch, OnRealTimeCatchStateChanged);
		AzurWorld.PetCatchManagerMgr.RegisterEvent(EPetCatchEvent.ExitRealTimeCatch, OnRealTimeCatchStateChanged);
		_isRealTimeCatch = AzurWorld.PetCatchManagerMgr.GetRealTimePetCatchInstance()?.IsActive ?? false;
		LuaShitManager.BattleDataManager.DoMgrAddListenerFunc("battleMonsterEntityInfoChange", OnBattleMonsterEntityInfoChange);
		LuaShitManager.L_BattleManager.DoMgrAddListenerFunc("exitBattle", OnExitBattle);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.BagChange, OnCatchBallChange);
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		if (AppConfigManager.IsMobilePlatformForGamepad)
		{
			m_petCatchBtn?.BindInputKeyToSimulateClick(EInputKeyType.EMainPetCatch);
		}
		RefreshCapPet();
		m_State = EAniState.None;
		if (m_rectBgKey != null)
		{
			m_rectBgKey.gameObject.SetActive(value: false);
			if (AppConfigManager.IsMobilePlatformForGamepad)
			{
				LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "RealTimeCatchBack", 5, m_rectBgKey.parent.transform as RectTransform, AppConfigManager.IsMobilePlatformForGamepad ? (m_rectBgKey.localPosition.xy() + new Vector2(0f, 10f)) : m_rectBgKey.localPosition.xy(), AppConfigManager.IsMobilePlatformForGamepad ? 1f : 1.3f, LuaCallMode.Self);
			}
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainPetCatch", 5, m_rectBgKey.parent.transform as RectTransform, AppConfigManager.IsMobilePlatformForGamepad ? (m_rectBgKey.localPosition.xy() + new Vector2(0f, 10f)) : new Vector2(0f, -68f), AppConfigManager.IsMobilePlatformForGamepad ? 0.95f : 1.3f, LuaCallMode.Self);
			RefreshShortKeyFlagShow();
		}
		m_timer.AddTimer("cellBattleBossHP", OnUpdateFunc, 0.1f);
	}

	public override void OnClose()
	{
		m_timer.ClearTimer();
		EventAdapter<ESystemUnlockEvent>.instance?.Cancel(ESystemUnlockEvent.UpdateSystem, OnSystemUnlockUpdate);
		EventAdapter<ESystemUnlockEvent>.instance?.Cancel(ESystemUnlockEvent.OnBanChange, OnSystemUnlockUpdate);
		AzurWorld.PetCatchManagerMgr.UnregisterEvent(EPetCatchEvent.CatchBallChangeRealTime, OnCatchBallChange);
		AzurWorld.PetCatchManagerMgr.UnregisterEvent(EPetCatchEvent.EnterRealTimeCatch, OnRealTimeCatchStateChanged);
		AzurWorld.PetCatchManagerMgr.UnregisterEvent(EPetCatchEvent.ExitRealTimeCatch, OnRealTimeCatchStateChanged);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.BagChange, OnCatchBallChange);
		LuaShitManager.BattleDataManager.DoMgrRemoveListenerFunc("battleMonsterEntityInfoChange", OnBattleMonsterEntityInfoChange);
		LuaShitManager.L_BattleManager.DoMgrRemoveListenerFunc("exitBattle", OnExitBattle);
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		m_petCatchBtn?.UnbindInputKeyToSimulateClick(EInputKeyType.EMainPetCatch);
	}

	private void OnBattleMonsterEntityInfoChange()
	{
		if (!LuaShitManager.BattleDataManager.DoFunc<bool>("getShowBossHpNode"))
		{
			return;
		}
		EntityHandle entityHandle = null;
		if (AzurWorld.KiboDuelSystemMgr.isNestCoop)
		{
			entityHandle = EntityManager.GetKiBoBoss();
		}
		else
		{
			foreach (KeyValuePair<int, EntityHandle> item in LuaShitManager.BattleDataManager.DoFunc<Dictionary<int, EntityHandle>>("getMonsterCsEntityDic"))
			{
				if (item.Value != null)
				{
					TDEnemy data = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(item.Value.GetEntity<AliveEntity>().data.configId);
					if (data != null && data.enemyType == 1)
					{
						entityHandle = item.Value;
						break;
					}
				}
			}
		}
		if (entityHandle != null)
		{
			_bossEntityHandle = entityHandle;
		}
	}

	private void OnExitBattle()
	{
		BossCanCatch = false;
		_bossEntityHandle = null;
	}

	private void OnUpdateFunc(float deltaTime)
	{
		bool force = TickCatchBoss();
		TickAniState(force);
	}

	private bool TickCatchBoss()
	{
		bool flag = false;
		if (_bossEntityHandle != null)
		{
			MonsterData monsterData = _bossEntityHandle.GetEntity<MonsterEntity>()?.data;
			if (monsterData != null)
			{
				float num = (float)monsterData.config.catchHp / 10000f;
				if (num > 0f)
				{
					float totalHp = monsterData.GetTotalHp();
					float totalMaxHp = monsterData.GetTotalMaxHp();
					if (totalHp != 0f && totalMaxHp != 0f)
					{
						flag = totalHp / totalMaxHp <= num;
					}
				}
			}
		}
		if (flag != BossCanCatch)
		{
			BossCanCatch = flag;
			return true;
		}
		return false;
	}

	private void OnCatchBallChange(EPetCatchEvent id, VarList args)
	{
		RefreshCapPet();
	}

	private void OnRealTimeCatchStateChanged(EPetCatchEvent id, VarList args)
	{
		_isRealTimeCatch = id == EPetCatchEvent.EnterRealTimeCatch;
		TickAniState(force: true);
	}

	private void OnCatchBallChange(EBagEvent id, VarList args)
	{
		RefreshCapPet();
	}

	private void OnSystemUnlockUpdate(ESystemUnlockEvent id, VarList args)
	{
		RefreshCapPet();
	}

	public void RefreshCapPet()
	{
		if (gameObject == null)
		{
			return;
		}
		bool flag = (AppConfigManager.IsPcPlatformForUI == PcShow || (AppConfigManager.IsMobilePlatformForGamepad && InputManager.IsEnableGamePad)) && (!AppConfigManager.IsMobilePlatformForUI || PcShow || !InputManager.IsEnableGamePad);
		_ = $"RefreshCapPet IsPcPlatform:{AppConfigManager.IsPcPlatformForUI},PcShow:{PcShow},isPlatformMatched:{flag}";
		if (!flag)
		{
			gameObject.SetActive(value: false);
			return;
		}
		if (!_systemUnlockStore.GetSystemIsOpen(1006))
		{
			gameObject.SetActive(value: false);
			return;
		}
		EWorldType proxyType = AzurWorld.proxyCenter.curProxy.proxyType;
		if (proxyType != EWorldType.World && proxyType != EWorldType.MultipleWorld && proxyType != EWorldType.Interim && proxyType != EWorldType.WhiteBox && proxyType != EWorldType.Prologue && proxyType != EWorldType.BigBattleWorld && proxyType != EWorldType.LevelSimulator)
		{
			gameObject.SetActive(value: false);
			return;
		}
		gameObject.SetActive(value: true);
		int count = 0;
		uint currentCatchBallId = AzurWorld.PetCatchManagerMgr.GetCurrentCatchBallId();
		if (currentCatchBallId != 0)
		{
			(TDPetCatchitem, bool) petCatchItemByItemId = PetCatchManager.GetPetCatchItemByItemId(currentCatchBallId);
			count = AzurWorld.BagMgr.getItemNumByItemId((int)currentCatchBallId);
			if (petCatchItemByItemId.Item2 && petCatchItemByItemId.Item1 != null && petCatchItemByItemId.Item1.cardBgImg.Length > 1)
			{
				string value = petCatchItemByItemId.Item1.cardBgImg[1];
				m_icon.Value = value;
			}
		}
		m_txtNum.Value = CellRealTimeCaptureCardInfo.GetCardNum(count);
	}

	private void RefreshShortKeyFlagShow()
	{
		if (!AppConfigManager.IsMobilePlatformForGamepad)
		{
			LuaShitManager.ShortCutManager.DoAction("setShortKeyActive", (object)this, "MainPetCatch", !InputManager.IsEnableGamePad, LuaCallMode.Self);
			return;
		}
		bool flag = string.Equals(InputManager.GetCurrentInputMapName(), "RealTimePetCatch");
		LuaShitManager.ShortCutManager.DoAction("setShortKeyActive", (object)this, "MainPetCatch", InputManager.IsEnableGamePad && !flag, LuaCallMode.Self);
		LuaShitManager.ShortCutManager.DoAction("setShortKeyActive", (object)this, "RealTimeCatchBack", InputManager.IsEnableGamePad & flag, LuaCallMode.Self);
	}

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		RefreshShortKeyFlagShow();
		RefreshCapPet();
		if (AppConfigManager.IsMobilePlatformForGamepad)
		{
			if (InputManager.IsEnableGamePad)
			{
				TickAniState(force: true);
			}
			else if (m_transCancel != null)
			{
				m_transCancel.gameObject.SetActive(value: false);
			}
		}
	}
}
