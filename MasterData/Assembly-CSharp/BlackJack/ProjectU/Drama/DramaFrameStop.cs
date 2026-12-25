using BlackJack.ProjectU.Battle;
using UnityEngine;

namespace BlackJack.ProjectU.Drama;

public class DramaFrameStop : DramaBase
{
	private float m_duration;

	private float m_curTime;

	private int m_timeScaleId;

	public override bool TryGet(string p1, ref float p2)
	{
		if (p1 != null && p1 == "duration")
		{
			p2 = m_duration;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public override void Set(string p1, float p2)
	{
		if (p1 != null && p1 == "duration")
		{
			m_duration = p2;
		}
		base.Set(p1, p2);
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

	protected override void OnTick(float p1)
	{
		base.OnTick(p1);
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
