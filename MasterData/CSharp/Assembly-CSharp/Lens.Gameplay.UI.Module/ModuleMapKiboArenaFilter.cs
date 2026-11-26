using System;
using System.Collections.Generic;
using System.Linq;
using AK.Wwise;
using Assets.Scripts.Gameplay.UI;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Cell;
using Lens.Gameplay.UI.Map;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Module;

public class ModuleMapKiboArenaFilter : UIModule
{
	protected const string LIST_KIBO_ARENA_FILTER = "listKiboArenaFilter";

	protected const string ON_CLICK_KIBO_ARENA_CLOSE = "onClick_kiboArenaClose";

	protected const string ON_CLICK_WORLD_MAP = "onClick_WorldMap";

	protected const string ON_CLICK_BATTLE_FORMATION = "onClick_BattleFormation";

	protected const string ON_CLICK_MUTILPLAYER = "onClick_Mutilplayer";

	protected const string LIST_LEVEL_FILTER = "listLevelFilter";

	protected const string LIST_MAP_FILTER = "listMapFilter";

	protected const string ALL_MAPS = "AllMaps";

	protected const string ON_CLICK_CLOSE_MAP_BG = "OnClick_CloseMapBg";

	protected const string MULTIPLAYER_LOCK = "Multiplayer_Lock";

	protected const string BTN_ARENA_LEVEL = "btnArenaLevel";

	protected const string ARENA_LEBEL_ICON = "ArenaLebelIcon";

	protected const string SAPCE = "sapce";

	protected const string BTN_MULTIPLAYER_LOCK = "btn_MultiplayerLock";

	protected const string AREA_LEVEL_TEXT = "AreaLevelText";

	protected const string AREA_NAME = "areaName";

	protected const string AREA_ICON = "areaIcon";

	protected const string BATTLE_TRAIN = "BattleTrain";

	protected const string ON_POINT_ENTER_MULTIPLAYER = "onPointEnter_Multiplayer";

	protected const string ON_POINT_ENTER_WORLD_MAP = "onPointEnter_WorldMap";

	protected const string ON_POINT_ENTER_BTN_ARENA_LEVEL = "OnPointEnter_btnArenaLevel";

	protected LListBinderModuleWrap<CellMapKiboArenaNpcItem> m_listKiboArenaFilter;

	protected LButtonBinderWrap<UnityAction> m_onClickKiboArenaClose;

	protected LButtonBinderWrap<UnityAction> m_onClickWorldMap;

	protected LButtonBinderWrap<UnityAction> m_onClickBattleFormation;

	protected LButtonBinderWrap<UnityAction> m_onClickMutilplayer;

	protected LListBinderModuleWrap<CellMapKiboArenaLevelToggle> m_listLevelFilter;

	protected LListBinderModuleWrap<CellKiboArenaWorldDomainItem> m_listMapFilter;

	protected GameObjectBinderWrapBool m_allMaps;

	protected LButtonBinderWrap<UnityAction> m_onClickCloseMapBg;

	protected GameObjectBinderWrapBool m_multiplayerLock;

	protected LButtonBinderWrap<UnityAction> m_btnArenaLevel;

	protected LImageBinderWrap<string> m_arenaLebelIcon;

	protected GameObjectBinderWrapBool m_sapce;

	protected LButtonBinderWrap<UnityAction> m_btnMultiplayerLock;

	protected LTextMeshProUGUIBinderWrap<string> m_areaLevelText;

	protected LTextMeshProUGUIBinderWrap<string> m_areaName;

	protected LImageBinderWrap<string> m_areaIcon;

	protected LButtonBinderWrap<UnityAction> m_battleTrain;

	protected LButtonBinderWrap<UnityAction> m_onPointEnterMultiplayer;

	protected LButtonBinderWrap<UnityAction> m_onPointEnterWorldMap;

	protected LButtonBinderWrap<UnityAction> m_onPointEnterBtnArenaLevel;

	protected const string GO_BATTLE_TRAIN = "go_BattleTrain";

	protected const string GO_ARENA_LEVEL = "go_ArenaLevel";

	protected RectTransform m_goBattleTrain;

	protected RectTransform m_goArenaLevel;

	private const string MapSelectionTopBarMainBtnHideSource = "ModuleMapKiboArenaFilter.MapSelection";

	private PageBigMap _pageBigMap;

	private MapBuilderData mapData;

	public int curArenaLevel;

	private static readonly Dictionary<int, List<int>> listArenaLevel = new Dictionary<int, List<int>>();

	private List<KiboArenaFilterItemData> kiboArenaFData = new List<KiboArenaFilterItemData>();

	private List<int> listCurArenaLevel = new List<int>();

	private static readonly Dictionary<int, Dictionary<int, KiboArenaFilterItemData>> s_kiboArenaFilterStates = new Dictionary<int, Dictionary<int, KiboArenaFilterItemData>>();

	private static readonly List<KiboArenaWorldDomainOption> mapOptions = new List<KiboArenaWorldDomainOption>();

	private TimerComponent m_timer;

	private KiBoDuelStore PetDuelStore;

	private const string NAV_AREA_RIVAL = "rival";

	private int _targetDuelId = -1;

	private int _selectedDuelId = -1;

	private int _cachedAreaId = -1;

	private int _currentAreaType = -1;

