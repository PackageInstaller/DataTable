using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld.CanvasNodes;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoRingPlayerCardGroup
{
	public enum ECostCheckState
	{
		CardNotFound,
		NotEnough,
		Enough
	}

	public List<AliveProperty.KiBoInfo> currentKiBoCardList = new List<AliveProperty.KiBoInfo>(8);

	public List<AliveProperty.KiBoInfo> currentKiBoList = new List<AliveProperty.KiBoInfo>(8);

	private Dictionary<ulong, int> cardUid2Index = new Dictionary<ulong, int>(8);

	public ECampType campType { get; private set; }

	public KiBoRingPlayerCardGroup(ECampType campType)
	{
		this.campType = campType;
	}

	public void InitKiBoCardList()
	{
		currentKiBoCardList.Clear();
		currentKiBoList.Clear();
		cardUid2Index.Clear();
		ECampTypeFilter targetCampType = LockUtility.GetTargetCampType(campType, ETargetType.Ally);
		List<EntityHandle> list = new List<EntityHandle>();
		EntityManager.GetKiBoCardList(list, targetCampType);
		int num = 0;
		foreach (EntityHandle item3 in list)
		{
			KiBoEntity entity = item3.GetEntity<KiBoEntity>();
			AliveProperty.KiBoInfo item = new AliveProperty.KiBoInfo
			{
				id = entity.data.configId,
				level = entity.data.level,
				cost = 1f,
				index = num,
				cardUid = entity.data.source_pet_guid
			};
			cardUid2Index.set_Item(entity.data.source_pet_guid, num);
			num++;
			currentKiBoCardList.Add(item);
		}
		list.Clear();
		EntityManager.GetKiBoList(targetCampType, list, filterCard: true);
		foreach (EntityHandle item4 in list)
		{
			if (item4.IsValid())
			{
				KiBoEntity entity2 = item4.GetEntity<KiBoEntity>();
				if (entity2 != null && entity2.data.kiBoCardProperty.state == KiBoCardProperty.State.Battle)
				{
					AliveProperty.KiBoInfo item2 = new AliveProperty.KiBoInfo
					{
						id = entity2.data.configId,
						level = entity2.data.level,
						cost = 1f,
						index = num,
						cardUid = entity2.data.source_pet_guid
					};
					cardUid2Index.set_Item(entity2.data.source_pet_guid, num);
					num++;
					currentKiBoList.Add(item2);
				}
			}
		}
		EntityManager.entityDyingHandler.Remove(OnEntityDyingHandler);
		EntityManager.entityDyingHandler.Add(OnEntityDyingHandler);
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.KiBoCardToBattle, OnKiBoCardToBattle);
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.KiBoCardToBattle, OnKiBoCardToBattle);
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.KiBoBackToCard, OnKiBoBackToCard);
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.KiBoBackToCard, OnKiBoBackToCard);
	}

	public AliveProperty.KiBoInfo GetCard(int index)
	{
		AliveProperty.KiBoInfo result = default;
		for (int i = 0; i < currentKiBoCardList.Count; i++)
		{
			result = currentKiBoCardList.get_Item(i);
			if (result.index == index)
			{
				return result;
			}
		}
		return result;
	}

	public int GetCurCost()
	{
		if (Macro.IsKiboRingSimulator)
		{
			PlayerEntity playerEntity = null;
			if (campType == ECampType.Blue)
			{
				playerEntity = BattleManager.kiBoFieldEntity.GetEntity<KiBoFieldEntity>().data.bluePlayer.GetEntity<PlayerEntity>();
			}
			else if (campType == ECampType.Red)
			{
				playerEntity = BattleManager.kiBoFieldEntity.GetEntity<KiBoFieldEntity>().data.redPlayer.GetEntity<PlayerEntity>();
			}
			if (playerEntity == null)
			{
				MJLog.LogError("[KIBO_COST_TRACE][GetCurCost] simulator player is null. campType={0}", campType, ELogModule.KiboArena);
			}
			return (int)playerEntity.data.aliveProperty.cost;
		}
		return (int)StoreManager.GetStore<KiboArenaStore>().currentCost;
	}

	public void GetKiBoList(List<AliveProperty.KiBoInfo> kiBoList, KiboCardSelect.EKIBoSelectCostType ekiBoSelectCostType, KiboCardSelect.EKIBoTypeSelectType ekiBoTypeSelectType, int entityElementType, List<AliveProperty.KiBoInfo> fitKiBoInfos = null)
	{
		bool flag = false;
		if (fitKiBoInfos == null)
		{
			flag = true;
			fitKiBoInfos = ListPool<AliveProperty.KiBoInfo>.Get();
			for (int i = 0; i < currentKiBoCardList.Count; i++)
			{
				fitKiBoInfos.Add(currentKiBoCardList.get_Item(i));
			}
		}
		List<AliveProperty.KiBoInfo> list = ListPool<AliveProperty.KiBoInfo>.Get();
		List<AliveProperty.KiBoInfo> list2 = ListPool<AliveProperty.KiBoInfo>.Get();
		List<AliveProperty.KiBoInfo> list3 = ListPool<AliveProperty.KiBoInfo>.Get();
		List<AliveProperty.KiBoInfo> list4 = ListPool<AliveProperty.KiBoInfo>.Get();
		for (int j = 0; j < fitKiBoInfos.Count; j++)
		{
			AliveProperty.KiBoInfo item = fitKiBoInfos.get_Item(j);
			EntityHandle kiBoBySourcePetUid = EntityManager.GetKiBoBySourcePetUid(item.cardUid);
			if (kiBoBySourcePetUid == null || !kiBoBySourcePetUid.GetEntity<KiBoEntity>().data.kiBoCardProperty.canEnterBattle || (ekiBoSelectCostType == KiboCardSelect.EKIBoSelectCostType.MeetCost && (float)GetCurCost() < item.cost))
			{
				continue;
			}
			switch (ekiBoTypeSelectType)
			{
			case KiboCardSelect.EKIBoTypeSelectType.Restraint:
			{
				List<int> element = TDBaseTable<TDPetTable, TDPet, int>.GetData(item.id).element;
				if (element == null || element.Count == 0)
				{
					return;
				}
				int elementType = element.get_Item(0);
				KiBoVersusUtility.EElementSingleRestraintType kiBoRestraintType = KiBoVersusUtility.GetKiBoRestraintType(entityElementType, elementType);
				switch (kiBoRestraintType)
				{
				case KiBoVersusUtility.EElementSingleRestraintType.RestraintAll:
					list.Add(item);
					break;
				case KiBoVersusUtility.EElementSingleRestraintType.RestraintSingle:
					list2.Add(item);
					break;
				default:
					if (element.Count == 1)
					{
						switch (kiBoRestraintType)
						{
						case KiBoVersusUtility.EElementSingleRestraintType.NoneRestraint:
							list3.Add(item);
							break;
						case KiBoVersusUtility.EElementSingleRestraintType.BeRestraint:
							list4.Add(item);
							break;
						}
					}
					else if (KiBoVersusUtility.IsNoneRestraint(entityElementType, element))
					{
						list3.Add(item);
					}
					else
					{
						list4.Add(item);
					}
					break;
				}
				break;
			}
			case KiboCardSelect.EKIBoTypeSelectType.UnRestraint:
				kiBoList.Add(item);
				break;
			}
		}
		if (ekiBoTypeSelectType == KiboCardSelect.EKIBoTypeSelectType.Restraint)
		{
			if (list.Count > 0)
			{
				kiBoList.AddRange(list);
			}
			else if (list2.Count > 0)
			{
				kiBoList.AddRange(list2);
			}
			else if (list3.Count > 0)
			{
				kiBoList.AddRange(list3);
			}
			else if (list4.Count > 0)
			{
				kiBoList.AddRange(list4);
			}
		}
		list.Clear();
		list2.Clear();
		list3.Clear();
		list4.Clear();
		ListPool<AliveProperty.KiBoInfo>.Release(list);
		ListPool<AliveProperty.KiBoInfo>.Release(list2);
		ListPool<AliveProperty.KiBoInfo>.Release(list3);
		ListPool<AliveProperty.KiBoInfo>.Release(list4);
		if (flag)
		{
			fitKiBoInfos.Clear();
			ListPool<AliveProperty.KiBoInfo>.Release(fitKiBoInfos);
		}
	}

	public void GetKiBoUnSummonedList(List<AliveProperty.KiBoInfo> kiBoList, ECampType campType, List<AliveProperty.KiBoInfo> fitKiBoInfos = null, bool isZeroUnsummonedFail = false)
	{
		bool flag = false;
		if (fitKiBoInfos == null)
		{
			flag = true;
			fitKiBoInfos = ListPool<AliveProperty.KiBoInfo>.Get();
			fitKiBoInfos.AddRange(currentKiBoCardList);
		}
		List<EntityHandle> list = ListPool<EntityHandle>.Get();
		EntityManager.GetKiBoList(LockUtility.GetTargetCampType(campType, ETargetType.Ally), list, filterCard: true);
		try
		{
			HashSet<int> hashSet = new HashSet<int>(list.Count);
			foreach (EntityHandle item in list)
			{
				hashSet.Add(item.entity.data.configId);
			}
			foreach (AliveProperty.KiBoInfo fitKiBoInfo in fitKiBoInfos)
			{
				EntityHandle kiBoBySourcePetUid = EntityManager.GetKiBoBySourcePetUid(fitKiBoInfo.cardUid);
				if (kiBoBySourcePetUid != null && kiBoBySourcePetUid.GetEntity<KiBoEntity>().data.kiBoCardProperty.canEnterBattle && !hashSet.Contains(fitKiBoInfo.id))
				{
					kiBoList.Add(fitKiBoInfo);
				}
			}
			if (kiBoList.Count != 0 || isZeroUnsummonedFail || list.Count <= 0)
			{
				return;
			}
			list.Sort((EntityHandle x, EntityHandle y) => Mathf.FloorToInt(x.GetEntity<AliveEntity>().data.aliveProperty.hp - y.GetEntity<AliveEntity>().data.aliveProperty.hp));
			EntityHandle entityHandle = list.get_Item(0);
			foreach (AliveProperty.KiBoInfo fitKiBoInfo2 in fitKiBoInfos)
			{
				if (fitKiBoInfo2.id == entityHandle.GetEntity<AliveEntity>().data.configId)
				{
					kiBoList.Add(fitKiBoInfo2);
					break;
				}
			}
		}
		finally
		{
			ListPool<EntityHandle>.Release(list);
			if (flag)
			{
				fitKiBoInfos.Clear();
				ListPool<AliveProperty.KiBoInfo>.Release(fitKiBoInfos);
			}
		}
	}

	private void AddKiboCard(int index)
	{
		for (int i = 0; i < currentKiBoList.Count; i++)
		{
			AliveProperty.KiBoInfo item = currentKiBoList.get_Item(i);
			if (item.index == index)
			{
				currentKiBoList.RemoveAt(i);
				currentKiBoCardList.Add(item);
				break;
			}
		}
	}

	private void RemoveKibo(int index)
	{
		for (int i = 0; i < currentKiBoList.Count; i++)
		{
			if (currentKiBoList.get_Item(i).index == index)
			{
				currentKiBoList.RemoveAt(i);
				break;
			}
		}
	}

	private void RemoveKiBoCard(int index)
	{
		for (int i = 0; i < currentKiBoCardList.Count; i++)
		{
			AliveProperty.KiBoInfo item = currentKiBoCardList.get_Item(i);
			if (item.index == index)
			{
				currentKiBoCardList.RemoveAt(i);
				currentKiBoList.Add(item);
				break;
			}
		}
	}

	public ECostCheckState CheckCostState(int index)
	{
		AliveProperty.KiBoInfo kiBoInfo = default;
		for (int i = 0; i < currentKiBoCardList.Count; i++)
		{
			kiBoInfo = currentKiBoCardList.get_Item(i);
			if (kiBoInfo.index == index)
			{
				if (!((float)GetCurCost() >= kiBoInfo.cost))
				{
					return ECostCheckState.NotEnough;
				}
				return ECostCheckState.Enough;
			}
		}
		List<string> list = new List<string>(currentKiBoCardList.Count);
		for (int j = 0; j < currentKiBoCardList.Count; j++)
		{
			AliveProperty.KiBoInfo kiBoInfo2 = currentKiBoCardList.get_Item(j);
			list.Add($"index={kiBoInfo2.index},id={kiBoInfo2.id},cardUid={kiBoInfo2.cardUid}");
		}
		return ECostCheckState.CardNotFound;
	}

	public bool CheckCostIsEnough(int index)
	{
		return CheckCostState(index) == ECostCheckState.Enough;
	}

	private void OnKiBoCardToBattle(BaseTriggerParams parameters)
	{
		if (parameters is KiboCardStateChangePrarams { source_pet_guid: var source_pet_guid } && cardUid2Index.TryGetValue(source_pet_guid, out var value))
		{
			RemoveKiBoCard(value);
		}
	}

	private void OnKiBoBackToCard(BaseTriggerParams parameters)
	{
		if (parameters is KiboCardStateChangePrarams { source_pet_guid: var source_pet_guid } && cardUid2Index.TryGetValue(source_pet_guid, out var value))
		{
			AddKiboCard(value);
		}
	}

	public void Clear()
	{
		currentKiBoCardList.Clear();
		currentKiBoList.Clear();
		cardUid2Index.Clear();
		EntityManager.entityDyingHandler.Remove(OnEntityDyingHandler);
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.KiBoCardToBattle, OnKiBoCardToBattle);
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.KiBoBackToCard, OnKiBoBackToCard);
	}

	private void OnEntityDyingHandler(EntityHandle obj)
	{
		KiBoEntity entity = obj.GetEntity<KiBoEntity>();
		if (entity != null && entity.IsValid() && entity.data.campType == campType)
		{
			ulong source_pet_guid = entity.data.source_pet_guid;
			if (cardUid2Index.TryGetValue(source_pet_guid, out var value))
			{
				RemoveKiBoCard(value);
				RemoveKibo(value);
			}
		}
	}
}
