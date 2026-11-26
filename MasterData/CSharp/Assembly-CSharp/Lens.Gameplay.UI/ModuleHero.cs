using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleHero : UIModule, IModuleEventSystem<ECellHeroAvatar>, IUISystem
{
	protected const string SCROLL_RECT_HERO = "scrollRectHero";

	protected const string GO_NODE_NORMAL = "goNodeNormal";

	protected const string BTN_FORMATION = "btnFormation";

	protected const string GO_BTN_FORMATION = "goBtnFormation";

	protected LListBinderModuleWrap<CellHeroAvatar> m_scrollRectHero;

	protected GameObjectBinderWrapBool m_goNodeNormal;

	protected LButtonBinderWrap<UnityAction> m_btnFormation;

	protected GameObjectBinderWrapBool m_goBtnFormation;

	protected const string HERO_LIST = "heroList";

	protected const string VERTICAL_LAYOUT = "verticalLayout";

	protected const string TRANS_CLICK_AREA = "transClickArea";

	protected const string MODULE_KEY = "module_key";

	protected LList m_heroList;

	protected VerticalLayoutGroup m_verticalLayout;

	protected RectTransform m_transClickArea;

	protected RectTransform m_moduleKey;

	private List<ModuleHeroInfoCell> _heroInfoList = new List<ModuleHeroInfoCell>();

	private List<ModuleHeroInfoCell> _nextHeroInfoList = new List<ModuleHeroInfoCell>();

	private bool m_initialied;

	private bool needRefresh;

	private bool m_isOffsetSeted;

	public override void BindComponent()
	{
		base.BindComponent();
		m_heroList = bind.GetComponent<LList>("heroList");
		m_verticalLayout = bind.GetComponent<VerticalLayoutGroup>("verticalLayout");
		m_transClickArea = bind.GetComponent<RectTransform>("transClickArea");
		m_moduleKey = bind.GetComponent<RectTransform>("module_key");
		m_scrollRectHero = new LListBinderModuleWrap<CellHeroAvatar>("scrollRectHero", bind, this);
		m_goNodeNormal = new GameObjectBinderWrapBool("goNodeNormal", bind);
		m_btnFormation = new LButtonBinderWrap<UnityAction>("btnFormation", bind);
		m_goBtnFormation = new GameObjectBinderWrapBool("goBtnFormation", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_scrollRectHero.Dispose();
	}

	public override void Created()
	{
		m_scrollRectHero.SetOnAddAction(OnList_AddCellHeroAvatar);
		m_scrollRectHero.SetOnDeleteAction(OnList_DeleteCellHeroAvatar);
		RefreshFormation();
	}

	public override void OnOpen()
	{
		if (!m_initialied)
		{
			if (m_verticalLayout != null && AppConfigManager.IsMobilePlatformForUI)
			{
				m_verticalLayout.childAlignment = TextAnchor.LowerCenter;
			}
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, 26, 5, m_moduleKey, new Vector3(0f, 0f, 0f), 1f, LuaCallMode.Self);
			RefreshFormation();
			m_initialied = true;
		}
		m_btnFormation.Add = OnClickFormation;
		RegisterListeners();
	}

	private void UpdateOffset()
	{
		SetOffsetState(AppConfigManager.IsMobilePlatformForUI && AzurWorld.Instance.IsMutilDungeon);
	}

	private void SetOffsetState(bool value)
	{
		if (m_isOffsetSeted != value)
		{
			m_isOffsetSeted = value;
			RectTransform obj = gameObject.transform as RectTransform;
			Vector2 anchoredPosition = obj.anchoredPosition;
			int num = (m_isOffsetSeted ? 120 : (-120));
			anchoredPosition.y += num;
			obj.anchoredPosition = anchoredPosition;
		}
	}

	public void OnModuleEvent(UIEntity sender, ECellHeroAvatar eve, BaseModuleEventArgs args)
	{
		if (eve == ECellHeroAvatar.OnClick)
		{
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.SwitchFormationIndex);
			CellHeroAvatarEventArgs e = args as CellHeroAvatarEventArgs;
			int heroPlaceInFormation = AzurWorld.formationMgr.GetHeroPlaceInFormation(AzurWorld.formationMgr.GetCurFormationType(), AzurWorld.formationMgr.GetUsingTeamIndex(AzurWorld.formationMgr.GetCurFormationType()), e.heroId);
			AzurWorld.playerMgr.myPlayerUnitAdapter.SwitchFormationMainControlIndex(heroPlaceInFormation);
		}
	}

	private void OnList_AddCellHeroAvatar(GameObject go, int index, bool isAnim, CellHeroAvatar cell)
	{
		cell.SetHeroInfo(_heroInfoList.get_Item(index));
		m_heroList.SetTableComponent(bAdd: true, index, cell);
	}

	private void OnList_DeleteCellHeroAvatar(GameObject go, int index, bool isAnim, CellHeroAvatar cell)
	{
		m_heroList.SetTableComponent(bAdd: false, index);
	}

	private void OnClickFormation()
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("isSubFormation", value: true);
		luaTable.Set("dontBack2RootWhenClose", value: true);
		LuaTable luaTable2 = LuaShitManager.SystemConst.Get<LuaTable>("enum");
		LuaShitManager.SystemBreakManager.DoAction("jumpTo", luaTable2.Get<int>("formation"), luaTable);
	}

	public override void OnShow()
	{
		if (needRefresh)
		{
			RefreshFormation();
			needRefresh = false;
		}
		for (int i = 0; i < m_scrollRectHero.Count; i++)
		{
			if (m_scrollRectHero.ModuleTable.TryGetCell(i, out var cell))
			{
				cell.PlaySelectAnim();
				cell.PlayHeroLevelUpFx();
				cell.PlayPetLevelUpFx();
			}
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_moduleKey);
	}

	private void OnPagePreOpen(EUIStatus status, VarList args)
	{
		if (args.GetString(0).Equals("pageBattleSettle"))
		{
			m_goNodeNormal.Value = false;
			m_goBtnFormation.Value = false;
			CheckBtnFormation(forceHide: true);
		}
	}

	private void OnPageClosed(EUIStatus status, VarList args)
	{
		if (args.GetString(0).Equals("pageBattleSettle"))
		{
			m_goNodeNormal.Value = true;
			m_goBtnFormation.Value = true;
			CheckBtnFormation();
			OnShow();
		}
	}

	private void OnSwitchTeamMatchAdapter(TeamMatchEvents id, VarList args = null)
	{
		RefreshFormation();
	}

	private void OnCutWorld(EGameFlowEvent id, VarList args = null)
	{
		RefreshFormation();
	}

	private void OnRefreshModAvatar()
	{
		RefreshFormation();
	}

	private void OnSyncFormationEntityData(EPlayerEvent id, VarList args)
	{
		RefreshFormation(skipReloadIfSame: true);
	}

	private void OnRefreshHeroForbidInfo(ETaskEvent id, VarList args)
	{
		RefreshFormation();
	}

	private void OnSyncHeroServerDataList(EHeroEvent id, VarList args)
	{
		if (bShow)
		{
			RefreshFormation();
		}
		else
		{
			needRefresh = true;
		}
	}

	private void OnBattleExit(BaseEventArgs args)
	{
		RefreshFormation();
	}

	private void OnClearLevelSettleDataByGuid(int roleType, ulong guid)
	{
		if (UIManager.GetTopPage(EUIGroup.Stack).name.Equals(UIManager.GetRootPage(EUIGroup.Stack).name))
		{
			PlayLevelUpFx(roleType, guid);
		}
	}

	private void PlayLevelUpFx(int roleType, ulong guid)
	{
		for (int i = 0; i < m_scrollRectHero.Count; i++)
		{
			if (m_scrollRectHero.ModuleTable.TryGetCell(i, out var cell))
			{
				if (roleType == 1 && guid == cell.GetHeroId())
				{
					cell.PlayHeroLevelUpFx();
					break;
				}
				if (roleType == 5 && guid == cell.GetPetId())
				{
					cell.PlayPetLevelUpFx();
					break;
				}
			}
		}
	}

	private void RefreshFormation(bool skipReloadIfSame = false)
	{
		UpdateOffset();
		if (AzurWorld.HomeMgr.isInHome)
		{
			ShowLeaderOnly(skipReloadIfSame);
			return;
		}
		ShowFormationList(skipReloadIfSame);
		CheckBtnFormation();
	}

	private void OnEnterOrExitBattle()
	{
		CheckBtnFormation();
	}

	private void OnControlSchemeChange(BaseEventArgs args)
	{
		CheckBtnFormation();
	}

	private void CheckBtnFormation(bool forceHide = false)
	{
		if (forceHide)
		{
			m_goBtnFormation.Value = false;
			return;
		}
		if (!AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(4))
		{
			m_goBtnFormation.Value = false;
			return;
		}
		bool flag = BattleManager.IsInBossBattle();
		bool flag2 = AzurWorld.DungeonMgr.CheckIsDungeonScene();
		bool flag3 = AzurWorld.proxyCenter.curWorldType == EWorldType.MultiDungeon;
		bool isInAbyss = AzurWorld.abyssMgr.isInAbyss;
		bool flag4 = AzurWorld.proxyCenter.curWorldType == EWorldType.CulTrial;
		m_goBtnFormation.Value = !flag2 && !flag3 && !flag && !isInAbyss && !flag4;
		if (InputManager.IsEnableGamePad)
		{
			m_goBtnFormation.Value = false;
		}
	}

	private void ShowLeaderOnly(bool skipReloadIfSame = false)
	{
		_nextHeroInfoList.Clear();
		uint curFormationType = AzurWorld.formationMgr.GetCurFormationType();
		ulong mainControl = AzurWorld.formationMgr.GetFormation(curFormationType).mainControl;
		_nextHeroInfoList.Add(new ModuleHeroInfoCell
		{
			heroId = mainControl,
			index = 0
		});
		ReloadHeroListIfNeeded(skipReloadIfSame);
		m_goBtnFormation.Value = false;
		CheckBtnFormation(forceHide: true);
	}

	private void ShowFormationList(bool skipReloadIfSame = false)
	{
		_nextHeroInfoList.Clear();
		int formationMainControlIndex = AzurWorld.playerMgr.myPlayerData.formationMainControlIndex;
		foreach (KeyValuePair<int, FormationHero> formationHero in AzurWorld.playerMgr.myPlayerData.formationHeroes)
		{
			int key = formationHero.Key;
			FormationHero value = formationHero.Value;
			if (key >= 0 && !value.disable && value.createData.heroGuid != 0L && value.heroEntityCreateStatus == EntityCreateStatus.Completed && (!AppConfigManager.IsMobilePlatformForUI || formationMainControlIndex != key))
			{
				ModuleHeroInfoCell item = new ModuleHeroInfoCell
				{
					heroId = value.createData.heroGuid,
					index = key,
					petId = value.createData.petGuid
				};
				_nextHeroInfoList.Add(item);
			}
		}
		ReloadHeroListIfNeeded(skipReloadIfSame);
	}

	private void ReloadHeroListIfNeeded(bool skipReloadIfSame)
	{
		if (!skipReloadIfSame || !IsSameHeroInfoList(_heroInfoList, _nextHeroInfoList))
		{
			List<ModuleHeroInfoCell> heroInfoList = _heroInfoList;
			_heroInfoList = _nextHeroInfoList;
			_nextHeroInfoList = heroInfoList;
			m_heroList.totalCount = _heroInfoList.Count;
			m_heroList.ReloadData(isReload: false, hideOldItemsBeforeReload: false);
		}
	}

	private bool IsSameHeroInfoList(List<ModuleHeroInfoCell> oldList, List<ModuleHeroInfoCell> newList)
	{
		if (oldList.Count != newList.Count)
		{
			return false;
		}
		for (int i = 0; i < oldList.Count; i++)
		{
			ModuleHeroInfoCell moduleHeroInfoCell = oldList.get_Item(i);
			ModuleHeroInfoCell moduleHeroInfoCell2 = newList.get_Item(i);
			if (moduleHeroInfoCell.heroId != moduleHeroInfoCell2.heroId || moduleHeroInfoCell.petId != moduleHeroInfoCell2.petId || moduleHeroInfoCell.index != moduleHeroInfoCell2.index)
			{
				return false;
			}
		}
		return true;
	}

	public void SetHeroListFormationNodeVisible(bool isVisible)
	{
		for (int i = 0; i < m_scrollRectHero.Count; i++)
		{
			if (m_scrollRectHero.ModuleTable.TryGetCell(i, out var cell))
			{
				cell.SetFormationNodeVisible(isVisible);
			}
		}
	}

	private void RegisterListeners()
	{
		UIManager.RegisterEvent(EUIStatus.PreOpen, OnPagePreOpen);
		UIManager.RegisterEvent(EUIStatus.Closed, OnPageClosed);
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldComplete, OnCutWorld);
		LuaShitManager.L_PlayerStore.DoStoreListenCallFunc("refreshModAvatar", OnRefreshModAvatar);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnSyncFormationEntityData);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.RefreshHeroForbidInfo, OnRefreshHeroForbidInfo);
		AzurWorld.heroMgr.RegisterEvent(EHeroEvent.ESyncHeroServerDataList, OnSyncHeroServerDataList);
		ExternalManager.AddEvent(EExternalEventType.BattleExit, OnBattleExit);
		LuaShitManager.BattleDataManager.DoMgrAddListenerFunc<int, ulong>("refreshHeroSettleData", OnClearLevelSettleDataByGuid);
		LuaShitManager.L_BattleManager.DoMgrAddListenerFunc("battleStart", OnEnterOrExitBattle);
		LuaShitManager.L_BattleManager.DoMgrAddListenerFunc("exitBattle", OnEnterOrExitBattle);
		EventAdapter<TeamMatchEvents>.instance?.Listen(TeamMatchEvents.SwitchTeamMatchAdapter, OnSwitchTeamMatchAdapter);
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	private void RemoveListeners()
	{
		UIManager.UnregisterEvent(EUIStatus.PreOpen, OnPagePreOpen);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClosed);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldComplete, OnCutWorld);
		LuaShitManager.L_PlayerStore.DoStoreUnListenCallFunc("refreshModAvatar", OnRefreshModAvatar);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnSyncFormationEntityData);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.RefreshHeroForbidInfo, OnRefreshHeroForbidInfo);
		AzurWorld.heroMgr.UnregisterEvent(EHeroEvent.ESyncHeroServerDataList, OnSyncHeroServerDataList);
		ExternalManager.RemoveEvent(EExternalEventType.BattleExit, OnBattleExit);
		LuaShitManager.BattleDataManager.DoMgrRemoveListenerFunc<int, ulong>("refreshHeroSettleData", OnClearLevelSettleDataByGuid);
		LuaShitManager.L_BattleManager.DoMgrRemoveListenerFunc("battleStart", OnEnterOrExitBattle);
		LuaShitManager.L_BattleManager.DoMgrRemoveListenerFunc("exitBattle", OnEnterOrExitBattle);
		EventAdapter<TeamMatchEvents>.instance?.Cancel(TeamMatchEvents.SwitchTeamMatchAdapter, OnSwitchTeamMatchAdapter);
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	public override void OnHide()
	{
		LuaShitManager.BattleDataManager.DoAction("clearLevelSettleData");
	}

	public override void OnClose()
	{
		RemoveListeners();
		m_btnFormation.Remove = OnClickFormation;
	}

	public override void Destroy()
	{
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		base.Destroy();
	}
}
