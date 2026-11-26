using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using UnityEngine;

namespace Azur.Gameplay.Units.World;

public abstract class BaseWorldUnitUpdateBucket<TUpdate> : IUpdateBucket<TUpdate>, IUpdateBucket, IWorldUnitUpdateBucketConfiguration where TUpdate : class, IUnitBaseUpdate<TUpdate>
{
	private struct UpdateLodState
	{
		public IWorldUnitUpdateLodInfo lodInfo;

		public uint cachedLodVersion;

		public float cachedFrequencyFactor;

		public int cachedFrequencyDivisor;

		public float accumulatedUpdateCredit;

		public float accumulatedSkippedDeltaTime;
	}

	private const int DEFAULT_CAPACITY = 128;

	private List<TUpdate> m_RegisteredUpdates;

	private Type m_ProfilerSampleType;

	private List<WorldUnit> m_UpdateOwners;

	private List<UpdateLodState> m_UpdateLodStates;

	private EWorldUnitUpdateCondition m_UpdateCondition;

	private EWorldUnitUpdateLodMode m_UpdateLodMode;

	private bool m_AccumulateDeltaTimeWhenLodSkipped;

	private int m_UpdateLodRegistrationCount;

	private Dictionary<ulong, int> m_RegistrationIndexMap;

	private List<int> m_EmptyIndexList;

	private List<int> m_PendingEmptyIndexList;

	private List<int> m_TickUpdateIndexes;

	private ulong m_NextRegistrationId;

	private bool m_IsTicking;

	public int bucketId { get; private set; }

	public float frequencyFactor { get; private set; } = 1f;

	public bool ShouldCheckDirty { get; }

	protected IReadOnlyList<TUpdate> registeredUpdates => m_RegisteredUpdates;

	protected int registeredCount => m_RegistrationIndexMap?.Count ?? 0;

	protected virtual bool useBucketIndividualUpdateContext => false;

	protected virtual bool bucketUpdateContextIncludesLodSkippedDeltaTime => false;

	private bool useIndividualUpdateContext
	{
		get
		{
			if (!useBucketIndividualUpdateContext)
			{
				if (m_AccumulateDeltaTimeWhenLodSkipped && m_UpdateLodRegistrationCount > 0)
				{
					return !bucketUpdateContextIncludesLodSkippedDeltaTime;
				}
				return false;
			}
			return true;
		}
	}

	protected BaseWorldUnitUpdateBucket(bool shouldCheckDirty = false)
	{
		ShouldCheckDirty = shouldCheckDirty;
	}

	void IWorldUnitUpdateBucketConfiguration.SetUpdateConfiguration(EWorldUnitUpdateCondition updateCondition, EWorldUnitUpdateLodMode updateLodMode, bool accumulateDeltaTimeWhenLodSkipped)
	{
		if (bucketId > 0)
		{
			MJLog.LogError("WorldUnit update configuration must be set before Bucket initialization.", ELogModule.World);
			return;
		}
		m_UpdateCondition = updateCondition;
		m_UpdateLodMode = updateLodMode;
		m_AccumulateDeltaTimeWhenLodSkipped = accumulateDeltaTimeWhenLodSkipped;
	}

	public void SetFrequencyFactor(float frequencyFactor)
	{
		if (float.IsNaN(frequencyFactor) || float.IsInfinity(frequencyFactor) || frequencyFactor < 0f || frequencyFactor > 1f)
		{
			MJLog.LogError("Frequency factor must be a finite value between 0 and 1. Value: {0}", frequencyFactor, ELogModule.World);
		}
		else if (this.frequencyFactor != frequencyFactor)
		{
			float previousFrequencyFactor = this.frequencyFactor;
			this.frequencyFactor = frequencyFactor;
			OnFrequencyFactorChanged(previousFrequencyFactor, frequencyFactor);
		}
	}

	public void ClearFrequencyFactor()
	{
		SetFrequencyFactor(1f);
	}

	protected virtual void OnFrequencyFactorChanged(float previousFrequencyFactor, float currentFrequencyFactor)
	{
	}

	protected virtual UpdateContext CreateUpdateContext(int updateIndex, in UpdateContext context)
	{
		return context;
	}