	public override void BindComponent()
	{
		base.BindComponent();
		m_goBattleTrain = bind.GetComponent<RectTransform>("go_BattleTrain");
		m_goArenaLevel = bind.GetComponent<RectTransform>("go_ArenaLevel");
		m_listKiboArenaFilter = new LListBinderModuleWrap<CellMapKiboArenaNpcItem>("listKiboArenaFilter", bind, this);
		m_onClickKiboArenaClose = new LButtonBinderWrap<UnityAction>("onClick_kiboArenaClose", bind);
		m_onClickWorldMap = new LButtonBinderWrap<UnityAction>("onClick_WorldMap", bind);
		m_onClickBattleFormation = new LButtonBinderWrap<UnityAction>("onClick_BattleFormation", bind);
		m_onClickMutilplayer = new LButtonBinderWrap<UnityAction>("onClick_Mutilplayer", bind);
		m_listLevelFilter = new LListBinderModuleWrap<CellMapKiboArenaLevelToggle>("listLevelFilter", bind, this);
		m_listMapFilter = new LListBinderModuleWrap<CellKiboArenaWorldDomainItem>("listMapFilter", bind, this);
		m_allMaps = new GameObjectBinderWrapBool("AllMaps", bind);
		m_onClickCloseMapBg = new LButtonBinderWrap<UnityAction>("OnClick_CloseMapBg", bind);
		m_multiplayerLock = new GameObjectBinderWrapBool("Multiplayer_Lock", bind);
		m_btnArenaLevel = new LButtonBinderWrap<UnityAction>("btnArenaLevel", bind);
		m_arenaLebelIcon = new LImageBinderWrap<string>("ArenaLebelIcon", bind);
		m_sapce = new GameObjectBinderWrapBool("sapce", bind);
		m_btnMultiplayerLock = new LButtonBinderWrap<UnityAction>("btn_MultiplayerLock", bind);
		m_areaLevelText = new LTextMeshProUGUIBinderWrap<string>("AreaLevelText", bind);
		m_areaName = new LTextMeshProUGUIBinderWrap<string>("areaName", bind);
		m_areaIcon = new LImageBinderWrap<string>("areaIcon", bind);
		m_battleTrain = new LButtonBinderWrap<UnityAction>("BattleTrain", bind);
		m_onPointEnterMultiplayer = new LButtonBinderWrap<UnityAction>("onPointEnter_Multiplayer", bind);
		m_onPointEnterWorldMap = new LButtonBinderWrap<UnityAction>("onPointEnter_WorldMap", bind);
		m_onPointEnterBtnArenaLevel = new LButtonBinderWrap<UnityAction>("OnPointEnter_btnArenaLevel", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listKiboArenaFilter.Dispose();
		m_listLevelFilter.Dispose();
		m_listMapFilter.Dispose();
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		m_onClickKiboArenaClose.Add = OnClick_KiboArenaClose;
		m_onClickCloseMapBg.Add = OnClick_CloseMapBg;
		m_onClickBattleFormation.Add = OnClick_BattleFormation;
		m_onClickMutilplayer.Add = OnClick_Mutilplayer;
		m_onClickWorldMap.Add = OnClick_WorldMap;
		m_onClickWorldMap.Add = () =>
		{
			AudioManager.Play("Play_SFX_System_QiboChallenge_External_Click_L3");
		};
		m_onPointEnterWorldMap.Add = () =>
		{
			AudioManager.Play("Play_SFX_System_QiboChallenge_External_Glance_L3");
		};
		m_onClickMutilplayer.Add = () =>
		{
			AudioManager.Play("Play_SFX_System_QiboChallenge_External_Click_L3");
		};
		m_onPointEnterMultiplayer.Add = () =>
		{
			AudioManager.Play("Play_SFX_System_QiboChallenge_External_Glance_L3");
		};
		m_btnArenaLevel.Add = OnClick_ArenaLevel;
		m_btnArenaLevel.Add = () =>
		{
			AudioManager.Play("Play_SFX_System_QiboChallenge_Region_Click");
		};
		m_onPointEnterBtnArenaLevel.Add = () =>
		{
			AudioManager.Play("Play_SFX_System_QiboChallenge_Region_Glance");
		};
		m_battleTrain.Add = OnCLick_BattleTrain;
		m_btnMultiplayerLock.Add = OnCLick_MultiplayerLock;
		m_listKiboArenaFilter.SetOnAddAction(OnAddKiboArenaFilterItem);
		m_listLevelFilter.SetOnAddAction(OnAddLevelFilterItem);
		m_listMapFilter.SetOnAddAction(OnAllKiboArenaMapItem);
		if (_pageBigMap == null)
		{
			_pageBigMap = parent as PageBigMap;
		}
		if (PetDuelStore == null)
		{
			PetDuelStore = StoreManager.GetStore<KiBoDuelStore>();
		}
		AzurWorld.RedDotMgr?.BindRedDotRenderer("KiboDuelAreaLevelReward", new RedDotRenderConfig(m_goArenaLevel, new Vector2(-42f, -27.5f)));
		AzurWorld.RedDotMgr?.BindRedDotRenderer("KiboDuelBattleTrain", new RedDotRenderConfig(m_goBattleTrain));
	}

	public override void Destroy()
	{
		base.Destroy();
		m_onClickKiboArenaClose.Remove = OnClick_KiboArenaClose;
		m_onClickCloseMapBg.Remove = OnClick_CloseMapBg;
		m_onClickWorldMap.Remove = OnClick_WorldMap;
		m_onClickBattleFormation.Remove = OnClick_BattleFormation;
		m_onClickMutilplayer.Remove = OnClick_Mutilplayer;
		m_btnArenaLevel.Remove = OnClick_ArenaLevel;
		m_battleTrain.Remove = OnCLick_BattleTrain;
		m_btnMultiplayerLock.Remove = OnCLick_MultiplayerLock;
		AzurWorld.RedDotMgr?.UnBindRedDotRenderer("KiboDuelAreaLevelReward");
		AzurWorld.RedDotMgr?.UnBindRedDotRenderer("KiboDuelBattleTrain");
		s_kiboArenaFilterStates.Clear();
		listArenaLevel.Clear();
		mapOptions.Clear();
		UINavigationBinding uINavigationBinding = _pageBigMap?.navigationBinding;
		if (uINavigationBinding != null)
		{
			uINavigationBinding.OnInitCompleted -= OnNavigationInitComplete;
		}
		LList lList = m_listKiboArenaFilter.bindData.obj as LList;
		if (lList != null)
		{
			lList.onLoadCompleteHandler = (Action)Delegate.Remove(lList.onLoadCompleteHandler, new Action(OnKiboArenaListLoadComplete_ForSwitchArea));
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		OnClick_CloseMapBg();
		CheckButtonLock();
	}

	public void RefreshTopBarMainBtnHidden()
	{
		bool hidden = gameObject != null && gameObject.activeSelf && m_allMaps.Value;
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarMainBtnHidden("ModuleMapKiboArenaFilter.MapSelection", hidden);
	}

	private void CheckButtonLock()
	{
		bool flag = AzurWorld.IntegrateMgr.SystemUnlockModule.Check(1015);
		m_multiplayerLock.Value = !flag;
		bool active = AzurWorld.IntegrateMgr.SystemUnlockModule.Check(1110);
		m_goArenaLevel.gameObject.SetActive(active);
	}

	private void OnAddKiboArenaFilterItem(GameObject go, int index, bool isAnim, CellMapKiboArenaNpcItem cell)
	{
		if (cell == null || kiboArenaFData == null || index >= kiboArenaFData.Count)
		{
			return;
		}
		KiboArenaFilterItemData kiboArenaFilterItemData = kiboArenaFData.get_Item(index);
		cell.id = kiboArenaFilterItemData.id;
		cell.isGetReward = kiboArenaFilterItemData.isGetReward;
		cell.duelId = kiboArenaFilterItemData.duelId;
		cell.IconPath = kiboArenaFilterItemData.img_icon;
		cell.TxtName = kiboArenaFilterItemData.txtName;
		cell.TxtLevel = $"Lv.{kiboArenaFilterItemData.level}";
		bool flag = (cell.IsOn = kiboArenaFilterItemData.duelId == _selectedDuelId);
		cell.ClickCallback = (CellMapKiboArenaNpcItem c, bool isOn) =>
		{
			TriggerKiboDuelNodeClick(c, isOn);
		};
		if (flag || _selectedDuelId <= 0)
		{
			return;
		}
		int num = FindNpcIndexByDuelId(_selectedDuelId);
		if (num >= 0 && num < index)
		{
			CellMapKiboArenaNpcItem cellByIndex = m_listKiboArenaFilter.ModuleTable.GetCellByIndex(num);
			if (cellByIndex != null)
			{
				cellByIndex.IsOn = true;
			}
		}
	}

	private void OnAddLevelFilterItem(GameObject go, int index, bool isAnim, CellMapKiboArenaLevelToggle cell)
	{
		if (cell == null || listCurArenaLevel == null || index >= listCurArenaLevel.Count)
		{
			return;
		}
		int num = (cell.ArenaLevel = listCurArenaLevel.get_Item(index));
		int currentAreaType = GetCurrentAreaType();
		int areaLevel = PetDuelStore.GetAreaLevel(currentAreaType);
		cell.IsLock = num > areaLevel;
		cell.IconPath = getAreaLevelIcon(currentAreaType, index);
		cell.SetLineActive(index != listCurArenaLevel.Count - 1);
		bool flag = (cell.IsOn = curArenaLevel == num);
		cell.ClickCallback = (CellMapKiboArenaLevelToggle c, bool isOn) =>
		{
			RefreshKiboArenaFilter(c, isOn);
		};
		cell.ClickLockCallBack = (int level) =>
		{
			ShowLockedLevelTip(level);
		};
		if (flag)
		{
			return;
		}
		int num3 = listCurArenaLevel.IndexOf(curArenaLevel);
		if (num3 >= 0 && num3 < index)
		{
			CellMapKiboArenaLevelToggle cellByIndex = m_listLevelFilter.ModuleTable.GetCellByIndex(num3);
			if (cellByIndex != null)
			{
				cellByIndex.IsOn = true;
			}
		}
	}

	private void OnAllKiboArenaMapItem(GameObject go, int index, bool isAnim, CellKiboArenaWorldDomainItem cell)
	{
		if (cell != null && mapOptions != null && index < mapOptions.Count)
		{
			KiboArenaWorldDomainOption option = mapOptions.get_Item(index);
			cell.InitWorldNode(option, mapData);
			cell.ClickCallback = (KiboArenaWorldDomainOption c) =>
			{
				ReFreshKiboArenaMap(c);
			};
		}
	}

	private string getAreaLevelIcon(int areaLevel, int level)
	{
		return $"Assets/Arts/UI/Page/Map/KiboDuel/tex_kiboduel_icon_tab_{level + 1:D2}.png";
	}

	public void ShowKiboArenaFilterPage(MapBuilderData data, bool switchArea = false)
	{
		mapData = data;
		SetActive(isActive: true);
		OnClick_CloseMapBg();
		InitKiboArenaFilterConfig();
		InitKiboArenaLevelItem();
		BuildKiboArenaFilterData();
		UINavigationBinding uINavigationBinding = _pageBigMap?.navigationBinding;
		bool flag = switchArea && uINavigationBinding != null && uINavigationBinding.IsInitialized;
		if (flag)
		{
			UIPageAreaStateMachine.instance.ReplaceArea(_pageBigMap.name, "AreaKiboArenaLevel");
		}
		ComputeSelectedNpc(_targetDuelId > 0);
		m_listKiboArenaFilter.Count = 0;
		m_listKiboArenaFilter.Count = kiboArenaFData.Count;
		if (switchArea)
		{
			if (flag)
			{
				LList lList = m_listKiboArenaFilter.bindData.obj as LList;
				if ((bool)lList && lList.IsFrameLoading())
				{
					lList.onLoadCompleteHandler = (Action)Delegate.Combine(lList.onLoadCompleteHandler, new Action(OnKiboArenaListLoadComplete_ForSwitchArea));
				}
			}
			else if (uINavigationBinding != null)
			{
				uINavigationBinding.OnInitCompleted += OnNavigationInitComplete;
			}
		}
		int currentAreaType = GetCurrentAreaType();
		m_arenaLebelIcon.Value = TDBaseTable<TDKiboDuelAreaTypeTable, TDKiboDuelAreaType, int>.GetData(currentAreaType).uiIcon[0];
		m_areaLevelText.Value = AzurWorld.DungeonEntrustManager.IntToRoman(PetDuelStore.GetAreaLevel(currentAreaType));
		TDArea areaTableByWoldAreaId = TDAreaTable.GetAreaTableByWoldAreaId(mapData.areaId);
		m_areaName.Value = areaTableByWoldAreaId.areaName.ToString();
		m_areaIcon.Value = areaTableByWoldAreaId.icon[0];
		EventAdapter<EGuideEvents>.instance.Dispatch(EGuideEvents.OpenKiboArenaFilter, VarList.Get() < 1);
	}

	private void OnNavigationInitComplete()
	{
		UINavigationBinding uINavigationBinding = _pageBigMap?.navigationBinding;
		if (uINavigationBinding != null)
		{
			uINavigationBinding.OnInitCompleted -= OnNavigationInitComplete;
		}
		UIPageAreaStateMachine.instance.ReplaceArea(_pageBigMap.name, "AreaKiboArenaLevel");
		LList lList = m_listKiboArenaFilter.bindData.obj as LList;
		if ((bool)lList && lList.IsFrameLoading())
		{
			lList.onLoadCompleteHandler = (Action)Delegate.Combine(lList.onLoadCompleteHandler, new Action(OnKiboArenaListLoadComplete_ForSwitchArea));
		}
		else if ((bool)lList)
		{
			SwitchToRivalAreaWithoutAutoSubmit();
		}
	}

	private void SwitchToRivalAreaWithoutAutoSubmit()
	{
		UINavigationBinding.NavigationArea navigationArea = ((navigationBinding != null) ? navigationBinding.FindAreaByName("rival") : null);
		if (navigationArea == null)
		{
			UIPageAreaStateMachine.instance.RequireSwitchArea(_pageBigMap.name, "AreaKiboArenaRival");
			return;
		}
		bool skipAutoSubmitOnRestoreSelected = navigationArea.skipAutoSubmitOnRestoreSelected;
		navigationArea.skipAutoSubmitOnRestoreSelected = true;
		try
		{
			UIPageAreaStateMachine.instance.RequireSwitchArea(_pageBigMap.name, "AreaKiboArenaRival");
		}
		finally
		{
			navigationArea.skipAutoSubmitOnRestoreSelected = skipAutoSubmitOnRestoreSelected;
		}
	}

	private void OnKiboArenaListLoadComplete_ForSwitchArea()
	{
		LList lList = m_listKiboArenaFilter.bindData.obj as LList;
		if ((bool)lList)
		{
			lList.onLoadCompleteHandler = (Action)Delegate.Remove(lList.onLoadCompleteHandler, new Action(OnKiboArenaListLoadComplete_ForSwitchArea));
		}
		SwitchToRivalAreaWithoutAutoSubmit();
	}

	public void ShowKiboArenaFilterPageByDuelId(MapBuilderData data, int duelId, bool switchArea = false)
	{
		_targetDuelId = duelId;
		ShowKiboArenaFilterPage(data, switchArea);
		_targetDuelId = -1;
	}

	public void HideKiboArenaFilterPage()
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarMainBtnHidden("ModuleMapKiboArenaFilter.MapSelection", hidden: false);
		SetActive(isActive: false);
	}

	private void InitKiboArenaFilterConfig(int WorldAreaId = -1)
	{
		TDKiboDuelNpcLevelGroupTable instance = TDBaseTable<TDKiboDuelNpcLevelGroupTable, TDKiboDuelNpcLevelGroup, int>.GetInstance();
		WorldAreaId = ((WorldAreaId < 0) ? mapData.areaId : WorldAreaId);
		if (s_kiboArenaFilterStates.ContainsKey(WorldAreaId))
		{
			return;
		}
		s_kiboArenaFilterStates.set_Item(WorldAreaId, new Dictionary<int, KiboArenaFilterItemData>());
		listArenaLevel.set_Item(WorldAreaId, new List<int>());
		Dictionary<int, KiboArenaFilterItemData> dictionary = s_kiboArenaFilterStates.get_Item(WorldAreaId);
		StoreManager.GetStore<KiBoDuelStore>();
		foreach (KeyValuePair<int, TDKiboDuelNpcLevelGroup> item in instance)
		{
			TDKiboDuelNpcLevelGroup value = item.Value;
			if (TDBaseTable<TDAreaTable, TDArea, int>.GetData(value.area).worldAreaId != WorldAreaId)
			{
				continue;
			}
			int id = value.id;
			string value2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(value.id).name.value;
			foreach (int item2 in value.levelGroup)
			{
				TDKiboDuel data = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(item2);
				int areaLevel = data.areaLevel;
				int recommendLevel = data.recommendLevel;
				string text = ((data.npcIcon != null && data.npcIcon.Length != 0) ? data.npcIcon[0] : "");
				dictionary.Add(item2, new KiboArenaFilterItemData
				{
					id = id,
					duelId = item2,
					img_icon = text,
					img_iconOff = text,
					txtName = value2,
					level = recommendLevel,
					areaLevel = areaLevel,
					isGetReward = PetDuelStore.GetIsSuccess(item2)
				});
				if (!listArenaLevel.get_Item(WorldAreaId).Contains(areaLevel))
				{
					listArenaLevel.get_Item(WorldAreaId).Add(areaLevel);
				}
			}
		}
	}

	private void BuildKiboArenaFilterData()
	{
		int areaId = mapData.areaId;
		List<KiboArenaFilterItemData> list = s_kiboArenaFilterStates.get_Item(areaId).Values.ToList();
		kiboArenaFData.Clear();
		foreach (KiboArenaFilterItemData item in list)
		{
			if (item.areaLevel == curArenaLevel)
			{
				item.isGetReward = PetDuelStore.GetIsSuccess(item.duelId);
				if (PetDuelStore.IsLevelGroupUnlock(item.id))
				{
					kiboArenaFData.Add(item);
				}
			}
		}
		kiboArenaFData.Sort((KiboArenaFilterItemData a, KiboArenaFilterItemData b) =>
		{
			int num = a.level.CompareTo(b.level);
			return (num != 0) ? num : a.duelId.CompareTo(b.duelId);
		});
	}

	private void InitKiboArenaFilterPage()
	{
		BuildKiboArenaFilterData();
		m_listKiboArenaFilter.Count = 0;
		m_listKiboArenaFilter.Count = kiboArenaFData.Count;
	}

	private void InitKiboArenaLevelItem()
	{
		int areaId = mapData.areaId;
		listCurArenaLevel = listArenaLevel.get_Item(areaId);
		listCurArenaLevel.Sort();
		if (_targetDuelId > 0)
		{
			TDKiboDuel data = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(_targetDuelId);
			curArenaLevel = ((data != null) ? data.areaLevel : ((listCurArenaLevel.Count <= 0) ? 1 : listCurArenaLevel.get_Item(0)));
		}
		else
		{
			curArenaLevel = FindBestNpcTarget(areaId)?.areaLevel ?? ((listCurArenaLevel.Count <= 0) ? 1 : listCurArenaLevel.get_Item(0));
		}
		m_listLevelFilter.Count = listCurArenaLevel.Count;
	}

	private void InitKiboArenaMapData()
	{
		if (mapOptions.Count > 0)
		{
			m_listMapFilter.Count = mapOptions.Count;
			return;
		}
		mapOptions.Clear();
		TDAreaTable instance = TDBaseTable<TDAreaTable, TDArea, int>.GetInstance();
		TDKiboDuelAreaTypeTable instance2 = TDBaseTable<TDKiboDuelAreaTypeTable, TDKiboDuelAreaType, int>.GetInstance();
		foreach (KeyValuePair<int, TDArea> item2 in instance)
		{
			TDArea value = item2.Value;
			bool flag = true;
			IReadOnlyList<IReadOnlyList<int>> unlockConditionList = value.UnlockConditionList;
			for (int i = 0; i < unlockConditionList.Count; i++)
			{
				if (unlockConditionList.get_Item(i).Count > 0)
				{
					List<int> cond = unlockConditionList.get_Item(i).ToList();
					flag = AzurWorld.ConditionMgr.CheckCond(cond);
				}
			}
			if (!flag)
			{
				continue;
			}
			if (!s_kiboArenaFilterStates.TryGetValue(value.worldAreaId, out var value2))
			{
				InitKiboArenaFilterConfig(value.worldAreaId);
			}
			value2 = s_kiboArenaFilterStates.get_Item(value.worldAreaId);
			int areaType = 1;
			foreach (KeyValuePair<int, TDKiboDuelAreaType> item3 in instance2)
			{
				if (item3.Value.area.Contains(value.areaId))
				{
					areaType = item3.Value.id;
				}
			}
			int areaLevel = PetDuelStore.GetAreaLevel(areaType);
			bool isLock = true;
			foreach (KeyValuePair<int, KiboArenaFilterItemData> item4 in value2)
			{
				if (item4.Value.areaLevel <= areaLevel && PetDuelStore.IsLevelGroupUnlock(item4.Value.id))
				{
					isLock = false;
					break;
				}
			}
			KiboArenaWorldDomainOption item = new KiboArenaWorldDomainOption
			{
				config = value,
				Name = value.areaName.ToString(),
				Icon = value.icon[0],
				areaLevel = areaLevel,
				isLock = isLock
			};
			mapOptions.Add(item);
		}
		m_listMapFilter.Count = mapOptions.Count;
	}

	private void ComputeSelectedNpc(bool isClick = true)
	{
		if (_pageBigMap == null)
		{
			_pageBigMap = parent as PageBigMap;
		}
		if (kiboArenaFData.Count > 0)
		{
			int num = ((_targetDuelId > 0) ? FindNpcIndexByDuelId(_targetDuelId) : (-1));
			if (num < 0)
			{
				num = FindBestNpcIndexInFilteredList();
			}
			KiboArenaFilterItemData kiboArenaFilterItemData = kiboArenaFData.get_Item(num);
			_selectedDuelId = (isClick ? kiboArenaFilterItemData.duelId : (-1));
			_pageBigMap?.TriggerKiboDuelNodeClick(kiboArenaFilterItemData.id, kiboArenaFilterItemData.duelId, isClick);
			return;
		}
		List<int> item = AzurWorld.KiboArenaSystemMgr.GetRecommondKiboArenaNpc().Item1;
		if (item.Count <= 0)
		{
			return;
		}
		int num2 = item.get_Item(0);
		if (!TDKiboDuelTable.TryGetAreaByDuelId(num2, out var areaId))
		{
			MJLog.LogError("奇波擂台推荐跳转未找到有效地区，duelId:{0}", num2, ELogModule.KiboArena);
			return;
		}
		int worldAreaId = TDBaseTable<TDAreaTable, TDArea, int>.GetData(areaId).worldAreaId;
		if (worldAreaId <= 0)
		{
			MJLog.LogError("奇波擂台推荐跳转未找到有效地图区域，duelId:{0}, areaId:{1}", num2, areaId, ELogModule.KiboArena);
			return;
		}
		_pageBigMap?.RebuildMapForArea(worldAreaId);
		_pageBigMap?.RefreshKiboArenaMarksByFilter();
	}

	public void RefreshKiboArenaFilter(CellMapKiboArenaLevelToggle cell, bool isOn)
	{
		if (isOn)
		{
			if (cell.IsLock)
			{
				ShowLockedLevelTip();
				return;
			}
			curArenaLevel = cell.ArenaLevel;
			InitKiboArenaFilterPage();
		}
	}

	private void TriggerKiboDuelNodeClick(CellMapKiboArenaNpcItem cell, bool isOn)
	{
		if (isOn)
		{
			_selectedDuelId = cell.duelId;
			if (_pageBigMap == null)
			{
				_pageBigMap = parent as PageBigMap;
			}
			_pageBigMap?.TriggerKiboDuelNodeClick(cell.id, cell.duelId, isclick: true);
			m_timer.RemoveTimer("closeDetail");
			OnClick_CloseMapBg();
			return;
		}
		_selectedDuelId = 0;
		if (_pageBigMap == null)
		{
			_pageBigMap = parent as PageBigMap;
		}
		_pageBigMap?.TriggerKiboDuelNodeClick(cell.id, cell.duelId, isclick: false);
		m_timer.AddTimerOnce("closeDetail", (float deltaTime) =>
		{
			if (_selectedDuelId == 0)
			{
				PageBigMap pageBigMap = _pageBigMap;
				if (pageBigMap != null && pageBigMap.IsDetailPanelShown)
				{
					_pageBigMap?.ActiveDetailPanel(show: false);
				}
			}
		}, 0f);
	}

	public void ReFreshKiboArenaMap(KiboArenaWorldDomainOption option)
	{
		if (option.isLock)
		{
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", string.Format(TDWordsTable.GetValue("notice_kibo_duel_pve_maplist_tab_lock"), option.Name));
			return;
		}
		_pageBigMap?.PlayCutAnimation(isIn: false);
		m_timer.AddTimerOnce("toBigAni", (float deltaTime) =>
		{
			_pageBigMap?.PlayCutAnimation(isIn: true);
			_pageBigMap?.RebuildMapForArea(option.config.worldAreaId);
			_pageBigMap?.RefreshKiboArenaMarksByFilter();
			OnClick_CloseMapBg();
		}, 0.3f);
	}

	private void OnClick_KiboArenaClose()
	{
		HideKiboArenaFilterPage();
	}

	private void OnClick_CloseMapBg()
	{
		m_allMaps.Value = false;
		m_sapce.Value = true;
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarMainBtnHidden("ModuleMapKiboArenaFilter.MapSelection", hidden: false);
	}

	private void OnClick_WorldMap()
	{
		m_allMaps.Value = true;
		m_sapce.Value = false;
		InitKiboArenaMapData();
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarMainBtnHidden("ModuleMapKiboArenaFilter.MapSelection", hidden: true);
	}

	private void OnClick_BattleFormation()
	{
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.table.Set("mode", 2);
		luaOptions.table.Set("isFromMapKiboArenaSearch", value: true);
		luaOptions.table.Set("dontBack2RootWhenClose", value: true);
		UIManager.Open("pagePetDuelMain", luaOptions);
	}

	private void OnClick_Mutilplayer()
	{
		UIManager.Open<PageKiboDuelPVPEntrance>(new PageKiboDuelPVPEntranceOption(kiboDuelPVPEntranceTab.pvp));
	}

	private void OnClick_ArenaLevel()
	{
		UIManager.Open<PageKiboDuelAreaLevel>(new KiboDuelAreaLevelOptions
		{
			mode = EUIMode.Coexist,
			areaType = _currentAreaType
		});
	}

	private void OnCLick_BattleTrain()
	{
		AzurWorld.RedDotMgr?.MarkNew("KiboDuelBattleTrain");
		AzurWorld.RedDotMgr?.RefreshRedDot("KiboDuelBattleTrain");
		UIManager.Open<PageEntrustTaskNew>(new PageEntrustTaskNewParam
		{
			SelectType = EntrustTaskNewStore.TrainTaskType.kiBoDuel
		});
	}

	private int GetCurrentAreaType()
	{
		if (_currentAreaType > 0 && _cachedAreaId == mapData.areaId)
		{
			return _currentAreaType;
		}
		_cachedAreaId = mapData.areaId;
		_currentAreaType = 1;
		foreach (KeyValuePair<int, TDKiboDuelAreaType> item in TDBaseTable<TDKiboDuelAreaTypeTable, TDKiboDuelAreaType, int>.GetInstance())
		{
			foreach (int item2 in item.Value.area)
			{
				if (TDBaseTable<TDAreaTable, TDArea, int>.GetData(item2).worldAreaId == mapData.areaId)
				{
					_currentAreaType = item.Value.id;
					break;
				}
			}
		}
		return _currentAreaType;
	}

	private void OnCLick_MultiplayerLock()
	{
		string value = TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(1015).lockTips.value;
		if (!string.IsNullOrEmpty(value))
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(value);
		}
	}

