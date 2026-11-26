using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Azur.Gameplay.World.Service;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasNodes;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.Modules.BigWorld.KiboDuelSimulator;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class AliveProperty : BaseProperty
{
	public struct CostChange
	{
		public float curCost;

		public float changeCost;

		public float maxCost;
	}

	public struct KiBoInfo
	{
		public int id;

		public int level;

		public float cost;

		public int index;

		public ulong cardUid;

		public static readonly KiBoInfo emptyKiBoInfo;
	}

	private struct LockHpData(int lowerPercent, int upperPercent, bool lockTotalHp)
	{
		public int lowerPercent = lowerPercent;

		public int upperPercent = upperPercent;

		public bool lockTotalHp = lockTotalHp;
	}

	public EventListHandler<CostChange> costChangeEvent;

	private EventListHandler<EAliveSpHpChangeType, int> m_hpSpChangeEvent;

	private EventListHandler m_ShieldChangeEvent;

	public EventListHandler<TSpElementParams.ERecoverTagType, float, float> spChangeEvent;

	private float m_hp;

	private float m_sp;

	private float m_weaknessPoint;

	private float m_preBreakThresholdPercent;

	public int RescueVal;

	private float lastShieldInterruptLevel;

	private bool m_lockBreakWeakPoint;

	private bool m_forceBreak;

	private const int DynamicToughnessRatioBase = 10000;

	private bool m_dynamicToughnessEnabled;

	private int m_breakCount;

	private Dictionary<int, int> m_dynamicToughnessSteps;

	private int m_dynamicToughnessMaxBreakCount;

	private float m_dynamicToughnessAppliedRate;

	private float m_cost;

	public bool hasEngageRootmotion;

	public bool hasRunRootmotion;

	private float m_totalDamageIndexValue;

	private Dictionary<int, DamageIndex> m_damageIndexMap = new Dictionary<int, DamageIndex>();

	private readonly Dictionary<int, LockHpData> m_lockHpDataDic = new Dictionary<int, LockHpData>();

	private int m_lockHpDataId = 1;

	private Dictionary<int, BattlePropertyData> battlePropertyDic { get; set; }

	public bool dynamicToughnessEnabled => m_dynamicToughnessEnabled;

	public int breakCount => m_breakCount;

	public int lookupBreakCount
	{
		get
		{
			if (m_breakCount <= m_dynamicToughnessMaxBreakCount)
			{
				return m_breakCount;
			}
			return m_dynamicToughnessMaxBreakCount;
		}
	}

	public int skillMinCdPer { get; private set; }

	public bool isLocalLogic { get; private set; }

	public List<ShieldData> shieldOutputValueList { get; private set; }

	public List<ShieldData> shieldHitValueList { get; private set; }

	public float hp => m_hp;

	public float lastHp { get; private set; }

	public int hpIndex { get; private set; }

	public int hpCount { get; private set; }

	public float LocalHp => hp + m_totalDamageIndexValue;

	public float TotalHp => aliveData.GetTotalHp();

	public float OverHeal { get; private set; }

	public int luaHp => Mathf.FloorToInt(m_hp);

	public int luaMaxHp => Mathf.FloorToInt(maxHp);

	public int luaSp => Mathf.FloorToInt(m_sp);

	public int luaMaxSp => Mathf.FloorToInt(maxSp);

	public int luaShieldOutputCount => shieldOutputValueList.Count;

	public int luaShieldHitCount => shieldHitValueList.Count;

	public int luaShieldOutputHp
	{
		get
		{
			int num = 0;
			foreach (ShieldData shieldOutputValue in shieldOutputValueList)
			{
				num += shieldOutputValue.shieldHp;
			}
			return num;
		}
	}

	public int luaShieldHitHp
	{
		get
		{
			int num = 0;
			foreach (ShieldData shieldHitValue in shieldHitValueList)
			{
				num += shieldHitValue.shieldHp;
			}
			return num;
		}
	}

	public float maxHp => GetBattlePropertyCurrentValue(5);

	public float totalMaxHp => aliveData.GetTotalMaxHp();

	public float hpPercent
	{
		get
		{
			if ((double)Mathf.Abs(maxHp) < 1E-05)
			{
				return 0f;
			}
			return hp / maxHp;
		}
	}

	public float weaknessPoint => m_weaknessPoint;

	public float weaknessPointMax => GetBattlePropertyCurrentValue(201, isRatio: true);

	public float preBreakThreshold => m_preBreakThresholdPercent * weaknessPointMax;

	public float breakDmgUp => GetBattlePropertyCurrentValue(221, isRatio: true);

	public float sp => m_sp;

	public float maxSp => GetBattlePropertyCurrentValue(6, isRatio: true);

	public float moveSpeed => GetBattlePropertyCurrentValue(35, isRatio: true);

	public float fastRunSpeedFactor => GetBattlePropertyCurrentValue(36, isRatio: true);

	public float SpeedReviseRatio
	{
		get
		{
			float battlePropertyCurrentValue = GetBattlePropertyCurrentValue(45, isRatio: true);
			return 1f + battlePropertyCurrentValue;
		}
	}

	public float runBattleSpeed
	{
		get
		{
			if (GetBattlePropertyCurrentValue(37) == -1f)
			{
				return -1f;
			}
			return GetBattlePropertyCurrentValue(37, isRatio: true);
		}
	}

	public float walkBattleSpeed
	{
		get
		{
			if (GetBattlePropertyCurrentValue(41) == -1f)
			{
				return -1f;
			}
			return GetBattlePropertyCurrentValue(41, isRatio: true);
		}
	}

	public float runWorldSpeed
	{
		get
		{
			if (GetBattlePropertyCurrentValue(42) == -1f)
			{
				return -1f;
			}
			return GetBattlePropertyCurrentValue(42, isRatio: true);
		}
	}

	public float walkWorldSpeed
	{
		get
		{
			if (GetBattlePropertyCurrentValue(35) == -1f)
			{
				return -1f;
			}
			return GetBattlePropertyCurrentValue(35, isRatio: true);
		}
	}

	public float engageSpeed
	{
		get
		{
			if (GetBattlePropertyCurrentValue(38) == -1f)
			{
				return -1f;
			}
			return GetBattlePropertyCurrentValue(38, isRatio: true);
		}
	}

	public float runSpeedReviseRatio => GetBattlePropertyCurrentValue(46, isRatio: true);

	public float flySpeedReviseRatio => GetBattlePropertyCurrentValue(47, isRatio: true);

	public float swimSpeedReviseRatio => GetBattlePropertyCurrentValue(48, isRatio: true);

	public float diveSpeedReviseRatio => GetBattlePropertyCurrentValue(49, isRatio: true);

	public bool lockBreakWeakPoint => m_lockBreakWeakPoint;

	public bool forceBreak => m_forceBreak;

	public float mass => GetBattlePropertyCurrentValue(34);

	public float cost => m_cost;

	public float maxCost => GetBattlePropertyCurrentValue(305);

	public List<KiBoInfo> currentKiBoCardList { get; private set; }

	public Queue<KiBoInfo> waitKiBoCardList { get; private set; }

	public int lockHpPercent { get; private set; }

	public int lockHpFullPercent { get; private set; } = 10000;

	public int lockTotalHpPercent { get; private set; }

	public int lockBreakPercent { get; set; }

	public int lockSpPercent { get; set; }

	public void RegisterShieldChangeEvent(Action _action)
	{
		m_ShieldChangeEvent?.Add(_action);
	}

	public void RemoveShieldChangeEvent(Action _action)
	{
		m_ShieldChangeEvent?.Remove(_action);
	}

	public void RegisterSpHpChangeEvent(Action<EAliveSpHpChangeType, int> _action)
	{
		m_hpSpChangeEvent?.Add(_action);
	}

	public void RemoveSpHpChangeEvent(Action<EAliveSpHpChangeType, int> _action)
	{
		m_hpSpChangeEvent?.Remove(_action);
	}

	public void SetSkillMinCdPer(int minCdPer)
	{
		skillMinCdPer = minCdPer;
	}

	public void SetIsLocalLogic(bool flag)
	{
		isLocalLogic = flag;
	}

	public void SetHpCount(int _hpCount)
	{
		hpCount = _hpCount;
	}

	public void SetHpIndex(int _hpIndex)
	{
		hpIndex = _hpIndex;
	}

	public void SetOverHeal(float overHeal)
	{
		OverHeal = overHeal;
	}

	public void InitCost()
	{
		m_cost = GetBattlePropertyCurrentValue(307);
	}

	public void SetCost(int _cost)
	{
		m_cost = _cost;
	}

	public void GetKiBoList(List<KiBoInfo> kiBoList, KiboCardSelect.EKIBoSelectCostType ekiBoSelectCostType, KiboCardSelect.EKIBoTypeSelectType ekiBoTypeSelectType, int entityElementType, List<KiBoInfo> fitKiBoInfos = null)
	{
		bool flag = false;
		if (fitKiBoInfos == null)
		{
			flag = true;
			fitKiBoInfos = AzurCollectionPool<List<KiBoInfo>, KiBoInfo>.Get();
			for (int i = 0; i < currentKiBoCardList.Count; i++)
			{
				fitKiBoInfos.Add(currentKiBoCardList.get_Item(i));
			}
		}
		List<KiBoInfo> list = AzurCollectionPool<List<KiBoInfo>, KiBoInfo>.Get();
		List<KiBoInfo> list2 = AzurCollectionPool<List<KiBoInfo>, KiBoInfo>.Get();
		List<KiBoInfo> list3 = AzurCollectionPool<List<KiBoInfo>, KiBoInfo>.Get();
		List<KiBoInfo> list4 = AzurCollectionPool<List<KiBoInfo>, KiBoInfo>.Get();
		for (int j = 0; j < fitKiBoInfos.Count; j++)
		{
			KiBoInfo item = fitKiBoInfos.get_Item(j);
			if (ekiBoSelectCostType == KiboCardSelect.EKIBoSelectCostType.MeetCost && cost < item.cost)
			{
				continue;
			}
			switch (ekiBoTypeSelectType)
			{
			case KiboCardSelect.EKIBoTypeSelectType.Restraint:
			{
				List<int> element = TDBaseTable<TDPetTable, TDPet, int>.GetData(item.id).element;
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
		AzurCollectionPool<List<KiBoInfo>, KiBoInfo>.Release(list);
		AzurCollectionPool<List<KiBoInfo>, KiBoInfo>.Release(list2);
		AzurCollectionPool<List<KiBoInfo>, KiBoInfo>.Release(list3);
		AzurCollectionPool<List<KiBoInfo>, KiBoInfo>.Release(list4);
		if (flag)
		{
			fitKiBoInfos.Clear();
			AzurCollectionPool<List<KiBoInfo>, KiBoInfo>.Release(fitKiBoInfos);
		}
	}

	public void GetKiBoUnsmmonedList(List<KiBoInfo> kiBoList, ECampType campType, List<KiBoInfo> fitKiBoInfos = null, bool isZeroUnsummonedFail = false)
	{
		bool flag = false;
		if (fitKiBoInfos == null)
		{
			flag = true;
			fitKiBoInfos = AzurCollectionPool<List<KiBoInfo>, KiBoInfo>.Get();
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
			foreach (KiBoInfo fitKiBoInfo in fitKiBoInfos)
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
			foreach (KiBoInfo fitKiBoInfo2 in fitKiBoInfos)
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
				AzurCollectionPool<List<KiBoInfo>, KiBoInfo>.Release(fitKiBoInfos);
			}
		}
	}

	public bool RequestKiBoCost(int index, bool isCost = false)
	{
		KiBoInfo emptyKiBoInfo = KiBoInfo.emptyKiBoInfo;
		if (waitKiBoCardList.Count <= 0)
		{
			return false;
		}
		for (int i = 0; i < currentKiBoCardList.Count; i++)
		{
			emptyKiBoInfo = currentKiBoCardList.get_Item(i);
			if (emptyKiBoInfo.index == index)
			{
				if (!isCost)
				{
					return m_cost >= emptyKiBoInfo.cost;
				}
				if (m_cost >= emptyKiBoInfo.cost)
				{
					ChangeCost(0f - emptyKiBoInfo.cost);
					KiBoInfo kiBoInfo = emptyKiBoInfo;
					KiBoInfo value = waitKiBoCardList.Dequeue();
					currentKiBoCardList.set_Item(i, value);
					waitKiBoCardList.Enqueue(kiBoInfo);
					return true;
				}
			}
		}
		return false;
	}

	public void InitKiBoCardList(KiboDuelSceneData data)
	{
		List<int> list = data.GetEnemy();
		if (Macro.IsKiboDuelSimulator)
		{
			list = KiboDuelSimulatorManager.instance.kiboDuelTeam.enemyData.GetKiboFakeTdList();
		}
		List<KiBoInfo> list2 = AzurCollectionPool<List<KiBoInfo>, KiBoInfo>.Get();
		int num = 0;
		int recommondLevel = data.GetRecommondLevel();
		foreach (int item2 in list)
		{
			TDPet data2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(item2);
			if (data2 == null)
			{
				continue;
			}
			TDTemplateValue data3 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(data2.propertyId);
			if (data3 == null)
			{
				continue;
			}
			Dictionary<int, float> baseAttribute = data3.GetBaseAttribute();
			TDTemplateValue data4 = TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(TDGameExtend.intVal(TDGameTable.GetData("PETGROW_ID")) + recommondLevel);
			if (!(data4 == null))
			{
				Dictionary<int, float> baseAttribute2 = data4.GetBaseAttribute();
				if (baseAttribute.TryGetValue(304, out var value) && baseAttribute2.TryGetValue(304, out var value2))
				{
					float num2 = value * value2;
					TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(304);
					KiBoInfo item = new KiBoInfo
					{
						id = item2,
						level = recommondLevel,
						cost = num2,
						index = num,
						cardUid = (ulong)num
					};
					num++;
					list2.Add(item);
				}
			}
		}
		currentKiBoCardList.Clear();
		waitKiBoCardList.Clear();
		for (int i = 0; i < Mathf.Min(4, list2.Count); i++)
		{
			currentKiBoCardList.Add(list2.get_Item(i));
		}
		for (int j = 0; j < Mathf.Min(4, list2.Count - 4); j++)
		{
			waitKiBoCardList.Enqueue(list2.get_Item(j + 4));
		}
		AzurCollectionPool<List<KiBoInfo>, KiBoInfo>.Release(list2);
	}

	public float ChangeCost(float changeCost)
	{
		float num = m_cost + changeCost;
		if (num < 0f)
		{
			return 0f;
		}
		num = Mathf.Clamp(num, 0f, maxCost);
		changeCost = num - m_cost;
		m_cost = num;
		CostChange value = new CostChange
		{
			curCost = cost,
			maxCost = maxCost,
			changeCost = changeCost
		};
		costChangeEvent?.Invoke(value);
		return changeCost;
	}

	public AliveProperty()
	{
		m_hpSpChangeEvent = new EventListHandler<EAliveSpHpChangeType, int>();
		m_ShieldChangeEvent = new EventListHandler();
		costChangeEvent = new EventListHandler<CostChange>();
		spChangeEvent = new EventListHandler<TSpElementParams.ERecoverTagType, float, float>();
		battlePropertyDic = new Dictionary<int, BattlePropertyData>(50);
		shieldHitValueList = new List<ShieldData>(1);
		shieldOutputValueList = new List<ShieldData>(1);
		currentKiBoCardList = new List<KiBoInfo>(4);
		waitKiBoCardList = new Queue<KiBoInfo>(4);
	}

	internal void ConfigureDynamicToughness(bool enabled, Dictionary<int, int> nmax)
	{
		if (m_dynamicToughnessAppliedRate != 0f)
		{
			SetDynamicToughnessRate(0);
		}
		m_dynamicToughnessEnabled = false;
		m_breakCount = 0;
		m_dynamicToughnessMaxBreakCount = 0;
		m_dynamicToughnessSteps?.Clear();
		if ((AzurWorld.proxyCenter != null && AzurWorld.proxyCenter.curWorldType == EWorldType.World) || !enabled || nmax == null || nmax.Count == 0)
		{
			SetDynamicToughnessRate(0);
			return;
		}
		if (m_dynamicToughnessSteps == null)
		{
			m_dynamicToughnessSteps = new Dictionary<int, int>(nmax.Count);
		}
		foreach (KeyValuePair<int, int> item in nmax)
		{
			if (item.Key > 0)
			{
				m_dynamicToughnessSteps.set_Item(item.Key, item.Value);
				if (item.Key > m_dynamicToughnessMaxBreakCount)
				{
					m_dynamicToughnessMaxBreakCount = item.Key;
				}
			}
		}
		if (m_dynamicToughnessSteps.Count == 0)
		{
			SetDynamicToughnessRate(0);
		}
		else
		{
			m_dynamicToughnessEnabled = true;
		}
	}

	internal void IncreaseDynamicToughness()
	{
		if (m_dynamicToughnessEnabled)
		{
			if (m_breakCount < int.MaxValue)
			{
				m_breakCount++;
			}
			ApplyDynamicToughnessByBreakCount();
		}
	}

	internal void RecoverDynamicToughnessBreakCount(uint breakCount)
	{
		if (m_dynamicToughnessEnabled)
		{
			m_breakCount = (int)((breakCount > int.MaxValue) ? int.MaxValue : breakCount);
			ApplyDynamicToughnessByBreakCount();
		}
	}

	private void ApplyDynamicToughnessByBreakCount()
	{
		int num = 0;
		int dynamicToughnessRate = 0;
		foreach (KeyValuePair<int, int> dynamicToughnessStep in m_dynamicToughnessSteps)
		{
			if (dynamicToughnessStep.Key <= lookupBreakCount && dynamicToughnessStep.Key > num)
			{
				num = dynamicToughnessStep.Key;
				dynamicToughnessRate = dynamicToughnessStep.Value;
			}
		}
		SetDynamicToughnessRate(dynamicToughnessRate);
	}

	internal void ResetDynamicToughness()
	{
		m_breakCount = 0;
		SetDynamicToughnessRate(0);
	}

	private void SetDynamicToughnessRate(int rate)
	{
		BattlePropertyData battlePropertyData = GetBattlePropertyData(201);
		if (battlePropertyData == null)
		{
			m_dynamicToughnessAppliedRate = 0f;
			return;
		}
		float value = battlePropertyData.dynamicChangePercentValue.GetValue(0);
		float num = (float)rate / 10000f;
		float num2 = value - m_dynamicToughnessAppliedRate;
		battlePropertyData.SetDynamicChangePercent(num2 + num, 0);
		m_dynamicToughnessAppliedRate = num;
	}

	private static int ShieldDataComparer(ShieldData a, ShieldData b)
	{
		int num = a.endTime.CompareTo(b.endTime);
		if (num != 0)
		{
			return num;
		}
		num = a.elementId.CompareTo(b.elementId);
		if (num != 0)
		{
			return num;
		}
		return a.id.CompareTo(b.id);
	}

	public ShieldData GetHitShield(int id)
	{
		for (int i = 0; i < shieldHitValueList.Count; i++)
		{
			if (shieldHitValueList.get_Item(i).id == id)
			{
				return shieldHitValueList.get_Item(i);
			}
		}
		return null;
	}

	public void AddShield(ShieldData shield)
	{
		if (shield.calculateType == 0)
		{
			int num = 0;
			for (int i = 0; i < shieldOutputValueList.Count; i++)
			{
				if (shieldOutputValueList.get_Item(i).elementId == shield.elementId)
				{
					shieldOutputValueList.get_Item(i).endTime = shield.endTime;
					num++;
				}
			}
			if (shield.maxNum > 0 && num >= shield.maxNum)
			{
				ShieldData shieldData = null;
				for (int j = 0; j < shieldOutputValueList.Count; j++)
				{
					if (shieldOutputValueList.get_Item(j).elementId == shield.elementId && (shieldData == null || shieldOutputValueList.get_Item(j).id < shieldData.id))
					{
						shieldData = shieldOutputValueList.get_Item(j);
					}
				}
				if (shieldData != null)
				{
					shieldOutputValueList.Remove(shieldData);
				}
			}
			shieldOutputValueList.Add(shield);
			shieldOutputValueList.Sort(ShieldDataComparer);
			shield.onShieldHpChanged = () =>
			{
				m_ShieldChangeEvent?.Invoke();
			};
			m_ShieldChangeEvent?.Invoke();
		}
		else
		{
			int num2 = 0;
			for (int num3 = 0; num3 < shieldHitValueList.Count; num3++)
			{
				if (shieldHitValueList.get_Item(num3).elementId == shield.elementId)
				{
					shieldHitValueList.get_Item(num3).endTime = shield.endTime;
					num2++;
				}
			}
			if (shield.maxNum > 0 && num2 >= shield.maxNum)
			{
				ShieldData shieldData2 = null;
				for (int num4 = 0; num4 < shieldHitValueList.Count; num4++)
				{
					if (shieldHitValueList.get_Item(num4).elementId == shield.elementId && (shieldData2 == null || shieldHitValueList.get_Item(num4).id < shieldData2.id))
					{
						shieldData2 = shieldHitValueList.get_Item(num4);
					}
				}
				if (shieldData2 != null)
				{
					shieldHitValueList.Remove(shieldData2);
				}
			}
			shieldHitValueList.Add(shield);
			shieldHitValueList.Sort(ShieldDataComparer);
			shield.onShieldHpChanged = () =>
			{
				m_ShieldChangeEvent?.Invoke();
			};
			m_ShieldChangeEvent?.Invoke();
		}
		UpdateShieldInterruptLevel();
	}

	public void RefreshSheild(ShieldData shield)
	{
		if (shield.calculateType == 0)
		{
			for (int i = 0; i < shieldOutputValueList.Count; i++)
			{
				if (shieldOutputValueList.get_Item(i).elementId == shield.elementId)
				{
					shieldOutputValueList.get_Item(i).endTime = shield.endTime;
				}
			}
			shieldOutputValueList.Sort(ShieldDataComparer);
			return;
		}
		for (int j = 0; j < shieldHitValueList.Count; j++)
		{
			if (shieldHitValueList.get_Item(j).elementId == shield.elementId)
			{
				shieldHitValueList.get_Item(j).endTime = shield.endTime;
			}
		}
		shieldHitValueList.Sort(ShieldDataComparer);
	}

	public int GetShieldHP(int elementId)
	{
		int num = 0;
		for (int i = 0; i < shieldOutputValueList.Count; i++)
		{
			if (shieldOutputValueList.get_Item(i).elementId == elementId)
			{
				num += shieldOutputValueList.get_Item(i).shieldHp;
			}
		}
		if (num <= 0)
		{
			return 0;
		}
		return num;
	}

	public int GetShieldMaxHp(int elementId)
	{
		int num = 0;
		for (int i = 0; i < shieldOutputValueList.Count; i++)
		{
			if (shieldOutputValueList.get_Item(i).elementId == elementId)
			{
				num += shieldOutputValueList.get_Item(i).shieldMaxHp;
			}
		}
		if (num <= 0)
		{
			return 0;
		}
		return num;
	}

	public ShieldData GetDamageShield(int id)
	{
		for (int i = 0; i < shieldOutputValueList.Count; i++)
		{
			if (shieldOutputValueList.get_Item(i).id == id)
			{
				return shieldOutputValueList.get_Item(i);
			}
		}
		return null;
	}

	public void RemoveHitShield(int id)
	{
		for (int i = 0; i < shieldHitValueList.Count; i++)
		{
			if (shieldHitValueList.get_Item(i).id == id)
			{
				ClassManager.Free(shieldHitValueList.get_Item(i));
				shieldHitValueList.RemoveAt(i);
				UpdateShieldInterruptLevel();
				break;
			}
		}
		m_ShieldChangeEvent?.Invoke();
	}

	public void RemoveDamageShield(int id)
	{
		for (int i = 0; i < shieldOutputValueList.Count; i++)
		{
			if (shieldOutputValueList.get_Item(i).id == id)
			{
				ClassManager.Free(shieldOutputValueList.get_Item(i));
				shieldOutputValueList.RemoveAt(i);
				UpdateShieldInterruptLevel();
				break;
			}
		}
		m_ShieldChangeEvent?.Invoke();
	}

	public bool SetWeaknessPoint(float v, bool force = false)
	{
		float num = m_weaknessPoint;
		v = Mathf.Max(0f, v);
		float battlePropertyCurrentValue = GetBattlePropertyCurrentValue(201);
		v = Mathf.Min(v, battlePropertyCurrentValue);
		if (!force && lockBreakPercent > 0 && v < m_weaknessPoint)
		{
			float num2 = (float)lockBreakPercent / 10000f * battlePropertyCurrentValue;
			if (v > num2)
			{
				m_weaknessPoint = v;
			}
			else if (m_weaknessPoint > num2)
			{
				m_weaknessPoint = num2;
			}
		}
		else
		{
			m_weaknessPoint = v;
		}
		if (m_forceBreak && m_weaknessPoint > preBreakThreshold)
		{
			m_forceBreak = false;
		}
		return m_weaknessPoint != num;
	}

	public void SetForceBreak(bool forceBreak)
	{
		m_forceBreak = forceBreak;
	}

	public void SetLockBreakWeakPoint(bool lockBreakWeakPoint)
	{
		m_lockBreakWeakPoint = lockBreakWeakPoint;
	}

	public void SetPreBreakThresholdPercent(float v)
	{
		v = Mathf.Max(0f, v);
		m_preBreakThresholdPercent = v;
	}

	public void AddDamageIndex(DamageIndex damageIndex)
	{
		m_damageIndexMap.Add(damageIndex.index, damageIndex);
		m_totalDamageIndexValue += damageIndex.changedHp;
	}

	public bool RemoveDamageIndex(HurtInfo hurtInfo, out DamageIndex damageIndex)
	{
		int dmgIncId = (int)hurtInfo.dmgIncId;
		damageIndex = default;
		if (m_damageIndexMap.TryGetValue(dmgIncId, out damageIndex))
		{
			m_totalDamageIndexValue -= damageIndex.changedHp;
			m_damageIndexMap.Remove(dmgIncId);
			return true;
		}
		return false;
	}

	public void ClearDamageIndexes()
	{
		m_damageIndexMap.Clear();
		m_totalDamageIndexValue = 0f;
	}

	public void SetHp(float value, bool fromServer = false)
	{
		_ = aliveData;
		if (!fromServer && !Macro.IsBattleSimulator && !isLocalLogic)
		{
			return;
		}
		bool flag = false;
		value = Mathf.Max(0f, value);
		if (value != m_hp)
		{
			lastHp = m_hp;
			flag = true;
		}
		m_hp = value;
		if (flag)
		{
			float f = m_hp - lastHp;
			m_hpSpChangeEvent?.Invoke(EAliveSpHpChangeType.HpChange, Mathf.FloorToInt(f));
			if (entityHandle != null)
			{
				SkillUtility.InvokeTriggerElementHandle(entityHandle, entityHandle, null, EElementTriggerEventType.OnHpChange);
			}
		}
	}

	public void SetSp(float value, bool fromServer = false)
	{
		bool flag = Macro.IsBattleSimulator || Macro.IsKiboDuelSimulator || Macro.IsKiboDuelSimulator;
		if (!fromServer && !flag)
		{
			return;
		}
		float f = m_sp;
		if (lockSpPercent > 0 && value > m_sp)
		{
			int num = Mathf.CeilToInt((float)lockSpPercent / 10000f * maxSp);
			if (m_sp <= (float)num)
			{
				if (value >= (float)num)
				{
					m_sp = num;
				}
				else
				{
					m_sp = value;
				}
			}
		}
		else
		{
			m_sp = value;
		}
		int num2 = Mathf.FloorToInt(m_sp);
		int num3 = Mathf.FloorToInt(f);
		bool flag2 = num2 != num3;
		int parameter = num2 - num3;
		if (!flag2)
		{
			return;
		}
		m_hpSpChangeEvent?.Invoke(EAliveSpHpChangeType.SpChange, parameter);
		if (aliveData != null)
		{
			EEntityType entityType = aliveData.entityType;
			if (sp == maxSp && (entityType == EEntityType.Pet || entityType == EEntityType.KiBo || entityType == EEntityType.KiBoBoss))
			{
				SkillUtility.InvokeTriggerElementHandle(entityHandle, entityHandle, null, EElementTriggerEventType.OnSpFull);
			}
		}
	}

	public float GetBattlePropertyCurrentValue(int id, bool isRatio = false, List<int> tags = null)
	{
		battlePropertyDic.TryGetValue(id, out var value);
		if (value == null)
		{
			return 0f;
		}
		float num = value.GetPropertyValue(isRatio, tags);
		if (id == 5)
		{
			num = (int)num;
		}
		return num;
	}

	public BattlePropertyData GetBattlePropertyData(int id)
	{
		battlePropertyDic.TryGetValue(id, out var value);
		return value;
	}

	public bool ContainsAttrById(int id)
	{
		return battlePropertyDic.ContainsKey(id);
	}

	public bool ChangeProperty(EPropertyCalculateType calculateType, int attributeId, float output, ref float changeValue, int counts = 1, List<int> tags = null)
	{
		if (!ContainsAttrById(attributeId))
		{
			changeValue = 0f;
			return false;
		}
		BattlePropertyData battlePropertyData = GetBattlePropertyData(attributeId);
		if (battlePropertyData.isReadOnly)
		{
			changeValue = 0f;
			return false;
		}
		float num = maxHp;
		switch (calculateType)
		{
		case EPropertyCalculateType.Force:
			battlePropertyData.SetForceValue(output);
			break;
		case EPropertyCalculateType.Extra:
			if (tags == null || tags.Count == 0)
			{
				float value3 = battlePropertyData.dynamicExtraChangeValue.GetValue();
				changeValue = output * (float)counts;
				float extraChangeValue = value3 + changeValue;
				battlePropertyData.SetDynamicExtraChangeValue(extraChangeValue, 0);
				break;
			}
			foreach (int tag in tags)
			{
				float value4 = battlePropertyData.dynamicExtraChangeValue.GetValue(tag);
				changeValue = output * (float)counts;
				float extraChangeValue2 = value4 + changeValue;
				battlePropertyData.SetDynamicExtraChangeValue(extraChangeValue2, tag);
			}
			break;
		case EPropertyCalculateType.Percentage:
			if (tags == null || tags.Count == 0)
			{
				float value = battlePropertyData.dynamicChangePercentValue.GetValue();
				changeValue = output * (float)counts;
				float percent = value + changeValue;
				battlePropertyData.SetDynamicChangePercent(percent, 0);
				break;
			}
			foreach (int tag2 in tags)
			{
				float value2 = battlePropertyData.dynamicChangePercentValue.GetValue(tag2);
				changeValue = output * (float)counts;
				float percent2 = value2 + changeValue;
				battlePropertyData.SetDynamicChangePercent(percent2, tag2);
			}
			break;
		}
		if (attributeId == 5)
		{
			m_hpSpChangeEvent?.Invoke(EAliveSpHpChangeType.MaxHpChange, Mathf.FloorToInt(maxHp - num));
			if (entityHandle != null)
			{
				SkillUtility.InvokeTriggerElementHandle(entityHandle, entityHandle, null, EElementTriggerEventType.OnHpChange);
			}
		}
		return true;
	}

	public bool ResetProperty(EPropertyCalculateType calculateType, int attributeId, ref float changeValue, List<int> tags = null)
	{
		if (!ContainsAttrById(attributeId))
		{
			changeValue = 0f;
			return false;
		}
		BattlePropertyData battlePropertyData = GetBattlePropertyData(attributeId);
		if (battlePropertyData.isReadOnly)
		{
			changeValue = 0f;
			return false;
		}
		float num = maxHp;
		switch (calculateType)
		{
		case EPropertyCalculateType.Force:
			battlePropertyData.RemoveForceValue();
			break;
		case EPropertyCalculateType.Extra:
			if (tags == null || tags.Count == 0)
			{
				float extraChangeValue = battlePropertyData.dynamicExtraChangeValue.GetValue() - changeValue;
				battlePropertyData.SetDynamicExtraChangeValue(extraChangeValue, 0);
				break;
			}
			foreach (int tag in tags)
			{
				float extraChangeValue2 = battlePropertyData.dynamicExtraChangeValue.GetValue(tag) - changeValue;
				battlePropertyData.SetDynamicExtraChangeValue(extraChangeValue2, tag);
			}
			break;
		case EPropertyCalculateType.Percentage:
			if (tags == null || tags.Count == 0)
			{
				float percent = battlePropertyData.dynamicChangePercentValue.GetValue() - changeValue;
				battlePropertyData.SetDynamicChangePercent(percent, 0);
				break;
			}
			foreach (int tag2 in tags)
			{
				float percent2 = battlePropertyData.dynamicChangePercentValue.GetValue(tag2) - changeValue;
				battlePropertyData.SetDynamicChangePercent(percent2, tag2);
			}
			break;
		}
		if (attributeId == 5)
		{
			m_hpSpChangeEvent?.Invoke(EAliveSpHpChangeType.MaxHpChange, Mathf.FloorToInt(maxHp - num));
			if (entityHandle != null)
			{
				SkillUtility.InvokeTriggerElementHandle(entityHandle, entityHandle, null, EElementTriggerEventType.OnHpChange);
			}
		}
		return true;
	}

	public void AddAttrById(int id, BattlePropertyData data)
	{
		battlePropertyDic.Add(id, data);
	}

	public Dictionary<int, BattlePropertyData> GetAllBattlePropertyData()
	{
		return battlePropertyDic;
	}

	public void CollectBattleProperty(Dictionary<int, AttrInfo> attrInfos)
	{
		foreach (KeyValuePair<int, BattlePropertyData> item in battlePropertyDic)
		{
			float battlePropertyCurrentValue = GetBattlePropertyCurrentValue(item.Key);
			if (item.Key < 1000 && !attrInfos.ContainsKey(item.Key))
			{
				attrInfos.Add(item.Key, new AttrInfo
				{
					id = item.Key,
					baseValue = battlePropertyCurrentValue,
					extraValue = 0f,
					percent = 0f
				});
			}
		}
	}

	public void SetSyncProperty(SyncBattlePropertyDataBlock syncBattlePropertyDataBlock)
	{
		if (battlePropertyDic.TryGetValue((int)syncBattlePropertyDataBlock.propertyId, out var value))
		{
			syncBattlePropertyDataBlock.SyncToTarget(value);
			return;
		}
		value = ClassManager.Get<BattlePropertyData>();
		value.SetPropertyId((int)syncBattlePropertyDataBlock.propertyId);
		syncBattlePropertyDataBlock.SyncToTarget(value);
		battlePropertyDic.Add((int)syncBattlePropertyDataBlock.propertyId, value);
	}

	public bool TryGetValueNoRef(int k, out BattlePropertyData battlePropertyData)
	{
		return battlePropertyDic.TryGetValue(k, out battlePropertyData);
	}

	public void CloneBattlePropertyTo(AliveProperty target)
	{
		foreach (KeyValuePair<int, BattlePropertyData> item in battlePropertyDic)
		{
			if (target.battlePropertyDic.TryGetValue(item.Key, out var value))
			{
				value.CopyData(item.Value);
				continue;
			}
			BattlePropertyData battlePropertyData = ClassManager.Get<BattlePropertyData>();
			battlePropertyData.CopyData(item.Value);
			target.battlePropertyDic.Add(item.Key, battlePropertyData);
		}
	}

	public void CloneBattlePropertyTo(ref Dictionary<int, SnapshotPropertyManager.SimplePropertyData> listData)
	{
		foreach (KeyValuePair<int, BattlePropertyData> item in battlePropertyDic)
		{
			BattlePropertyData value = item.Value;
			if (listData.TryGetValue(item.Key, out var value2))
			{
				value2.baseValue = value.baseValue;
				value2.externalBaseValue = value.externalBaseProperty;
				value2.externalExtraValue = value.externalExtraValue;
				value.dynamicChangePercentValue.CopyTo(value2.dynamicChangePercentValue);
				value.dynamicExtraChangeValue.CopyTo(value2.dynamicExtraChangeValue);
				value.dynamicBaseChangeValue.CopyTo(value2.dynamicBaseChangeValue);
				value2.ratio = value.ratio;
				value2.isForce = value.isForce;
				value2.forceValue = value.forceValue;
				value2.useMininumValue = value.useMininumValue;
				value2.minimumValue = value.minimumValue;
				value2.useMaximumValue = value.useMaximumValue;
				value2.maximumValue = value.maximumValue;
			}
			else
			{
				SnapshotPropertyManager.SimplePropertyData value3 = new SnapshotPropertyManager.SimplePropertyData
				{
					baseValue = value.baseValue,
					externalBaseValue = value.externalBaseProperty,
					externalExtraValue = value.externalExtraValue,
					dynamicBaseChangeValue = new BattlePropertyData.DynamicBattlePropertyValue(),
					dynamicExtraChangeValue = new BattlePropertyData.DynamicBattlePropertyValue(),
					dynamicChangePercentValue = new BattlePropertyData.DynamicBattlePropertyValue(),
					isRatio = value.isRatio,
					ratio = value.ratio,
					isForce = value.isForce,
					forceValue = value.forceValue,
					useMininumValue = value.useMininumValue,
					minimumValue = value.minimumValue,
					useMaximumValue = value.useMaximumValue,
					maximumValue = value.maximumValue
				};
				value.dynamicChangePercentValue.CopyTo(value3.dynamicChangePercentValue);
				value.dynamicExtraChangeValue.CopyTo(value3.dynamicExtraChangeValue);
				value.dynamicBaseChangeValue.CopyTo(value3.dynamicBaseChangeValue);
				listData.Add(item.Key, value3);
			}
		}
	}

	public void SetBaseAttribute(Dictionary<int, AttrInfo> d)
	{
		foreach (KeyValuePair<int, AttrInfo> item in d)
		{
			if (item.Key == 5 && entityHandle != null)
			{
				SkillUtility.InvokeTriggerElementHandle(entityHandle, entityHandle, null, EElementTriggerEventType.OnHpChange);
			}
			bool flag = item.Key == 5;
			float num = (flag ? maxHp : 0f);
			if (!battlePropertyDic.ContainsKey(item.Key))
			{
				battlePropertyDic.Add(item.Key, ClassManager.Get<BattlePropertyData>());
			}
			battlePropertyDic.get_Item(item.Key).SetPropertyId(item.Key);
			battlePropertyDic.get_Item(item.Key).SetExternalBaseProperty(item.Value.baseValue);
			battlePropertyDic.get_Item(item.Key).SetExternalExtraValue(item.Value.extraValue);
			battlePropertyDic.get_Item(item.Key).SetExternalPercentValue(item.Value.percent);
			if (flag && maxHp != num)
			{
				m_hpSpChangeEvent?.Invoke(EAliveSpHpChangeType.MaxHpChange, Mathf.FloorToInt(maxHp - num));
			}
		}
	}

	public void SetBaseAttribute(Dictionary<int, BattlePropertyData> battleProperty)
	{
		foreach (KeyValuePair<int, BattlePropertyData> item in battleProperty)
		{
			if (!battlePropertyDic.ContainsKey(item.Key))
			{
				battlePropertyDic.Add(item.Key, item.Value);
			}
		}
	}

	public void SetBaseAttribute(int id, float value)
	{
		if (!battlePropertyDic.ContainsKey(id))
		{
			BattlePropertyData battlePropertyData = ClassManager.Get<BattlePropertyData>();
			battlePropertyData.SetPropertyId(id);
			battlePropertyData.SetExternalBaseProperty(value);
			battlePropertyDic.Add(id, battlePropertyData);
		}
		else
		{
			battlePropertyDic.get_Item(id).SetExternalBaseProperty(value);
		}
	}

	public int AddBattlePropertyForceValue(int id, float value)
	{
		if (battlePropertyDic.TryGetValue(id, out var value2))
		{
			return value2.AddForceValue(value);
		}
		return -1;
	}

	public void RemoveBattlePropertyForceValue(int id, int forceValueID)
	{
		if (battlePropertyDic.TryGetValue(id, out var value))
		{
			value.RemoveForceValue(forceValueID);
		}
	}

	private void UpdateShieldInterruptLevel()
	{
		if (!TryGetValueNoRef(113, out var battlePropertyData))
		{
			return;
		}
		battlePropertyData.SetDynamicExtraChangeValue(battlePropertyData.dynamicExtraChangeValue.GetValue() - lastShieldInterruptLevel, 0);
		lastShieldInterruptLevel = 0f;
		for (int num = shieldOutputValueList.Count - 1; num >= 0; num--)
		{
			ShieldData shieldData = shieldOutputValueList.get_Item(num);
			if ((float)shieldData.interruptLevel > lastShieldInterruptLevel)
			{
				lastShieldInterruptLevel = shieldData.interruptLevel;
			}
		}
		for (int num2 = shieldHitValueList.Count - 1; num2 >= 0; num2--)
		{
			ShieldData shieldData2 = shieldHitValueList.get_Item(num2);
			if ((float)shieldData2.interruptLevel > lastShieldInterruptLevel)
			{
				lastShieldInterruptLevel = shieldData2.interruptLevel;
			}
		}
		battlePropertyData.SetDynamicExtraChangeValue(battlePropertyData.dynamicExtraChangeValue.GetValue() + lastShieldInterruptLevel, 0);
	}

	public int AddLockHpData(int lowerPercent, int upperPercent, bool lockTotalHp = false)
	{
		int upperPercent2 = ((upperPercent >= lowerPercent) ? upperPercent : 10000);
		int num = m_lockHpDataId++;
		m_lockHpDataDic.set_Item(num, new LockHpData(lowerPercent, upperPercent2, lockTotalHp));
		RefreshLockHpPercent();
		return num;
	}

	public void RemoveLockHpData(int id)
	{
		if (m_lockHpDataDic.Remove(id))
		{
			RefreshLockHpPercent();
		}
	}

	private void RefreshLockHpPercent()
	{
		int num = 0;
		int num2 = 10000;
		int num3 = 0;
		foreach (LockHpData value in m_lockHpDataDic.Values)
		{
			if (value.lockTotalHp)
			{
				if (value.lowerPercent > num3)
				{
					num3 = value.lowerPercent;
				}
				continue;
			}
			if (value.lowerPercent > num)
			{
				num = value.lowerPercent;
			}
			if (value.upperPercent < num2)
			{
				num2 = value.upperPercent;
			}
		}
		lockHpPercent = num;
		lockHpFullPercent = num2;
		lockTotalHpPercent = num3;
	}

	public override void OnReset()
	{
		base.OnReset();
		for (int i = 0; i < shieldOutputValueList.Count; i++)
		{
			ClassManager.Free(shieldOutputValueList.get_Item(i));
		}
		for (int j = 0; j < shieldHitValueList.Count; j++)
		{
			ClassManager.Free(shieldHitValueList.get_Item(j));
		}
		foreach (BattlePropertyData value in battlePropertyDic.Values)
		{
			ClassManager.Free(value);
		}
		battlePropertyDic.Clear();
		m_dynamicToughnessEnabled = false;
		m_breakCount = 0;
		m_dynamicToughnessMaxBreakCount = 0;
		m_dynamicToughnessSteps?.Clear();
		m_dynamicToughnessAppliedRate = 0f;
		m_weaknessPoint = 0f;
		m_lockBreakWeakPoint = false;
		m_preBreakThresholdPercent = 0f;
		RescueVal = 0;
		m_hpSpChangeEvent.Clear();
		costChangeEvent.Clear();
		spChangeEvent.Clear();
		shieldHitValueList.Clear();
		shieldOutputValueList.Clear();
		currentKiBoCardList.Clear();
		waitKiBoCardList.Clear();
		m_forceBreak = false;
		lockHpPercent = 0;
		lockHpFullPercent = 10000;
		lockTotalHpPercent = 0;
		m_lockHpDataDic.Clear();
		m_lockHpDataId = 1;
		hasRunRootmotion = false;
		hasEngageRootmotion = false;
		lockBreakPercent = 0;
		lockSpPercent = 0;
		isLocalLogic = false;
		hpIndex = 0;
		hpCount = 0;
		m_hp = 0f;
		m_sp = 0f;
		lastHp = 0f;
		lastShieldInterruptLevel = 0f;
		m_lockBreakWeakPoint = false;
		m_cost = 0f;
		OverHeal = 0f;
		skillMinCdPer = 0;
		m_ShieldChangeEvent.Clear();
		m_damageIndexMap.Clear();
		m_totalDamageIndexValue = 0f;
	}
}