	private UpdateContext FinalizeUpdateContext(int updateIndex, in UpdateContext context)
	{
		if (!m_AccumulateDeltaTimeWhenLodSkipped || bucketUpdateContextIncludesLodSkippedDeltaTime || m_UpdateLodStates == null)
		{
			return context;
		}
		UpdateLodState value = m_UpdateLodStates.get_Item(updateIndex);
		if (value.accumulatedSkippedDeltaTime <= 0f)
		{
			return context;
		}
		float deltaTime = context.deltaTime + value.accumulatedSkippedDeltaTime;
		value.accumulatedSkippedDeltaTime = 0f;
		m_UpdateLodStates.set_Item(updateIndex, value);
		return new UpdateContext(deltaTime, context.rawDeltaTime);
	}

	protected virtual void OnRegistered(int updateIndex)
	{
	}

	protected virtual void OnDeregistered(int updateIndex)
	{
	}

	protected virtual void CollectTickUpdateIndexes(List<int> updateIndexes, in UpdateContext context)
	{
		for (int i = 0; i < m_RegisteredUpdates.Count; i++)
		{
			if (m_RegisteredUpdates.get_Item(i) != null && CanCollectUpdateIndex(i, in context))
			{
				updateIndexes.Add(i);
			}
		}
	}

	protected bool CanCollectUpdateIndex(int updateIndex, in UpdateContext context)
	{
		if (m_UpdateLodStates == null || m_UpdateLodRegistrationCount == 0)
		{
			return true;
		}
		UpdateLodState value = m_UpdateLodStates.get_Item(updateIndex);
		IWorldUnitUpdateLodInfo lodInfo = value.lodInfo;
		if (lodInfo == null)
		{
			return true;
		}
		uint lODVersion = lodInfo.LODVersion;
		if (value.cachedLodVersion != lODVersion)
		{
			value.cachedLodVersion = lODVersion;
			value.cachedFrequencyFactor = GetValidLodFrequencyFactor(lodInfo);
			WorldUnit worldUnit = m_UpdateOwners.get_Item(updateIndex);
			value.cachedFrequencyDivisor = worldUnit.updateLodFrequencyDivisor;
			value.accumulatedUpdateCredit = CreateInitialLodUpdateCredit(updateIndex, value.cachedFrequencyDivisor, value.cachedFrequencyFactor);
		}
		float cachedFrequencyFactor = value.cachedFrequencyFactor;
		bool flag;
		if (cachedFrequencyFactor >= 1f)
		{
			value.accumulatedUpdateCredit = 1f;
			flag = true;
		}
		else if (cachedFrequencyFactor <= 0f)
		{
			flag = false;
		}
		else
		{
			flag = value.accumulatedUpdateCredit >= 1f;
			if (flag)
			{
				value.accumulatedUpdateCredit--;
			}
			value.accumulatedUpdateCredit += cachedFrequencyFactor;
		}
		if (!flag && m_AccumulateDeltaTimeWhenLodSkipped && !bucketUpdateContextIncludesLodSkippedDeltaTime)
		{
			value.accumulatedSkippedDeltaTime += context.deltaTime;
		}
		m_UpdateLodStates.set_Item(updateIndex, value);
		return flag;
	}

	private static float CreateInitialLodUpdateCredit(int updateIndex, int updateFrequencyDivisor, float updateFrequencyFactor)
	{
		if (updateIndex < 0 || updateFrequencyDivisor <= 1 || updateFrequencyFactor >= 1f)
		{
			return 1f;
		}
		int num = updateIndex % updateFrequencyDivisor;
		return 1f - (float)num * updateFrequencyFactor;
	}

	private static float GetValidLodFrequencyFactor(IWorldUnitUpdateLodInfo lodInfo)
	{
		float updateLodFrequencyFactor = lodInfo.GetUpdateLodFrequencyFactor();
		if (!float.IsNaN(updateLodFrequencyFactor) && !float.IsInfinity(updateLodFrequencyFactor) && updateLodFrequencyFactor >= 0f && updateLodFrequencyFactor <= 1f)
		{
			return updateLodFrequencyFactor;
		}
		MJLog.LogError("WorldUnit update LOD frequency factor must be a finite value between 0 and 1. Value: {0}", updateLodFrequencyFactor, ELogModule.World);
		return 1f;
	}

