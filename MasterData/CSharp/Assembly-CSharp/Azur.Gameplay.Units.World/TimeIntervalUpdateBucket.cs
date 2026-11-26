using Azur.Gameplay.Log;

namespace Azur.Gameplay.Units.World;

public sealed class TimeIntervalUpdateBucket<TUpdate> : BaseWorldUnitUpdateBucket<TUpdate> where TUpdate : class, IUnitBaseUpdate<TUpdate>
{
	private float m_AccumulatedDeltaTime;

	private float m_RealUpdateInterval;

	public float interval { get; }

	public TimeIntervalUpdateBucket(float interval, bool shouldCheckDirty = false)
		: base(shouldCheckDirty)
	{
		if (float.IsNaN(interval) || float.IsInfinity(interval) || interval <= 0f)
		{
			MJLog.LogError("Update interval must be a finite positive value. Value: {0}", interval, ELogModule.World);
			interval = 1f;
		}
		this.interval = interval;
		m_RealUpdateInterval = interval;
	}

	public override void Dispose()
	{
		m_AccumulatedDeltaTime = 0f;
		base.Dispose();
	}

	public override void Tick(float deltaTime)
	{
		if (registeredCount == 0)
		{
			m_AccumulatedDeltaTime = 0f;
			return;
		}
		m_AccumulatedDeltaTime += deltaTime;
		if (!(m_AccumulatedDeltaTime < m_RealUpdateInterval))
		{
			float accumulatedDeltaTime = m_AccumulatedDeltaTime;
			m_AccumulatedDeltaTime = 0f;
			InvokeRegisteredUpdates(new UpdateContext(accumulatedDeltaTime, deltaTime));
		}
	}

	protected override void OnFrequencyFactorChanged(float previousFrequencyFactor, float currentFrequencyFactor)
	{
		m_RealUpdateInterval = ((currentFrequencyFactor <= 0f) ? float.PositiveInfinity : (interval / currentFrequencyFactor));
	}
}
