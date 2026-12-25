using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Drama;

public class DramaCameraShake : DramaBase
{
	public enum ShakeType
	{
		Small,
		Middle,
		Large
	}

	private float m_amplitude = 1.5f;

	private float m_frequency = 2f;

	private float m_duration = 0.35f;

	private ShakeType m_shakeType = ShakeType.Middle;

	public override bool TryGet(string p1, ref int p2)
	{
		if (p1 != null && p1 == "ShakeType")
		{
			p2 = (int)m_shakeType;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public override bool TryGet(string p1, ref float p2)
	{
		if (p1 != null && p1 == "duration")
		{
			p2 = m_duration;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public override void Set(string p1, int p2)
	{
		if (p1 != null && p1 == "ShakeType")
		{
			m_shakeType = (ShakeType)p2;
		}
		base.Set(p1, p2);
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
		TryGet("ShakeType", ref m_shakeType);
		switch (m_shakeType)
		{
		case ShakeType.Small:
			m_duration = 0.2f;
			m_amplitude = 1.2f;
			m_frequency = 1.5f;
			break;
		case ShakeType.Middle:
			m_duration = 0.3f;
			m_amplitude = 2.2f;
			m_frequency = 2f;
			break;
		case ShakeType.Large:
			m_duration = 0.35f;
			m_amplitude = 2.5f;
			m_frequency = 2f;
			break;
		default:
			m_duration = 0.3f;
			m_amplitude = 1.2f;
			m_frequency = 2f;
			break;
		}
		base.ParseData();
		return true;
	}

	public override bool SetDataFromActionProcess(ActionProcess p1)
	{
		ActionProcessCameraShake actionProcessCameraShake = (ActionProcessCameraShake)p1;
		m_duration = actionProcessCameraShake.m_duration;
		m_amplitude = actionProcessCameraShake.m_amplitude;
		m_frequency = actionProcessCameraShake.m_frequency;
		return base.SetDataFromActionProcess(p1);
	}

	protected override void OnStart()
	{
		VirtualCameraShake.Shake(m_duration, m_amplitude, m_frequency, OnCompelteShake);
		base.OnStart();
	}

	private void OnCompelteShake()
	{
		mbCheckEnd = true;
	}

	public override void Stop()
	{
		VirtualCameraShake.Stop();
		base.Stop();
	}
}