	private bool CanInvokeUpdateOwner(int updateIndex, int frameCount)
	{
		WorldUnit worldUnit = m_UpdateOwners.get_Item(updateIndex);
		if (worldUnit == null)
		{
			return false;
		}
		return m_UpdateCondition switch
		{
			EWorldUnitUpdateCondition.CanUpdate => worldUnit.GetCachedCanUpdate(frameCount), 
			EWorldUnitUpdateCondition.CanWorldUpdate => worldUnit.GetCachedCanWorldUpdate(frameCount), 
			_ => true, 
		};
	}

	protected void InvokeRegisteredUpdates(in UpdateContext context)
	{
		if (registeredCount == 0)
		{
			return;
		}
		m_TickUpdateIndexes.Clear();
		CollectTickUpdateIndexes(m_TickUpdateIndexes, in context);
		m_IsTicking = true;
		bool flag = useIndividualUpdateContext;
		bool shouldCheckDirty = ShouldCheckDirty;
		bool flag2 = m_UpdateCondition != EWorldUnitUpdateCondition.None;
		int frameCount = (flag2 ? Time.frameCount : 0);
		try
		{
			if (flag)
			{
				if (shouldCheckDirty)
				{
					for (int i = 0; i < m_TickUpdateIndexes.Count; i++)
					{
						int num = m_TickUpdateIndexes.get_Item(i);
						if ((uint)num < (uint)m_RegisteredUpdates.Count)
						{
							TUpdate val = m_RegisteredUpdates.get_Item(num);
							if (val != null && val.IsDirty && (!flag2 || CanInvokeUpdateOwner(num, frameCount)))
							{
								val.Update(FinalizeUpdateContext(num, CreateUpdateContext(num, in context)));
							}
						}
					}
					return;
				}
				for (int j = 0; j < m_TickUpdateIndexes.Count; j++)
				{
					int num2 = m_TickUpdateIndexes.get_Item(j);
					if ((uint)num2 < (uint)m_RegisteredUpdates.Count)
					{
						TUpdate val2 = m_RegisteredUpdates.get_Item(num2);
						if (val2 != null && (!flag2 || CanInvokeUpdateOwner(num2, frameCount)))
						{
							val2.Update(FinalizeUpdateContext(num2, CreateUpdateContext(num2, in context)));
						}
					}
				}
				return;
			}
			if (shouldCheckDirty)
			{
				for (int k = 0; k < m_TickUpdateIndexes.Count; k++)
				{
					int num3 = m_TickUpdateIndexes.get_Item(k);
					if ((uint)num3 < (uint)m_RegisteredUpdates.Count)
					{
						TUpdate val3 = m_RegisteredUpdates.get_Item(num3);
						if (val3 != null && val3.IsDirty && (!flag2 || CanInvokeUpdateOwner(num3, frameCount)))
						{
							val3.Update(in context);
						}
					}
				}
				return;
			}
			for (int l = 0; l < m_TickUpdateIndexes.Count; l++)
			{
				int num4 = m_TickUpdateIndexes.get_Item(l);
				if ((uint)num4 < (uint)m_RegisteredUpdates.Count)
				{
					TUpdate val4 = m_RegisteredUpdates.get_Item(num4);
					if (val4 != null && (!flag2 || CanInvokeUpdateOwner(num4, frameCount)))
					{
						val4.Update(in context);
					}
				}
			}
		}
		finally
		{
			m_IsTicking = false;
			m_TickUpdateIndexes.Clear();
			if (m_PendingEmptyIndexList.Count > 0)
			{
				m_EmptyIndexList.AddRange(m_PendingEmptyIndexList);
				m_PendingEmptyIndexList.Clear();
			}
		}
	}

