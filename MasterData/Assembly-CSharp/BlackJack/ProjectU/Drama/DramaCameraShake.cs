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

	public override bool TryGet(string _1, ref int _1)
	{
		if (_1 != null && _1 == "ShakeType")
		{
			_1 = (int)m_shakeType;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public override bool TryGet(string _1, ref float _1)
	{
		if (_1 != null && _1 == "duration")
		{
			_1 = m_duration;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public override void Set(string _1, int _1)
	{
		if (_1 != null && _1 == "ShakeType")
		{
			m_shakeType = (ShakeType)_1;
		}
		base.Set(_1, _1);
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

	public override bool SetDataFromActionProcess(ActionProcess _1)
	{
		ActionProcessCameraShake actionProcessCameraShake = (ActionProcessCameraShake)_1;
		m_duration = actionProcessCameraShake.m_duration;
		m_amplitude = actionProcessCameraShake.m_amplitude;
		m_frequency = actionProcessCameraShake.m_frequency;
		return base.SetDataFromActionProcess(_1);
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
