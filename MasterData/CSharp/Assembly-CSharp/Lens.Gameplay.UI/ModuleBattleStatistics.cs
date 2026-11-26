using System.Collections.Generic;
using System.Linq;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.KiboDuelArena;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.KiboArenaSystem;
using Lens.Gameplay.KiboDuel;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Tea.Utils;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleBattleStatistics : UIModule
{
	public const int INFO_DAMAGE = 6001;

	public const int INFO_TAKEN = 6002;

	public const int INFO_HEAL = 6003;

	public List<PetStatisticsData> enemyPets;

	public Dictionary<long, PetStatisticsData> playerPets;

	public PetStatisticsTotalData statisticsData;

	public List<KiboDuelFormationPetInfo> petGuids;

	public List<ulong> PlayerPetGuids;

	public List<ulong> EnemyPetGuids;

	public int duleId;

	public List<ModuleBattleStatisticsPet> pets;

	public bool isExpend;

	public int tabId = -1;

	public bool refreshDirty;

	public TimerComponent m_timerComponent;

	private GameObject statisticsActive;

	private LToggle statisticsToggleIsOn;

	private LTableView statisticsList;

	private TableComponent<CellTopStatistics> statisticsListTableComponent;

	private LTableView statisticsSmallList;

	private TableComponent<CellTopStatisticsSmall> statisticsSmallListTableComponent;

	private ModuleNewCommonTabList tabList;

	private LButton OnClick_fold;

	private LButton OnClick_expend;

	private GameObject keyTab1;

	private GameObject keyTab2;

	public bool StatisticsToggleIsOn => statisticsToggleIsOn.isOn;

	public override void Created()
	{
		InitUIBinding();
	}

	public override void OnOpen()
	{
		enemyPets = new List<PetStatisticsData>();
		playerPets = new Dictionary<long, PetStatisticsData>();
		statisticsData = new PetStatisticsTotalData();
		InputManager.AddKeyListener(EInputKeyType.EPetDuelStatistics, OnPetDuelStatistics);
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.RestartKiBoDuel, RestartKiBoDuel);
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.RefreshStatistics, OnRefreshStatistics);
		EventAdapter<EKiboDuelStoreEvent>.instance.RegisterEvent(EKiboDuelStoreEvent.syncKiboSeverCount, OnRefreshStatistics);
		AzurWorld.KiboDuelArenaMgr.RegisterEvent(EKiboDuelArenaEvent.ServerStatusChanged, OnServerStatusChanged);
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.SummonStart, OnSummonStateChanged);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.EnterNormal, OnSummonStateChanged);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.StartSwapSummon, OnSummonStateChanged);
		RefreshRStickScroll();
		List<int> idList = new List<int> { 6001, 6002, 6003 };
		petGuids = AzurWorld.KiboDuelSystemMgr.GetKiboDuelFormationInfo();
		PlayerPetGuids = StoreManager.GetStore<KiboArenaStore>().AllFormationPetGuid;
		EnemyPetGuids = StoreManager.GetStore<KiboArenaStore>().allEnemyPetGuid;
		duleId = LuaShitManager.L_PetDuelStore.DoFunc<int>("getCurChallengeLevelId");
		pets = new List<ModuleBattleStatisticsPet>();
		tabList.SetData(idList, OnSelectTabId);
		m_timerComponent = AddComponent<TimerComponent>();
		m_timerComponent.AddTimer("Update", (float deltaTime) =>
		{
			Update();
		}, 0.5f);
		statisticsToggleIsOn.isOn = AzurWorld.KiboDuelSystemMgr.GetIsShowStatistics();
		RefreshInfo();
		keyTab1?.SetActive(AppConfigManager.IsPcPlatformForUI && !InputManager.IsEnableGamePad);
		keyTab2?.SetActive(AppConfigManager.IsPcPlatformForUI && !InputManager.IsEnableGamePad);
	}

	public override void OnShow()
	{
		refreshDirty = true;
		RefreshRStickScroll();
	}

	public override void OnClose()
	{
		InputManager.RemoveKeyListener(EInputKeyType.EPetDuelStatistics, OnPetDuelStatistics);
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.RestartKiBoDuel, RestartKiBoDuel);
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.RefreshStatistics, OnRefreshStatistics);
		EventAdapter<EKiboDuelStoreEvent>.instance.UnregisterEvent(EKiboDuelStoreEvent.syncKiboSeverCount, OnRefreshStatistics);
		AzurWorld.KiboDuelArenaMgr.UnregisterEvent(EKiboDuelArenaEvent.ServerStatusChanged, OnServerStatusChanged);
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.SummonStart, OnSummonStateChanged);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.EnterNormal, OnSummonStateChanged);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.StartSwapSummon, OnSummonStateChanged);
		if (inputActionBinding != null)
		{
			inputActionBinding.useLeftStickScroll = false;
			inputActionBinding.enableRStickScroll = true;
		}
		DisposeTimer();
		DisposeUIBinding();
	}

	public void DisposeTimer()
	{
		m_timerComponent?.ClearTimer();
		m_timerComponent = null;
	}

	public void RefreshInfo()
	{
		if (!AzurWorld.KiboDuelSystemMgr.IsInNestCoop() && !IsArenaStatisticsReady())
		{
			refreshDirty = true;
			return;
		}
		if (tabId == -1)
		{
			tabId = 6001;
		}
		tabList.SetSelectTabId(tabId);
		if (AzurWorld.KiboDuelSystemMgr.IsInNestCoop())
		{
			RefreshNestInfo();
		}
		else
		{
			RefreshStatisticsData();
		}
		isExpend = isExpend || statisticsToggleIsOn.isOn;
		List<ModuleBattleStatisticsPet> list = pets;
		if (isExpend)
		{
			LTableView lTableView = statisticsList;
			if (lTableView.totalCount == 0)
			{
				lTableView.totalCount = list.Count;
				lTableView.ReloadData();
			}
		}
		else
		{
			LTableView lTableView2 = statisticsSmallList;
			if (lTableView2.totalCount == 0)
			{
				lTableView2.totalCount = list.Count;
				lTableView2.ReloadData();
			}
		}
		IncrementReload();
	}

	private void IncrementReload()
	{
		int num = 0;
		LTableView lTableView;
		if (isExpend)
		{
			lTableView = statisticsList;
			num = pets.Count - lTableView.totalCount;
		}
		else
		{
			lTableView = statisticsSmallList;
			num = pets.Count - statisticsSmallList.totalCount;
		}
		if (num > 0)
		{
			for (int i = 0; i < num; i++)
			{
				lTableView.AddItemByIndex(lTableView.totalCount);
			}
		}
		else
		{
			for (int j = 0; j < -num; j++)
			{
				lTableView.RemoveItemByIndex(lTableView.totalCount - 1);
			}
		}
		if (isExpend)
		{
			foreach (LTableViewCell usingCell in lTableView.usingCells)
			{
				int id = usingCell.id;
				GameObject go = usingCell.gameObject;
				statisticsListTableComponent.Spawn(go, id).Refresh(pets.get_Item(id));
			}
			return;
		}
		foreach (LTableViewCell usingCell2 in lTableView.usingCells)
		{
			int id2 = usingCell2.id;
			GameObject go2 = usingCell2.gameObject;
			statisticsSmallListTableComponent.Spawn(go2, id2).Refresh(pets.get_Item(id2));
		}
	}

	public void OnRefreshStatistics(EKiboDuelEvent eKiboDuelEvent, VarList varList)
	{
		refreshDirty = true;
	}

	public void OnRefreshStatistics(EKiboDuelStoreEvent e, VarList varList)
	{
		refreshDirty = true;
	}

	private void OnServerStatusChanged(EKiboDuelArenaEvent e, VarList v)
	{
		if (AzurWorld.KiboDuelArenaMgr.serverStatus == KiboDuelArenaStatus.KiboDuelArenaStatusFinish)
		{
			gameObject.SetActive(value: false);
		}
	}

	private bool IsArenaStatisticsReady()
	{
		if (AzurWorld.KiboDuelSystemMgr.IsInNestCoop() || !AzurWorld.KiboArenaSystemMgr.isInArena)
		{
			return true;
		}
		List<KiboDuelPVPPlayerInfo> playerInfos = AzurWorld.KiboDuelArenaMgr.playerInfos;
		if (playerInfos == null)
		{
			return false;
		}
		KiboDuelPVPPlayerInfo selfInfo = null;
		KiboDuelPVPPlayerInfo enemyInfo = null;
		foreach (KiboDuelPVPPlayerInfo item in playerInfos)
		{
			if (item.playerId == AzurWorld.playerMgr.myPlayerId)
			{
				selfInfo = item;
			}
			else
			{
				enemyInfo = item;
			}
		}
		if (selfInfo?.attr?.infos != null && enemyInfo?.attr?.infos != null && PlayerPetGuids != null && PlayerPetGuids.Count > 0 && EnemyPetGuids != null && EnemyPetGuids.Count > 0 && PlayerPetGuids.All((ulong guid) => selfInfo.attr.infos.Any((KiboDuelPetAttrInfo info) => info.petGuid.guid == guid)))
		{
			return EnemyPetGuids.All((ulong guid) => enemyInfo.attr.infos.Any((KiboDuelPetAttrInfo info) => info.petGuid.guid == guid));
		}
		return false;
	}

	public void RefreshStatisticsData()
	{
		int num = tabId;
		ERecordValueType dataType = GetDataType(num);
		statisticsData = AzurWorld.KiboDuelSystemMgr.GetPetStatistics(dataType, 9999999, statisticsData);
		GetMaxValues(statisticsData.playerData, out var maxDamge, out var maxDamgeTaken, out var maxHealing);
		GetMaxValues(statisticsData.enemyData, out var maxDamge2, out var maxDamgeTaken2, out var maxHealing2);
		float maxValue = maxDamge + maxDamge2;
		float maxValue2 = maxDamgeTaken + maxDamgeTaken2;
		float maxValue3 = maxHealing + maxHealing2;
		Dictionary<long, PetStatisticsData> dictionary = (playerPets = new Dictionary<long, PetStatisticsData>());
		List<PetStatisticsData> playerData = statisticsData.playerData;
		for (int i = 0; i < playerData.Count; i++)
		{
			PetStatisticsData petStatisticsData = playerData.get_Item(i);
			dictionary.set_Item(petStatisticsData.guid, petStatisticsData);
		}
		List<PetStatisticsData> list = (enemyPets = new List<PetStatisticsData>());
		List<PetStatisticsData> enemyData = statisticsData.enemyData;
		for (int j = 0; j < enemyData.Count; j++)
		{
			PetStatisticsData item = enemyData.get_Item(j);
			list.Add(item);
		}
		List<ModuleBattleStatisticsPet> list2 = (pets = new List<ModuleBattleStatisticsPet>());
		if (AzurWorld.KiboArenaSystemMgr.isInArena)
		{
			KiboDuelPVPPlayerInfo kiboDuelPVPPlayerInfo = null;
			KiboDuelPVPPlayerInfo kiboDuelPVPPlayerInfo2 = null;
			foreach (KiboDuelPVPPlayerInfo playerInfo in AzurWorld.KiboDuelArenaMgr.playerInfos)
			{
				if (playerInfo.playerId == AzurWorld.playerMgr.myPlayerId)
				{
					kiboDuelPVPPlayerInfo = playerInfo;
				}
				else
				{
					kiboDuelPVPPlayerInfo2 = playerInfo;
				}
			}
			if (kiboDuelPVPPlayerInfo2 == null || kiboDuelPVPPlayerInfo == null)
			{
				return;
			}
			foreach (ulong playerPetGuid in PlayerPetGuids)
			{
				KiboDuelPetAttrInfo kiboDuelPetAttrInfo = null;
				foreach (KiboDuelPetAttrInfo info in kiboDuelPVPPlayerInfo.attr.infos)
				{
					if (info.petGuid.guid == playerPetGuid)
					{
						kiboDuelPetAttrInfo = info;
						break;
					}
				}
				ModuleBattleStatisticsPet moduleBattleStatisticsPet = new ModuleBattleStatisticsPet
				{
					isPlayer = true,
					is_trial = kiboDuelPetAttrInfo.petGuid.isTrial,
					guid = playerPetGuid,
					id = (kiboDuelPetAttrInfo.petGuid.isTrial ? kiboDuelPetAttrInfo.petConfId : kiboDuelPetAttrInfo.petGuid.guid),
					value = 0f,
					tag = num
				};
				list2.Add(moduleBattleStatisticsPet);
				foreach (KeyValuePair<long, PetStatisticsData> item3 in dictionary)
				{
					PetStatisticsData value = item3.Value;
					if (value.guid == (long)moduleBattleStatisticsPet.guid)
					{
						moduleBattleStatisticsPet.value = GetValue(value);
					}
				}
				switch (num)
				{
				case 6001:
					moduleBattleStatisticsPet.maxValue = maxValue;
					break;
				case 6002:
					moduleBattleStatisticsPet.maxValue = maxValue2;
					break;
				case 6003:
					moduleBattleStatisticsPet.maxValue = maxValue3;
					break;
				}
			}
			foreach (ulong enemyPetGuid in EnemyPetGuids)
			{
				KiboDuelPetAttrInfo kiboDuelPetAttrInfo2 = null;
				foreach (KiboDuelPetAttrInfo info2 in kiboDuelPVPPlayerInfo2.attr.infos)
				{
					if (info2.petGuid.guid == enemyPetGuid)
					{
						kiboDuelPetAttrInfo2 = info2;
						break;
					}
				}
				ModuleBattleStatisticsPet moduleBattleStatisticsPet2 = new ModuleBattleStatisticsPet
				{
					isPlayer = false,
					is_trial = kiboDuelPetAttrInfo2.petGuid.isTrial,
					id = (kiboDuelPetAttrInfo2.petGuid.isTrial ? kiboDuelPetAttrInfo2.petConfId : kiboDuelPetAttrInfo2.petGuid.guid),
					guid = enemyPetGuid,
					value = 0f,
					tag = num
				};
				list2.Add(moduleBattleStatisticsPet2);
				foreach (PetStatisticsData item4 in list)
				{
					if (item4.guid == (long)moduleBattleStatisticsPet2.guid)
					{
						moduleBattleStatisticsPet2.value = GetValue(item4);
						moduleBattleStatisticsPet2.id = (ulong)item4.petConfigId;
					}
				}
				switch (num)
				{
				case 6001:
					moduleBattleStatisticsPet2.maxValue = maxValue;
					break;
				case 6002:
					moduleBattleStatisticsPet2.maxValue = maxValue2;
					break;
				case 6003:
					moduleBattleStatisticsPet2.maxValue = maxValue3;
					break;
				}
			}
		}
		else
		{
			foreach (KiboDuelFormationPetInfo petGuid in petGuids)
			{
				ModuleBattleStatisticsPet moduleBattleStatisticsPet3 = new ModuleBattleStatisticsPet
				{
					isPlayer = true,
					slotId = petGuid.slotId,
					guid = petGuid.guid,
					is_trial = petGuid.is_trial,
					id = petGuid.id,
					value = 0f,
					tag = num
				};
				list2.Add(moduleBattleStatisticsPet3);
				foreach (KeyValuePair<long, PetStatisticsData> item5 in dictionary)
				{
					PetStatisticsData value2 = item5.Value;
					if (value2.guid == (long)moduleBattleStatisticsPet3.guid)
					{
						moduleBattleStatisticsPet3.value = GetValue(value2);
					}
				}
				switch (num)
				{
				case 6001:
					moduleBattleStatisticsPet3.maxValue = maxValue;
					break;
				case 6002:
					moduleBattleStatisticsPet3.maxValue = maxValue2;
					break;
				case 6003:
					moduleBattleStatisticsPet3.maxValue = maxValue3;
					break;
				}
			}
			List<int> enemy = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(duleId).enemy;
			List<int> list3 = new List<int>();
			foreach (int item6 in enemy)
			{
				ModuleBattleStatisticsPet moduleBattleStatisticsPet4 = new ModuleBattleStatisticsPet
				{
					isPlayer = false,
					is_trial = false,
					id = (ulong)item6,
					value = 0f,
					tag = num
				};
				list2.Add(moduleBattleStatisticsPet4);
				for (int k = 0; k < list.Count; k++)
				{
					int item2 = k + 1;
					PetStatisticsData petStatisticsData2 = list.get_Item(k);
					if (!list3.Contains(item2) && petStatisticsData2.petConfigId == item6)
					{
						moduleBattleStatisticsPet4.value = GetValue(petStatisticsData2);
						moduleBattleStatisticsPet4.guid = (ulong)petStatisticsData2.guid;
						list3.Add(item2);
					}
				}
				switch (num)
				{
				case 6001:
					moduleBattleStatisticsPet4.maxValue = maxValue;
					break;
				case 6002:
					moduleBattleStatisticsPet4.maxValue = maxValue2;
					break;
				case 6003:
					moduleBattleStatisticsPet4.maxValue = maxValue3;
					break;
				}
			}
		}
		pets.Sort((ModuleBattleStatisticsPet a, ModuleBattleStatisticsPet b) => -a.value.CompareTo(b.value));
		for (int num2 = 0; num2 < pets.Count; num2++)
		{
			int index = num2 + 1;
			pets.get_Item(num2).index = index;
		}
	}

	public float GetValue(PetStatisticsData pet)
	{
		if (tabId == 6001)
		{
			return pet.damgeValue;
		}
		if (tabId == 6002)
		{
			return pet.damgeTakenValue;
		}
		if (tabId == 6003)
		{
			return pet.healingValue;
		}
		return 0f;
	}

	public void GetMaxValues(List<PetStatisticsData> data, out float maxDamge, out float maxDamgeTaken, out float maxHealing)
	{
		AzurWorld.KiboDuelSystemMgr.GetMaxValues(data, out maxDamge, out maxDamgeTaken, out maxHealing);
	}

	public ERecordValueType GetDataType(int tabId)
	{
		ERecordValueType result = ERecordValueType.Damage;
		switch (tabId)
		{
		case 6001:
			result = ERecordValueType.Damage;
			break;
		case 6002:
			result = ERecordValueType.ReceiveDamage;
			break;
		case 6003:
			result = ERecordValueType.Heal;
			break;
		}
		return result;
	}

	public void RestartKiBoDuel(EKiboDuelEvent eKiboDuelEvent, VarList varList)
	{
		tabId = -1;
		AzurWorld.KiboDuelSystemMgr.SetIsShowStatistics(statisticsToggleIsOn.isOn);
	}

	public void OnSelectTabId(int tabId)
	{
		if (this.tabId != tabId)
		{
			this.tabId = tabId;
			RefreshInfo();
		}
	}

	public void OnPetDuelStatistics(bool ispress)
	{
		statisticsToggleIsOn.isOn = !statisticsToggleIsOn.isOn;
		SetContentInfo(statisticsToggleIsOn.isOn);
		if (isExpend)
		{
			AudioManager.Play("Play_SFX_System_UI_CrisisHunt_DamageStats_Filter_Open");
		}
		else
		{
			AudioManager.Play("Play_SFX_System_UI_CrisisHunt_DamageStats_Filter_Close");
		}
	}

	public void SetContentInfo(bool isOn)
	{
		refreshDirty = false;
		isExpend = isOn;
		if (isOn)
		{
			tabId = ((tabId == -1) ? 6001 : tabId);
			if (IsArenaStatisticsReady())
			{
				statisticsList.ClearCells();
			}
			RefreshInfo();
		}
		else
		{
			if (IsArenaStatisticsReady())
			{
				statisticsSmallList.ClearCells();
			}
			RefreshInfo();
		}
	}

	public void ShowStatistics(bool isShow)
	{
		statisticsActive.TrySetActive(isShow);
	}

	public void Update()
	{
		if (refreshDirty)
		{
			refreshDirty = false;
			RefreshInfo();
		}
	}

	public void RefreshNestInfo()
	{
		if (pets == null)
		{
			pets = new List<ModuleBattleStatisticsPet>();
		}
		pets.Clear();
		if (tabId == -1)
		{
			tabId = 6001;
		}
		int num = tabId;
		ERecordValueType dataType = GetDataType(num);
		List<PetStatisticsData> nestPetStatistics = AzurWorld.KiboDuelSystemMgr.GetNestPetStatistics(dataType);
		for (int i = 0; i < nestPetStatistics.Count; i++)
		{
			PetStatisticsData petStatisticsData = nestPetStatistics.get_Item(i);
			ModuleBattleStatisticsPet moduleBattleStatisticsPet = new ModuleBattleStatisticsPet
			{
				isNest = true,
				guid = (ulong)petStatisticsData.guid,
				is_trial = false,
				petConfigId = petStatisticsData.petConfigId,
				tag = tabId,
				value = GetValue(petStatisticsData),
				special = petStatisticsData.special,
				nestPos = petStatisticsData.nestPos
			};
			switch (num)
			{
			case 6001:
				moduleBattleStatisticsPet.maxValue = petStatisticsData.maxDamge;
				break;
			case 6002:
				moduleBattleStatisticsPet.maxValue = petStatisticsData.maxDamgeTaken;
				break;
			case 6003:
				moduleBattleStatisticsPet.maxValue = petStatisticsData.maxHealing;
				break;
			}
			pets.Add(moduleBattleStatisticsPet);
		}
	}

	private void OnSummonStateChanged(EKiboArenaSystemEvent e, VarList v)
	{
		RefreshRStickScroll();
	}

	private void RefreshRStickScroll()
	{
		if (!(inputActionBinding == null))
		{
			inputActionBinding.useLeftStickScroll = AzurWorld.KiboArenaSystemMgr.isInArena;
			inputActionBinding.enableRStickScroll = !AzurWorld.KiboArenaSystemMgr.isInArena || AzurWorld.KiboArenaSystemMgr.CurStateType == EKiboArenaSystemUIState.Normal;
		}
	}

	private void OnControlSchemeChange(BaseEventArgs args)
	{
		if (keyTab1 != null)
		{
			keyTab1.SetActive(AppConfigManager.IsPcPlatformForUI && !InputManager.IsEnableGamePad);
		}
		if (keyTab2 != null)
		{
			keyTab2.SetActive(AppConfigManager.IsPcPlatformForUI && !InputManager.IsEnableGamePad);
		}
	}

	private void InitUIBinding()
	{
		Dictionary<string, UIBinding.BindConfig> label2BindConfigDic = uiBinding.GetLabel2BindConfigDic();
		statisticsActive = label2BindConfigDic.Get("statisticsActive").obj as GameObject;
		statisticsToggleIsOn = label2BindConfigDic.Get("statisticsToggleIsOn").obj as LToggle;
		statisticsList = label2BindConfigDic.Get("statisticsList").obj as LTableView;
		statisticsListTableComponent = AddComponent<TableComponent<CellTopStatistics>>();
		statisticsSmallList = label2BindConfigDic.Get("statisticsSmallList").obj as LTableView;
		statisticsSmallListTableComponent = AddComponent<TableComponent<CellTopStatisticsSmall>>();
		tabList = AddModule<ModuleNewCommonTabList, GameObject>(this, (label2BindConfigDic.Get("tabList").obj as UIBinding)?.gameObject);
		keyTab1 = bind.GetComponent<RectTransform>("key_tab1")?.gameObject;
		keyTab2 = bind.GetComponent<RectTransform>("key_tab2")?.gameObject;
		OnClick_fold = label2BindConfigDic.Get("onClick_fold").obj as LButton;
		OnClick_expend = label2BindConfigDic.Get("onClick_expend").obj as LButton;
		statisticsActive.gameObject.TrySetActive(isActive: true);
		statisticsToggleIsOn.isOn = false;
		statisticsList.cellOnUseDelegate = OnAddCellTopStatistics;
		statisticsList.IsUseOriPivot = true;
		statisticsSmallList.cellOnUseDelegate = OnAddCellTopStatisticsSmall;
		statisticsSmallList.IsUseOriPivot = true;
		OnClick_fold.onClick.AddListener(() =>
		{
			statisticsToggleIsOn.isOn = false;
			SetContentInfo(isOn: false);
			AudioManager.Play("Play_SFX_System_UI_CrisisHunt_DamageStats_Filter_Close");
		});
		OnClick_expend.onClick.AddListener(() =>
		{
			statisticsToggleIsOn.isOn = true;
			SetContentInfo(isOn: true);
			AudioManager.Play("Play_SFX_System_UI_CrisisHunt_DamageStats_Filter_Open");
		});
	}

	private void DisposeUIBinding()
	{
		statisticsActive = null;
		statisticsToggleIsOn = null;
		statisticsList?.ClearCells();
		statisticsList = null;
		statisticsListTableComponent?.Clear();
		statisticsListTableComponent = null;
		statisticsSmallList?.ClearCells();
		statisticsSmallList = null;
		statisticsSmallListTableComponent?.Clear();
		statisticsSmallListTableComponent = null;
		tabList = null;
		OnClick_fold?.onClick.RemoveAllListeners();
		OnClick_expend?.onClick.RemoveAllListeners();
	}

	public void OnAddCellTopStatistics(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		GameObject go = cell.gameObject;
		statisticsListTableComponent.Spawn(go, id).Refresh(pets.get_Item(id));
	}

	public void OnAddCellTopStatisticsSmall(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		GameObject go = cell.gameObject;
		statisticsSmallListTableComponent.Spawn(go, id).Refresh(pets.get_Item(id));
	}
}
