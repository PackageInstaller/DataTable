using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasNodes;
using Lens.Gameplay.Modules.BigWorld.KiboDuelSimulator;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoRingSimulatorCardGroup
{
	public List<AliveProperty.KiBoInfo> currentKiBoCardList = new List<AliveProperty.KiBoInfo>(8);

	private Dictionary<ulong, AliveProperty.KiBoInfo> cardUid2Index = new Dictionary<ulong, AliveProperty.KiBoInfo>(8);

	public ECampType campType { get; private set; }

	public KiBoRingSimulatorCardGroup(ECampType campType)
	{
		this.campType = campType;
	}

	private AliveProperty.KiBoInfo GetCard(int index)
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
		PlayerEntity playerEntity = null;
		if (campType == ECampType.Blue)
		{
			playerEntity = BattleManager.kiBoFieldEntity.GetEntity<KiBoFieldEntity>().data.bluePlayer.GetEntity<PlayerEntity>();
		}
		else if (campType == ECampType.Red)
		{
			playerEntity = BattleManager.kiBoFieldEntity.GetEntity<KiBoFieldEntity>().data.redPlayer.GetEntity<PlayerEntity>();
		}
		return (int)playerEntity.data.aliveProperty.cost;
	}

	public void ChangeCost(int cost)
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
		playerEntity.data.aliveProperty.ChangeCost(cost);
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
			if (!EntityManager.GetKiBoBySourcePetUid(item.cardUid).GetEntity<KiBoEntity>().data.kiBoCardProperty.canEnterBattle || (ekiBoSelectCostType == KiboCardSelect.EKIBoSelectCostType.MeetCost && (float)GetCurCost() < item.cost))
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
				if (EntityManager.GetKiBoBySourcePetUid(fitKiBoInfo.cardUid).GetEntity<KiBoEntity>().data.kiBoCardProperty.canEnterBattle && !hashSet.Contains(fitKiBoInfo.id))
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

	private void ReplaceCard(int replaceIndex, AliveProperty.KiBoInfo replaceKiBoInfo)
	{
		for (int i = 0; i < currentKiBoCardList.Count; i++)
		{
			if (currentKiBoCardList.get_Item(i).index == replaceIndex)
			{
				currentKiBoCardList.set_Item(i, replaceKiBoInfo);
			}
		}
	}

	private void RemoveKiBoCard(int index)
	{
		for (int i = 0; i < currentKiBoCardList.Count; i++)
		{
			if (currentKiBoCardList.get_Item(i).index == index)
			{
				currentKiBoCardList.RemoveAt(i);
			}
		}
	}

	public KiBoRingPlayerCardGroup.ECostCheckState CheckCostState(int index)
	{
		AliveProperty.KiBoInfo kiBoInfo = default;
		for (int i = 0; i < currentKiBoCardList.Count; i++)
		{
			kiBoInfo = currentKiBoCardList.get_Item(i);
			if (kiBoInfo.index == index)
			{
				if (!((float)GetCurCost() >= kiBoInfo.cost))
				{
					return KiBoRingPlayerCardGroup.ECostCheckState.NotEnough;
				}
				return KiBoRingPlayerCardGroup.ECostCheckState.Enough;
			}
		}
		return KiBoRingPlayerCardGroup.ECostCheckState.CardNotFound;
	}

	public bool CheckCostIsEnough(int index)
	{
		return CheckCostState(index) == KiBoRingPlayerCardGroup.ECostCheckState.Enough;
	}

	public bool SummonKiBo(int index, Vector3 pos, Quaternion rot, KiBoEntity replaceKiBo)
	{
		if (GetCurCost() <= 0)
		{
			return false;
		}
		AliveProperty.KiBoInfo card = GetCard(index);
		if (card.cost == 0f)
		{
			return false;
		}
		EntityHandle cardKiBo = KiboDuelSimulatorManager.instance.GetCardKiBo(campType, card.cardUid);
		if (cardKiBo == null || !cardKiBo.IsValid())
		{
			return false;
		}
		ChangeCost(-1);
		if (replaceKiBo != null)
		{
			replaceKiBo.BackToKiBoCard();
			ulong source_pet_guid = replaceKiBo.data.source_pet_guid;
			if (cardUid2Index.TryGetValue(source_pet_guid, out var value))
			{
				ReplaceCard(index, value);
			}
			AzurWorld.KiboDuelArenaMgr.SimulatorOnKiboChange(isSelf: false, add: false, replaceKiBo.data.source_pet_guid, replaceKiBo.data.entityId);
		}
		else
		{
			RemoveKiBoCard(index);
		}
		cardKiBo.GetEntity<KiBoEntity>().KiBoCardToBattle(new KiBoVersusBaseEntity.KiBoToBattleInfo
		{
			position = pos,
			rotation = rot
		});
		CommonValueTransmitArgs commonValueTransmitArgs = ClassManager.Get<CommonValueTransmitArgs>();
		commonValueTransmitArgs.SetInt(cardKiBo.entity.data.entityId);
		EntityManager.MainPlayer?.entity?.Transmit(ETransmitType.KiboRingSimulatorFadeIn, commonValueTransmitArgs);
		commonValueTransmitArgs.Free();
		AzurWorld.KiboDuelArenaMgr.SimulatorOnKiboChange(isSelf: false, add: true, card.cardUid, cardKiBo.GetEntity<KiBoEntity>().data.entityId);
		return true;
	}

	public void InitKiBoCardList(List<KiboSimulatorKiboData> enemyList)
	{
		currentKiBoCardList.Clear();
		cardUid2Index.Clear();
		int num = 0;
		foreach (KiboSimulatorKiboData enemy in enemyList)
		{
			AliveProperty.KiBoInfo kiBoInfo = new AliveProperty.KiBoInfo
			{
				id = enemy.kiboId,
				level = enemy.level,
				cost = 1f,
				index = num,
				cardUid = enemy.source_pet_guid
			};
			cardUid2Index.set_Item(enemy.source_pet_guid, kiBoInfo);
			num++;
			currentKiBoCardList.Add(kiBoInfo);
		}
		EntityManager.entityDyingHandler.Remove(OnEntityDyingHandler);
		EntityManager.entityDyingHandler.Add(OnEntityDyingHandler);
	}

	public void Clear()
	{
		currentKiBoCardList.Clear();
		cardUid2Index.Clear();
		EntityManager.entityDyingHandler.Remove(OnEntityDyingHandler);
	}

	private void OnEntityDyingHandler(EntityHandle obj)
	{
		KiBoEntity entity = obj.GetEntity<KiBoEntity>();
		if (entity != null && entity.IsValid() && entity.data.campType == campType)
		{
			ulong source_pet_guid = entity.data.source_pet_guid;
			if (cardUid2Index.TryGetValue(source_pet_guid, out var value))
			{
				RemoveKiBoCard(value.index);
			}
		}
	}
}
