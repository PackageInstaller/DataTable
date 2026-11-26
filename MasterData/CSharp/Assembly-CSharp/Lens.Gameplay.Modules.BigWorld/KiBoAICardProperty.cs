using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld.CanvasNodes;
using Lens.Gameplay.UI;
using Protocal.Cs;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.Modules.BigWorld;

[BlackList]
public class KiBoAICardProperty : BaseProperty
{
	public List<AliveProperty.KiBoInfo> currentKiBoCardList = new List<AliveProperty.KiBoInfo>(4);

	private Queue<AliveProperty.KiBoInfo> waitKiBoCardList = new Queue<AliveProperty.KiBoInfo>(4);

	private Dictionary<ulong, int> cardUid2Index = new Dictionary<ulong, int>(8);

	private Dictionary<ulong, Action<bool, EntityHandle>> m_waitSummon = new Dictionary<ulong, Action<bool, EntityHandle>>(8);

	public int summonCount { get; private set; }

	public override void OnReset()
	{
		currentKiBoCardList.Clear();
		waitKiBoCardList.Clear();
		cardUid2Index.Clear();
		m_waitSummon.Clear();
		summonCount = 0;
		base.OnReset();
	}

	public void GetKiBoList(List<AliveProperty.KiBoInfo> kiBoList, KiboCardSelect.EKIBoSelectCostType ekiBoSelectCostType, KiboCardSelect.EKIBoTypeSelectType ekiBoTypeSelectType, int entityElementType, List<AliveProperty.KiBoInfo> fitKiBoInfos = null)
	{
		bool flag = false;
		if (fitKiBoInfos == null)
		{
			flag = true;
			fitKiBoInfos = AzurCollectionPool<List<AliveProperty.KiBoInfo>, AliveProperty.KiBoInfo>.Get();
			for (int i = 0; i < currentKiBoCardList.Count; i++)
			{
				fitKiBoInfos.Add(currentKiBoCardList.get_Item(i));
			}
		}
		List<AliveProperty.KiBoInfo> list = AzurCollectionPool<List<AliveProperty.KiBoInfo>, AliveProperty.KiBoInfo>.Get();
		List<AliveProperty.KiBoInfo> list2 = AzurCollectionPool<List<AliveProperty.KiBoInfo>, AliveProperty.KiBoInfo>.Get();
		List<AliveProperty.KiBoInfo> list3 = AzurCollectionPool<List<AliveProperty.KiBoInfo>, AliveProperty.KiBoInfo>.Get();
		List<AliveProperty.KiBoInfo> list4 = AzurCollectionPool<List<AliveProperty.KiBoInfo>, AliveProperty.KiBoInfo>.Get();
		for (int j = 0; j < fitKiBoInfos.Count; j++)
		{
			AliveProperty.KiBoInfo item = fitKiBoInfos.get_Item(j);
			if (ekiBoSelectCostType == KiboCardSelect.EKIBoSelectCostType.MeetCost && aliveData.aliveProperty.cost < item.cost)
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
		AzurCollectionPool<List<AliveProperty.KiBoInfo>, AliveProperty.KiBoInfo>.Release(list);
		AzurCollectionPool<List<AliveProperty.KiBoInfo>, AliveProperty.KiBoInfo>.Release(list2);
		AzurCollectionPool<List<AliveProperty.KiBoInfo>, AliveProperty.KiBoInfo>.Release(list3);
		AzurCollectionPool<List<AliveProperty.KiBoInfo>, AliveProperty.KiBoInfo>.Release(list4);
		if (flag)
		{
			fitKiBoInfos.Clear();
			AzurCollectionPool<List<AliveProperty.KiBoInfo>, AliveProperty.KiBoInfo>.Release(fitKiBoInfos);
		}
	}

	public void GetKiBoUnSummonedList(List<AliveProperty.KiBoInfo> kiBoList, ECampType campType, List<AliveProperty.KiBoInfo> fitKiBoInfos = null, bool isZeroUnsummonedFail = false)
	{
		bool flag = false;
		if (fitKiBoInfos == null)
		{
			flag = true;
			fitKiBoInfos = AzurCollectionPool<List<AliveProperty.KiBoInfo>, AliveProperty.KiBoInfo>.Get();
			fitKiBoInfos.AddRange(currentKiBoCardList);
		}
		List<EntityHandle> list = AzurCollectionPool<List<EntityHandle>, EntityHandle>.Get();
		EntityManager.GetKiBoList(LockUtility.GetTargetCampType(campType, ETargetType.Ally), list);
		try
		{
			HashSet<int> hashSet = new HashSet<int>(list.Count);
			foreach (EntityHandle item in list)
			{
				hashSet.Add(item.entity.data.configId);
			}
			foreach (AliveProperty.KiBoInfo fitKiBoInfo in fitKiBoInfos)
			{
				if (!hashSet.Contains(fitKiBoInfo.id))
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
			AzurCollectionPool<List<EntityHandle>, EntityHandle>.Release(list);
			if (flag)
			{
				fitKiBoInfos.Clear();
				AzurCollectionPool<List<AliveProperty.KiBoInfo>, AliveProperty.KiBoInfo>.Release(fitKiBoInfos);
			}
		}
	}

	public bool CheckCostIsEnough(int index)
	{
		AliveProperty.KiBoInfo kiBoInfo = default;
		for (int i = 0; i < currentKiBoCardList.Count; i++)
		{
			kiBoInfo = currentKiBoCardList.get_Item(i);
			if (kiBoInfo.index == index)
			{
				return aliveData.aliveProperty.cost >= kiBoInfo.cost;
			}
		}
		return false;
	}

	public AliveProperty.KiBoInfo GetKiBoInfoBySourcePetGuid(ulong sourcePetGuid)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < currentKiBoCardList.Count; i++)
		{
			AliveProperty.KiBoInfo result = currentKiBoCardList.get_Item(i);
			if (result.cardUid == sourcePetGuid)
			{
				return result;
			}
		}
		Enumerator<AliveProperty.KiBoInfo> enumerator = waitKiBoCardList.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				AliveProperty.KiBoInfo current = enumerator.Current;
				if (current.cardUid == sourcePetGuid)
				{
					return current;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		return default;
	}

	public void OnSummonRsp(ulong sourcePetGuid, bool result, EntityHandle entityHandle)
	{
		summonCount++;
		AliveProperty.KiBoInfo kiBoInfoBySourcePetGuid = GetKiBoInfoBySourcePetGuid(sourcePetGuid);
		if (m_waitSummon.TryGetValue(kiBoInfoBySourcePetGuid.cardUid, out var value))
		{
			value?.Invoke(result, entityHandle);
			m_waitSummon.Remove(kiBoInfoBySourcePetGuid.cardUid);
		}
	}

	public void ReduceSummonCount()
	{
		summonCount--;
		if (summonCount < 0)
		{
			MJLog.LogError("NPC召唤数量出错");
		}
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

	public void SummonNestKiBo(int index, Vector3 pos, Quaternion rot, KiBoData replaceKiBo, Action<bool, EntityHandle> onComplete)
	{
		AliveProperty.KiBoInfo card = GetCard(index);
		if (m_waitSummon.ContainsKey(card.cardUid))
		{
			return;
		}
		if (!CheckCostIsEnough(index))
		{
			onComplete?.Invoke(arg1: false, null);
			return;
		}
		m_waitSummon.Add(card.cardUid, onComplete);
		NestCoopSummonReq nestCoopSummonReq = ProtoFactory.Get<NestCoopSummonReq>();
		nestCoopSummonReq.SetType(NestCoopSummonType.NcstNpc);
		nestCoopSummonReq.pos = pos.ToServerPos();
		nestCoopSummonReq.angle = (int)rot.eulerAngles.y;
		nestCoopSummonReq.SetSourcePetGuid(card.cardUid);
		nestCoopSummonReq.npcGuid = aliveData.UUID;
		if (replaceKiBo != null && replaceKiBo.source_pet_guid != card.cardUid)
		{
			nestCoopSummonReq.replaceGuid = replaceKiBo.UUID;
		}
	}

	public void RefreshKiBoInfo()
	{
		currentKiBoCardList.Clear();
		waitKiBoCardList.Clear();
		List<ulong> npcCardsByUid = StoreManager.GetStore<KiBoDuelStore>().GetNpcCardsByUid(aliveData.UUID);
		Dictionary<ulong, Lens.Gameplay.UI.PetData> npcPetsByNpcUId = StoreManager.GetStore<KiBoDuelStore>().GetNpcPetsByNpcUId(aliveData.UUID);
		if (npcCardsByUid == null || npcPetsByNpcUId == null)
		{
			return;
		}
		for (int i = 0; i < npcCardsByUid.Count; i++)
		{
			ulong num = npcCardsByUid.get_Item(i);
			if (npcPetsByNpcUId.TryGetValue(num, out var value) && cardUid2Index.TryGetValue(num, out var value2))
			{
				if (i < 4)
				{
					value.attrDict.TryGetValue(304, out var value3);
					currentKiBoCardList.Add(new AliveProperty.KiBoInfo
					{
						id = value.configId,
						level = value.lv,
						cost = value3.baseValue,
						index = value2,
						cardUid = num
					});
				}
				else
				{
					value.attrDict.TryGetValue(304, out var value4);
					waitKiBoCardList.Enqueue(new AliveProperty.KiBoInfo
					{
						id = value.configId,
						level = value.lv,
						cost = value4.baseValue,
						index = value2,
						cardUid = num
					});
				}
			}
		}
	}

	public void InitAIFriendKiBoCardList(ulong uuid)
	{
		if (StoreManager.GetStore<KiBoDuelStore>() == null)
		{
			return;
		}
		List<ulong> npcCardsByUid = StoreManager.GetStore<KiBoDuelStore>().GetNpcCardsByUid(uuid);
		Dictionary<ulong, Lens.Gameplay.UI.PetData> npcPetsByNpcUId = StoreManager.GetStore<KiBoDuelStore>().GetNpcPetsByNpcUId(uuid);
		if (npcCardsByUid == null || npcPetsByNpcUId == null)
		{
			return;
		}
		for (int i = 0; i < npcCardsByUid.Count; i++)
		{
			ulong num = npcCardsByUid.get_Item(i);
			if (npcPetsByNpcUId.TryGetValue(num, out var value))
			{
				cardUid2Index.Add(num, i);
				if (value.attrDict == null)
				{
					MJLog.LogError("下发NPC奇波卡牌列表属性为空,宠物id:{0}", value.configId);
				}
				else if (i < 4)
				{
					value.attrDict.TryGetValue(304, out var value2);
					currentKiBoCardList.Add(new AliveProperty.KiBoInfo
					{
						id = value.configId,
						level = value.lv,
						cost = value2.baseValue,
						index = i,
						cardUid = num
					});
				}
				else
				{
					value.attrDict.TryGetValue(304, out var value3);
					waitKiBoCardList.Enqueue(new AliveProperty.KiBoInfo
					{
						id = value.configId,
						level = value.lv,
						cost = value3.baseValue,
						index = i,
						cardUid = num
					});
				}
			}
		}
	}
}
