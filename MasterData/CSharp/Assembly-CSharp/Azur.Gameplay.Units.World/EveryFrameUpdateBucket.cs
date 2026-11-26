using System;

namespace Azur.Gameplay.Units.World;

public sealed class EveryFrameUpdateBucket<TUpdate>(bool shouldCheckDirty = false) : BaseWorldUnitUpdateBucket<TUpdate>(shouldCheckDirty) where TUpdate : class, IUnitBaseUpdate<TUpdate>
{
	private double m_AccumulatedFrameCount;

	private double m_RealUpdateFrameInterval = 1.0;

	public override void Tick(float deltaTime)
	{
		if (registeredCount == 0)
		{
			m_AccumulatedFrameCount = 0.0;
		}
		else if (!double.IsPositiveInfinity(m_RealUpdateFrameInterval))
		{
			m_AccumulatedFrameCount++;
			if (!(m_AccumulatedFrameCount < m_RealUpdateFrameInterval))
			{
				m_AccumulatedFrameCount = 0.0;
				InvokeRegisteredUpdates(new UpdateContext(deltaTime, deltaTime));
			}
		}
	}

	protected override void OnFrequencyFactorChanged(float previousFrequencyFactor, float currentFrequencyFactor)
	{
		m_AccumulatedFrameCount = 0.0;
		m_RealUpdateFrameInterval = ((currentFrequencyFactor <= 0f) ? double.PositiveInfinity : Math.Ceiling(1.0 / (double)currentFrequencyFactor));
	}

	public override void Dispose()
	{
		m_AccumulatedFrameCount = 0.0;
		m_RealUpdateFrameInterval = 1.0;
		base.Dispose();
	}
}
