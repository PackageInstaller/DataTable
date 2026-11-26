using System;
using Azur.Gameplay.Log;

namespace Azur.Gameplay.Units.World;

public sealed class DynamicRoundRobinUpdateBucket<TUpdate> : BaseRoundRobinUpdateBucket<TUpdate> where TUpdate : class, IUnitBaseUpdate<TUpdate>
{
	private float m_RealUpdatePercentagePerTick;

	public float updatePercentagePerTick { get; }

	public int maxUpdateCountPerTick { get; }

	public DynamicRoundRobinUpdateBucket(float updatePercentagePerTick, int maxUpdateCountPerTick, bool accumulateDeltaTimePerElement, bool shouldCheckDirty = false)
		: base(accumulateDeltaTimePerElement, shouldCheckDirty)
	{
		if (float.IsNaN(updatePercentagePerTick) || float.IsInfinity(updatePercentagePerTick) || updatePercentagePerTick < 0f || updatePercentagePerTick > 1f)
		{
			MJLog.LogError("Dynamic RoundRobin update percentage must be a finite value between 0 and 1. Value: {0}", updatePercentagePerTick, ELogModule.World);
			updatePercentagePerTick = 0f;
		}
		if (maxUpdateCountPerTick <= 0)
		{
			MJLog.LogError("Dynamic RoundRobin max update count per Tick must be greater than zero. Value: {0}", maxUpdateCountPerTick, ELogModule.World);
			maxUpdateCountPerTick = 1;
		}
		this.updatePercentagePerTick = updatePercentagePerTick;
		this.maxUpdateCountPerTick = maxUpdateCountPerTick;
		m_RealUpdatePercentagePerTick = updatePercentagePerTick;
	}

	protected override int GetUpdateCountPerTick()
	{
		if (m_RealUpdatePercentagePerTick <= 0f || registeredCount <= 0)
		{
			return 0;
		}
		return Math.Min((int)Math.Ceiling((double)registeredCount * (double)m_RealUpdatePercentagePerTick), maxUpdateCountPerTick);
	}

	protected override void OnFrequencyFactorChanged(float previousFrequencyFactor, float currentFrequencyFactor)
	{
		m_RealUpdatePercentagePerTick = updatePercentagePerTick * currentFrequencyFactor;
	}

	public override void Dispose()
	{
		m_RealUpdatePercentagePerTick = updatePercentagePerTick;
		base.Dispose();
	}
}
