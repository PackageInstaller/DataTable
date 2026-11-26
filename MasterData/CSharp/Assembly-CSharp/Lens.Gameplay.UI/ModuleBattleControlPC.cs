using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Gameplay.Modules.Integrate;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleBattleControlPC : UIModule
{
	private enum SystemToTrans
	{
		HeroSkill = 3000,
		Dodge,
		CountermeasuresSkil,
		UltimateSkill
	}

	protected class Const
	{
		public static string goContent = "goContent";

		public static string onClick_jump = "onClick_jump";

		public const int AttackHintShowLevel = 10;
	}

	private ControllingEntitySwitchListener m_ControllingEntitySwitchListener;

	private readonly Dictionary<int, Type> _specialSkillUIDic = new Dictionary<int, Type>
	{
		{
			108002,
			typeof(ModuleChargingSkill108002)
		},
		{
			101010,
			typeof(ModuleChargingSkill101010)
		},
		{
			103002,
			typeof(ModuleChargingSkill103002)
		},
		{
			101004,
			typeof(ModuleChargingSkill101004)
		},
		{
			101006,
			typeof(ModuleChargingSkill101006)
		},
		{
			104001,
			typeof(ModuleChargingSkill104001)
		}
	};

	private Dictionary<int, RectTransform> m_systemToTransDic = new Dictionary<int, RectTransform>();

	private Dictionary<int, SystemLocker> m_systemLockersDic = new Dictionary<int, SystemLocker>();

	private EntityHandle _lastSpSkillHero;

	private int m_lastHeroConfigId;

	private SystemUnlockStore _systemUnlockStore;

	private SkillCdTimer cdTimer = new SkillCdTimer();

	public override void Created()
	{
		bind.SetAction(Const.onClick_jump, onClick_jump);
		EWorldType worldType = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(AzurWorld.Instance.CurWorldId).WorldType;
		bool flag = worldType == EWorldType.Home || worldType == EWorldType.HomeBase || worldType == EWorldType.HomeDorm || worldType == EWorldType.HomeStory;
		if (!flag)
		{
			AddModule<ModulePetCatchBtn, GameObject>(this, bind.GetComponent<RectTransform>("transPetCatch").gameObject);
			AddModule<ModuleBattlePetSkill, GameObject>(this, bind.GetComponent<RectTransform>("transPetSkill").gameObject);
			AddModule<ModuleBattleHeroSkillBtn, GameObject>(this, bind.GetComponent<RectTransform>("transHeroESkill").gameObject);
			AddModule<ModuleBattleHeroUltimateSkillBtn, GameObject>(this, bind.GetComponent<RectTransform>("transHeroUltimateSkill").gameObject);
		}
		AddModule<ModuleCollectSkillBtn, GameObject>(this, bind.GetComponent<RectTransform>("transCollect").gameObject);
		bind.GetComponent<RectTransform>("transPetSkill").gameObject.SetActive(!flag);
		bind.GetComponent<RectTransform>("transHeroESkill").gameObject.SetActive(!flag);
		bind.GetComponent<RectTransform>("transHeroUltimateSkill").gameObject.SetActive(!flag);
		_systemUnlockStore = StoreManager.GetStore<SystemUnlockStore>();
		AddModule<ModuleBattleDodgeSkillBtn, GameObject>(this, bind.GetComponent<RectTransform>("transDodge").gameObject);
		AddModule<ModuleBattleCountermeasuresSkillBtn, GameObject>(this, bind.GetComponent<RectTransform>("transCounter").gameObject);
		if (moduleCtrl == null)
		{
			moduleCtrl = new UIModulesCtrl(this);
			moduleCtrl.Init();
		}
	}

	private void RefreshSystemWrapper(ESystemUnlockEvent id, VarList args)
	{
		RefreshSystem();
	}

	protected virtual void RefreshSystem()
	{
		int num = 0;
		foreach (int key in m_systemToTransDic.Keys)
		{
			if (_systemUnlockStore.GetSystemIsOpen(key) && m_systemLockersDic.ContainsKey(key))
			{
				SystemLocker systemLocker = m_systemLockersDic.get_Item(key);
				RectTransform rectTransform = m_systemToTransDic.get_Item(key);
				if (systemLocker == null || rectTransform == null)
				{
					return;
				}
				systemLocker.TryShowOrHide(rectTransform, isUnlock: true);
				num = key;
			}
		}
		if (num != 0)
		{
			m_systemLockersDic.Remove(num);
			m_systemToTransDic.Remove(num);
		}
	}

	public override void OnOpen()
	{
		RegisterListeners();
		InitSystem();
		bool playerIsRidingMount = AzurWorld.playerMgr.myPlayerData.GetPlayerIsRidingMount();
		bind.SetBool(Const.goContent, !playerIsRidingMount && EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>() != null);
		BindTimer();
		cdTimer.StartTimer();
		RefreshHint();
	}

	public override void OnShow()
	{
		RefreshSkillIcon();
		SetHintActive(active: true);
	}

	public override void OnHide()
	{
		base.OnHide();
		SetHintActive(active: false);
	}

	private void InitSystem()
	{
		m_systemToTransDic.Clear();
		m_systemToTransDic.Add(3000, bind.GetComponent<RectTransform>("transHeroESkill"));
		m_systemToTransDic.Add(3001, bind.GetComponent<RectTransform>("transDodgeRoot"));
		m_systemToTransDic.Add(3002, bind.GetComponent<RectTransform>("activeCounter"));
		m_systemToTransDic.Add(3003, bind.GetComponent<RectTransform>("transHeroUltimateSkill"));
		foreach (KeyValuePair<int, RectTransform> item in m_systemToTransDic)
		{
			int key = item.Key;
			SystemLocker systemLocker = AzurWorld.IntegrateMgr.SystemUnlockModule.TryGenerateLocker(key);
			if (systemLocker != null)
			{
				m_systemLockersDic.TryAdd(key, systemLocker);
				RefreshSystem(key, isUnlock: false);
				systemLocker.SetCallback((int j, bool k) =>
				{
					RefreshSystem(j, k);
				}, null, gameObject);
			}
		}
	}

	protected virtual void RefreshSystem(int systemId, bool isUnlock)
	{
		if (m_systemToTransDic.ContainsKey(systemId))
		{
			RectTransform rectTransform = m_systemToTransDic.get_Item(systemId);
			SystemLocker systemLocker = m_systemLockersDic.get_Item(systemId);
			if (systemLocker != null && !(rectTransform == null))
			{
				systemLocker.TryShowOrHide(rectTransform, isUnlock);
			}
		}
	}

	private void RefreshSkillIcon(VarList args = null)
	{
		if (AzurWorld.playerMgr.myPlayerData.modeType != EPlayerModeType.MainPlayer)
		{
			return;
		}
		EPlayerMainControlType mainControlType = AzurWorld.playerMgr.myPlayerData.mainControlType;
		EntityHandle heroEntity = AzurWorld.playerMgr.myPlayerData.GetHeroEntity();
		bind.SetBool(Const.goContent, mainControlType == EPlayerMainControlType.Formation && heroEntity != null);
		if (IsControllingNonFormationHero(heroEntity))
		{
			CloseSpecialSkillModule();
			return;
		}
		HeroEntity heroEntity2 = heroEntity?.GetEntity<HeroEntity>();
		if (heroEntity2 == null || heroEntity2 == _lastSpSkillHero?.GetEntity<HeroEntity>())
		{
			return;
		}
		if (m_lastHeroConfigId != 0)
		{
			UISubModule subModule = moduleCtrl.GetSubModule($"moduleUISpecialSkill_{m_lastHeroConfigId}");
			if (subModule.obj != null && m_lastHeroConfigId == heroEntity2.data.configId)
			{
				(subModule.script as ModuleChargingSkillBase)?.RefreshUI(changeHero: true, heroEntity2.data.entityId);
				return;
			}
			CloseSpecialSkillModule();
		}
		if (_specialSkillUIDic.TryGetValue(heroEntity2.data.configId, out var value))
		{
			_lastSpSkillHero = heroEntity2.BindHandle;
			m_lastHeroConfigId = heroEntity2.data.configId;
			string text = $"moduleUISpecialSkill_{m_lastHeroConfigId}";
			Transform transform = bind.GetComponent<RectTransform>("transCharge1").gameObject.transform;
			if (moduleCtrl.GetSubModule(text) == null)
			{
				moduleCtrl.AddSubModule(heroEntity2.data.configId, text, transform, value);
			}
			moduleCtrl.OpenSubModule(text, value, transform);
			if (moduleCtrl.GetSubModule(text)?.script is ModuleChargingSkillBase moduleChargingSkillBase && moduleChargingSkillBase.entityId != heroEntity2.data.entityId)
			{
				moduleChargingSkillBase.RefreshUI(changeHero: true, heroEntity2.data.entityId);
			}
		}
	}

	private static bool IsControllingNonFormationHero(EntityHandle formationHeroHandle)
	{
		if (AzurWorld.playerMgr.myPlayerData.mainControlType != EPlayerMainControlType.Formation)
		{
			return false;
		}
		HeroEntity heroEntity = EntityManager.ControllingEntity?.GetEntity<HeroEntity>();
		if (heroEntity == null)
		{
			return false;
		}
		return heroEntity != formationHeroHandle?.GetEntity<HeroEntity>();
	}

	private void CloseSpecialSkillModule()
	{
		if (m_lastHeroConfigId == 0)
		{
			return;
		}
		string moduleName = $"moduleUISpecialSkill_{m_lastHeroConfigId}";
		UISubModule subModule = moduleCtrl.GetSubModule(moduleName);
		if (subModule.obj != null)
		{
			ModuleChargingSkillBase moduleChargingSkillBase = subModule.script as ModuleChargingSkillBase;
			if (Macro.IsBattleSimulator || AzurWorld.formationMgr.GetHeroIndexByConfigIdx(m_lastHeroConfigId) >= 0)
			{
				subModule.obj.SetActive(value: false);
				subModule.script.OnHide();
			}
			else
			{
				moduleChargingSkillBase?.PreClose((bool hasClose) =>
				{
					if (hasClose)
					{
						moduleCtrl.CloseSubModule(moduleName, isDestroyImm: true);
					}
				});
			}
		}
		else
		{
			moduleCtrl.CloseSubModule(moduleName, isDestroyImm: true);
		}
		_lastSpSkillHero = null;
		m_lastHeroConfigId = 0;
	}

	private void OnPlayerOnMount()
	{
		bind.SetBool(Const.goContent, val: false);
		GetModule<ModuleBattlePetSkill>()?.OnHide();
		RefreshHint();
	}

	private void OnPlayerOutMount()
	{
		if (!AzurWorld.mountMgr.IsRidingAnyMount())
		{
			bind.SetBool(Const.goContent, val: true);
			GetModule<ModuleBattlePetSkill>()?.OnShow();
			RefreshHint();
		}
	}

	protected virtual void OnMainControlSnapshot(EModuleBattleEvents id, VarList args)
	{
		RefreshSkillIcon();
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		RefreshSkillIcon(args);
	}

	protected virtual void OnControllingEntitySwitch(EntityHandle lastHandle, EntityHandle nextHandle)
	{
		RefreshSkillIcon();
	}

	private void OnMountStateChange(BaseEventArgs args)
	{
		bind.SetBool(Const.goContent, !AzurWorld.playerMgr.myPlayerData.GetPlayerIsRidingMount());
		RefreshHint();
	}

	public virtual void RegisterListeners()
	{
		if (m_ControllingEntitySwitchListener == null)
		{
			m_ControllingEntitySwitchListener = new ControllingEntitySwitchListener();
		}
		EventAdapter<EModuleBattleEvents>.instance.Listen(EModuleBattleEvents.MainControlSnapshot, OnMainControlSnapshot);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		m_ControllingEntitySwitchListener.Bind(OnControllingEntitySwitch);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ERefreshPlayerLevelEvent, OnPlayerLevelRefresh);
		ExternalManager.AddEvent(EExternalEventType.MountStateChange, OnMountStateChange);
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		EventAdapter<ESystemUnlockEvent>.instance?.RegisterEvent(ESystemUnlockEvent.UpdateSystem, RefreshSystemWrapper);
		LuaShitManager.PlayerManager.DoMgrAddListenerFunc("playMount", OnPlayerOnMount);
		LuaShitManager.PlayerManager.DoMgrAddListenerFunc("outMountEnd", OnPlayerOutMount);
	}

	public virtual void RemoveListeners()
	{
		EventAdapter<EModuleBattleEvents>.instance.Cancel(EModuleBattleEvents.MainControlSnapshot, OnMainControlSnapshot);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		m_ControllingEntitySwitchListener?.Unbind();
		m_ControllingEntitySwitchListener = null;
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ERefreshPlayerLevelEvent, OnPlayerLevelRefresh);
		ExternalManager.RemoveEvent(EExternalEventType.MountStateChange, OnMountStateChange);
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		LuaShitManager.PlayerManager.DoMgrRemoveListenerFunc("playMount", OnPlayerOnMount);
		LuaShitManager.PlayerManager.DoMgrRemoveListenerFunc("outMountEnd", OnPlayerOutMount);
		EventAdapter<ESystemUnlockEvent>.instance?.UnregisterEvent(ESystemUnlockEvent.UpdateSystem, RefreshSystemWrapper);
	}

	public override void OnClose()
	{
		RemoveListeners();
		m_systemToTransDic.Clear();
		_lastSpSkillHero = null;
		m_lastHeroConfigId = 0;
		moduleCtrl.CloseAllSubModules();
		cdTimer.StopTimer();
	}

	private void onClick_jump()
	{
		LuaShitManager.PlayerManager.DoAction("fireJump");
	}

	private void BindTimer()
	{
		foreach (UIEntity value in modules.Values)
		{
			if (value is ISkillCdTimerListener skillCdTimerListener)
			{
				skillCdTimerListener.BindTimer(cdTimer);
			}
		}
	}

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		RefreshHint();
	}

	private void OnPlayerLevelRefresh(EPlayerEvent id, VarList args)
	{
		RefreshHint();
	}

	private void RefreshHint()
	{
		int level = AzurWorld.playerMgr.myPlayerData.baseInfoData.level;
		if (InputManager.IsEnableGamePad && level < 10)
		{
			_ = !AzurWorld.playerMgr.myPlayerData.GetPlayerIsRidingMount();
		}
		else
			_ = 0;
		SetHintActive(status == EUIStatus.Showed);
	}

	private void SetHintActive(bool active)
	{
	}
}
