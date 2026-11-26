using System;
using Azur.Gameplay.Log;

namespace Azur.Gameplay.Units.World;

public sealed class RoundRobinUpdateBucket<TUpdate> : BaseRoundRobinUpdateBucket<TUpdate> where TUpdate : class, IUnitBaseUpdate<TUpdate>
{
	private int m_RealUpdateCountPerTick;

	public int updateCountPerTick { get; }

	public RoundRobinUpdateBucket(int updateCountPerTick, bool accumulateDeltaTimePerElement, bool shouldCheckDirty = false)
		: base(accumulateDeltaTimePerElement, shouldCheckDirty)
	{
		if (updateCountPerTick <= 0)
		{
			MJLog.LogError("Update count per Tick must be greater than zero. Value: {0}", updateCountPerTick, ELogModule.World);
			updateCountPerTick = 1;
		}
		this.updateCountPerTick = updateCountPerTick;
		m_RealUpdateCountPerTick = updateCountPerTick;
	}

	protected override int GetUpdateCountPerTick()
	{
		return m_RealUpdateCountPerTick;
	}

	protected override void OnFrequencyFactorChanged(float previousFrequencyFactor, float currentFrequencyFactor)
	{
		m_RealUpdateCountPerTick = ((!(currentFrequencyFactor <= 0f)) ? ((int)Math.Ceiling((double)updateCountPerTick * (double)currentFrequencyFactor)) : 0);
	}
}
