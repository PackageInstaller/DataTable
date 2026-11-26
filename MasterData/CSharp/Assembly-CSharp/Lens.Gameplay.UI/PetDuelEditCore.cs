using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.SortFilter;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class PetDuelEditCore
{
	public const int KiBoDuelBlockSlot = 0;

	public const int FormationPetNum = 8;

	public const int FormationTypeTeach = 7;

	private const int ResTypePet = 5;

	private const int SortFilterSystemId = 4007;

	private readonly IPetDuelEditCoreHost m_host;

	private Dictionary<int, List<PetDuelEditPetSlot>> m_curFormationPetData;

	private Dictionary<int, ulong> m_curFormationHeroData;

	private Dictionary<int, List<UnitSkillInfo>> m_curFormationSkillData;

	private List<CellIconPetDuelEntranceNewData> m_formationItems;

	private List<CellIconPetDuelEntranceNewData> m_teachItems;

	private List<CellIconPetDuelEntranceNewData> m_poolItems;

	private bool? m_lastFormationPage;

	private bool m_isPetBoxMode = true;

	private bool m_petBoxGridInited;

	private bool m_petPoolEmpty;

	private List<PetDuelEditFilterPetItem> m_petTotalDataList;

	private SortFilterInstance<PetDuelEditFilterPetItem> m_petSortFilter;

	private int m_lastEditFormationIndex = -1;

	private bool m_isDrag;

	private readonly List<CellIconPetDuelEntranceNew> m_dragOcclusionCards = new List<CellIconPetDuelEntranceNew>(32);

	private readonly Vector3[] m_cardCorners = new Vector3[4];

	private bool m_isBlankSlot;

	private ulong m_holdGuid;

	private bool m_holdIsTrial;

	private int m_holdSlotId;

	private PetDuelEntranceCellMode m_holdCellMode;

	private int m_fingerId;

	private int m_autoDragTimerId = -1;

	private bool m_derivedDirty = true;

	private List<string> m_derivedNames;

	private List<bool> m_derivedRepeatFlags;

	private List<bool> m_derivedValidFlags;

	private int m_derivedCost;

	private int m_selectFormationSlotId;

	private static int MaxFormationNum => TDGameExtend.intVal(TDGameTable.GetData("KIBO_DUEL_ARENA_MODE_FORMATION_NUM"));

	private static int ArenaCostLimit => TDGameExtend.intVal(TDGameTable.GetData("KIBO_DUEL_ARENA_MODE_COST_LIMIT"));

	private static bool ArenaNoSameCard => TDGameExtend.intVal(TDGameTable.GetData("KIBO_DUEL_PVP_SAME_CARD")) == 0;

	public int SelectFormationSlotId
	{
		get
		{
			return m_selectFormationSlotId;
		}
		set
		{
			if (m_selectFormationSlotId != value)
			{
				m_selectFormationSlotId = value;
				MarkFormationDirty();
			}
		}
	}

	public int SelectSlotId { get; set; } = 1;

	public long SelectHeroGuid { get; set; } = -1L;

	public ulong SelectPetGuid { get; set; }

	public int SelectPetBoxIndex { get; set; } = 1;

	public bool PetBoxGridInited
	{
		get
		{
			return m_petBoxGridInited;
		}
		set
		{
			m_petBoxGridInited = value;
		}
	}

	public bool IsDrag => m_isDrag;

	public bool IsPetBoxMode => m_isPetBoxMode;

	public SortFilterInstance<PetDuelEditFilterPetItem> PetSortFilter => m_petSortFilter;

	public Dictionary<int, List<PetDuelEditPetSlot>> CurFormationPetData => m_curFormationPetData;

	public Dictionary<int, ulong> CurFormationHeroData => m_curFormationHeroData;

	public Dictionary<int, List<UnitSkillInfo>> CurFormationSkillData => m_curFormationSkillData;

	private static KiBoDuelStore DuelStore => StoreManager.GetStore<KiBoDuelStore>();

	private void MarkFormationDirty()
	{
		m_derivedDirty = true;
	}

	private void EnsureDerived(List<PetDuelEditPetSlot> pets)
	{
		if (pets != null && m_derivedDirty)
		{
			List<KiBoDuelStore.TrialPet> data = ToTrialPetList(pets);
			m_derivedNames = DuelStore.GetPetName(data);
			m_derivedRepeatFlags = DuelStore.GetRepeatPetParam(data);
			m_derivedCost = DuelStore.CalKiboDuelFormationCost(data);
			m_derivedValidFlags = new List<bool>(pets.Count);
			for (int i = 0; i < pets.Count; i++)
			{
				m_derivedValidFlags.Add(CheckPetValid(pets.get_Item(i), m_host.LevelId));
			}
			m_derivedDirty = false;
		}
	}

	public PetDuelEditCore(IPetDuelEditCoreHost host)
	{
		m_host = host ?? throw new ArgumentNullException("host");
	}

	public List<PetDuelEditPetSlot> GetPetsAt(int slotId)
	{
		if (m_curFormationPetData == null || !m_curFormationPetData.TryGetValue(slotId, out var value))
		{
			return null;
		}
		return value;
	}

	public ulong GetHeroAt(int slotId)
	{
		if (m_curFormationHeroData == null || !m_curFormationHeroData.TryGetValue(slotId, out var value))
		{
			return 0uL;
		}
		return value;
	}

	public List<UnitSkillInfo> GetSkillsAt(int slotId)
	{
		if (m_curFormationSkillData == null || !m_curFormationSkillData.TryGetValue(slotId, out var value))
		{
			return null;
		}
		return value;
	}

	public void ShareDataFrom(PetDuelEditCore source)
	{
		m_curFormationPetData = source.m_curFormationPetData;
		m_curFormationHeroData = source.m_curFormationHeroData;
		m_curFormationSkillData = source.m_curFormationSkillData;
		MarkFormationDirty();
	}

	public void ClearFormationData()
	{
		m_curFormationPetData = null;
		m_curFormationHeroData = null;
		m_curFormationSkillData = null;
		MarkFormationDirty();
	}

	public void Dispose()
	{
		RestoreDragCardEffects();
		KillAutoDragTimer();
		ClearFormationData();
		m_formationItems = null;
		m_teachItems = null;
		m_poolItems = null;
		m_lastFormationPage = null;
		m_petTotalDataList = null;
		m_petSortFilter = null;
		m_isDrag = false;
		m_holdGuid = 0uL;
		m_fingerId = 0;
		m_derivedDirty = true;
		m_derivedNames = null;
		m_derivedRepeatFlags = null;
		m_derivedValidFlags = null;
	}

	public bool CheckCanEditFormation()
	{
		if (AzurWorld.KiboDuelSystemMgr.IsTrialDuel(m_host.LevelId))
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_duel_block_formation"));
			return false;
		}
		return true;
	}

	public void InitSortFilterModule()
	{
		m_isPetBoxMode = true;
		if (m_petSortFilter == null || m_lastEditFormationIndex != SelectFormationSlotId)
		{
			m_lastEditFormationIndex = SelectFormationSlotId;
			m_petSortFilter = SortFilterManager.Instance.CreateInstance(4007, (PetDuelEditFilterPetItem item) => new SortFilterIdentity(item.itemType, item.itemId, (long)item.guid), OnSortFilterChanged, OnSortFilterChanged);
			if (m_host.SortFilterModule != null)
			{
				m_petSortFilter.BindModule(m_host.SortFilterModule);
			}
		}
	}

	private void OnSortFilterChanged()
	{
		InitPetList();
		RefreshLeftPetGrid();
	}

	private static bool IsOwnedNormalPet(ulong guid, PetData pet)
	{
		PlayerManager playerMgr = AzurWorld.playerMgr;
		if (pet != null && pet.guid == guid && playerMgr != null && playerMgr.myPlayerId != 0 && EntityManager.GetFightObjType(guid) == FightObjType.FOPet && DataUtil.GetUuid2PlayerId(guid) == playerMgr.myPlayerId && pet.configId > 0)
		{
			return TDBaseTable<TDPetTable, TDPet, int>.GetInstance().HasKey(pet.configId);
		}
		return false;
	}

	private static bool IsOwnedInventoryPet(ulong guid, PetData pet)
	{
		if (!IsOwnedNormalPet(guid, pet))
		{
			return false;
		}
		LuaTable l_PetStore = LuaShitManager.L_PetStore;
		if (l_PetStore != null)
		{
			return l_PetStore.DoFunc<ulong, bool>("isOwnPet", guid);
		}
		return false;
	}

	public bool CheckCanUsePet(ulong guid, bool isTrial)
	{
		if (isTrial)
		{
			return true;
		}
		PetData pet = StoreManager.GetStore<PetStore>().GetPet(guid);
		if (!IsOwnedInventoryPet(guid, pet))
		{
			m_host.PetPropertyPanel?.ShowModuleInfo(show: false, 0uL);
			return false;
		}
		int num = 0;
		LuaTable l_PetStore = LuaShitManager.L_PetStore;
		using (LuaTable luaTable = ((l_PetStore != null) ? l_PetStore.DoFunc<ulong, LuaTable>("getPetItem", guid) : null))
		{
			if (luaTable != null)
			{
				ulong num2 = luaTable.Get<ulong>("guid");
				num = luaTable.Get<int>("id");
				if (num2 == guid && num > 0 && TDBaseTable<TDPetTable, TDPet, int>.GetInstance().HasKey(num))
				{
					return true;
				}
			}
		}
		m_host.PetPropertyPanel?.ShowModuleInfo(show: false, 0uL);
		return false;
	}

	public void InitPetList()
	{
		if (m_petSortFilter != null)
		{
			m_isPetBoxMode = !m_petSortFilter.FilterKeyDic.ContainsKey(2) && !m_petSortFilter.FilterKeyDic.ContainsKey(13);
		}
		else
		{
			m_isPetBoxMode = true;
		}
		m_host.SetFilterToggleOn(!m_isPetBoxMode);
		m_host.SetPetGridSwitchButtonsActive(m_isPetBoxMode);
		if (!m_isPetBoxMode)
		{
			Dictionary<ulong, PetData> ownPetDic = StoreManager.GetStore<PetStore>().GetOwnPetDic();
			m_petTotalDataList = new List<PetDuelEditFilterPetItem>(ownPetDic.Count);
			foreach (KeyValuePair<ulong, PetData> item in ownPetDic)
			{
				PetData value = item.Value;
				if (IsOwnedInventoryPet(item.Key, value))
				{
					m_petTotalDataList.Add(new PetDuelEditFilterPetItem
					{
						itemType = 5,
						itemId = value.configId,
						guid = value.guid,
						groupId = 0
					});
				}
			}
			m_petTotalDataList = m_petSortFilter.Execute(m_petTotalDataList);
		}
		m_host.PetPropertyPanel?.ShowModuleInfo(show: false, 0uL);
	}

	public void InitPropertyModule()
	{
		m_host.ResetPetPropertyPanel();
	}

	public void InitPlayerFormation()
	{
		if (m_host.GameMode == PetDuelGameType.Battle)
		{
			m_host.SetArenaCostModuleActive(active: false);
			InitFormationData();
			SelectFormationSlotId = DuelStore.GetCurPetDuelFormationSlot();
		}
		else if (m_host.GameMode == PetDuelGameType.Arena)
		{
			InitFormationData(isArena: true);
			m_host.SetArenaCostModuleActive(active: true);
			m_host.SetCancelEditButtonActive(active: false);
			SelectFormationSlotId = DuelStore.GetCurPetDuelArenaFormationSlot();
		}
		SelectFormationSlotId = SanitizeFormationSlot(SelectFormationSlotId);
		InitSpecialFormationIfNeeded(strictModeCheck: true);
		ApplyFormationSlot();
		m_host.SetFormationSwitchButtonsActive(SelectFormationSlotId != 0);
		InitModulePetBoxFilter();
		RepeatCheck();
		SelectSlotId = 1;
		SelectHeroGuid = -1L;
		SetCurFormationNameText();
	}

	public void InitFormationDataOnly()
	{
		if (m_host.GameMode == PetDuelGameType.Battle)
		{
			InitFormationData();
			SelectFormationSlotId = DuelStore.GetCurPetDuelFormationSlot();
		}
		else
		{
			InitFormationData(isArena: true);
			SelectFormationSlotId = DuelStore.GetCurPetDuelArenaFormationSlot();
		}
		SelectFormationSlotId = SanitizeFormationSlot(SelectFormationSlotId);
		InitSpecialFormationIfNeeded(strictModeCheck: false);
		RepeatCheck();
		SelectSlotId = 1;
		SelectHeroGuid = -1L;
	}

	private static int SanitizeFormationSlot(int slot)
	{
		if (slot == 0 || slot < 1 || slot > MaxFormationNum)
		{
			return 1;
		}
		return slot;
	}

	private void InitSpecialFormationIfNeeded(bool strictModeCheck)
	{
		int levelId = m_host.LevelId;
		if (levelId <= 0)
		{
			return;
		}
		if (AzurWorld.KiboDuelSystemMgr.IsTrialDuel(levelId))
		{
			SelectFormationSlotId = 0;
			InitTrialFormation(0);
		}
		else if (TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().IsKiboLock(levelId))
		{
			SelectFormationSlotId = 0;
			if (m_host.GameMode == PetDuelGameType.Battle)
			{
				RefreshLockFormationInfo(0);
			}
			else if (!strictModeCheck || m_host.GameMode == PetDuelGameType.Arena)
			{
				RefreshLockArenaFormationInfo(0);
			}
		}
		else if (DuelStore.GetIsTrailPetLevel())
		{
			SelectFormationSlotId = 0;
			RefreshEmptyFormationInfo(0);
		}
	}

	public void RefreshCurSlotFormationInfo(int selectSlotId = 0)
	{
		SelectSlotId = ((selectSlotId <= 0) ? 1 : selectSlotId);
		SelectHeroGuid = -1L;
		SetCurFormationNameText();
		RefreshPlayerFormationInfo();
		m_host.RefreshHeroShow(bSwitch: false);
	}

	private void SetCurFormationNameText()
	{
		if (SelectFormationSlotId == 0)
		{
			m_host.SetCurFormationName(TDWordsTable.GetValue("residual_code_pagepetduelformationnew_02"));
		}
		else
		{
			m_host.SetCurFormationName(TDWordsTable.Get("residual_code_pagepetduelformationnew_03", SelectFormationSlotId));
		}
	}

	public void InitFormationData(bool isArena = false)
	{
		m_curFormationPetData = new Dictionary<int, List<PetDuelEditPetSlot>>(MaxFormationNum);
		m_curFormationHeroData = new Dictionary<int, ulong>(MaxFormationNum);
		m_curFormationSkillData = new Dictionary<int, List<UnitSkillInfo>>(MaxFormationNum);
		for (int i = 1; i <= MaxFormationNum; i++)
		{
			m_curFormationPetData.set_Item(i, GetFormationPetSlots(i, isArena));
			m_curFormationHeroData.set_Item(i, GetFormationHeroGuid(i, isArena));
			m_curFormationSkillData.set_Item(i, GetFormationHeroSkillsCloned(i, isArena));
		}
		MarkFormationDirty();
	}

	public void RevertArenaFormationSlotData(int slot)
	{
		m_curFormationPetData.set_Item(slot, GetFormationPetSlots(slot, isArena: true));
		MarkFormationDirty();
		RefreshPlayerFormationInfo();
	}

	public void InitTrialFormation(int slotId)
	{
		int levelId = m_host.LevelId;
		if (levelId <= 0 || !TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().HasKey(levelId))
		{
			MJLog.LogError("kiBoDuelCfg is nil, levelId: {0}", levelId, ELogModule.KiboDuel);
			return;
		}
		TDKiboDuel data = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(levelId);
		List<int> kiboList = data.kiboList;
		List<PetDuelEditPetSlot> list = new List<PetDuelEditPetSlot>(8);
		int num = kiboList?.Count ?? 0;
		if (kiboList != null)
		{
			foreach (int item in kiboList)
			{
				list.Add(new PetDuelEditPetSlot
				{
					isTrial = true,
					id = (ulong)item
				});
			}
		}
		for (int i = num; i < 8; i++)
		{
			list.Add(new PetDuelEditPetSlot
			{
				isTrial = false,
				id = 0uL
			});
		}
		m_curFormationPetData.set_Item(slotId, list);
		MarkFormationDirty();
		int trialRole = data.trialRole;
		ulong value = (ulong)GameUtil.GetDefaultHeroId((int)AzurWorld.playerMgr.myPlayerData.baseInfoData.sex);
		if (trialRole != 0 && TDBaseTable<TDHeroInterimTable, TDHeroInterim, int>.GetInstance().HasKey(trialRole))
		{
			value = (ulong)TDBaseTable<TDHeroInterimTable, TDHeroInterim, int>.GetData(trialRole).heroId;
		}
		m_curFormationHeroData.set_Item(slotId, value);
		SetSkillsAt(slotId, new List<UnitSkillInfo>());
	}

	public void InitBlockFormation(int slotId)
	{
		m_curFormationPetData.set_Item(slotId, GetFormationPetSlots(slotId, isArena: false));
		m_curFormationHeroData.set_Item(slotId, GetFormationHeroGuid(slotId, isArena: false));
		SetSkillsAt(slotId, GetFormationHeroSkillsCloned(slotId, isArena: false));
		MarkFormationDirty();
	}

	public void InitModulePetBoxFilter()
	{
		m_host.InitPetBoxFilterModule(OnRspPetBoxSelectCallBack);
	}

	public void SetInitialArenaFormation()
	{
		List<UnitSkillInfo> defaultSkillInfos = DuelStore.GetDefaultSkillInfos(m_host.LevelId);
		int selectFormationSlotId = SelectFormationSlotId;
		int lockSlot = DuelStore.GetPetDuelArenaFormationGroupInfo(SelectFormationSlotId).lockSlot;
		List<KiBoDuelStore.TrialPet> petDuelArenaFormationPetGuids = DuelStore.GetPetDuelArenaFormationPetGuids(selectFormationSlotId);
		DuelStore.Req_SetPetDuelArenaFormation(selectFormationSlotId, petDuelArenaFormationPetGuids, AzurWorld.heroMgr.GetDefaultHeroGuid(), defaultSkillInfos, m_host.LevelId, lockSlot);
	}

	public void SetInitialFormation()
	{
		List<UnitSkillInfo> defaultSkillInfos = DuelStore.GetDefaultSkillInfos(m_host.LevelId);
		int curPetDuelFormationSlot = DuelStore.GetCurPetDuelFormationSlot();
		int lockSlot = DuelStore.GetPetDuelFormationGroupInfo(curPetDuelFormationSlot).lockSlot;
		List<KiBoDuelStore.TrialPet> petDuelFormationPetGuids = DuelStore.GetPetDuelFormationPetGuids(0);
		DuelStore.Req_SetPetDuelFormation(curPetDuelFormationSlot, petDuelFormationPetGuids, AzurWorld.heroMgr.GetDefaultHeroGuid(), defaultSkillInfos, m_host.LevelId, lockSlot, null);
	}

	public void RefreshLockArenaFormationInfo(int slotId)
	{
		if (DuelStore.GetPetDuelArenaFormationHeroGuid(slotId) == 0 && !m_host.IsFailureJumpFormationLocked)
		{
			SetInitialArenaFormation();
		}
		m_curFormationPetData.set_Item(slotId, GetFormationPetSlots(slotId, isArena: true));
		m_curFormationHeroData.set_Item(slotId, DuelStore.GetPetDuelArenaFormationHeroGuid(slotId));
		MarkFormationDirty();
	}

	public void RefreshLockFormationInfo(int slotId)
	{
		if (DuelStore.GetCurPetDuelFormationHeroGuid() == 0)
		{
			SetInitialFormation();
		}
		m_curFormationPetData.set_Item(slotId, GetFormationPetSlots(slotId, isArena: false));
		int levelId = m_host.LevelId;
		ulong num = (ulong)GameUtil.GetDefaultHeroId((int)AzurWorld.playerMgr.myPlayerData.baseInfoData.sex);
		num = AzurWorld.heroMgr.GetDefaultHeroGuid();
		if (levelId > 0 && TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().HasKey(levelId))
		{
			int trialRole = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(levelId).trialRole;
			if (trialRole != 0 && TDBaseTable<TDHeroInterimTable, TDHeroInterim, int>.GetInstance().HasKey(trialRole))
			{
				num = (ulong)TDBaseTable<TDHeroInterimTable, TDHeroInterim, int>.GetData(trialRole).heroId;
			}
		}
		m_curFormationHeroData.set_Item(slotId, num);
		SetSkillsAt(slotId, GetFormationHeroSkillsCloned(slotId, isArena: false));
		MarkFormationDirty();
	}

	public void RefreshEmptyFormationInfo(int slotId)
	{
		List<PetDuelEditPetSlot> list = new List<PetDuelEditPetSlot>(8);
		for (int i = 0; i < 8; i++)
		{
			list.Add(new PetDuelEditPetSlot
			{
				isTrial = false,
				id = 0uL
			});
		}
		m_curFormationPetData.set_Item(slotId, list);
		m_curFormationHeroData.set_Item(slotId, AzurWorld.heroMgr.GetDefaultHeroGuid());
		MarkFormationDirty();
		SetSkillsAt(slotId, DuelStore.GetDefaultSkillInfos(m_host.LevelId));
		SaveFormationInfoNew();
	}

	public void OnRspPetBoxSelectCallBack(int selectBoxIndex)
	{
		SelectPetBoxIndex = selectBoxIndex;
		RefreshLeftPetGrid();
		if (m_petBoxGridInited && !m_petPoolEmpty)
		{
			m_host.SetPetPoolFocusIndex(1);
		}
	}

	public void RefreshPetCostNum(int? petCost = null)
	{
		if (m_host.GameMode == PetDuelGameType.Arena && m_host.HasArenaCostModule)
		{
			int num = petCost ?? DuelStore.CalKiboDuelFormationCost(ToTrialPetList(GetPetsAt(SelectFormationSlotId)));
			int arenaCostLimit = ArenaCostLimit;
			bool flag = num > arenaCostLimit;
			if ((m_host.GetArenaCostCurNum() <= arenaCostLimit) & flag)
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_kiboDuel_08"));
			}
			m_host.SetArenaCostCurNum(num);
			m_host.SetSaveButtonStateByCost(flag, TDWordsTable.GetValue("ui_kiboDuel_08"));
		}
	}

	public void RefreshPlayerCardBack()
	{
		List<PetDuelEditPetSlot> petsAt = GetPetsAt(SelectFormationSlotId);
		if (petsAt != null)
		{
			for (int i = 0; i < petsAt.Count; i++)
			{
				m_host.GetFormationEditCell(i)?.RefreshBackImgOut(petsAt.get_Item(i).id);
			}
		}
	}

	private static List<CellIconPetDuelEntranceNewData> EnsureEightItemPool(ref List<CellIconPetDuelEntranceNewData> pool)
	{
		if (pool == null)
		{
			pool = new List<CellIconPetDuelEntranceNewData>(8);
			for (int i = 0; i < 8; i++)
			{
				pool.Add(default);
			}
		}
		return pool;
	}

	public List<CellIconPetDuelEntranceNewData> GetPlayerFormationPetList()
	{
		List<CellIconPetDuelEntranceNewData> list = EnsureEightItemPool(ref m_formationItems);
		List<PetDuelEditPetSlot> petsAt = GetPetsAt(SelectFormationSlotId);
		EnsureDerived(petsAt);
		RefreshPetCostNum(m_derivedCost);
		if (petsAt != null)
		{
			bool flag = false;
			foreach (PetDuelEditPetSlot item in petsAt)
			{
				if (item.id != 0 && !item.isTrial && StoreManager.GetStore<PetStore>().GetPet(item.id) == null)
				{
					item.id = 0uL;
					flag = true;
				}
			}
			if (flag)
			{
				MarkFormationDirty();
				EnsureDerived(petsAt);
			}
		}
		if (petsAt == null || petsAt.Count < 8)
		{
			MJLog.LogError("PetDuelEditCore.GetPlayerFormationPetList 编队数据异常, slot: {0}", SelectFormationSlotId, ELogModule.KiboDuel);
			return list;
		}
		for (int i = 0; i < 8; i++)
		{
			PetDuelEditPetSlot petDuelEditPetSlot = petsAt.get_Item(i);
			CellIconPetDuelEntranceNewData value = list.get_Item(i);
			value.slotId = i + 1;
			value.selectSlotId = SelectSlotId;
			value.petGuid = petDuelEditPetSlot.id;
			value.isTrial = petDuelEditPetSlot.isTrial;
			value.isForbidden = !m_derivedValidFlags.get_Item(i) || (m_derivedRepeatFlags.get_Item(i) && m_host.GameMode == PetDuelGameType.Arena && ArenaNoSameCard);
			value.petName = m_derivedNames.get_Item(i);
			value.petCfgId = 0;
			value.petLv = 0;
			value.isTeachMode = false;
			value.trialPetCfgId = 0;
			value.petSpecial = 0;
			value.catchItem = 0;
			list.set_Item(i, value);
		}
		return list;
	}

	public List<CellIconPetDuelEntranceNewData> GetTeachPlayerFormationPetList()
	{
		List<CellIconPetDuelEntranceNewData> list = EnsureEightItemPool(ref m_teachItems);
		List<int> kiboList = GetKiboList(m_host.LevelId);
		int num = kiboList?.Count ?? 0;
		for (int i = 0; i < 8; i++)
		{
			CellIconPetDuelEntranceNewData value = list.get_Item(i);
			value.isForbidden = false;
			value.slotId = 0;
			value.trialPetCfgId = ((i < num) ? kiboList.get_Item(i) : 0);
			value.petGuid = 0uL;
			value.isTeachMode = true;
			list.set_Item(i, value);
		}
		return list;
	}

	public void RefreshPlayerFormationInfo()
	{
		List<CellIconPetDuelEntranceNewData> list = ((m_host.Mode != 7) ? GetPlayerFormationPetList() : GetTeachPlayerFormationPetList());
		if (m_host.IsFormationPage)
		{
			StampFormationItemMode(list, isEdit: true);
			bool forceRebuild = m_lastFormationPage == false;
			m_host.SetFormationEditListData(list, forceRebuild);
		}
		else if (!m_host.IsSubFormation)
		{
			StampFormationItemMode(list, isEdit: false);
			bool forceRebuild2 = m_lastFormationPage == true;
			m_host.SetFormationPrepareListData(list, forceRebuild2);
		}
		m_lastFormationPage = m_host.IsFormationPage;
	}

	private void StampFormationItemMode(List<CellIconPetDuelEntranceNewData> petItems, bool isEdit)
	{
		for (int i = 0; i < petItems.Count; i++)
		{
			CellIconPetDuelEntranceNewData value = petItems.get_Item(i);
			if (isEdit)
			{
				value.cellMode = PetDuelEntranceCellMode.FormationSlot;
				value.callback = m_host.OnClickEditFormation;
				value.callbackRemove = m_host.OnClickRemoveFromFormation;
				value.pointEnterCallback = OnPointEnterPetCell;
				value.pointExitCallback = OnPointExitPetCell;
			}
			else
			{
				value.cellMode = PetDuelEntranceCellMode.PrepareSelf;
				value.callback = m_host.OnClickPrepareFormation;
				value.callbackRemove = null;
				value.pointEnterCallback = null;
				value.pointExitCallback = null;
			}
			petItems.set_Item(i, value);
		}
	}

	public void ChangePetFormation(ulong dstPetUid, bool isTrial)
	{
		if (!CheckCanUsePet(dstPetUid, isTrial))
		{
			return;
		}
		int petSlot = GetPetSlot(dstPetUid, isTrial);
		if (IsKiboLockLevel())
		{
			int lockSlot = DuelStore.GetPetDuelArenaFormationGroupInfo(DuelStore.GetCurPetDuelArenaFormationSlot()).lockSlot;
			if (SelectSlotId <= lockSlot)
			{
				ShowCannotFormationTip();
				return;
			}
			if (petSlot > 0 && petSlot <= lockSlot)
			{
				ShowCannotFormationTip();
				return;
			}
		}
		List<PetDuelEditPetSlot> petsAt = GetPetsAt(SelectFormationSlotId);
		if (petsAt == null || SelectSlotId < 1 || SelectSlotId > petsAt.Count)
		{
			MJLog.LogError("PetDuelEditCore.ChangePetFormation 编队数据异常, slot: {0}, selectSlot: {1}", SelectFormationSlotId, SelectSlotId, ELogModule.KiboDuel);
			return;
		}
		PetDuelEditPetSlot petDuelEditPetSlot = petsAt.get_Item(SelectSlotId - 1);
		ulong id = petDuelEditPetSlot.id;
		bool isTrial2 = petDuelEditPetSlot.isTrial;
		if (petSlot <= 0 || id == 0 || CheckCanUsePet(id, isTrial2))
		{
			m_isBlankSlot = id == 0;
			petDuelEditPetSlot.id = dstPetUid;
			petDuelEditPetSlot.isTrial = isTrial;
			if (petSlot > 0)
			{
				petsAt.get_Item(petSlot - 1).id = id;
				petsAt.get_Item(petSlot - 1).isTrial = isTrial2;
			}
			MarkFormationDirty();
			GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_Qibo_SelectUp");
			RefreshFormationListUI();
		}
	}

	public void ChangePetFormationFromDrag(ulong fromPetGuid, int fromSlotId, bool fromIsTrial, int toPetSlotId)
	{
		if (!CheckCanUsePet(fromPetGuid, fromIsTrial))
		{
			return;
		}
		if (IsKiboLockLevel())
		{
			int lockSlot = DuelStore.GetPetDuelArenaFormationGroupInfo(DuelStore.GetCurPetDuelArenaFormationSlot()).lockSlot;
			if (toPetSlotId <= lockSlot)
			{
				ShowCannotFormationTip();
				return;
			}
			if (fromSlotId > 0 && fromSlotId <= lockSlot)
			{
				ShowCannotFormationTip();
				return;
			}
		}
		List<PetDuelEditPetSlot> petsAt = GetPetsAt(SelectFormationSlotId);
		if (petsAt == null || toPetSlotId < 1 || toPetSlotId > petsAt.Count)
		{
			MJLog.LogError("PetDuelEditCore.ChangePetFormationFromDrag 编队数据异常, slot: {0}, toSlot: {1}", SelectFormationSlotId, toPetSlotId, ELogModule.KiboDuel);
			return;
		}
		ulong id = petsAt.get_Item(toPetSlotId - 1).id;
		bool isTrial = petsAt.get_Item(toPetSlotId - 1).isTrial;
		int petSlot = GetPetSlot(fromPetGuid, fromIsTrial);
		if (petSlot <= 0 || id == 0 || CheckCanUsePet(id, isTrial))
		{
			m_isBlankSlot = id == 0;
			petsAt.get_Item(toPetSlotId - 1).id = fromPetGuid;
			petsAt.get_Item(toPetSlotId - 1).isTrial = fromIsTrial;
			if (petSlot > 0)
			{
				petsAt.get_Item(petSlot - 1).id = id;
				petsAt.get_Item(petSlot - 1).isTrial = isTrial;
			}
			MarkFormationDirty();
			GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_Qibo_SelectUp");
			RefreshFormationListUI();
		}
	}

	private void RefreshFormationListUI()
	{
		List<PetDuelEditPetSlot> petsAt = GetPetsAt(SelectFormationSlotId);
		if (petsAt == null || petsAt.Count < 8)
		{
			MJLog.LogError("PetDuelEditCore.RefreshFormationListUI 编队数据异常, slot: {0}", SelectFormationSlotId, ELogModule.KiboDuel);
			return;
		}
		EnsureDerived(petsAt);
		RefreshPetCostNum(m_derivedCost);
		bool flag = false;
		for (int i = SelectSlotId; i <= 8; i++)
		{
			if (petsAt.get_Item(i - 1).id == 0 && m_isBlankSlot)
			{
				SelectSlotId = i;
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			for (int j = 1; j <= SelectSlotId; j++)
			{
				if (petsAt.get_Item(j - 1).id == 0 && m_isBlankSlot)
				{
					SelectSlotId = j;
					break;
				}
			}
		}
		if (m_formationItems == null)
		{
			MJLog.LogError("PetDuelEditCore.RefreshFormationListUI 编队列表数据尚未初始化", ELogModule.KiboDuel);
			return;
		}
		int num = Mathf.Min(m_formationItems.Count, petsAt.Count);
		for (int k = 0; k < num; k++)
		{
			PetDuelEditPetSlot petDuelEditPetSlot = petsAt.get_Item(k);
			CellIconPetDuelEntranceNewData value = m_formationItems.get_Item(k);
			value.selectSlotId = SelectSlotId;
			value.petGuid = petDuelEditPetSlot.id;
			value.isTrial = petDuelEditPetSlot.isTrial;
			value.isForbidden = !m_derivedValidFlags.get_Item(k) || (m_derivedRepeatFlags.get_Item(k) && m_host.GameMode == PetDuelGameType.Arena && ArenaNoSameCard);
			value.petName = m_derivedNames.get_Item(k);
			m_formationItems.set_Item(k, value);
		}
		m_host.RefreshFormationEditCells();
	}

	public void RefreshLeftPetGridLit()
	{
		List<PetDuelEditPetSlot> curPetList = GetCurPetList();
		int num = Mathf.Min(curPetList.Count, m_poolItems?.Count ?? 0);
		for (int i = 0; i < num; i++)
		{
			CellIconPetDuelEntranceNewData value = m_poolItems.get_Item(i);
			PetDuelEditPetSlot petDuelEditPetSlot = curPetList.get_Item(i);
			value.petGuid = petDuelEditPetSlot.id;
			value.isTrial = petDuelEditPetSlot.isTrial;
			value.slotId = GetPetSlot(petDuelEditPetSlot.id, petDuelEditPetSlot.isTrial);
			value.selectSlotId = SelectSlotId;
			m_poolItems.set_Item(i, value);
		}
		m_host.RefreshPetPoolCells();
	}

	public void RefreshLeftPetGrid()
	{
		List<PetDuelEditPetSlot> petsAt = GetPetsAt(SelectFormationSlotId);
		if (petsAt == null || SelectSlotId < 1 || SelectSlotId > petsAt.Count)
		{
			return;
		}
		EnsureDerived(petsAt);
		RefreshPetCostNum(m_derivedCost);
		ulong id = petsAt.get_Item(SelectSlotId - 1).id;
		List<PetDuelEditPetSlot> curPetList = GetCurPetList();
		int count = curPetList.Count;
		m_host.SetPetPoolEmptyState(count > 0);
		m_petPoolEmpty = count < 1;
		if (id == 0 && count < 1)
		{
			return;
		}
		if (m_poolItems == null)
		{
			m_poolItems = new List<CellIconPetDuelEntranceNewData>(count);
		}
		if (m_poolItems.Count > count)
		{
			m_poolItems.RemoveRange(count, m_poolItems.Count - count);
		}
		for (int i = 0; i < count; i++)
		{
			PetDuelEditPetSlot petDuelEditPetSlot = curPetList.get_Item(i);
			CellIconPetDuelEntranceNewData cellIconPetDuelEntranceNewData;
			if (i < m_poolItems.Count)
			{
				cellIconPetDuelEntranceNewData = m_poolItems.get_Item(i);
			}
			else
			{
				cellIconPetDuelEntranceNewData = default;
				m_poolItems.Add(cellIconPetDuelEntranceNewData);
			}
			cellIconPetDuelEntranceNewData.petGuid = petDuelEditPetSlot.id;
			cellIconPetDuelEntranceNewData.isTrial = petDuelEditPetSlot.isTrial;
			cellIconPetDuelEntranceNewData.slotId = GetPetSlot(petDuelEditPetSlot.id, petDuelEditPetSlot.isTrial);
			cellIconPetDuelEntranceNewData.selectSlotId = SelectSlotId;
			cellIconPetDuelEntranceNewData.callback = m_host.OnClickPoolSelect;
			cellIconPetDuelEntranceNewData.callbackRemove = m_host.OnClickPoolRemove;
			cellIconPetDuelEntranceNewData.pointEnterCallback = OnPointEnterPetCell;
			cellIconPetDuelEntranceNewData.pointExitCallback = OnPointExitPetCell;
			cellIconPetDuelEntranceNewData.cellMode = PetDuelEntranceCellMode.FormationPetPool;
			cellIconPetDuelEntranceNewData.isForbidden = !CheckPetValid(petDuelEditPetSlot, m_host.LevelId);
			m_poolItems.set_Item(i, cellIconPetDuelEntranceNewData);
		}
		m_host.SetPetPoolListData(m_poolItems);
	}

	public int GetPetSlot(ulong id, bool isTrial)
	{
		if (id == 0)
		{
			return -1;
		}
		List<PetDuelEditPetSlot> petsAt = GetPetsAt(SelectFormationSlotId);
		if (petsAt == null)
		{
			return -1;
		}
		for (int i = 0; i < petsAt.Count; i++)
		{
			if (petsAt.get_Item(i).id == id && petsAt.get_Item(i).isTrial == isTrial)
			{
				return i + 1;
			}
		}
		return -1;
	}

	public List<PetDuelEditPetSlot> GetCurPetList()
	{
		List<PetDuelEditPetSlot> list = new List<PetDuelEditPetSlot>();
		if (m_host.LevelType == KiBoDuelStore.KiboDuelLevelType.system || m_host.LevelType == KiBoDuelStore.KiboDuelLevelType.mix)
		{
			List<int> kiboList = GetKiboList(m_host.LevelId);
			if (kiboList != null)
			{
				foreach (int item in kiboList)
				{
					list.Add(new PetDuelEditPetSlot
					{
						isTrial = true,
						id = (ulong)item
					});
				}
			}
		}
		PetStore store = StoreManager.GetStore<PetStore>();
		if (m_isPetBoxMode)
		{
			if (SelectPetBoxIndex >= 1 && store.petBoxDict.TryGetValue((uint)(SelectPetBoxIndex - 1), out var value) && value != null)
			{
				for (uint num = 0u; num < value.Count; num++)
				{
					if (value.TryGetValue(num, out var value2) && value2 != 0 && IsOwnedInventoryPet(value2, store.GetPet(value2)))
					{
						list.Add(new PetDuelEditPetSlot
						{
							isTrial = false,
							id = value2
						});
					}
				}
			}
		}
		else if (m_petTotalDataList != null)
		{
			foreach (PetDuelEditFilterPetItem petTotalData in m_petTotalDataList)
			{
				if (IsOwnedInventoryPet(petTotalData.guid, store.GetPet(petTotalData.guid)))
				{
					list.Add(new PetDuelEditPetSlot
					{
						isTrial = false,
						id = petTotalData.guid
					});
				}
			}
		}
		return list;
	}

	public void ApplyFormationSlot(Action onApplied = null)
	{
		if (m_host.GameMode == PetDuelGameType.Battle)
		{
			if (!AzurWorld.KiboDuelSystemMgr.IsTrialDuel(m_host.LevelId))
			{
				DuelStore.Req_SetPetCurDuelFormation(SelectFormationSlotId);
			}
		}
		else if (m_host.GameMode == PetDuelGameType.Arena)
		{
			if (AzurWorld.formationMgr.GetFormation(6u, (uint)SelectFormationSlotId) == null)
			{
				SaveFormationInfoNew(isChangeHero: false, applyFormation: true, onApplied);
			}
			else
			{
				DuelStore.Req_SetPetCurDuelArenaFormation(SelectFormationSlotId, onApplied);
			}
		}
	}

	public void SaveFormationInfoNew(bool isChangeHero = false, bool applyFormation = false, Action onApplied = null)
	{
		if (m_host.GameMode == PetDuelGameType.Battle)
		{
			if (!AzurWorld.KiboDuelSystemMgr.IsTrialDuel(m_host.LevelId))
			{
				int lockSlot = DuelStore.GetPetDuelFormationGroupInfo(SelectFormationSlotId).lockSlot;
				DuelStore.Req_SetPetDuelFormation(SelectFormationSlotId, ToTrialPetList(GetPetsAt(SelectFormationSlotId)), GetHeroAt(SelectFormationSlotId), GetSkillsAt(SelectFormationSlotId), m_host.LevelId, lockSlot, onApplied);
				if (applyFormation)
				{
					ApplyFormationSlot();
				}
				m_host.RestoreTopBarCloseFunc();
			}
		}
		else
		{
			if (m_host.GameMode != PetDuelGameType.Arena)
			{
				return;
			}
			if (!isChangeHero || SelectFormationSlotId == 0)
			{
				int lockSlot2 = DuelStore.GetPetDuelArenaFormationGroupInfo(SelectFormationSlotId).lockSlot;
				DuelStore.Req_SetPetDuelArenaFormation(SelectFormationSlotId, ToTrialPetList(GetPetsAt(SelectFormationSlotId)), GetHeroAt(SelectFormationSlotId), GetSkillsAt(SelectFormationSlotId), m_host.LevelId, lockSlot2, onApplied, applyFormation);
				return;
			}
			if (GetHeroAt(SelectFormationSlotId) == DuelStore.GetPetDuelArenaFormationHeroGuid(SelectFormationSlotId) && AzurWorld.formationMgr.GetFormation(6u, (uint)SelectFormationSlotId) != null)
			{
				if (applyFormation)
				{
					DuelStore.Req_SetPetCurDuelArenaFormation(SelectFormationSlotId, onApplied);
				}
				else
				{
					onApplied?.Invoke();
				}
				return;
			}
			for (int i = 1; i <= MaxFormationNum; i++)
			{
				m_curFormationHeroData.set_Item(i, GetHeroAt(SelectFormationSlotId));
				DuelStore.Req_SetPetDuelArenaFormation(i, ToTrialPetList(GetPetsAt(i)), GetHeroAt(i), GetSkillsAt(i), m_host.LevelId, 0, (i == SelectFormationSlotId) ? onApplied : null, applyFormation && i == SelectFormationSlotId);
			}
		}
	}

	public bool CheckSlotCanEdit(int slot)
	{
		int lockSlot = DuelStore.GetPetDuelArenaFormationGroupInfo(DuelStore.GetCurPetDuelArenaFormationSlot()).lockSlot;
		if (slot <= lockSlot && slot > 0)
		{
			ShowCannotFormationTip();
			return false;
		}
		return true;
	}

	public void OnBtnCancelFormation(int slotId)
	{
		if (!CheckCanEditFormation() || (IsKiboLockLevel() && !CheckSlotCanEdit(slotId)))
		{
			return;
		}
		SelectSlotId = slotId;
		List<PetDuelEditPetSlot> petsAt = GetPetsAt(SelectFormationSlotId);
		if (petsAt == null || SelectSlotId < 1 || SelectSlotId > petsAt.Count)
		{
			MJLog.LogError("PetDuelEditCore.OnBtnCancelFormation 编队数据异常, slot: {0}, selectSlot: {1}", SelectFormationSlotId, SelectSlotId, ELogModule.KiboDuel);
			return;
		}
		petsAt.get_Item(SelectSlotId - 1).id = 0uL;
		petsAt.get_Item(SelectSlotId - 1).isTrial = false;
		MarkFormationDirty();
		EnsureDerived(petsAt);
		RefreshPetCostNum(m_derivedCost);
		int num = Mathf.Min(m_formationItems?.Count ?? 0, petsAt.Count);
		for (int i = 0; i < num; i++)
		{
			PetDuelEditPetSlot petDuelEditPetSlot = petsAt.get_Item(i);
			CellIconPetDuelEntranceNewData value = m_formationItems.get_Item(i);
			value.selectSlotId = SelectSlotId;
			value.petGuid = petDuelEditPetSlot.id;
			value.isTrial = petDuelEditPetSlot.isTrial;
			value.isForbidden = !m_derivedValidFlags.get_Item(i) || (m_derivedRepeatFlags.get_Item(i) && m_host.GameMode == PetDuelGameType.Arena && ArenaNoSameCard);
			value.petName = m_derivedNames.get_Item(i);
			m_formationItems.set_Item(i, value);
		}
		m_host.RefreshFormationEditCells();
		GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_Qibo_SelectDown");
		RefreshLeftPetGridLit();
	}

	public void OnBtnChangeFormation(int index)
	{
		if (m_host.IsPlayingAnimation || SelectFormationSlotId == 0)
		{
			return;
		}
		if (m_host.GameMode == PetDuelGameType.Arena && DuelStore.CheckCostCondition(ToTrialPetList(GetPetsAt(SelectFormationSlotId))))
		{
			ShowCostConfirmTips(() =>
			{
				RevertArenaFormationSlotData(SelectFormationSlotId);
				SwitchFormation();
			});
		}
		else
		{
			SaveFormationInfoNew();
			SwitchFormation();
		}
		void SwitchFormation()
		{
			Animation cardListRootAnim = m_host.CardListRootAnim;
			if (cardListRootAnim != null)
			{
				cardListRootAnim.Stop();
				cardListRootAnim.Play("anim_PetDuelMain_CardListRoot_switch");
			}
			m_host.SetBlockClickWhenAnimation(active: true);
			if (SelectFormationSlotId + index < 1)
			{
				SelectFormationSlotId = MaxFormationNum;
			}
			else if (SelectFormationSlotId + index > MaxFormationNum)
			{
				SelectFormationSlotId = 1;
			}
			else
			{
				SelectFormationSlotId += index;
			}
			RefreshPlayerCardBack();
			GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_04_SetupCard_Switch");
			m_host.AddTimerOnce(0.066f, () =>
			{
				RepeatCheck();
				RefreshCurSlotFormationInfo();
				m_host.PetPropertyPanel?.ShowModuleInfo(show: false, 0uL);
				RefreshLeftPetGridLit();
			});
			m_host.AddTimerOnce(0.5f, () =>
			{
				m_host.CardListRootAnim?.Play("anim_PetDuelMain_CardListRoot_reset");
				m_host.SetBlockClickWhenAnimation(active: false);
			});
		}
	}

	public void OnBtnPageLeft()
	{
		GameAudioManager.PlaySound("Play_SFX_System_UI_QiboHouse_Switch");
		SelectPetBoxIndex--;
		m_host.PetBoxFilterChangeIndexOutside(SelectPetBoxIndex);
		m_host.PetPropertyPanel?.ShowModuleInfo(show: false, 0uL);
	}

	public void OnBtnPageRight()
	{
		GameAudioManager.PlaySound("Play_SFX_System_UI_QiboHouse_Switch");
		SelectPetBoxIndex++;
		m_host.PetBoxFilterChangeIndexOutside(SelectPetBoxIndex);
		m_host.PetPropertyPanel?.ShowModuleInfo(show: false, 0uL);
	}

	public void OnPointEnterPetCell(CellIconPetDuelEntranceNew cell)
	{
		if (AppConfigManager.IsPcPlatformForUI && !cell.IsTrial)
		{
			ShowPetProperty(cell.GetRaycastGo(), cell.PetGuid);
		}
	}

	public void OnPointExitPetCell(CellIconPetDuelEntranceNew cell)
	{
		if (AppConfigManager.IsPcPlatformForUI)
		{
			m_host.PetPropertyPanel?.ShowModuleInfo(show: false, 0uL);
		}
	}

	public void ConfigTouch(bool register)
	{
		if (register)
		{
			ScreenTouch.OnUI_LongTapStart += OnUITouchHandle;
			ScreenTouch.OnUI_LongTapEnd += OnUIClickHandle;
			ScreenTouch.OnUI_Drag += OnUIDragHandle;
			ScreenTouch.OnUI_DragEnd += OnUIDragEndHandle;
		}
		else
		{
			ScreenTouch.OnUI_LongTapStart -= OnUITouchHandle;
			ScreenTouch.OnUI_LongTapEnd -= OnUIClickHandle;
			ScreenTouch.OnUI_Drag -= OnUIDragHandle;
			ScreenTouch.OnUI_DragEnd -= OnUIDragEndHandle;
		}
	}

	public bool GetHoldInfo(GameObject go, out ulong petGuid, out bool isTrial, out int slotId, out PetDuelEntranceCellMode cellMode)
	{
		foreach (CellIconPetDuelEntranceNew item in m_host.EnumFormationEditCells())
		{
			if (item != null && item.GetRaycastGo() == go)
			{
				petGuid = item.PetGuid;
				isTrial = item.IsTrial;
				slotId = item.SlotId;
				cellMode = item.CellMode;
				return true;
			}
		}
		foreach (CellIconPetDuelEntranceNew item2 in m_host.EnumPoolCells())
		{
			if (item2 != null && item2.GetRaycastGo() == go)
			{
				petGuid = item2.PetGuid;
				isTrial = item2.IsTrial;
				slotId = item2.SlotId;
				cellMode = item2.CellMode;
				return true;
			}
		}
		petGuid = 0uL;
		isTrial = false;
		slotId = 0;
		cellMode = PetDuelEntranceCellMode.None;
		return false;
	}

	public void OnUIClickHandle(Gesture gesture)
	{
		if (m_host.IsBind && m_host.RectDrag != null)
		{
			OnUIDragEndHandle(gesture);
		}
	}

	public void OnUITouchHandle(Gesture gesture)
	{
		if (!m_host.IsBind)
		{
			return;
		}
		RectTransform rectDrag = m_host.RectDrag;
		if ((rectDrag != null && rectDrag.gameObject.activeSelf) || !m_host.IsPetEditActive || !CheckCanEditFormation() || StoreGetIsReleaseMode())
		{
			return;
		}
		GameObject go = gesture.go;
		m_fingerId = gesture.fingerId;
		if (!GetHoldInfo(go, out var holdGuid, out var holdIsTrial, out var holdSlotId, out var holdCellMode) || holdGuid == 0L)
		{
			return;
		}
		RectTransform rectContent = m_host.RectContent;
		if (rectContent == null)
		{
			return;
		}
		Vector2 touchPos = ScreenToLocal(rectContent, gesture.position);
		GameAudioManager.PlaySound("Play_SFX_System_UI_General_Click_Hold");
		AzurWorld.FlymsgManager.StartLongPress(gesture, 0.3f, () =>
		{
			if (CheckSlotCanEdit(holdSlotId))
			{
				m_isDrag = true;
				m_holdGuid = holdGuid;
				m_holdIsTrial = holdIsTrial;
				m_holdSlotId = holdSlotId;
				m_holdCellMode = holdCellMode;
				rectDrag.anchoredPosition = touchPos;
				ShowDragImg(isShow: true, holdGuid, holdIsTrial, holdGuid);
			}
		});
	}

	public void OnUIDragHandle(Gesture gesture)
	{
		if (m_host.IsBind && !StoreGetIsReleaseMode())
		{
			RectTransform rectContent = m_host.RectContent;
			RectTransform rectDrag = m_host.RectDrag;
			if (!(rectContent == null) && !(rectDrag == null))
			{
				rectDrag.anchoredPosition = ScreenToLocal(rectContent, gesture.position);
				UpdateDragCardEffects();
			}
		}
	}

	public void OnUIDragEndHandle(Gesture gesture)
	{
		if (!m_host.IsBind || StoreGetIsReleaseMode() || gesture.fingerId != m_fingerId)
		{
			return;
		}
		GameObject currentFirstPickedUIElement = gesture.GetCurrentFirstPickedUIElement();
		if (m_holdGuid != 0L && currentFirstPickedUIElement != null)
		{
			GetHoldInfo(currentFirstPickedUIElement, out var petGuid, out var _, out var slotId, out var cellMode);
			if (petGuid == m_holdGuid || slotId == m_holdSlotId)
			{
				EndDrag();
			}
			else if (slotId == 0)
			{
				EndDrag();
			}
			else if (cellMode == PetDuelEntranceCellMode.FormationPetPool)
			{
				EndDrag();
			}
			else if (m_holdSlotId <= 0 && m_host.GameMode == PetDuelGameType.Arena && DuelStore.CheckKiboRepeat(m_holdIsTrial, m_holdGuid, slotId, ToTrialPetList(GetPetsAt(SelectFormationSlotId))))
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_kiboDuel_11"));
				EndDrag();
			}
			else
			{
				HandleDragEffect(m_holdGuid, m_holdSlotId, m_holdIsTrial, petGuid, slotId);
				EndDrag();
			}
		}
		else
		{
			EndDrag();
		}
	}

	public void ShowDragImg(bool isShow, ulong holdGuid, bool holdIsTrial, ulong holdSlotId)
	{
		if (StoreGetIsReleaseMode())
		{
			return;
		}
		if (isShow)
		{
			RestoreDragCardEffects();
			m_host.PetPropertyPanel?.ShowModuleInfo(show: false, 0uL);
			RectTransform rectDrag = m_host.RectDrag;
			if (rectDrag != null)
			{
				rectDrag.gameObject.ActiveTrans(isActive: true);
			}
			ChangeDragCardInfo(holdGuid, holdIsTrial);
			LGridView scrollPetGrid = m_host.ScrollPetGrid;
			if (scrollPetGrid != null)
			{
				scrollPetGrid.enabled = false;
			}
			GameAudioManager.PlaySound("Play_SFX_System_UI_QiboHouse_PickUp");
			foreach (CellIconPetDuelEntranceNew item in m_host.EnumFormationEditCells())
			{
				if (item != null)
				{
					if (item.PetGuid == holdGuid && item.bind != null)
					{
						item.SetIsDragging(isDragging: true, isDragSelect: true);
					}
					else
					{
						item.SetIsDragging(isDragging: true, isDragSelect: false);
					}
					m_dragOcclusionCards.Add(item);
				}
			}
			foreach (CellIconPetDuelEntranceNew item2 in m_host.EnumPoolCells())
			{
				if (item2 != null && item2.bind != null)
				{
					item2.SetIsDragging(isDragging: true, item2.PetGuid == holdGuid);
					m_dragOcclusionCards.Add(item2);
				}
			}
			UpdateDragCardEffects();
		}
		else
		{
			EndDrag();
		}
	}

	private void ChangeDragCardInfo(ulong petGuid, bool isTrial)
	{
		if (petGuid != 0)
		{
			m_host.DragCardModule?.InitData(new CellIconPetDuelEntranceNewData
			{
				petGuid = petGuid,
				isTrial = isTrial,
				slotId = GetPetSlot(petGuid, isTrial),
				cellMode = PetDuelEntranceCellMode.FormationSlot,
				isForbidden = false
			});
		}
	}

	private void HandleDragEffect(ulong fromGuid, int fromSlotId, bool fromIsTrial, ulong toGuid, int toSlotId)
	{
		ChangePetFormationFromDrag(fromGuid, fromSlotId, fromIsTrial, toSlotId);
		RefreshLeftPetGridLit();
		GameAudioManager.PlaySound("Play_SFX_System_UI_QiboHouse_Drop");
	}

	public void EndDrag()
	{
		RestoreDragCardEffects();
		if (StoreGetIsReleaseMode() || !m_isDrag)
		{
			return;
		}
		m_holdGuid = 0uL;
		m_holdSlotId = 0;
		m_holdIsTrial = false;
		m_holdCellMode = PetDuelEntranceCellMode.None;
		m_fingerId = 0;
		m_isDrag = false;
		RectTransform rectDrag = m_host.RectDrag;
		if (rectDrag != null)
		{
			rectDrag.gameObject.ActiveTrans(isActive: false);
		}
		LGridView scrollPetGrid = m_host.ScrollPetGrid;
		if (scrollPetGrid != null)
		{
			scrollPetGrid.enabled = true;
		}
		foreach (CellIconPetDuelEntranceNew item in m_host.EnumFormationEditCells())
		{
			if (item != null && item.bind != null)
			{
				item.SetIsDragging(isDragging: false, isDragSelect: false);
			}
		}
		foreach (CellIconPetDuelEntranceNew item2 in m_host.EnumPoolCells())
		{
			if (item2 != null && item2.bind != null)
			{
				item2.SetIsDragging(isDragging: false, isDragSelect: false);
			}
		}
		KillAutoDragTimer();
	}

	private void UpdateDragCardEffects()
	{
		if (!m_isDrag)
		{
			return;
		}
		RectTransform rectTransform = m_host.DragCardModule?.CardRect;
		if (!(rectTransform == null) && rectTransform.gameObject.activeInHierarchy)
		{
			Rect cardScreenBounds = GetCardScreenBounds(rectTransform);
			for (int i = 0; i < m_dragOcclusionCards.Count; i++)
			{
				CellIconPetDuelEntranceNew cellIconPetDuelEntranceNew = m_dragOcclusionCards.get_Item(i);
				RectTransform cardRect = cellIconPetDuelEntranceNew.CardRect;
				bool cardEffectsOccluded = cardRect != null && cardRect.gameObject.activeInHierarchy && cardScreenBounds.Overlaps(GetCardScreenBounds(cardRect));
				cellIconPetDuelEntranceNew.SetCardEffectsOccluded(cardEffectsOccluded);
			}
		}
	}

	private Rect GetCardScreenBounds(RectTransform rect)
	{
		rect.GetWorldCorners(m_cardCorners);
		Vector2 vector = RectTransformUtility.WorldToScreenPoint(CameraManager.uiCamera, m_cardCorners[0]);
		Vector2 lhs = vector;
		for (int i = 1; i < m_cardCorners.Length; i++)
		{
			Vector2 rhs = RectTransformUtility.WorldToScreenPoint(CameraManager.uiCamera, m_cardCorners[i]);
			vector = Vector2.Min(vector, rhs);
			lhs = Vector2.Max(lhs, rhs);
		}
		return Rect.MinMaxRect(vector.x, vector.y, lhs.x, lhs.y);
	}

	private void RestoreDragCardEffects()
	{
		for (int i = 0; i < m_dragOcclusionCards.Count; i++)
		{
			m_dragOcclusionCards.get_Item(i).SetCardEffectsOccluded(occluded: false);
		}
		m_dragOcclusionCards.Clear();
	}

	public void CreateAutoDragTimer(int index)
	{
		KillAutoDragTimer();
		int value = ((index == 1) ? 1 : (-1));
		m_autoDragTimerId = m_host.AddTimerRepeat(1.1f, () =>
		{
			m_host.ClearFilter();
			m_host.SetSnapToItemIndex(m_host.RealIndex + value);
			GameAudioManager.PlaySound("Play_SFX_System_UI_QiboHouse_Switch");
		});
	}

	public void KillAutoDragTimer()
	{
		if (m_autoDragTimerId >= 0)
		{
			m_host.RemoveTimer(m_autoDragTimerId);
			m_autoDragTimerId = -1;
		}
	}

	private static Vector2 ScreenToLocal(RectTransform rect, Vector2 screenPos)
	{
		RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, screenPos, CameraManager.uiCamera, out var localPoint);
		return localPoint;
	}

	public void ShowPetProperty(GameObject go, ulong guid)
	{
		if (CheckCanUsePet(guid, isTrial: false))
		{
			IPetDuelPetPropertyPanel petDuelPetPropertyPanel = m_host.EnsurePetPropertyPanel();
			if (petDuelPetPropertyPanel != null)
			{
				petDuelPetPropertyPanel.HideAllSkillDetails();
				petDuelPetPropertyPanel.ShowModuleInfo(show: true, guid, fromFormation: true);
				petDuelPetPropertyPanel.CheckTipsHeight(expand: true);
				petDuelPetPropertyPanel.SetArrowActive(active: false);
			}
		}
	}

	public void OnClosePetBox()
	{
		RefreshLeftPetGrid();
		InitModulePetBoxFilter();
		m_host.PetPropertyPanel?.ShowModuleInfo(show: false, 0uL);
		m_host.RefreshFormationEditCells();
		RepeatCheck();
		RefreshCurSlotFormationInfo();
	}

	public bool RepeatCheck()
	{
		bool flag = false;
		List<PetDuelEditPetSlot> petsAt = GetPetsAt(SelectFormationSlotId);
		if (petsAt == null)
		{
			return false;
		}
		List<bool> repeatPetParam = DuelStore.GetRepeatPetParam(ToTrialPetList(petsAt));
		if (m_host.GameMode == PetDuelGameType.Arena && ArenaNoSameCard)
		{
			for (int i = 0; i < 8 && i < petsAt.Count; i++)
			{
				if (repeatPetParam.get_Item(i))
				{
					flag = true;
					petsAt.get_Item(i).id = 0uL;
					petsAt.get_Item(i).isTrial = false;
				}
			}
			if (flag)
			{
				MarkFormationDirty();
			}
		}
		return flag;
	}

	public int GetValidPetNum(IReadOnlyList<PetDuelEditPetSlot> petIds)
	{
		if (petIds == null)
		{
			return 0;
		}
		int num = 0;
		foreach (PetDuelEditPetSlot petId in petIds)
		{
			if (petId != null && petId.id != 0)
			{
				num++;
			}
		}
		return num;
	}

	public bool CheckSkillUsable()
	{
		List<UnitSkillInfo> skillsAt = GetSkillsAt(SelectFormationSlotId);
		if (skillsAt == null)
		{
			MJLog.LogError("PetDuelEditCore.CheckSkillUsable 技能列表为 null, slot: {0}", SelectFormationSlotId, ELogModule.KiboDuel);
			return true;
		}
		foreach (UnitSkillInfo item in skillsAt)
		{
			if (item != null && !DuelStore.CheckSkillCanUse(m_host.LevelId, (int)item.skillId))
			{
				AzurWorld.FlymsgManager.ShowNormalMsgByKey("notice_pagePetPrepareDuel_04");
				return false;
			}
		}
		return true;
	}

	public void ShowCostConfirmTips(Action confirmCallback)
	{
		PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
		pageCommonTipParams.txtTitle = TDWordsTable.GetValue("ui_kiboDuel_09");
		pageCommonTipParams.txtContent = TDWordsTable.GetValue("ui_kiboDuel_10");
		pageCommonTipParams.confirmCallback = () =>
		{
			confirmCallback?.Invoke();
		};
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	public void HandleSaveConfirm()
	{
		int selectFormationSlotId = SelectFormationSlotId;
		if (DuelStore.CheckArenaFormationChange(selectFormationSlotId, ToTrialPetList(GetPetsAt(SelectFormationSlotId)), GetHeroAt(SelectFormationSlotId), GetSkillsAt(SelectFormationSlotId)))
		{
			m_host.OnEditFormation(isEdit: false, noSave: true);
			return;
		}
		PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
		pageCommonTipParams.txtContent = TDWordsTable.GetValue("notice_option_secondconfirm");
		pageCommonTipParams.txtCancel = TDWordsTable.GetValue("ui_kibo_duel_giveup");
		pageCommonTipParams.txtConfirm = TDWordsTable.GetValue("ui_kibo_duel_save");
		pageCommonTipParams.confirmCallback = () =>
		{
			m_host.OnEditFormation(isEdit: false, noSave: false);
		};
		pageCommonTipParams.cancelCallback = () =>
		{
			bool isArena = m_host.GameMode == PetDuelGameType.Arena;
			m_curFormationPetData.set_Item(SelectFormationSlotId, GetFormationPetSlots(SelectFormationSlotId, isArena));
			MarkFormationDirty();
			RefreshPlayerFormationInfo();
			m_host.OnEditFormation(isEdit: false, noSave: true);
		};
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private static bool IsKiboLockLevel(int levelId)
	{
		return TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().IsKiboLock(levelId);
	}

	private bool IsKiboLockLevel()
	{
		return IsKiboLockLevel(m_host.LevelId);
	}

	private static List<int> GetKiboList(int levelId)
	{
		if (levelId <= 0 || !TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().HasKey(levelId))
		{
			return null;
		}
		return TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(levelId).kiboList;
	}

	private static void ShowCannotFormationTip()
	{
		AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_kibo_duel_cannt_formation"));
	}

	private void SetSkillsAt(int slotId, List<UnitSkillInfo> skills)
	{
		if (m_curFormationSkillData != null)
		{
			m_curFormationSkillData.set_Item(slotId, skills);
		}
	}

	private static List<KiBoDuelStore.TrialPet> ToTrialPetList(IReadOnlyList<PetDuelEditPetSlot> slots)
	{
		List<KiBoDuelStore.TrialPet> list = new List<KiBoDuelStore.TrialPet>(slots?.Count ?? 0);
		if (slots != null)
		{
			foreach (PetDuelEditPetSlot slot in slots)
			{
				if (slot != null)
				{
					list.Add(new KiBoDuelStore.TrialPet
					{
						id = slot.id,
						isTrial = slot.isTrial
					});
				}
			}
		}
		return list;
	}

	private static List<PetDuelEditPetSlot> ToPetSlotList(List<KiBoDuelStore.TrialPet> pets)
	{
		List<PetDuelEditPetSlot> list = new List<PetDuelEditPetSlot>(pets?.Count ?? 0);
		if (pets != null)
		{
			foreach (KiBoDuelStore.TrialPet pet in pets)
			{
				if (pet != null)
				{
					list.Add(new PetDuelEditPetSlot
					{
						id = pet.id,
						isTrial = pet.isTrial
					});
				}
			}
		}
		return list;
	}

	private static List<PetDuelEditPetSlot> GetFormationPetSlots(int slotId, bool isArena)
	{
		return ToPetSlotList(isArena ? DuelStore.GetPetDuelArenaFormationPetGuids(slotId) : DuelStore.GetPetDuelFormationPetGuids(slotId));
	}

	private static ulong GetFormationHeroGuid(int slotId, bool isArena)
	{
		if (!isArena)
		{
			return DuelStore.GetPetDuelFormationHeroGuid(slotId);
		}
		return DuelStore.GetPetDuelArenaFormationHeroGuid(slotId);
	}

	private static List<UnitSkillInfo> GetFormationHeroSkillsCloned(int slotId, bool isArena)
	{
		return CloneSkillList(isArena ? DuelStore.GetPetDuelArenaFormationHeroSkills(slotId) : DuelStore.GetPetDuelFormationHeroSkills(slotId));
	}

	private static List<UnitSkillInfo> CloneSkillList(List<UnitSkillInfo> src)
	{
		List<UnitSkillInfo> list = new List<UnitSkillInfo>(src?.Count ?? 0);
		if (src != null)
		{
			foreach (UnitSkillInfo item in src)
			{
				if (item != null)
				{
					list.Add(new UnitSkillInfo
					{
						skillId = item.skillId,
						skillLv = item.skillLv,
						skillSlot = item.skillSlot,
						type = item.type
					});
				}
			}
		}
		return list;
	}

	private static bool CheckPetValid(PetDuelEditPetSlot pet, int levelId)
	{
		return DuelStore.CheckPetValid(new KiBoDuelStore.TrialPet
		{
			id = pet.id,
			isTrial = pet.isTrial
		}, levelId);
	}

	private static bool StoreGetIsReleaseMode()
	{
		return LuaShitManager.GetTable("L_PetReleaseManager").DoFunc<bool>("getIsReleaseMode");
	}
}
