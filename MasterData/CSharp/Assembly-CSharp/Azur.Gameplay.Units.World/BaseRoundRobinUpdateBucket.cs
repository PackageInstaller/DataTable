using System;
using System.Collections.Generic;

namespace Azur.Gameplay.Units.World;

public abstract class BaseRoundRobinUpdateBucket<TUpdate> : BaseWorldUnitUpdateBucket<TUpdate> where TUpdate : class, IUnitBaseUpdate<TUpdate>
{
	private int m_NextUpdateIndex;

	private double m_AccumulatedTime;

	private List<double> m_LastUpdateTimeList;

	private int m_CurrentUpdateCountPerTick;

	public bool accumulateDeltaTimePerElement { get; }

	protected override bool useBucketIndividualUpdateContext => accumulateDeltaTimePerElement;

	protected override bool bucketUpdateContextIncludesLodSkippedDeltaTime => accumulateDeltaTimePerElement;

	protected BaseRoundRobinUpdateBucket(bool accumulateDeltaTimePerElement, bool shouldCheckDirty)
		: base(shouldCheckDirty)
	{
		this.accumulateDeltaTimePerElement = accumulateDeltaTimePerElement;
	}

	public override void Init(int capacity = 128)
	{
		if (bucketId <= 0)
		{
			m_NextUpdateIndex = 0;
			m_AccumulatedTime = 0.0;
			m_CurrentUpdateCountPerTick = 0;
			base.Init(capacity);
			if (accumulateDeltaTimePerElement)
			{
				m_LastUpdateTimeList = new List<double>((capacity >= 0) ? capacity : 0);
			}
		}
	}

	public override void Dispose()
	{
		m_NextUpdateIndex = 0;
		m_AccumulatedTime = 0.0;
		m_CurrentUpdateCountPerTick = 0;
		m_LastUpdateTimeList?.Clear();
		m_LastUpdateTimeList = null;
		base.Dispose();
	}

	public override void Tick(float deltaTime)
	{
		if (registeredCount == 0)
		{
			if (accumulateDeltaTimePerElement)
			{
				m_AccumulatedTime = 0.0;
			}
			return;
		}
		if (accumulateDeltaTimePerElement)
		{
			m_AccumulatedTime += deltaTime;
		}
		m_CurrentUpdateCountPerTick = GetUpdateCountPerTick();
		if (m_CurrentUpdateCountPerTick > 0)
		{
			InvokeRegisteredUpdates(new UpdateContext(deltaTime, deltaTime));
		}
	}

	protected abstract int GetUpdateCountPerTick();

	protected override void OnRegistered(int updateIndex)
	{
		if (accumulateDeltaTimePerElement)
		{
			while (m_LastUpdateTimeList.Count <= updateIndex)
			{
				m_LastUpdateTimeList.Add(m_AccumulatedTime);
			}
			m_LastUpdateTimeList.set_Item(updateIndex, m_AccumulatedTime);
		}
	}

	protected override void OnDeregistered(int updateIndex)
	{
		if (accumulateDeltaTimePerElement && updateIndex < m_LastUpdateTimeList.Count)
		{
			m_LastUpdateTimeList.set_Item(updateIndex, m_AccumulatedTime);
		}
	}

	protected override UpdateContext CreateUpdateContext(int updateIndex, in UpdateContext context)
	{
		if (!accumulateDeltaTimePerElement)
		{
			return context;
		}
		double num = m_AccumulatedTime - m_LastUpdateTimeList.get_Item(updateIndex);
		m_LastUpdateTimeList.set_Item(updateIndex, m_AccumulatedTime);
		return new UpdateContext((float)num, context.rawDeltaTime);
	}

	protected override void CollectTickUpdateIndexes(List<int> updateIndexes, in UpdateContext context)
	{
		int count = registeredUpdates.Count;
		if (count == 0)
		{
			return;
		}
		if (m_NextUpdateIndex >= count)
		{
			m_NextUpdateIndex = 0;
		}
		int num = Math.Min(m_CurrentUpdateCountPerTick, registeredCount);
		int num2 = 0;
		int num3 = 0;
		while (num2 < count && num3 < num)
		{
			int nextUpdateIndex = m_NextUpdateIndex;
			m_NextUpdateIndex++;
			if (m_NextUpdateIndex >= count)
			{
				m_NextUpdateIndex = 0;
			}
			num2++;
			if (registeredUpdates.get_Item(nextUpdateIndex) != null && CanCollectUpdateIndex(nextUpdateIndex, in context))
			{
				updateIndexes.Add(nextUpdateIndex);
				num3++;
			}
		}
	}
}
