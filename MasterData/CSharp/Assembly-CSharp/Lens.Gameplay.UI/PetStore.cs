using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class PetStore : BaseStore
{
	private const string PET_VOICE_FORMAT = "Play_QVO_System_{0}_{1}";

	public Dictionary<ulong, PetData> petDic = new Dictionary<ulong, PetData>();

	private readonly Dictionary<ulong, PetData> ownPetDic = new Dictionary<ulong, PetData>();

	public Dictionary<ulong, uint> petGuid2RoulettteType = new Dictionary<ulong, uint>();

	private PetAttrService _attrService;

	private HeroManager _heroAttrEventSource;

	public Dictionary<int, List<CatchPetTimes>> petCatchHistoryDic = new Dictionary<int, List<CatchPetTimes>>();

	public Dictionary<ulong, CatchPetInfo> petCatchPetInfoHistoryDic = new Dictionary<ulong, CatchPetInfo>();

	private Dictionary<ulong, int> petEvolutionDict;

	private List<ulong> waitItemCheckPetList = new List<ulong>();

	private List<ulong> petEvolutionListThisFrame = new List<ulong>();

	private int petEvolutionTimerId = -1;

	public ObservableDictionary<uint, ObservableDictionary<uint, ulong>> petBoxDict = new ObservableDictionary<uint, ObservableDictionary<uint, ulong>>();

	public Dictionary<uint, string> petBoxNameDict = new Dictionary<uint, string>();

	private Dictionary<ulong, uint> m_petGuid2BoxId = new Dictionary<ulong, uint>();

	private int m_petBoxNum;

	private int m_petBoxLimit;

	private Dictionary<uint, PetEggData> eggDic = new Dictionary<uint, PetEggData>();

	private uint defaultCatchCardId;

	private readonly HashSet<int> m_petSkinIds = new HashSet<int>();

	public uint petFreeRewardNum { get; private set; }

	public override void Initialize()
	{
		_attrService = new PetAttrService();
		_attrService.Init();
		InitPetBox();
		EnsureHeroAttrListener();
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.BagChange, onEvent_refreshBagChange);
	}

	public void SyncAllRouletteInfo(AllRouletteInfo info)
	{
		petGuid2RoulettteType.Clear();
		foreach (RouletteInfo roulette in info.roulettes)
		{
			ulong[] guids = roulette.guids;
			foreach (ulong key in guids)
			{
				petGuid2RoulettteType.TryAdd(key, roulette.type);
			}
		}
	}

	public void SyncPetBaseInfo(PetBagInfo data)
	{
		List<PetbaseInfo> list = data?.pets;
		List<ulong> list2 = AzurCollectionPool<List<ulong>, ulong>.Get();
		List<ulong> list3 = AzurCollectionPool<List<ulong>, ulong>.Get();
		List<ulong> list4 = AzurCollectionPool<List<ulong>, ulong>.Get();
		List<ulong> list5 = AzurCollectionPool<List<ulong>, ulong>.Get();
		List<ulong> list6 = AzurCollectionPool<List<ulong>, ulong>.Get();
		if (list != null)
		{
			foreach (PetbaseInfo item in list)
			{
				ulong guid = item.guid;
				GetPet(guid, isCreate: true);
				if (petDic.TryGetValue(guid, out var value))
				{
					uint satietyVal = value.satietyVal;
					PetStationedWorkStatusType workStatus = value.workStatus;
					int lv = value.lv;
					uint wearSkinId = value.wearSkinId;
					uint colorMatId = value.colorMatId;
					value.Populate(item);
					_attrService.MarkDirty(value);
					if (satietyVal != item.satietyVal)
					{
						list2.Add(guid);
					}
					if (item.satietyVal > satietyVal)
					{
						list3.Add(guid);
					}
					if (value.workStatus != workStatus)
					{
						list4.Add(guid);
					}
					if (item.lv != lv && lv != 0)
					{
						OnLevelChanged(value.guid);
					}
					if (item.wearSkinId != wearSkinId)
					{
						list5.Add(guid);
					}
					if (item.colorful != colorMatId)
					{
						list6.Add(guid);
					}
				}
				else
				{
					value = GetPet(guid, isCreate: true);
					value.Populate(item);
					list4.Add(guid);
				}
				SetPetBox(guid, item.boxId);
				EventAdapter<EPetStoreEvent>.instance.Dispatch(EPetStoreEvent.refreshSinglePet, VarList.Get() < guid);
			}
		}
		ulong[] array = data?.guids;
		if (array != null)
		{
			ulong[] array2 = array;
			foreach (ulong guid2 in array2)
			{
				RemovePet(guid2);
			}
			EventAdapter<EPetStoreEvent>.instance.Dispatch(EPetStoreEvent.removePet);
		}
		EventAdapter<EPetStoreEvent>.instance.Dispatch(EPetStoreEvent.refreshPet);
		if (list2.Count > 0)
		{
			EventAdapter<EPetStoreEvent>.instance.Dispatch(EPetStoreEvent.refreshSatiety, VarList.Get() < list2);
		}
		if (list3.Count > 0)
		{
			EventAdapter<EPetStoreEvent>.instance.Dispatch(EPetStoreEvent.syncAddSatiety, VarList.Get() < list3);
		}
		if (list4.Count > 0)
		{
			EventAdapter<EPetStoreEvent>.instance.Dispatch(EPetStoreEvent.refreshPetWorkStatus, VarList.Get() < list4);
		}
		if (list5.Count > 0)
		{
			EventAdapter<EPetStoreEvent>.instance.Dispatch(EPetStoreEvent.refreshWearPetSkin, VarList.Get() < list5);
		}
		if (list6.Count > 0)
		{
			EventAdapter<EPetStoreEvent>.instance.Dispatch(EPetStoreEvent.refreshStarColor, VarList.Get() < list6);
		}
		AzurCollectionPool<List<ulong>, ulong>.Release(list2);
		AzurCollectionPool<List<ulong>, ulong>.Release(list3);
		AzurCollectionPool<List<ulong>, ulong>.Release(list4);
		AzurCollectionPool<List<ulong>, ulong>.Release(list5);
		AzurCollectionPool<List<ulong>, ulong>.Release(list6);
	}

	public void SyncPetFreeRewardNum(uint num)
	{
		if (num != 0)
		{
			petFreeRewardNum = num;
		}
	}

	public void SyncSetHasInitSync(bool hasSet)
	{
	}

	public void SyncTrialPetBaseInfo(List<PetbaseInfo> data)
	{
		if (data == null)
		{
			return;
		}
		foreach (PetbaseInfo datum in data)
		{
			ulong guid = datum.guid;
			GetPet(guid, isCreate: true);
			petDic.get_Item(guid).Populate(datum);
			_attrService.MarkDirty(petDic.get_Item(guid));
		}
	}

	public void SyncRoguePetBaseInfo(List<PetbaseInfo> data)
	{
		if (data == null)
		{
			return;
		}
		foreach (PetbaseInfo datum in data)
		{
			ulong guid = datum.guid;
			GetPet(guid, isCreate: true);
			petDic.get_Item(guid).Populate(datum);
			_attrService.MarkDirty(petDic.get_Item(guid));
		}
	}

	public void SyncAbbysPetBaseInfo(List<PetbaseInfo> data)
	{
		if (data == null)
		{
			return;
		}
		foreach (PetbaseInfo datum in data)
		{
			ulong guid = datum.guid;
			GetPet(guid, isCreate: true);
			petDic.get_Item(guid).Populate(datum);
			_attrService.MarkDirty(petDic.get_Item(guid));
		}
	}

	public void SyncPetAttrInfo(HeroAttrInfo petInfo)
	{
		if (petInfo != null)
		{
			ulong heroGuid = petInfo.heroGuid;
			GetPet(heroGuid, isCreate: true);
			petDic.get_Item(heroGuid).Populate(petInfo);
			_attrService.OnServerAttrSync(petDic.get_Item(heroGuid));
			EntityServerDataSyncUtility.SyncPetAndMountAttrDatas(heroGuid, petDic.get_Item(heroGuid).attrInfoCollection.ToList(), petDic.get_Item(heroGuid).skillDic);
		}
	}

	public void SyncPetAttrInfo(PetAttrInfo petInfo)
	{
		if (petInfo != null)
		{
			ulong guid = petInfo.guid;
			GetPet(guid, isCreate: true);
			petDic.get_Item(guid).Populate(petInfo);
			_attrService.OnServerAttrSync(petDic.get_Item(guid));
			EntityServerDataSyncUtility.SyncPetAndMountAttrDatas(guid, petDic.get_Item(guid).attrInfoCollection.ToList(), petDic.get_Item(guid).skillDic);
		}
	}

	private void EnsureHeroAttrListener()
	{
		if (_heroAttrEventSource == null)
		{
			_heroAttrEventSource = AzurWorld.heroMgr;
			_heroAttrEventSource?.RegisterEvent(EHeroEvent.ESyncHeroAttrData, OnHeroAttrSync);
		}
	}

	private void OnHeroAttrSync(EHeroEvent id, VarList args)
	{
		if (_attrService == null || !(args?.GetObject(0) is Azur.Gameplay.PlayerModule.HeroData heroData))
		{
			return;
		}
		foreach (PetData value in petDic.Values)
		{
			if (value.heroId == heroData.guid)
			{
				_attrService.MarkDirty(value);
			}
		}
	}

	public void MarkAllAttrDirty()
	{
		foreach (KeyValuePair<ulong, PetData> item in petDic)
		{
			_attrService.MarkDirty(item.Value);
		}
	}

	public PetData GetPet(ulong id, bool isCreate = false)
	{
		if (!petDic.TryGetValue(id, out var value) & isCreate)
		{
			value = new PetData(id);
			petDic.Add(id, value);
		}
		if (value != null && DataUtil.GetUuid2PlayerId(id) == AzurWorld.playerMgr.myPlayerId && !value.GetIsTrial() && !ownPetDic.ContainsKey(id))
		{
			ownPetDic.Add(id, value);
		}
		return value;
	}

	private void RemovePet(ulong guid)
	{
		ClearPetBox(guid);
		petDic.Remove(guid);
		ownPetDic.Remove(guid);
		petEvolutionDict?.Remove(guid);
	}

	public Dictionary<ulong, PetData> GetOwnPetDic()
	{
		return ownPetDic;
	}

	public Dictionary<ulong, PetData> GetTrialPetDic()
	{
		Dictionary<ulong, PetData> dictionary = new Dictionary<ulong, PetData>();
		foreach (KeyValuePair<ulong, PetData> item in petDic)
		{
			PetData value = item.Value;
			if (DataUtil.GetUuid2PlayerId(item.Key) == AzurWorld.playerMgr.myPlayerId && value.GetIsTrial())
			{
				dictionary.Add(item.Key, value);
			}
		}
		return dictionary;
	}

	public PetData GetClonePet(ulong id)
	{
		return new PetData(GetPet(id, isCreate: true));
	}

	public void UpdatePetCatchHistoryInfos(SCGetCatchPetInfo info)
	{
		petCatchHistoryDic.Clear();
		for (int i = 0; i < info.pets.Count; i++)
		{
			CatchPetInfo catchPetInfo = info.pets.get_Item(i);
			Entity entity = EntityManager.GetAliveEntityByUUID(catchPetInfo.uuid)?.GetEntity<Entity>();
			if (entity is AliveEntity)
			{
				int entityId = entity.data.entityId;
				petCatchHistoryDic.set_Item(entityId, catchPetInfo.catchPetTimes);
				petCatchPetInfoHistoryDic.set_Item(catchPetInfo.uuid, catchPetInfo);
			}
		}
		EventAdapter<EPetStoreEvent>.instance.Dispatch(EPetStoreEvent.refreshPetCatchHistoryInfos);
	}

	public void UpdatePetCatchHistoryInfoByScan(SCGetCatchPetInfo info)
	{
		for (int i = 0; i < info.pets.Count; i++)
		{
			CatchPetInfo catchPetInfo = info.pets.get_Item(i);
			ulong uuid = catchPetInfo.uuid;
			petCatchPetInfoHistoryDic.set_Item(catchPetInfo.uuid, catchPetInfo);
			Entity entity = EntityManager.GetAliveEntityByUUID(uuid)?.GetEntity<Entity>();
			if (entity is AliveEntity)
			{
				int entityId = entity.data.entityId;
				petCatchHistoryDic.set_Item(entityId, catchPetInfo.catchPetTimes);
			}
		}
		EventAdapter<EPetStoreEvent>.instance.Dispatch(EPetStoreEvent.refreshPetCatchHistoryInfos);
	}

	public void ClearTargetMonsterEntityHistoryCatchPetInfo()
	{
		petCatchPetInfoHistoryDic.Clear();
	}

	public CatchPetInfo GetTargetMonsterEntityHistoryCatchPetInfo(ulong uuid)
	{
		if (petCatchPetInfoHistoryDic.ContainsKey(uuid))
		{
			petCatchPetInfoHistoryDic.get_Item(uuid).geneInfos.Sort(OnCompareRank);
			return petCatchPetInfoHistoryDic.get_Item(uuid);
		}
		return null;
	}

	private int OnCompareRank(NewGeneInfo x, NewGeneInfo y)
	{
		TDPetDna data = TDBaseTable<TDPetDnaTable, TDPetDna, int>.GetData((int)x.geneId);
		TDPetDna data2 = TDBaseTable<TDPetDnaTable, TDPetDna, int>.GetData((int)y.geneId);
		if (data.rarity > data2.rarity)
		{
			return -1;
		}
		if (data.rarity < data2.rarity)
		{
			return 1;
		}
		return 0;
	}

	public int GetTargetMonsterEntityHistoryCatchNum(int entityId, int catchModulus)
	{
		int result = 0;
		if (petCatchHistoryDic.TryGetValue(entityId, out var value))
		{
			foreach (CatchPetTimes item in value)
			{
				if (item.catchColor == catchModulus)
				{
					result = (int)item.catchTimes;
					break;
				}
			}
		}
		return result;
	}

	public void IncrementCatchTimes(int entityId, int catchModulus)
	{
		if (!petCatchHistoryDic.TryGetValue(entityId, out var value))
		{
			return;
		}
		foreach (CatchPetTimes item in value)
		{
			if (item.catchColor == catchModulus)
			{
				item.catchTimes++;
				break;
			}
		}
	}

	private void InitEvolutionDict()
	{
		petEvolutionDict = new Dictionary<ulong, int>();
		foreach (KeyValuePair<ulong, PetData> item in GetOwnPetDic())
		{
			ulong key = item.Key;
			PetData value = item.Value;
			TDPetRank data = TDBaseTable<TDPetRankTable, TDPetRank, int>.GetData(value.configId);
			if (CanPetRankUp(key))
			{
				petEvolutionDict.set_Item(key, data.nextPetId);
			}
			if (data.nextPetId != 0 && value.lv >= data.levelNeed)
			{
				waitItemCheckPetList.Add(key);
			}
		}
	}

	private void OnLevelChanged(ulong petGuid)
	{
		PetData pet = GetPet(petGuid);
		if (pet == null || HasTriggerFlymsg(petGuid))
		{
			return;
		}
		TDPetRank data = TDBaseTable<TDPetRankTable, TDPetRank, int>.GetData(pet.configId);
		if (data.nextPetId != 0 && pet.lv >= data.levelNeed)
		{
			if (HasBreakthroughItem(petGuid))
			{
				EnqueueFlymsgThisFrame(petGuid);
			}
			else if (!waitItemCheckPetList.Contains(petGuid))
			{
				waitItemCheckPetList.Add(petGuid);
			}
		}
	}

	private void OnEvolutionItemChanged()
	{
		for (int num = waitItemCheckPetList.Count - 1; num >= 0; num--)
		{
			ulong num2 = waitItemCheckPetList.get_Item(num);
			if (GetPet(num2) != null)
			{
				if (HasTriggerFlymsg(num2))
				{
					waitItemCheckPetList.RemoveAt(num);
				}
				else if (CanPetRankUp(num2))
				{
					EnqueueFlymsgThisFrame(num2);
					waitItemCheckPetList.RemoveAt(num);
				}
			}
		}
	}

	private void onEvent_refreshBagChange(EBagEvent id, VarList varList)
	{
		if (!(varList.GetObject(0) is List<Protocal.Cs.CommonItem> list))
		{
			return;
		}
		if (petEvolutionDict == null)
		{
			InitEvolutionDict();
		}
		bool flag = false;
		foreach (Protocal.Cs.CommonItem item in list)
		{
			if (TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData((int)item.itemid).type == 499)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			OnEvolutionItemChanged();
		}
	}

	private void EnqueueFlymsgThisFrame(ulong petGuid)
	{
		PetData pet = GetPet(petGuid);
		if (pet == null)
		{
			return;
		}
		int nextPetId = TDBaseTable<TDPetRankTable, TDPetRank, int>.GetData(pet.configId).nextPetId;
		petEvolutionDict.set_Item(petGuid, nextPetId);
		if (UIManager.IsPageShowed("pagePet") || UIManager.IsPageShowed("pagePetBox") || petEvolutionListThisFrame.Contains(petGuid))
		{
			return;
		}
		petEvolutionListThisFrame.Add(petGuid);
		if (petEvolutionTimerId == -1)
		{
			petEvolutionTimerId = TimerMgr.instance.Once((float _) =>
			{
				NextFrameHandleFlymsgQueue();
			}, 0.01f);
		}
	}

	private void NextFrameHandleFlymsgQueue()
	{
		TimerMgr.instance.Stop(petEvolutionTimerId);
		petEvolutionTimerId = -1;
		petEvolutionListThisFrame.Sort(CompareEvolutionOrder);
		foreach (ulong item in petEvolutionListThisFrame)
		{
			GetPet(item);
			AzurWorld.FlymsgManager.Enqueue("petEvolution_flyMsg", item);
		}
		petEvolutionListThisFrame.Clear();
	}

	private int CompareEvolutionOrder(ulong a, ulong b)
	{
		PetData pet = GetPet(a);
		PetData pet2 = GetPet(b);
		bool flag = pet.heroId != 0;
		bool flag2 = pet2.heroId != 0;
		if (flag && !flag2)
		{
			return -1;
		}
		if (!flag & flag2)
		{
			return 1;
		}
		if (flag & flag2)
		{
			uint curFormationType = AzurWorld.formationMgr.GetCurFormationType();
			uint usingTeamIndex = AzurWorld.formationMgr.GetUsingTeamIndex(curFormationType);
			int petPlaceInFormation = AzurWorld.formationMgr.GetPetPlaceInFormation(curFormationType, usingTeamIndex, a);
			int petPlaceInFormation2 = AzurWorld.formationMgr.GetPetPlaceInFormation(curFormationType, usingTeamIndex, b);
			return petPlaceInFormation.CompareTo(petPlaceInFormation2);
		}
		(uint, uint) petBoxPosition = GetPetBoxPosition(a);
		(uint, uint) petBoxPosition2 = GetPetBoxPosition(b);
		int num = petBoxPosition.Item1.CompareTo(petBoxPosition2.Item1);
		if (num != 0)
		{
			return num;
		}
		return petBoxPosition.Item2.CompareTo(petBoxPosition2.Item2);
	}

	private (uint boxIndex, uint slotIndex) GetPetBoxPosition(ulong petGuid)
	{
		for (uint num = 0u; num < m_petBoxNum; num++)
		{
			if (!petBoxDict.ContainsKey(num))
			{
				continue;
			}
			ObservableDictionary<uint, ulong> observableDictionary = petBoxDict[num];
			for (uint num2 = 0u; num2 < m_petBoxLimit; num2++)
			{
				if (observableDictionary.ContainsKey(num2) && observableDictionary[num2] == petGuid)
				{
					return (boxIndex: num, slotIndex: num2);
				}
			}
		}
		return (boxIndex: uint.MaxValue, slotIndex: uint.MaxValue);
	}

	private bool HasTriggerFlymsg(ulong petGuid)
	{
		PetData pet = GetPet(petGuid);
		if (pet == null)
		{
			return true;
		}
		TDPetRank data = TDBaseTable<TDPetRankTable, TDPetRank, int>.GetData(pet.configId);
		if (petEvolutionDict != null && petEvolutionDict.TryGetValue(petGuid, out var value))
		{
			return data.nextPetId == value;
		}
		return false;
	}

	private bool HasBreakthroughItem(ulong petGuid)
	{
		foreach (List<int> item in TDBaseTable<TDPetRankTable, TDPetRank, int>.GetData(GetPet(petGuid).configId).rankBreakthroughItem)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			if (item.Count == 3)
			{
				num = item.get_Item(0);
				num2 = item.get_Item(1);
				num3 = item.get_Item(2);
			}
			else if (item.Count == 2)
			{
				num = 3;
				num2 = item.get_Item(0);
				num3 = item.get_Item(1);
			}
			if (num2 != 0 && num3 != 0 && num == 3 && AzurWorld.BagMgr.getItemNumByItemId(num2) < num3)
			{
				return false;
			}
		}
		return true;
	}

	public bool CanPetRankUp(ulong petGuid)
	{
		PetData pet = GetPet(petGuid);
		if (pet == null)
		{
			return false;
		}
		TDPetRank data = TDBaseTable<TDPetRankTable, TDPetRank, int>.GetData(pet.configId);
		if (data.nextPetId == 0)
		{
			return false;
		}
		if (pet.lv < data.levelNeed)
		{
			return false;
		}
		if (!HasBreakthroughItem(petGuid))
		{
			return false;
		}
		return true;
	}

	public bool CheckPetCanRelease(ulong petGuid, bool showTips = false)
	{
		PetData pet = GetPet(petGuid);
		if (pet == null)
		{
			return false;
		}
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(pet.configId);
		bool flag = pet.canNotRelease;
		if (!flag)
		{
			flag = !data.isRelease;
		}
		if (flag || !data.isRename)
		{
			if (showTips)
			{
				AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("ui_pet_release_block_name"));
			}
			return false;
		}
		if (pet.heroId != 0L)
		{
			if (showTips)
			{
				AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("ui_pet_release_block_hero"));
			}
			return false;
		}
		if (pet.IsInMountRoulette())
		{
			if (showTips)
			{
				AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("ui_pet_release_block_mount"));
			}
			return false;
		}
		if (pet.workStatus != PetStationedWorkStatusType.PswstNone)
		{
			if (showTips)
			{
				AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("ui_pet_release_block_building"));
			}
			return false;
		}
		return true;
	}

	public int GetPetAttrFinalValue(ulong petGuid, uint attrEnumId)
	{
		PetData pet = GetPet(petGuid);
		if (pet == null)
		{
			return 0;
		}
		if (pet.heroId != 0L)
		{
			int? petBattleAttrValue = GetPetBattleAttrValue(petGuid, (int)attrEnumId);
			if (petBattleAttrValue.HasValue)
			{
				return petBattleAttrValue.Value;
			}
		}
		if (GetPetAttrs(petGuid).TryGetValue((int)attrEnumId, out var value))
		{
			return Mathf.RoundToInt(value);
		}
		return 0;
	}

	private int? GetPetBattleAttrValue(ulong petGuid, int attrId)
	{
		MyPlayerData myPlayerData = AzurWorld.playerMgr?.myPlayerData;
		if (myPlayerData == null)
		{
			return null;
		}
		foreach (KeyValuePair<int, FormationHero> formationHero in myPlayerData.formationHeroes)
		{
			FormationHero value = formationHero.Value;
			if (value?.createData != null && value.createData.petGuid == petGuid)
			{
				PetEntity petEntity = myPlayerData.GetPetEntity(formationHero.Key)?.GetEntity<PetEntity>();
				if (petEntity?.data == null || petEntity.data.UUID != petGuid)
				{
					return null;
				}
				return Mathf.RoundToInt(petEntity.data.aliveProperty.GetBattlePropertyCurrentValue(attrId));
			}
		}
		return null;
	}

	public Dictionary<int, float> GetPetAttrs(ulong guid, PetAttrCalcContext ctx = null)
	{
		EnsureHeroAttrListener();
		PetData pet = GetPet(guid);
		if (pet == null)
		{
			return new Dictionary<int, float>();
		}
		if (ctx == null)
		{
			ctx = PetAttrCalcContext.Create(pet);
		}
		else
		{
			ctx.Resolve(pet);
		}
		return _attrService.CalcAttrs(ctx);
	}

	public void ResetPetEvolution(ulong petGuid)
	{
		if (petEvolutionDict != null)
		{
			petEvolutionDict.Remove(petGuid);
			if (!waitItemCheckPetList.Contains(petGuid))
			{
				waitItemCheckPetList.Add(petGuid);
			}
		}
	}

	public (int, int) GetPetGradeNew(ulong guid)
	{
		PetData pet = GetPet(guid);
		if (pet == null)
		{
			return (0, 0);
		}
		int petGrade = (int)pet.GetPetGrade();
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(pet.configId);
		int petRank = ((data.rowOffset == 0) ? 1 : data.petStage);
		int petRare = ((data.rowOffset != 0) ? data.petrare : 0);
		int item = CalculatePetGradeRank(petGrade, petRank, petRare);
		return (petGrade, item);
	}

	private static int CalculatePetGradeRank(int totalScore, int petRank, int petRare)
	{
		int intVal = TDGameTable.GetData("PET_GRADE_SCORE_MIN").intVal;
		totalScore = Math.Max(totalScore, intVal);
		TDPetGradeTable instance = TDBaseTable<TDPetGradeTable, TDPetGrade, int>.GetInstance();
		int num = int.MaxValue;
		bool flag = false;
		foreach (KeyValuePair<int, TDPetGrade> item in instance)
		{
			TDPetGrade value = item.Value;
			if (value.petRank == petRank && value.petRare == petRare)
			{
				List<int> grade = value.grade;
				if (grade.Count >= 2 && grade.get_Item(0) <= totalScore && grade.get_Item(1) >= totalScore && grade.get_Item(0) < num)
				{
					num = grade.get_Item(0);
					flag = true;
				}
			}
		}
		if (!flag)
		{
			return 1;
		}
		int num2 = 1;
		foreach (KeyValuePair<int, TDPetGrade> item2 in instance)
		{
			TDPetGrade value2 = item2.Value;
			if (value2.petRank == petRank && value2.petRare == petRare)
			{
				List<int> grade2 = value2.grade;
				if (grade2.Count >= 2 && grade2.get_Item(0) < num)
				{
					num2++;
				}
			}
		}
		return num2;
	}

	public LuaTable GetPetTrainPreviewPropertyDeltaMap(ulong trainGuid, ulong partnerGuid)
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		PetData pet = GetPet(trainGuid);
		PetData pet2 = GetPet(partnerGuid);
		if (pet == null || pet2 == null)
		{
			return luaTable;
		}
		Dictionary<uint, Comprehension> dictionary = new Dictionary<uint, Comprehension>(pet2.comprehension.Count);
		for (int i = 0; i < pet2.comprehension.Count; i++)
		{
			Comprehension comprehension = pet2.comprehension.get_Item(i);
			if (comprehension != null)
			{
				dictionary.set_Item(comprehension.attrId, comprehension);
			}
		}
		Dictionary<uint, uint> dictionary2 = new Dictionary<uint, uint>(pet.comprehension.Count);
		Dictionary<int, double> dictionary3 = new Dictionary<int, double>(pet.comprehension.Count);
		for (int j = 0; j < pet.comprehension.Count; j++)
		{
			Comprehension comprehension2 = pet.comprehension.get_Item(j);
			if (comprehension2 != null && dictionary.TryGetValue(comprehension2.attrId, out var value) && value.level > comprehension2.level)
			{
				uint num = comprehension2.level + 1;
				int petTrainPreviewComprehensionValue = GetPetTrainPreviewComprehensionValue(comprehension2.attrId, num, comprehension2.value);
				dictionary2.set_Item(comprehension2.attrId, num);
				dictionary3.set_Item((int)comprehension2.attrId, (double)petTrainPreviewComprehensionValue / 100.0);
			}
		}
		if (dictionary2.Count == 0)
		{
			return luaTable;
		}
		Dictionary<int, float> petAttrs = GetPetAttrs(trainGuid);
		PetAttrCalcContext petAttrCalcContext = PetAttrCalcContext.Create(pet);
		petAttrCalcContext.comprehensionFactorOverride = dictionary3;
		Dictionary<int, float> petAttrs2 = GetPetAttrs(trainGuid, petAttrCalcContext);
		foreach (KeyValuePair<uint, uint> item in dictionary2)
		{
			int petPreviewAttrFinalValue = GetPetPreviewAttrFinalValue(petAttrs, item.Key);
			int petPreviewAttrFinalValue2 = GetPetPreviewAttrFinalValue(petAttrs2, item.Key);
			LuaTable luaTable2 = LuaManager.GetLuaEnv().NewTable();
			luaTable2.Set("delta", petPreviewAttrFinalValue2 - petPreviewAttrFinalValue);
			luaTable2.Set("targetLevel", item.Value);
			luaTable.Set(item.Key, luaTable2);
			luaTable2.Dispose();
		}
		return luaTable;
	}

	private static int GetPetTrainPreviewComprehensionValue(uint attrId, uint targetLevel, int fallbackValue)
	{
		foreach (KeyValuePair<int, TDPetTalentUpgrade> item in TDBaseTable<TDPetTalentUpgradeTable, TDPetTalentUpgrade, int>.GetInstance())
		{
			TDPetTalentUpgrade value = item.Value;
			if (value.attrId == attrId && value.level == targetLevel)
			{
				return value.interA;
			}
		}
		return fallbackValue;
	}

	private static int GetPetPreviewAttrFinalValue(Dictionary<int, float> attrs, uint attrEnumId)
	{
		TDBattleInfoTable.ResolvedAttrGroup resolvedAttrGroup = TDBattleInfoTable.ResolveAttrGroup((int)attrEnumId);
		if (resolvedAttrGroup.hasGroup)
		{
			attrs.TryGetValue(resolvedAttrGroup.basicId, out var value);
			attrs.TryGetValue(resolvedAttrGroup.extraId, out var value2);
			return Mathf.RoundToInt(value + value2);
		}
		if (!attrs.TryGetValue((int)attrEnumId, out var value3))
		{
			return 0;
		}
		return Mathf.RoundToInt(value3);
	}

	public (int, int) GetPetCatalogInfo(int petId)
	{
		LuaTable table = LuaShitManager.GetTable("L_PetStore");
		if (table == null)
		{
			return (0, 0);
		}
		LuaFunction luaFunction = table.Get<LuaFunction>("getPetCatalogInfo");
		if (luaFunction == null)
		{
			return (0, 0);
		}
		object[] array = luaFunction.Call(table, petId);
		if (array != null && array.Length >= 2)
		{
			int item = Convert.ToInt32(array[0]);
			int item2 = Convert.ToInt32(array[1]);
			return (item, item2);
		}
		return (0, 0);
	}

	public bool GetIsSpecial(ulong guid)
	{
		return GetPet(guid)?.GetIsSpecialPet() ?? false;
	}

	public bool GetIsFlash(ulong guid)
	{
		return GetPet(guid)?.HasFlashGene() ?? false;
	}

	public bool GetIsColor(ulong guid)
	{
		PetData pet = GetPet(guid);
		if (pet == null)
		{
			return false;
		}
		return pet.colorMatId != 0;
	}

	public override void Clear()
	{
		_heroAttrEventSource?.UnregisterEvent(EHeroEvent.ESyncHeroAttrData, OnHeroAttrSync);
		_heroAttrEventSource = null;
		petDic.Clear();
		ownPetDic.Clear();
		eggDic.Clear();
		m_petSkinIds.Clear();
		petCatchHistoryDic.Clear();
		petCatchPetInfoHistoryDic.Clear();
		petEvolutionDict = null;
		waitItemCheckPetList.Clear();
		petEvolutionListThisFrame.Clear();
		petEvolutionTimerId = -1;
		_attrService = null;
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.BagChange, onEvent_refreshBagChange);
	}

	private void InitPetBox()
	{
		m_petBoxNum = TDGameTable.GetData("PET_BOX_NUM").intVal;
		m_petBoxLimit = TDGameTable.GetData("PET_BOX_LIMIT").intVal;
		petBoxDict.Clear();
		for (uint num = 0u; num < m_petBoxNum; num++)
		{
			petBoxDict.Add(num, new ObservableDictionary<uint, ulong>());
			for (uint num2 = 0u; num2 < m_petBoxLimit; num2++)
			{
				petBoxDict[num][num2] = 0uL;
			}
			petBoxNameDict.set_Item(num, StringTool.Format(TDWordsTable.GetValue("ui_petState"), num + 1));
		}
	}

	private void ClearPetBox(ulong guid)
	{
		if (m_petGuid2BoxId.Remove(guid, out var value))
		{
			uint key = value / 100 - 1;
			uint num = value % 100;
			if (petBoxDict.ContainsKey(key) && petBoxDict[key][num - 1] == guid)
			{
				petBoxDict[key][num - 1] = 0uL;
			}
		}
	}

	public uint GetPetBoxIdx(ulong guid)
	{
		uint valueOrDefault = m_petGuid2BoxId.GetValueOrDefault(guid, 0u);
		if (valueOrDefault == 0)
		{
			return 0u;
		}
		return valueOrDefault / 100 - 1;
	}

	private void SetPetBox(ulong guid, uint boxId)
	{
		ClearPetBox(guid);
		uint key = boxId / 100 - 1;
		uint num = boxId % 100;
		if (petBoxDict.ContainsKey(key) && num <= m_petBoxLimit && num != 0)
		{
			petBoxDict[key][num - 1] = guid;
			m_petGuid2BoxId.set_Item(guid, boxId);
		}
	}

	public void SyncPetEggBaseInfo(PetEggBagInfo infos)
	{
		if (infos.eggs != null)
		{
			foreach (PetEggbaseInfo egg in infos.eggs)
			{
				GetEggData(egg.guid, isCreate: true).Populate(egg);
			}
		}
		if (infos.guids != null)
		{
			uint[] guids = infos.guids;
			foreach (uint key in guids)
			{
				if (eggDic.ContainsKey(key))
				{
					eggDic.Remove(key);
				}
			}
			AzurWorld.petMgr.Dispatch(EPetEvent.removePetEgg);
		}
		EventAdapter<EPetStoreEvent>.instance.Dispatch(EPetStoreEvent.refreshPetEgg);
	}

	public Dictionary<uint, PetEggData> GetAllEgg()
	{
		return eggDic;
	}

	public PetEggData GetEggData(uint guid, bool isCreate = false)
	{
		if (eggDic.TryGetValue(guid, out var value))
		{
			return value;
		}
		if (isCreate)
		{
			value = new PetEggData(guid);
			eggDic.set_Item(guid, value);
			return value;
		}
		return null;
	}

	public int GetEggFirstAffix(uint guid)
	{
		PetEggData eggData = GetEggData(guid);
		if (eggData != null)
		{
			List<uint> affixList = eggData.affixList;
			if (affixList != null && affixList.Count > 0)
			{
				return (int)eggData.affixList.get_Item(0);
			}
		}
		return 0;
	}

	public void SyncPetEggFreeRewardNum(uint num)
	{
	}

	public void SyncDefaultCatchCardId(uint cardId)
	{
		defaultCatchCardId = cardId;
	}

	public uint GetDefaultCatchCardId()
	{
		return defaultCatchCardId;
	}

	public int GetEggIncubationTime(int petEggConfigId, uint buildingGuid = 0u, bool isProduct = false, ulong previewPetGuid = 0uL)
	{
		TDPetEgg data = TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetData(petEggConfigId, showErrorTips: false);
		if (data == null || data.id <= 0)
		{
			return 0;
		}
		float num = data.eggTime;
		HomeStore store = StoreManager.GetStore<HomeStore>();
		HomeBuildData homeBuildData = ((buildingGuid == 0) ? null : store.GetBuildData(buildingGuid));
		if (homeBuildData != null || previewPetGuid != 0L)
		{
			ulong num2 = previewPetGuid;
			if (isProduct && homeBuildData != null && homeBuildData.stationedPetGuidList.Count > 0 && homeBuildData.stationedPetGuidList.get_Item(0) != 0L)
			{
				num2 = homeBuildData.stationedPetGuidList.get_Item(0);
			}
			List<int> list = null;
			if (num2 != 0L)
			{
				PetData pet = GetPet(num2);
				if (pet != null && pet.talentIds.Count > 0)
				{
					list = new List<int>(pet.talentIds.Count);
					foreach (uint talentId in pet.talentIds)
					{
						list.Add((int)talentId);
					}
				}
			}
			Dictionary<int, int> petEggHatchCondition = store.HomeBuffModule.GetPetEggHatchCondition(petEggConfigId);
			HomeGetBuffParam param = new HomeGetBuffParam
			{
				petGuid = num2,
				isProduct = isProduct,
				talentIds = list
			};
			float petEggHatchTimeValue = store.HomeBuffModule.GetPetEggHatchTimeValue(petEggConfigId, petEggHatchCondition, param);
			float num3 = store.HomeBuffModule.GetPetEggHatchTimePercent(petEggConfigId, petEggHatchCondition, param);
			float num4 = num;
			if (isProduct && num2 != 0L && homeBuildData != null)
			{
				TDHomeBuildingProduction data2 = TDBaseTable<TDHomeBuildingProductionTable, TDHomeBuildingProduction, int>.GetData((int)homeBuildData.buildId, showErrorTips: false);
				if (data2 != null && data2.id > 0)
				{
					HomeGetBuffParam param2 = new HomeGetBuffParam
					{
						petGuid = num2,
						laborTypes = data2.laborType,
						isProduct = isProduct,
						buildType = 12
					};
					float qualityTimeReduct = store.HomeBuffModule.GetQualityTimeReduct(param2, num4);
					if (num4 != 0f)
					{
						float num5 = (num4 - qualityTimeReduct) / num4;
						num3 += num5;
					}
				}
			}
			num = num * (1f - num3) - petEggHatchTimeValue;
		}
		num = (float)Math.Floor(num);
		int intVal = TDGameTable.GetData("HOME_HATCH_BOTTOM_TIME").intVal;
		return (int)Math.Max(num, intVal);
	}

	public bool HasPetSkin(int skinId)
	{
		if (skinId > 0)
		{
			return m_petSkinIds.Contains(skinId);
		}
		return false;
	}

	public void SyncPetSkinInfo(SCPetSkinInfoSync data)
	{
		if (data?.skinInfos != null)
		{
			for (int i = 0; i < data.skinInfos.Count; i++)
			{
				PetSkinInfo petSkinInfo = data.skinInfos.get_Item(i);
				if (petSkinInfo != null && petSkinInfo.skinId != 0)
				{
					m_petSkinIds.Add((int)petSkinInfo.skinId);
				}
			}
		}
		EventAdapter<EPetStoreEvent>.instance.Dispatch(EPetStoreEvent.refreshPetSkin);
	}
}
