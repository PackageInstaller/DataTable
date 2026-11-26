using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Gameplay.Modules.Integrate;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModuleBattleControlMobile : UIModule
{
	protected class Const
	{
		public const string LOCK_ANIMATION = "lock_animation";

		public const string ATTACK_MOUNT_ANIMATION = "attack_mount_animation";

		public const string NODE_IN_ANIMATION = "anim_skillcontrolmobile_Node_in";
	}

	protected const string ON_CLICK_JUMP = "onClick_jump";

	protected const string GO_CONTENT = "goContent";

	protected const string ON_DOWN_LOCK = "onDown_Lock";

	protected const string ON_UP_LOCK = "onUp_Lock";

	protected const string GO_CONTENT2 = "goContent2";

	protected const string BG_WORLD = "bgWorld";

	protected const string BG_HOME = "bgHome";

	protected const string PET_CATCH = "petCatch";

	protected const string ON_CLICK_JUMP_UP = "onClick_jumpUp";

	protected LButtonBinderWrap<UnityAction> m_onClickJump;

	protected GameObjectBinderWrapBool m_goContent;

	protected LButtonBinderWrap<UnityAction> m_onDownLock;

	protected LButtonBinderWrap<UnityAction> m_onUpLock;

	protected GameObjectBinderWrapBool m_goContent2;

	protected GameObjectBinderWrapBool m_bgWorld;

	protected GameObjectBinderWrapBool m_bgHome;

	protected UIBindingBinderWrap<CellCapturePet> m_petCatch;

	protected LButtonBinderWrap<UnityAction> m_onClickJumpUp;

	protected const string TRANS_JUMP = "transJump";

	protected const string JUMP_BUTTON = "jumpButton";

	protected const string TRANS_RESCUE = "transRescue";

	protected const string TRANS_ATTACK = "transAttack";

	protected const string TRANS_PET_SKILL = "transPetSkill";

	protected const string TRANS_PET_SKILL_PARENT = "transPetSkillParent";

	protected const string TRANS_HERO_E_SKILL = "transHeroESkill";

	protected const string TRANS_HERO_ULTIMATE_SKILL = "transHeroUltimateSkill";

	protected const string TRANS_COUNTER = "transCounter";

	protected const string TRANS_DODGE = "transDodge";

	protected const string TRANS_CHARGE = "transCharge";

	protected const string TRANS_CHARGE1 = "transCharge1";

	protected const string TRANS_LOCK = "transLock";

	protected const string BG_UNLOCK = "bg_unlock";

	protected const string BG_LOCK = "bg_lock";

	protected const string LOCK_ANIMATION = "lock_animation";

	protected const string ATTACK_MOUNT_ANIMATION = "attack_mount_animation";

	protected const string BG_RECT_MASK = "bgRectMask";

	protected RectTransform m_transJump;

	protected LButton m_jumpButton;

	protected RectTransform m_transRescue;

	protected RectTransform m_transAttack;

	protected RectTransform m_transPetSkill;

	protected RectTransform m_transPetSkillParent;

	protected RectTransform m_transHeroESkill;

	protected RectTransform m_transHeroUltimateSkill;

	protected RectTransform m_transCounter;

	protected RectTransform m_transDodge;

	protected RectTransform m_transCharge;

	protected RectTransform m_transCharge1;

	protected RectTransform m_transLock;

	protected RectTransform m_bgUnlock;

	protected RectTransform m_bgLock;

	protected Animation m_lockAnimation;

	protected Animation m_attackMountAnimation;

	protected Animation m_nodeInAnimation;

	protected RectMask2D m_bgRectMask;

	private ControllingEntitySwitchListener m_ControllingEntitySwitchListener;

	private CellCapturePet m_CellCapture;

	public const int showSkillShowTime = 8;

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

	private static readonly EWorldType[] s_blockList = new EWorldType[4]
	{
		EWorldType.Home,
		EWorldType.HomeBase,
		EWorldType.HomeDorm,
		EWorldType.HomeStory
	};

	private readonly Dictionary<string, EWorldType[]> _skillBtnCfgs = new Dictionary<string, EWorldType[]>
	{
		{ "transHeroESkill", s_blockList },
		{ "transHeroUltimateSkill", s_blockList },
		{ "transPetCatch", s_blockList },
		{ "transPetSkillParent", s_blockList },
		{ "transLock", s_blockList }
	};

	private Dictionary<EWorldType, List<string>> m_showList = new Dictionary<EWorldType, List<string>>();

	private EntityHandle _lastSpSkillHero;

	private int m_lastHeroConfigId;

	private int currentCountCD;

	private EPlayerFightState currentState = EPlayerFightState.Idle;

	private TimerComponent m_timer;

	private bool p_isSkillShow = true;

	private Animation p_lockAnimation;

	private Animation p_attack2MountAnimation;

	private SystemUnlockStore _systemUnlockStore;

	private LButton m_unlockBtn;

	private LButton m_lockBtn;

	private bool m_isLookAt;

	private Dictionary<int, RectTransform> m_systemToTransDic = new Dictionary<int, RectTransform>();

	private Dictionary<int, SystemLocker> m_systemLockersDic = new Dictionary<int, SystemLocker>();

	private bool m_3CEvenRegistered;

	private SkillCdTimer cdTimer = new SkillCdTimer();

	public override void BindComponent()
	{
		base.BindComponent();
		m_transJump = bind.GetComponent<RectTransform>("transJump");
		m_jumpButton = bind.GetComponent<LButton>("jumpButton");
		m_transRescue = bind.GetComponent<RectTransform>("transRescue");
		m_transAttack = bind.GetComponent<RectTransform>("transAttack");
		m_transPetSkill = bind.GetComponent<RectTransform>("transPetSkill");
		m_transPetSkillParent = bind.GetComponent<RectTransform>("transPetSkillParent");
		m_transHeroESkill = bind.GetComponent<RectTransform>("transHeroESkill");
		m_transHeroUltimateSkill = bind.GetComponent<RectTransform>("transHeroUltimateSkill");
		m_transCounter = bind.GetComponent<RectTransform>("transCounter");
		m_transDodge = bind.GetComponent<RectTransform>("transDodge");
		m_transCharge = bind.GetComponent<RectTransform>("transCharge");
		m_transCharge1 = bind.GetComponent<RectTransform>("transCharge1");
		m_transLock = bind.GetComponent<RectTransform>("transLock");
		m_bgUnlock = bind.GetComponent<RectTransform>("bg_unlock");
		m_bgLock = bind.GetComponent<RectTransform>("bg_lock");
		m_lockAnimation = bind.GetComponent<Animation>("lock_animation");
		m_attackMountAnimation = bind.GetComponent<Animation>("attack_mount_animation");
		m_nodeInAnimation = gameObject.GetComponent<Animation>();
		m_bgRectMask = bind.GetComponent<RectMask2D>("bgRectMask");
		m_onClickJump = new LButtonBinderWrap<UnityAction>("onClick_jump", bind);
		m_goContent = new GameObjectBinderWrapBool("goContent", bind);
		m_onDownLock = new LButtonBinderWrap<UnityAction>("onDown_Lock", bind);
		m_onUpLock = new LButtonBinderWrap<UnityAction>("onUp_Lock", bind);
		m_goContent2 = new GameObjectBinderWrapBool("goContent2", bind);
		m_bgWorld = new GameObjectBinderWrapBool("bgWorld", bind);
		m_bgHome = new GameObjectBinderWrapBool("bgHome", bind);
		m_petCatch = new UIBindingBinderWrap<CellCapturePet>("petCatch", bind, this);
		m_onClickJumpUp = new LButtonBinderWrap<UnityAction>("onClick_jumpUp", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_petCatch.Dispose();
	}

	public override void Created()
	{
		bind.SetAction("onClick_jump", onClick_jumpDown);
		bind.SetAction("onClick_jumpUp", onClick_jumpUp);
		bind.SetAction("onDown_Lock", onDown_Lock);
		bind.SetAction("onUp_Lock", onUp_Lock);
		AddModule<ModuleBattleAttackBtn, GameObject>(this, bind.GetComponent<RectTransform>("transAttack").gameObject);
		AddModule<ModuleBattlePetSkillMobile, GameObject>(this, bind.GetComponent<RectTransform>("transPetSkill").gameObject);
		AddModule<ModuleBattleRescueBtn, GameObject>(this, bind.GetComponent<RectTransform>("transRescue").gameObject);
		AddModule<ModuleBattleHeroSkillBtn, GameObject>(this, bind.GetComponent<RectTransform>("transHeroESkill").gameObject);
		AddModule<ModuleBattleHeroUltimateSkillBtn, GameObject>(this, bind.GetComponent<RectTransform>("transHeroUltimateSkill").gameObject);
		AddModule<ModuleBattleCountermeasuresSkillBtnMobile, GameObject>(this, bind.GetComponent<RectTransform>("transCounter").gameObject);
		AddModule<ModuleBattleDodgeSkillBtnMobile, GameObject>(this, bind.GetComponent<RectTransform>("transDodge").gameObject);
		GameObject p = bind.Get<UIBinding>("petCatch").gameObject;
		m_CellCapture = AddModule<CellCapturePet, GameObject>(this, p);
		m_CellCapture.SetPcShow(pcCanShow: false);
		m_systemToTransDic.Clear();
		m_systemToTransDic.Add(3000, bind.GetComponent<RectTransform>("transHeroESkill"));
		m_systemToTransDic.Add(3001, bind.GetComponent<RectTransform>("transDodge"));
		m_systemToTransDic.Add(3002, bind.GetComponent<RectTransform>("transCounter"));
		m_systemToTransDic.Add(3003, bind.GetComponent<RectTransform>("transHeroUltimateSkill"));
		_systemUnlockStore = StoreManager.GetStore<SystemUnlockStore>();
		m_showList.Add(EWorldType.PopperParty, new List<string>());
		m_timer = AddComponent<TimerComponent>();
		if (moduleCtrl == null)
		{
			moduleCtrl = new UIModulesCtrl(this);
			moduleCtrl.Init();
		}
		p_lockAnimation = bind.GetComponent<Animation>("lock_animation");
		p_attack2MountAnimation = bind.GetComponent<Animation>("attack_mount_animation");
		SceneProxy curProxy = AzurWorld.proxyCenter.curProxy;
		bool flag = curProxy != null && curProxy.proxyType == EWorldType.Home;
		bind.SetBool("bgWorld", !flag);
		bind.SetBool("bgHome", flag);
		m_unlockBtn = bind.GetComponent<RectTransform>("bg_unlock").GetComponent<LButton>();
		m_lockBtn = bind.GetComponent<RectTransform>("bg_lock").GetComponent<LButton>();
	}

	public override void OnOpen()
	{
		RegisterListeners();
		bool playerIsRidingMount = AzurWorld.playerMgr.myPlayerData.GetPlayerIsRidingMount();
		SetSkillIcons(!playerIsRidingMount && EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>() != null);
		TryShowHideSkillBtn("bg_lock", isShow: false);
		TryShowHideSkillBtn("bg_unlock", isShow: true);
		RefreshLockBtnVisible();
		ShowHideSkill(isShow: true);
		BindTimer();
		cdTimer.StartTimer();
		m_CellCapture.RefreshCapPet();
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainJump", 5, m_transJump, new Vector3(-15f, -65f, 0f), 1f, LuaCallMode.Self);
			if (!AzurWorld.HomeDormMgr.IsInDorm)
			{
				LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainLockTarget", 5, m_transLock, new Vector3(0f, -65f, 0f), 1f, LuaCallMode.Self);
			}
		}
	}

	public override void OnShow()
	{
		TryRegister3CEntityEvent();
		RefreshSkillIcon();
		ShowHideSkill(isShow: true);
		TryShowMaskInHome();
	}

	private void CheckLockSystem()
	{
		foreach (KeyValuePair<int, RectTransform> item in m_systemToTransDic)
		{
			int key = item.Key;
			SystemLocker systemLocker = AzurWorld.IntegrateMgr.SystemUnlockModule.TryGenerateLocker(key);
			if (systemLocker != null)
			{
				if (!m_systemLockersDic.ContainsKey(key))
				{
					m_systemLockersDic.Add(key, systemLocker);
				}
				RefreshSystem(key, isUnlock: false);
				systemLocker.SetCallback((int j, bool k) =>
				{
					RefreshSystem(j, k);
				}, null, gameObject);
			}
		}
	}

	private void RefreshSystem(int systemId, bool isUnlock)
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
		SetSkillIcons(mainControlType == EPlayerMainControlType.Formation && heroEntity != null && !AzurWorld.playerMgr.myPlayerData.GetPlayerIsRidingMount());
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
			if (subModule.obj != null && heroEntity2.data.configId == m_lastHeroConfigId)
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
		ShowHideSkill(isShow: true);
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

	private void ShowHideSkill(bool isShow)
	{
		if (currentState != EPlayerFightState.Fighting || isShow)
		{
			TryShowHideSkillBtn("transHeroESkill", isShow);
			TryShowHideSkillBtn("transHeroUltimateSkill", isShow);
			TryShowHideSkillBtn("transCounter", isShow);
			TryShowHideSkillBtn("transPetSkillParent", isShow);
			TryShowHideSkillBtn("transAttack", isShow: true);
			TryShowHideSkillBtn("transPetCatch", isShow);
			string text = "transDodge";
			bind.GetComponent<RectTransform>(text)?.gameObject.SetActive(isShow && CheckPopperShowSkillBtn(text));
			CheckLockSystem();
		}
	}

	private void OnPlayerOnMount()
	{
		SetSkillIcons(isShow: false);
	}

	private void OnPlayerOutMountStart()
	{
		PlayNodeInAnimation();
	}

	private void OnPlayerOutMount()
	{
		if (!AzurWorld.mountMgr.IsRidingAnyMount())
		{
			SetSkillIcons(isShow: true);
		}
	}

	private void OnMainControlSnapshot(EModuleBattleEvents id, VarList args)
	{
		TryRegister3CEntityEvent();
		RefreshSkillIcon();
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		TryRegister3CEntityEvent();
		RefreshSkillIcon(args);
	}

	private void OnControllingEntitySwitch(EntityHandle lastHandle, EntityHandle nextHandle)
	{
		RefreshSkillIcon();
	}

	private void OnMountStateChange(BaseEventArgs args)
	{
		SetSkillIcons(!AzurWorld.playerMgr.myPlayerData.GetPlayerIsRidingMount());
	}

	private void OnMountChangeRefreshLockBtn(EMountEvent id = EMountEvent.EMountChangeMount, VarList args = null)
	{
		RefreshLockBtnVisible();
	}

	private void RefreshLockBtnVisible()
	{
		if (!(m_transLock == null))
		{
			bool isInDorm = AzurWorld.HomeDormMgr.IsInDorm;
			bool flag = AzurWorld.mountMgr.IsRidingAnyMount() && AzurWorld.mountMgr.GetRideMountType() == EMountType.Vehicle;
			bool flag2 = !isInDorm && !flag;
			if (m_transLock.gameObject.activeSelf != flag2)
			{
				m_transLock.gameObject.SetActive(flag2);
			}
		}
	}

	private void PlayNodeInAnimation()
	{
		if (!(m_nodeInAnimation == null) && !(m_nodeInAnimation.get_Item("anim_skillcontrolmobile_Node_in") == null))
		{
			m_nodeInAnimation.Stop();
			m_nodeInAnimation.Play("anim_skillcontrolmobile_Node_in");
		}
	}

	private void SetSkillIcons(bool isShow)
	{
		if (isShow == p_isSkillShow)
		{
			return;
		}
		if (!isShow)
		{
			GetModule<ModuleBattlePetSkillMobile>()?.OnHide();
		}
		p_isSkillShow = isShow;
		if (m_timer.FindTimer("hideIcons"))
		{
			m_timer.RemoveTimer("hideIcons");
		}
		bind.SetBool("goContent", isShow);
		bind.SetBool("goContent2", val: true);
		string text = (isShow ? "anim_skillcontrolmobile_FlyToAttack" : "anim_skillcontrolmobile_AttackToFly");
		p_attack2MountAnimation.Play(text);
		if (!isShow)
		{
			m_timer.AddTimerOnce("hideIcons", (float _) =>
			{
				bind.SetBool("goContent2", val: false);
			}, p_attack2MountAnimation.get_Item(text).length);
		}
	}

	private void TryRegister3CEntityEvent()
	{
		if (!m_3CEvenRegistered)
		{
			MyPlayerUnit myPlayerUnit = AzurWorld.playerMgr?.myPlayerUnit;
			if (myPlayerUnit != null)
			{
				m_3CEvenRegistered = myPlayerUnit.Register3CEntityEvent(OnPlayerEventCheck);
			}
		}
	}

	private void RegisterListeners()
	{
		if (m_ControllingEntitySwitchListener == null)
		{
			m_ControllingEntitySwitchListener = new ControllingEntitySwitchListener();
		}
		EventAdapter<EModuleBattleEvents>.instance.Listen(EModuleBattleEvents.MainControlSnapshot, OnMainControlSnapshot);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		m_ControllingEntitySwitchListener.Bind(OnControllingEntitySwitch);
		ExternalManager.AddEvent(EExternalEventType.MountStateChange, OnMountStateChange);
		AzurWorld.mountMgr.RegisterEvent(EMountEvent.EMountChangeMount, OnMountChangeRefreshLockBtn);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.ETriggerMobileShowSkill, OnTriggerNormalAttack);
		EventAdapter<ESystemUnlockEvent>.instance.RegisterEvent(ESystemUnlockEvent.UpdateSystem, RefreshSystemWrapper);
		LuaShitManager.PlayerManager.DoMgrAddListenerFunc("onPlayerOnMount", OnPlayerOnMount);
		LuaShitManager.PlayerManager.DoMgrAddListenerFunc("outMount", OnPlayerOutMountStart);
		LuaShitManager.PlayerManager.DoMgrAddListenerFunc("outMountEnd", OnPlayerOutMount);
		TryRegister3CEntityEvent();
		m_jumpButton?.BindInputKeyToSimulateClick(EInputKeyType.EMainJump);
		InputManager.AddKeyListener(EInputKeyType.EMainLockTarget, OnMainLockTarget);
	}

	private void RemoveListeners()
	{
		EventAdapter<EModuleBattleEvents>.instance.Cancel(EModuleBattleEvents.MainControlSnapshot, OnMainControlSnapshot);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		m_ControllingEntitySwitchListener?.Unbind();
		m_ControllingEntitySwitchListener = null;
		ExternalManager.RemoveEvent(EExternalEventType.MountStateChange, OnMountStateChange);
		AzurWorld.mountMgr.UnregisterEvent(EMountEvent.EMountChangeMount, OnMountChangeRefreshLockBtn);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.ETriggerMobileShowSkill, OnTriggerNormalAttack);
		EventAdapter<ESystemUnlockEvent>.instance.UnregisterEvent(ESystemUnlockEvent.UpdateSystem, RefreshSystemWrapper);
		LuaShitManager.PlayerManager.DoMgrRemoveListenerFunc("onPlayerOnMount", OnPlayerOnMount);
		LuaShitManager.PlayerManager.DoMgrRemoveListenerFunc("outMount", OnPlayerOutMountStart);
		LuaShitManager.PlayerManager.DoMgrRemoveListenerFunc("outMountEnd", OnPlayerOutMount);
		AzurWorld.playerMgr?.myPlayerUnit?.Unregister3CEntityEvent(OnPlayerEventCheck);
		m_3CEvenRegistered = false;
		m_jumpButton?.UnbindInputKeyToSimulateClick(EInputKeyType.EMainJump);
		InputManager.RemoveKeyListener(EInputKeyType.EMainLockTarget, OnMainLockTarget);
	}

	private void OnMainLockTarget(bool isPress)
	{
		if (isPress && InputManager.IsEnableGamePad)
		{
			if (m_isLookAt)
			{
				m_lockBtn?.SimulateClick();
			}
			else
			{
				m_unlockBtn?.SimulateClick();
			}
		}
	}

	private void RefreshSystemWrapper(ESystemUnlockEvent id, VarList args)
	{
		RefreshSystem();
	}

	private void RefreshSystem()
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

	private void OnTriggerNormalAttack(EWorldEvent id, VarList args)
	{
		TriggerCount();
	}

	private void TriggerCount()
	{
		ShowHideSkill(isShow: true);
	}

	private void CountShowCD(float t)
	{
		currentCountCD--;
		if (currentCountCD <= 0)
		{
			ShowHideSkill(isShow: true);
			m_timer.RemoveTimer("WaitToHideSkill");
		}
	}

	public override void OnClose()
	{
		RemoveListeners();
		_lastSpSkillHero = null;
		m_lastHeroConfigId = 0;
		moduleCtrl.CloseAllSubModules();
		cdTimer.StopTimer();
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
	}

	private void onClick_jumpDown()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EMainJump, isPress: true);
		InputManager.OnUITriggerKey(EInputKeyType.EMainFlyUp, isPress: true);
	}

	private void onClick_jumpUp()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EMainJump, isPress: false);
		InputManager.OnUITriggerKey(EInputKeyType.EMainFlyUp, isPress: false);
	}

	private void onDown_Lock()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EMainLockTarget, isPress: true);
		PointerEventData eventData = new PointerEventData(EventSystem.current);
		ExecuteEvents.Execute(m_unlockBtn.gameObject, eventData, ExecuteEvents.pointerDownHandler);
		ExecuteEvents.Execute(m_lockBtn.gameObject, eventData, ExecuteEvents.pointerDownHandler);
	}

	private void onUp_Lock()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EMainLockTarget, isPress: false);
		PointerEventData eventData = new PointerEventData(EventSystem.current);
		ExecuteEvents.Execute(m_unlockBtn.gameObject, eventData, ExecuteEvents.pointerUpHandler);
		ExecuteEvents.Execute(m_unlockBtn.gameObject, eventData, ExecuteEvents.pointerClickHandler);
		ExecuteEvents.Execute(m_lockBtn.gameObject, eventData, ExecuteEvents.pointerUpHandler);
		ExecuteEvents.Execute(m_lockBtn.gameObject, eventData, ExecuteEvents.pointerClickHandler);
	}

	private void TryShowHideSkillBtn(string btnName, bool isShow)
	{
		bind.GetComponent<RectTransform>(btnName)?.gameObject.SetActive(isShow && CheckShowSkillBtn(btnName));
	}

	private bool CheckPopperShowSkillBtn(string btnName)
	{
		List<string> value = null;
		if (m_showList.TryGetValue(AzurWorld.proxyCenter.curProxy.proxyType, out value))
		{
			return value.Contains(btnName);
		}
		return true;
	}

	private bool CheckShowSkillBtn(string btnName)
	{
		if (!CheckPopperShowSkillBtn(btnName))
		{
			return false;
		}
		if (_skillBtnCfgs.ContainsKey(btnName))
		{
			return Array.IndexOf(_skillBtnCfgs.get_Item(btnName), AzurWorld.proxyCenter.curProxy.proxyType) == -1;
		}
		return true;
	}

	private void TryShowMaskInHome()
	{
		RectMask2D component = bind.GetComponent<RectMask2D>("bgRectMask");
		if (!(component == null))
		{
			if (AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.Home)
			{
				component.enabled = true;
			}
			else
			{
				component.enabled = false;
			}
		}
	}

	private void OnPlayerEventCheck(EUIEventType type, BaseEventArgs args)
	{
		if (type == EUIEventType.CameraLookAtNotice)
		{
			OnCameraLootAt(((CameraLookAtNoticeArgs)args).isLookAt);
		}
	}

	private void OnCameraLootAt(bool isLookAt)
	{
		m_isLookAt = isLookAt;
		if (isLookAt)
		{
			p_lockAnimation.Play("anim_skillcontrolmobile_nodefixed_Lock");
		}
		else
		{
			p_lockAnimation.Play("anim_skillcontrolmobile_nodefixed_unLock");
		}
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
}