	public virtual void Init(int capacity = 128)
	{
		if (bucketId <= 0)
		{
			if (capacity < 0)
			{
				MJLog.LogError("Update bucket capacity cannot be negative. Capacity: {0}", capacity, ELogModule.World);
				capacity = 128;
			}
			bucketId = UpdateBucketIdAllocator.Allocate();
			m_RegisteredUpdates = new List<TUpdate>(capacity);
			m_UpdateOwners = ((m_UpdateCondition == EWorldUnitUpdateCondition.None && m_UpdateLodMode == EWorldUnitUpdateLodMode.None) ? null : new List<WorldUnit>(capacity));
			m_UpdateLodStates = ((m_UpdateLodMode == EWorldUnitUpdateLodMode.None) ? null : new List<UpdateLodState>(capacity));
			m_RegistrationIndexMap = new Dictionary<ulong, int>(capacity);
			m_EmptyIndexList = new List<int>(capacity);
			m_PendingEmptyIndexList = new List<int>(capacity);
			m_TickUpdateIndexes = new List<int>(capacity);
			m_NextRegistrationId = 0uL;
			m_UpdateLodRegistrationCount = 0;
			m_ProfilerSampleType = null;
			m_IsTicking = false;
		}
	}

	public virtual void Dispose()
	{
		m_RegisteredUpdates?.Clear();
		m_UpdateOwners?.Clear();
		m_UpdateLodStates?.Clear();
		m_RegistrationIndexMap?.Clear();
		m_EmptyIndexList?.Clear();
		m_PendingEmptyIndexList?.Clear();
		m_TickUpdateIndexes?.Clear();
		m_NextRegistrationId = 0uL;
		m_UpdateLodRegistrationCount = 0;
		m_ProfilerSampleType = null;
		m_IsTicking = false;
		ClearFrequencyFactor();
		bucketId = 0;
	}

	public abstract void Tick(float deltaTime);

	private bool ShouldFollowOwnerUpdateLod(TUpdate updateTarget)
	{
		switch (m_UpdateLodMode)
		{
		case EWorldUnitUpdateLodMode.None:
			return false;
		case EWorldUnitUpdateLodMode.UnitUpdate:
			if (updateTarget is IUnitUpdate unitUpdate)
			{
				return unitUpdate.FollowOwnerUpdateLod;
			}
			break;
		case EWorldUnitUpdateLodMode.UnitWorldUpdate:
			if (updateTarget is IUnitWorldUpdate unitWorldUpdate)
			{
				return unitWorldUpdate.FollowOwnerUpdateLod;
			}
			break;
		case EWorldUnitUpdateLodMode.ComponentUpdate:
			if (updateTarget is IUnitComponentUpdate unitComponentUpdate)
			{
				return unitComponentUpdate.FollowOwnerUpdateLod;
			}
			break;
		case EWorldUnitUpdateLodMode.ComponentWorldUpdate:
			if (updateTarget is IUnitComponentWorldUpdate unitComponentWorldUpdate)
			{
				return unitComponentWorldUpdate.FollowOwnerUpdateLod;
			}
			break;
		}
		MJLog.LogError("Bucket update LOD mode does not match update interface. Mode: {0}, Interface: {1}", m_UpdateLodMode, typeof(TUpdate), ELogModule.World);
		return false;
	}

	private bool TryCreateUpdateLodState(WorldUnit updateOwner, bool shouldFollowOwnerUpdateLod, out UpdateLodState lodState)
	{
		lodState = default;
		if (!shouldFollowOwnerUpdateLod)
		{
			return true;
		}
		if (updateOwner == null)
		{
			MJLog.LogError("Bucket update Owner does not implement IWorldUnitUpdateLodInfo. Type: {0}", updateOwner?.GetType(), ELogModule.World);
			return false;
		}
		lodState.lodInfo = updateOwner;
		lodState.cachedLodVersion = ((IWorldUnitUpdateLodInfo)updateOwner).LODVersion;
		lodState.cachedFrequencyFactor = GetValidLodFrequencyFactor(updateOwner);
		lodState.cachedFrequencyDivisor = updateOwner.updateLodFrequencyDivisor;
		lodState.accumulatedUpdateCredit = 1f;
		return true;
	}

	private void SetRegisteredUpdateAt(int updateIndex, TUpdate updateTarget, WorldUnit updateOwner, in UpdateLodState lodState)
	{
		m_RegisteredUpdates.set_Item(updateIndex, updateTarget);
		if (m_UpdateOwners != null)
		{
			m_UpdateOwners.set_Item(updateIndex, updateOwner);
		}
		if (m_UpdateLodStates != null)
		{
			m_UpdateLodStates.set_Item(updateIndex, lodState);
			if (lodState.lodInfo != null)
			{
				m_UpdateLodRegistrationCount++;
			}
		}
	}

