using BlackJack.ProjectU.Battle;
using UnityEngine;

namespace BlackJack.ProjectU.Drama;

public class DramaFrameStop : DramaBase
{
	private float m_duration;

	private float m_curTime;

	private int m_timeScaleId;

	public override bool TryGet(string _1, ref float _1)
	{
		if (_1 != null && _1 == "duration")
		{
			_1 = m_duration;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public override void Set(string _1, float _1)
	{
		if (_1 != null && _1 == "duration")
		{
			m_duration = _1;
		}
		base.Set(_1, _1);
	}

	public override bool ParseData()
	{
		return base.ParseData();
	}

	protected override void OnStart()
	{
		m_timeScaleId = Singleton<TimeScaleManager>.Instance.SetDynamicTimeScale(0f);
		base.OnStart();
	}

	protected override void OnTick(float _1)
	{
		base.OnTick(_1);
		if (!mbCheckEnd)
		{
			m_curTime += Time.unscaledDeltaTime;
			if (m_curTime > m_duration)
			{
				Singleton<TimeScaleManager>.Instance.ResetDynamicTimeScaleRef(ref m_timeScaleId);
				mbCheckEnd = true;
			}
		}
	}

	protected override void OnEnd()
	{
		base.OnEnd();
	}
}