	private void ShowLockedLevelTip(int _curLevel = -1)
	{
		int currentAreaType = GetCurrentAreaType();
		int areaLevel = PetDuelStore.GetAreaLevel(currentAreaType);
		int areaExp = PetDuelStore.GetAreaExp(currentAreaType);
		int maxExpOfKiboDuelAreaLevelTable = PetDuelStore.GetMaxExpOfKiboDuelAreaLevelTable(currentAreaType, areaLevel);
		if (maxExpOfKiboDuelAreaLevelTable <= 0 || areaExp < maxExpOfKiboDuelAreaLevelTable)
		{
			if (HasChallengableUncompletedNpc(mapData.areaId, areaLevel))
			{
				AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("notice_kibo_duel_pve_npclist_tab_lock1"));
				return;
			}
			string text = FindSmallestUncompletedNpcMapName(currentAreaType, areaLevel);
			if (!string.IsNullOrEmpty(text))
			{
				AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", string.Format(TDWordsTable.GetValue("notice_kibo_duel_pve_npclist_tab_lock2"), text));
			}
			else
			{
				AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("notice_kibo_duel_pve_npclist_tab_lock4"));
			}
		}
		else
		{
			int taskId = PetDuelStore.GetKiboDuelArealLevelConfigByAreaTypeAndLevel(currentAreaType, areaLevel).taskId;
			if (taskId > 0 && !AzurWorld.TaskMgr.IsFinishTask(taskId))
			{
				string value = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId).name.value;
				AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", string.Format(TDWordsTable.GetValue("notice_kibo_duel_pve_npclist_tab_lock3"), value));
			}
			else
			{
				AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("notice_kibo_duel_pve_npclist_tab_lock4"));
			}
		}
	}

	private bool HasChallengableUncompletedNpc(int worldAreaId, int curLevel)
	{
		foreach (KeyValuePair<int, TDKiboDuelNpcLevelGroup> item in TDBaseTable<TDKiboDuelNpcLevelGroupTable, TDKiboDuelNpcLevelGroup, int>.GetInstance())
		{
			TDKiboDuelNpcLevelGroup value = item.Value;
			if (TDBaseTable<TDAreaTable, TDArea, int>.GetData(value.area).worldAreaId != worldAreaId)
			{
				continue;
			}
			foreach (int item2 in value.levelGroup)
			{
				if (TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(item2).areaLevel <= curLevel && !PetDuelStore.GetIsSuccess(item2))
				{
					return true;
				}
			}
		}
		return false;
	}

	private string FindSmallestUncompletedNpcMapName(int areaType, int curLevel)
	{
		List<int> list = null;
		foreach (KeyValuePair<int, TDKiboDuelAreaType> item in TDBaseTable<TDKiboDuelAreaTypeTable, TDKiboDuelAreaType, int>.GetInstance())
		{
			if (item.Value.id == areaType)
			{
				list = item.Value.area;
				break;
			}
		}
		if (list == null)
		{
			return null;
		}
		int num = int.MaxValue;
		int num2 = -1;
		foreach (KeyValuePair<int, TDKiboDuelNpcLevelGroup> item2 in TDBaseTable<TDKiboDuelNpcLevelGroupTable, TDKiboDuelNpcLevelGroup, int>.GetInstance())
		{
			TDKiboDuelNpcLevelGroup value = item2.Value;
			if (!list.Contains(value.area))
			{
				continue;
			}
			foreach (int item3 in value.levelGroup)
			{
				if (TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(item3).areaLevel <= curLevel && !PetDuelStore.GetIsSuccess(item3))
				{
					if (value.id < num)
					{
						num = value.id;
						num2 = TDBaseTable<TDAreaTable, TDArea, int>.GetData(value.area).worldAreaId;
					}
					break;
				}
			}
		}
		if (num2 < 0)
		{
			return null;
		}
		foreach (KeyValuePair<int, TDArea> item4 in TDBaseTable<TDAreaTable, TDArea, int>.GetInstance())
		{
			if (item4.Value.worldAreaId == num2)
			{
				return item4.Value.areaName.value;
			}
		}
		return null;
	}

	private KiboArenaFilterItemData FindBestNpcTarget(int areaId)
	{
		if (!s_kiboArenaFilterStates.TryGetValue(areaId, out var value))
		{
			return null;
		}
		int currentAreaType = GetCurrentAreaType();
		int areaLevel = PetDuelStore.GetAreaLevel(currentAreaType);
		KiboArenaFilterItemData kiboArenaFilterItemData = null;
		KiboArenaFilterItemData kiboArenaFilterItemData2 = null;
		foreach (KeyValuePair<int, KiboArenaFilterItemData> item in value)
		{
			KiboArenaFilterItemData value2 = item.Value;
			if (value2.areaLevel > areaLevel || !PetDuelStore.IsLevelGroupUnlock(value2.id))
			{
				continue;
			}
			if (!PetDuelStore.GetIsSuccess(value2.duelId))
			{
				if (kiboArenaFilterItemData == null || value2.areaLevel < kiboArenaFilterItemData.areaLevel || (value2.areaLevel == kiboArenaFilterItemData.areaLevel && value2.duelId < kiboArenaFilterItemData.duelId))
				{
					kiboArenaFilterItemData = value2;
				}
			}
			else if (kiboArenaFilterItemData2 == null || value2.areaLevel > kiboArenaFilterItemData2.areaLevel || (value2.areaLevel == kiboArenaFilterItemData2.areaLevel && value2.duelId > kiboArenaFilterItemData2.duelId))
			{
				kiboArenaFilterItemData2 = value2;
			}
		}
		return kiboArenaFilterItemData ?? kiboArenaFilterItemData2;
	}

	private int FindBestNpcIndexInFilteredList()
	{
		int num = -1;
		int num2 = -1;
		int num3 = int.MaxValue;
		int num4 = int.MinValue;
		for (int i = 0; i < kiboArenaFData.Count; i++)
		{
			KiboArenaFilterItemData kiboArenaFilterItemData = kiboArenaFData.get_Item(i);
			if (!PetDuelStore.GetIsSuccess(kiboArenaFilterItemData.duelId))
			{
				if (kiboArenaFilterItemData.duelId < num3)
				{
					num3 = kiboArenaFilterItemData.duelId;
					num = i;
				}
			}
			else if (kiboArenaFilterItemData.duelId > num4)
			{
				num4 = kiboArenaFilterItemData.duelId;
				num2 = i;
			}
		}
		if (num >= 0)
		{
			return num;
		}
		if (num2 >= 0)
		{
			return num2;
		}
		return 0;
	}

	private int FindNpcIndexByDuelId(int duelId)
	{
		for (int i = 0; i < kiboArenaFData.Count; i++)
		{
			if (kiboArenaFData.get_Item(i).duelId == duelId)
			{
				return i;
			}
		}
		return -1;
	}

	public int SelectByDuelId(int duelId)
	{
		int areaId = mapData.areaId;
		if (!s_kiboArenaFilterStates.TryGetValue(areaId, out var value))
		{
			return -1;
		}
		KiboArenaFilterItemData kiboArenaFilterItemData = null;
		foreach (KeyValuePair<int, KiboArenaFilterItemData> item in value)
		{
			KiboArenaFilterItemData value2 = item.Value;
			if (value2.duelId == duelId)
			{
				kiboArenaFilterItemData = value2;
			}
		}
		if (kiboArenaFilterItemData == null)
		{
			return -1;
		}
		_selectedDuelId = kiboArenaFilterItemData.duelId;
		if (kiboArenaFilterItemData.areaLevel != curArenaLevel)
		{
			curArenaLevel = kiboArenaFilterItemData.areaLevel;
			int num = listCurArenaLevel.IndexOf(curArenaLevel);
			if (num >= 0 && m_listLevelFilter.Count > 0)
			{
				m_listLevelFilter.ModuleTable.GetCellByIndex(num).IsOn = true;
			}
			InitKiboArenaFilterPage();
		}
		else
		{
			int num2 = FindNpcIndexByDuelId(kiboArenaFilterItemData.duelId);
			if (num2 >= 0 && m_listKiboArenaFilter.Count > 0)
			{
				m_listKiboArenaFilter.ModuleTable.GetCellByIndex(num2).IsOn = true;
			}
		}
		return kiboArenaFilterItemData.duelId;
	}

	public void ClearNpcSelection()
	{
		_selectedDuelId = 0;
		if (m_listKiboArenaFilter.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < m_listKiboArenaFilter.Count; i++)
		{
			CellMapKiboArenaNpcItem cellByIndex = m_listKiboArenaFilter.ModuleTable.GetCellByIndex(i);
			if (cellByIndex != null && cellByIndex.IsOn)
			{
				cellByIndex.IsOn = false;
			}
		}
	}
}
