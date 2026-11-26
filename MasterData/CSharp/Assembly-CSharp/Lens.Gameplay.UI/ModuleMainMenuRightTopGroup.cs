using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.BattlePass;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleMainMenuRightTopGroup : UIModule
{
	protected const string ONCLICK_JOURNEY_TASK_BTN = "onclick_journey_task_btn";

	protected const string ONCLICK_ACTIVITY_TASK_BTN = "onclick_activity_task_btn";

	protected const string ONCLICK_GAME_ACT_BTN = "onclick_game_act_btn";

	protected const string ONCLICK_BATTLE_PASS_BTN = "onclick_battle_pass_btn";

	protected const string ONCLICK_GACHA_BTN = "onclick_gacha_btn";

	protected const string ONCLICK_HERO_BTN = "onclick_hero_btn";

	protected const string ONCLICK_PET_BTN = "onclick_pet_btn";

	protected const string ONCLICK_FORMATION_BTN = "onclick_formation_btn";

	protected const string ONCLICK_BAG_BTN = "onclick_bag_btn";

	protected const string MODULE_LIMIT_BAG = "module_limit_Bag";

	protected const string ACTIVE_LIMIT_BAG = "active_limit_Bag";

	protected const string SHORT_PART_KEY_SLOT = "shortPartKeySlot";

	protected const string ONCLICK_TASK_BTN = "onclick_task_btn";

	protected LButtonBinderWrap<UnityAction> m_onclickJourneyTaskBtn;

	protected LButtonBinderWrap<UnityAction> m_onclickActivityTaskBtn;

	protected LButtonBinderWrap<UnityAction> m_onclickGameActBtn;

	protected LButtonBinderWrap<UnityAction> m_onclickBattlePassBtn;

	protected LButtonBinderWrap<UnityAction> m_onclickGachaBtn;

	protected LButtonBinderWrap<UnityAction> m_onclickHeroBtn;

	protected LButtonBinderWrap<UnityAction> m_onclickPetBtn;

	protected LButtonBinderWrap<UnityAction> m_onclickFormationBtn;

	protected LButtonBinderWrap<UnityAction> m_onclickBagBtn;

	protected UIBindingBinderWrap<moduleLimitTime> m_moduleLimitBag;

	protected GameObjectBinderWrapBool m_activeLimitBag;

	protected GameObjectBinderWrapBool m_shortPartKeySlot;

	protected LButtonBinderWrap<UnityAction> m_onclickTaskBtn;

	protected const string RECT_JOURNEY_TASK_RED_DOT = "rect_journey_task_red_dot";

	protected const string RECT_JOURNEY_TASK_REDDOT_NEW = "rect_journey_task_reddotNew";

	protected const string RECT_ACTIVITY_RED_DOT = "rect_activity_red_dot";

	protected const string RECT_GAME_ACT_RED_DOT = "rect_game_act_red_dot";

	protected const string RECT_BATTLE_PASS_RED_DOT = "rect_battle_pass_red_dot";

	protected const string RECT_GACHA_RED_DOT = "rect_gacha_red_dot";

	protected const string RECT_HERO_RED_DOT = "rect_hero_red_dot";

	protected const string RECT_PET_RED_DOT = "rect_pet_red_dot";

	protected const string RECT_FORMATION_RED_DOT = "rect_formation_red_dot";

	protected const string RECT_TASK_RED_DOT = "rect_task_red_dot";

	protected const string RECT_BAG_RED_DOT = "rect_bag_red_dot";

	protected const string RECT_BAG_BTN = "rect_bag_btn";

	protected const string RECT_FORMATION_BTN = "rect_formation_btn";

	protected const string RECT_TASK_BTN = "rect_task_btn";

	protected const string RECT_HERO_BTN = "rect_hero_btn";

	protected const string RECT_PET_BTN = "rect_pet_btn";

	protected const string RECT_GACHA_BTN = "rect_gacha_btn";

	protected const string RECT_GAME_ACT_BTN = "rect_game_act_btn";

	protected const string RECT_BATTLE_PASS_BTN = "rect_battle_pass_btn";

	protected const string RECT_JOURNEY_TASK_BTN = "rect_journey_task_btn";

	protected const string RECT_ACTIVITY_BTN = "rect_activity_btn";

	protected RectTransform m_rectJourneyTaskRedDot;

	protected RectTransform m_rectJourneyTaskReddotNew;

	protected RectTransform m_rectActivityRedDot;

	protected RectTransform m_rectGameActRedDot;

	protected RectTransform m_rectBattlePassRedDot;

	protected RectTransform m_rectGachaRedDot;

	protected RectTransform m_rectHeroRedDot;

	protected RectTransform m_rectPetRedDot;

	protected RectTransform m_rectFormationRedDot;

	protected RectTransform m_rectTaskRedDot;

	protected RectTransform m_rectBagRedDot;

	protected RectTransform m_rectBagBtn;

	protected RectTransform m_rectFormationBtn;

	protected RectTransform m_rectTaskBtn;

	protected RectTransform m_rectHeroBtn;

	protected RectTransform m_rectPetBtn;

	protected RectTransform m_rectGachaBtn;

	protected RectTransform m_rectGameActBtn;

	protected RectTransform m_rectBattlePassBtn;

	protected RectTransform m_rectJourneyTaskBtn;

	protected RectTransform m_rectActivityBtn;

	private Dictionary<SystemConst.systemEnum, RectTransform> _specialSystemId2RectTransDic;

	private Dictionary<string, RectTransform> _redDot2RectTransDic;

	private Dictionary<string, RectTransform> _redDot2RectTransDicNew;

	private Dictionary<SystemConst.systemEnum, RectTransform> _systemId2RectTransDic;

	private bool m_pcKeyBound;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectJourneyTaskRedDot = bind.GetComponent<RectTransform>("rect_journey_task_red_dot");
		m_rectJourneyTaskReddotNew = bind.GetComponent<RectTransform>("rect_journey_task_reddotNew");
		m_rectActivityRedDot = bind.GetComponent<RectTransform>("rect_activity_red_dot");
		m_rectGameActRedDot = bind.GetComponent<RectTransform>("rect_game_act_red_dot");
		m_rectBattlePassRedDot = bind.GetComponent<RectTransform>("rect_battle_pass_red_dot");
		m_rectGachaRedDot = bind.GetComponent<RectTransform>("rect_gacha_red_dot");
		m_rectHeroRedDot = bind.GetComponent<RectTransform>("rect_hero_red_dot");
		m_rectPetRedDot = bind.GetComponent<RectTransform>("rect_pet_red_dot");
		m_rectFormationRedDot = bind.GetComponent<RectTransform>("rect_formation_red_dot");
		m_rectTaskRedDot = bind.GetComponent<RectTransform>("rect_task_red_dot");
		m_rectBagRedDot = bind.GetComponent<RectTransform>("rect_bag_red_dot");
		m_rectBagBtn = bind.GetComponent<RectTransform>("rect_bag_btn");
		m_rectFormationBtn = bind.GetComponent<RectTransform>("rect_formation_btn");
		m_rectTaskBtn = bind.GetComponent<RectTransform>("rect_task_btn");
		m_rectHeroBtn = bind.GetComponent<RectTransform>("rect_hero_btn");
		m_rectPetBtn = bind.GetComponent<RectTransform>("rect_pet_btn");
		m_rectGachaBtn = bind.GetComponent<RectTransform>("rect_gacha_btn");
		m_rectGameActBtn = bind.GetComponent<RectTransform>("rect_game_act_btn");
		m_rectBattlePassBtn = bind.GetComponent<RectTransform>("rect_battle_pass_btn");
		m_rectJourneyTaskBtn = bind.GetComponent<RectTransform>("rect_journey_task_btn");
		m_rectActivityBtn = bind.GetComponent<RectTransform>("rect_activity_btn");
		m_onclickJourneyTaskBtn = new LButtonBinderWrap<UnityAction>("onclick_journey_task_btn", bind);
		m_onclickActivityTaskBtn = new LButtonBinderWrap<UnityAction>("onclick_activity_task_btn", bind);
		m_onclickGameActBtn = new LButtonBinderWrap<UnityAction>("onclick_game_act_btn", bind);
		m_onclickBattlePassBtn = new LButtonBinderWrap<UnityAction>("onclick_battle_pass_btn", bind);
		m_onclickGachaBtn = new LButtonBinderWrap<UnityAction>("onclick_gacha_btn", bind);
		m_onclickHeroBtn = new LButtonBinderWrap<UnityAction>("onclick_hero_btn", bind);
		m_onclickPetBtn = new LButtonBinderWrap<UnityAction>("onclick_pet_btn", bind);
		m_onclickFormationBtn = new LButtonBinderWrap<UnityAction>("onclick_formation_btn", bind);
		m_onclickBagBtn = new LButtonBinderWrap<UnityAction>("onclick_bag_btn", bind);
		m_moduleLimitBag = new UIBindingBinderWrap<moduleLimitTime>("module_limit_Bag", bind, this);
		m_activeLimitBag = new GameObjectBinderWrapBool("active_limit_Bag", bind);
		m_shortPartKeySlot = new GameObjectBinderWrapBool("shortPartKeySlot", bind);
		m_onclickTaskBtn = new LButtonBinderWrap<UnityAction>("onclick_task_btn", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleLimitBag.Dispose();
	}

	public override void Created()
	{
		_specialSystemId2RectTransDic = new Dictionary<SystemConst.systemEnum, RectTransform>
		{
			{
				SystemConst.systemEnum.journeyTask,
				m_rectJourneyTaskBtn
			},
			{
				SystemConst.systemEnum.battlePass,
				m_rectBattlePassBtn
			}
		};
		_redDot2RectTransDic = new Dictionary<string, RectTransform>
		{
			{ "Activity", m_rectActivityRedDot },
			{ "Bag", m_rectBagRedDot },
			{ "Pet", m_rectPetRedDot },
			{ "JourneyTask", m_rectJourneyTaskRedDot },
			{ "JourneyTaskReward", m_rectJourneyTaskReddotNew },
			{ "BattlePassMainMenu", m_rectBattlePassRedDot },
			{ "Gacha", m_rectGachaRedDot }
		};
		_redDot2RectTransDicNew = new Dictionary<string, RectTransform>
		{
			{ "GameAct", m_rectGameActRedDot },
			{ "Hero", m_rectHeroRedDot }
		};
		_systemId2RectTransDic = new Dictionary<SystemConst.systemEnum, RectTransform>
		{
			{
				SystemConst.systemEnum.activation,
				m_rectActivityBtn
			},
			{
				SystemConst.systemEnum.gameAct,
				m_rectGameActBtn
			},
			{
				SystemConst.systemEnum.gacha,
				m_rectGachaBtn
			},
			{
				SystemConst.systemEnum.formation,
				m_rectFormationBtn
			},
			{
				SystemConst.systemEnum.hero,
				m_rectHeroBtn
			},
			{
				SystemConst.systemEnum.pet,
				m_rectPetBtn
			}
		};
		m_onclickJourneyTaskBtn.Add = OnJourneyTaskBtnClick;
		m_onclickActivityTaskBtn.Add = OnActivityBtnClick;
		m_onclickGameActBtn.Add = OnGameActBtnClick;
		m_onclickBattlePassBtn.Add = OnBattlePassBtnClick;
		m_onclickGachaBtn.Add = OnGachaBtnClick;
		m_onclickHeroBtn.Add = OnHeroBtnClick;
		m_onclickPetBtn.Add = OnPetBtnClick;
		m_onclickFormationBtn.Add = OnFormationBtnClick;
		m_onclickBagBtn.Add = OnBagBtnClick;
		m_onclickTaskBtn.Add = OnTaskBtnClick;
		EventAdapter<ESystemUnlockEvent>.instance?.Listen(ESystemUnlockEvent.UpdateSystem, RefreshSystemWrapper);
		EventAdapter<EBattlePassStoreEvent>.instance?.Listen(EBattlePassStoreEvent.FullInfoSync, OnBattlePassFullInfoSync);
		InitRedDot();
		InitSystem();
		TryBindPcKey();
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void OnShow()
	{
		base.OnShow();
		TryBindPcKey();
		foreach (KeyValuePair<string, RectTransform> item in _redDot2RectTransDic)
		{
			LuaShitManager.L_ReddotManager.DoAction("setDirty", item.Key, t2: true);
		}
		foreach (KeyValuePair<string, RectTransform> item2 in _redDot2RectTransDicNew)
		{
			AzurWorld.RedDotMgr.BindRedDotRenderer(item2.Key, item2.Value.gameObject);
			AzurWorld.RedDotMgr.MarkDirty(item2.Key);
		}
	}

	private void InitRedDot()
	{
		foreach (KeyValuePair<string, RectTransform> item in _redDot2RectTransDic)
		{
			LuaShitManager.L_ReddotManager.DoAction("registerReddot", item.Value, item.Key);
			LuaShitManager.L_ReddotManager.DoAction("setDirty", item.Key, t2: true);
		}
		foreach (KeyValuePair<string, RectTransform> item2 in _redDot2RectTransDicNew)
		{
			AzurWorld.RedDotMgr.BindRedDotRenderer(item2.Key, item2.Value.gameObject);
			AzurWorld.RedDotMgr.MarkDirty(item2.Key);
		}
	}

	private void InitSystem()
	{
		bool flag = true;
		foreach (KeyValuePair<SystemConst.systemEnum, RectTransform> item in _systemId2RectTransDic)
		{
			int key = (int)item.Key;
			bool flag2 = IsSystemVisible(key);
			TDSystemUnlock data = TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(key);
			bool flag3 = data != null && data.buttonShow == 1;
			item.Value.gameObject.SetActive(flag2 | flag3);
			if (flag2 | flag3)
			{
				flag = false;
			}
		}
		foreach (SystemConst.systemEnum key2 in _specialSystemId2RectTransDic.Keys)
		{
			RefreshSpecialSystem((int)key2);
		}
		m_shortPartKeySlot.Value = !flag;
	}

	private void OnControlSchemeChange(BaseEventArgs args)
	{
		TryBindPcKey();
	}

	private void TryBindPcKey()
	{
		if (!m_pcKeyBound && (!AppConfigManager.IsMobilePlatformForUI || InputManager.IsEnableGamePad))
		{
			BindPcKey();
			m_pcKeyBound = true;
		}
	}

	private void BindPcKey()
	{
		LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainOpenNoviceTask", 8, m_rectJourneyTaskBtn, new Vector3(0f, -11.5f, 0f), LuaCallMode.Self);
		LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainOpenActivity", 8, m_rectActivityBtn, new Vector3(0f, -11.5f, 0f), LuaCallMode.Self);
		LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainOpenGameAct", 8, m_rectGameActBtn, new Vector3(0f, -11.5f, 0f), LuaCallMode.Self);
		LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainOpenBattlePass", 8, m_rectBattlePassBtn, new Vector3(0f, -11.5f, 0f), LuaCallMode.Self);
		LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainOpenGacha", 8, m_rectGachaBtn, new Vector3(0f, -11.5f, 0f), LuaCallMode.Self);
		LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainOpenPet", 8, m_rectPetBtn, new Vector3(1.3f, -9.5f, 0f), LuaCallMode.Self);
		LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainOpenHero", 8, m_rectHeroBtn, new Vector3(0f, -9.5f, 0f), LuaCallMode.Self);
		LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainOpenTeam", 8, m_rectFormationBtn, new Vector3(0f, -9.5f, 0f), LuaCallMode.Self);
		LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainOpenTasks", 8, m_rectTaskBtn, new Vector3(0f, -9.5f, 0f), LuaCallMode.Self);
		InputManager.AddKeyListener(EInputKeyType.EMainOpenHero, OnHeroBtnShortCut);
		InputManager.AddKeyListener(EInputKeyType.EMainOpenPet, OnPetBtnShortCut);
		InputManager.AddKeyListener(EInputKeyType.EMainOpenTeam, OnFormationBtnShortCut);
		InputManager.AddKeyListener(EInputKeyType.EMainOpenTasks, OnTaskBtnShortCut);
		InputManager.AddKeyListener(EInputKeyType.EMainOpenNoviceTask, OnJourneyTaskBtnShortCut);
		InputManager.AddKeyListener(EInputKeyType.EMainOpenActivity, OnActivityBtnShortCut);
		InputManager.AddKeyListener(EInputKeyType.EMainOpenGameAct, OnGameActBtnShortCut);
		InputManager.AddKeyListener(EInputKeyType.EMainOpenBattlePass, OnBattlePassBtnShortCut);
		InputManager.AddKeyListener(EInputKeyType.EMainOpenGacha, OnGachaBtnShortCut);
	}

	public override void OnClose()
	{
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		EventAdapter<ESystemUnlockEvent>.instance?.Cancel(ESystemUnlockEvent.UpdateSystem, RefreshSystemWrapper);
		EventAdapter<EBattlePassStoreEvent>.instance?.Cancel(EBattlePassStoreEvent.FullInfoSync, OnBattlePassFullInfoSync);
		InputManager.RemoveKeyListener(EInputKeyType.EMainOpenHero, OnHeroBtnShortCut);
		InputManager.RemoveKeyListener(EInputKeyType.EMainOpenPet, OnPetBtnShortCut);
		InputManager.RemoveKeyListener(EInputKeyType.EMainOpenTeam, OnFormationBtnShortCut);
		InputManager.RemoveKeyListener(EInputKeyType.EMainOpenTasks, OnTaskBtnShortCut);
		InputManager.RemoveKeyListener(EInputKeyType.EMainOpenNoviceTask, OnJourneyTaskBtnShortCut);
		InputManager.RemoveKeyListener(EInputKeyType.EMainOpenActivity, OnActivityBtnShortCut);
		InputManager.RemoveKeyListener(EInputKeyType.EMainOpenGameAct, OnGameActBtnShortCut);
		InputManager.RemoveKeyListener(EInputKeyType.EMainOpenBattlePass, OnBattlePassBtnShortCut);
		InputManager.RemoveKeyListener(EInputKeyType.EMainOpenGacha, OnGachaBtnShortCut);
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		base.OnClose();
	}

	private void RefreshSystemWrapper(ESystemUnlockEvent id, VarList args)
	{
		int systemId = args.GetInt(0);
		RefreshSpecialSystem(systemId);
	}

	private void OnBattlePassFullInfoSync(EBattlePassStoreEvent id, VarList args)
	{
		RefreshSpecialSystem(65);
	}

	private void RefreshSpecialSystem(int systemId)
	{
		bool flag = false;
		switch ((SystemConst.systemEnum)systemId)
		{
		case SystemConst.systemEnum.journeyTask:
			flag = IsSystemVisible(systemId) && CheckCanShowJourneyTaskBtn();
			_specialSystemId2RectTransDic.get_Item(SystemConst.systemEnum.journeyTask).gameObject.SetActive(flag);
			break;
		case SystemConst.systemEnum.battlePass:
			flag = IsSystemVisible(systemId) && CheckCanShowBattlePassBtn();
			_specialSystemId2RectTransDic.get_Item(SystemConst.systemEnum.battlePass).gameObject.SetActive(flag);
			break;
		}
	}

	private bool IsSystemVisible(int systemId)
	{
		SystemUnlockStore store = StoreManager.GetStore<SystemUnlockStore>();
		if (!store.GetSystemIsOpen(systemId))
		{
			return store.IsUnlockedButGmBanned(systemId);
		}
		return true;
	}

	private bool CheckCanShowJourneyTaskBtn()
	{
		if (IsSystemVisible(57))
		{
			return true;
		}
		return false;
	}

	private bool CheckCanShowBattlePassBtn()
	{
		return BattlePassStore.CheckShowBattlePass();
	}

	private void OnGameActBtnShortCut(bool isPressed)
	{
		OnGameActBtnClick();
	}

	private void OnGameActBtnClick()
	{
		LuaTable luaTable = LuaShitManager.SystemConst.Get<LuaTable>("enum");
		LuaShitManager.SystemBreakManager.DoAction("jumpTo", luaTable.Get<int>("gameAct"));
	}

	private void OnActivityBtnShortCut(bool isPressed)
	{
		if (m_rectActivityBtn.gameObject.activeSelf)
		{
			OnActivityBtnClick();
		}
	}

	private void OnActivityBtnClick()
	{
		LuaTable luaTable = LuaShitManager.SystemConst.Get<LuaTable>("enum");
		LuaShitManager.SystemBreakManager.DoAction("jumpTo", luaTable.Get<int>("activation"));
	}

	private void OnGachaBtnShortCut(bool isPressed)
	{
		if (m_rectGachaBtn.gameObject.activeSelf)
		{
			OnGachaBtnClick();
		}
	}

	private void OnGachaBtnClick()
	{
		LuaTable luaTable = LuaShitManager.SystemConst.Get<LuaTable>("enum");
		LuaShitManager.SystemBreakManager.DoAction("jumpTo", luaTable.Get<int>("gacha"));
	}

	private void OnBagBtnShortCut(bool isPressed)
	{
		if (m_rectBagBtn.gameObject.activeSelf)
		{
			OnBagBtnClick();
		}
	}

	private void OnBagBtnClick()
	{
		LuaTable luaTable = LuaShitManager.SystemConst.Get<LuaTable>("enum");
		LuaShitManager.SystemBreakManager.DoAction("jumpTo", luaTable.Get<int>("bag"));
	}

	private void OnHeroBtnShortCut(bool isPressed)
	{
		if (m_rectHeroBtn.gameObject.activeSelf)
		{
			OnHeroBtnClick();
		}
	}

	private void OnHeroBtnClick()
	{
		LuaTable luaTable = LuaShitManager.SystemConst.Get<LuaTable>("enum");
		LuaShitManager.SystemBreakManager.DoAction("jumpTo", luaTable.Get<int>("hero"));
	}

	private void OnPetBtnShortCut(bool isPressed)
	{
		if (m_rectPetBtn.gameObject.activeSelf)
		{
			OnPetBtnClick();
		}
	}

	private void OnPetBtnClick()
	{
		LuaTable luaTable = LuaShitManager.SystemConst.Get<LuaTable>("enum");
		LuaShitManager.SystemBreakManager.DoAction("jumpTo", luaTable.Get<int>("pet"));
	}

	private void OnJourneyTaskBtnShortCut(bool isPress)
	{
		if (m_rectJourneyTaskBtn.gameObject.activeSelf)
		{
			OnJourneyTaskBtnClick();
		}
	}

	private void OnJourneyTaskBtnClick()
	{
		UIManager.Open("pageStarJourney");
	}

	private void OnTaskBtnShortCut(bool isPressed)
	{
		if (m_rectTaskBtn.gameObject.activeSelf)
		{
			OnTaskBtnClick();
		}
	}

	private void OnTaskBtnClick()
	{
		LuaTable luaTable = LuaShitManager.SystemConst.Get<LuaTable>("enum");
		LuaShitManager.SystemBreakManager.DoAction("jumpTo", luaTable.Get<int>("task"));
	}

	private void OnFormationBtnShortCut(bool isPressed)
	{
		if (m_rectFormationBtn.gameObject.activeSelf)
		{
			OnFormationBtnClick();
		}
	}

	private void OnFormationBtnClick()
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("isSubFormation", value: true);
		luaTable.Set("dontBack2RootWhenClose", value: true);
		LuaTable luaTable2 = LuaShitManager.SystemConst.Get<LuaTable>("enum");
		LuaShitManager.SystemBreakManager.DoAction("jumpTo", luaTable2.Get<int>("formation"), luaTable);
	}

	private void OnBattlePassBtnShortCut(bool isPressed)
	{
		if (m_rectBattlePassBtn.gameObject.activeSelf)
		{
			OnBattlePassBtnClick();
		}
	}

	private void OnBattlePassBtnClick()
	{
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(65))
		{
			UIManager.Open("pageBattlePassMain");
		}
	}
}
