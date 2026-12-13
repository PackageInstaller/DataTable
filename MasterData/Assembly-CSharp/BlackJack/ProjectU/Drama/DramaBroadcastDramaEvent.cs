using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Drama;

public class DramaBroadcastDramaEvent : DramaBase
{
	private float m_duration;

	private int m_param1;

	private DramaEventType m_dramaEventType;

	private DramaEventArgs m_dramaEventArgs;

	private float mfTick;

	public override bool TryGet(string _1, ref int _1)
	{
		switch (_1)
		{
		case "param1":
			_1 = m_param1;
			return true;
		case "dramaEventType":
			_1 = (int)m_dramaEventType;
			return true;
		default:
			return base.TryGet(_1, ref _1);
		}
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
		switch (_1)
		{
		case "param1":
			m_param1 = _1;
			break;
		case "dramaEventType":
			m_dramaEventType = (DramaEventType)_1;
			break;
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
		TryGet("dramaEventType", ref m_dramaEventType);
		m_dramaEventArgs = new DramaEventArgs
		{
			m_param1 = m_param1
		};
		return base.ParseData();
	}

	protected override void OnStart()
	{
		Singleton<EventManager>.Instance._0024sNb(EventID.DramaEventStart, m_dramaEventArgs);
		base.OnStart();
	}

	protected override void OnEnd()
	{
		Singleton<EventManager>.Instance._0024RNb(EventID.DramaEventEnd);
		base.OnEnd();
	}

	protected override void OnTick(float _1)
	{
		mfTick += _1;
		if (mfTick > m_duration)
		{
			mbCheckEnd = true;
		}
	}
}