	private int AddRegisteredUpdate(TUpdate updateTarget, WorldUnit updateOwner, in UpdateLodState lodState)
	{
		int count = m_RegisteredUpdates.Count;
		m_RegisteredUpdates.Add(updateTarget);
		if (m_UpdateOwners != null)
		{
			m_UpdateOwners.Add(updateOwner);
		}
		if (m_UpdateLodStates != null)
		{
			m_UpdateLodStates.Add(lodState);
			if (lodState.lodInfo != null)
			{
				m_UpdateLodRegistrationCount++;
			}
		}
		return count;
	}

	private void ClearRegisteredUpdateAt(int updateIndex)
	{
		m_RegisteredUpdates.set_Item(updateIndex, (TUpdate)null);
		if (m_UpdateOwners != null)
		{
			m_UpdateOwners.set_Item(updateIndex, (WorldUnit)null);
		}
		if (m_UpdateLodStates != null)
		{
			if (m_UpdateLodStates.get_Item(updateIndex).lodInfo != null)
			{
				m_UpdateLodRegistrationCount--;
			}
			m_UpdateLodStates.set_Item(updateIndex, default(UpdateLodState));
		}
	}

	public virtual UpdateHandle Register(TUpdate updateTarget)
	{
		if (bucketId <= 0)
		{
			MJLog.LogError("Update bucket must be initialized before registration.", ELogModule.World);
			return default;
		}
		if (updateTarget == null)
		{
			MJLog.LogError("Update target cannot be null.", ELogModule.World);
			return default;
		}
		if ((object)m_ProfilerSampleType == null)
		{
			m_ProfilerSampleType = updateTarget.GetType();
		}
		bool flag = ShouldFollowOwnerUpdateLod(updateTarget);
		bool num = (m_UpdateCondition != EWorldUnitUpdateCondition.None) | flag;
		WorldUnit worldUnit = null;
		if (num)
		{
			worldUnit = updateTarget.GetUpdateOwner();
			if (worldUnit == null)
			{
				MJLog.LogError("Bucket update target did not provide a valid WorldUnit Owner. Type: {0}", updateTarget.GetType(), ELogModule.World);
				return default;
			}
		}
		if (!TryCreateUpdateLodState(worldUnit, flag, out var lodState))
		{
			return default;
		}
		if (m_NextRegistrationId == ulong.MaxValue)
		{
			MJLog.LogError("Update bucket registration ID has reached its maximum value.", ELogModule.World);
			return default;
		}
		ulong num2 = ++m_NextRegistrationId;
		int count = m_EmptyIndexList.Count;
		int num3;
		if (count > 0)
		{
			int index = count - 1;
			num3 = m_EmptyIndexList.get_Item(index);
			m_EmptyIndexList.RemoveAt(index);
			SetRegisteredUpdateAt(num3, updateTarget, worldUnit, in lodState);
		}
		else
		{
			num3 = AddRegisteredUpdate(updateTarget, worldUnit, in lodState);
		}
		if (lodState.lodInfo != null)
		{
			lodState.accumulatedUpdateCredit = CreateInitialLodUpdateCredit(num3, lodState.cachedFrequencyDivisor, lodState.cachedFrequencyFactor);
			m_UpdateLodStates.set_Item(num3, lodState);
		}
		m_RegistrationIndexMap.Add(num2, num3);
		OnRegistered(num3);
		return new UpdateHandle(bucketId, num2);
	}

	public virtual bool Deregister(in UpdateHandle handle)
	{
		if (!handle.isValid || handle.bucketId != bucketId)
		{
			return false;
		}
		if (!m_RegistrationIndexMap.TryGetValue(handle.registrationId, out var value))
		{
			return false;
		}
		m_RegistrationIndexMap.Remove(handle.registrationId);
		ClearRegisteredUpdateAt(value);
		OnDeregistered(value);
		if (m_IsTicking)
		{
			m_PendingEmptyIndexList.Add(value);
		}
		else
		{
			m_EmptyIndexList.Add(value);
		}
		return true;
	}
}
