using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Drama;

public class DramaBroadcastDramaEvent : DramaBase
{
	private float m_duration;

	private int m_param1;

	private DramaEventType m_dramaEventType;

	private DramaEventArgs m_dramaEventArgs;

	private float mfTick;

	public override bool TryGet(string p1, ref int p2)
	{
		switch (p1)
		{
		case "param1":
			p2 = m_param1;
			return true;
		case "dramaEventType":
			p2 = (int)m_dramaEventType;
			return true;
		default:
			return base.TryGet(p1, ref p2);
		}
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
		switch (p1)
		{
		case "param1":
			m_param1 = p2;
			break;
		case "dramaEventType":
			m_dramaEventType = (DramaEventType)p2;
			break;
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
		TryGet("dramaEventType", ref m_dramaEventType);
		m_dramaEventArgs = new DramaEventArgs
		{
			m_param1 = m_param1
		};
		return base.ParseData();
	}

	protected override void OnStart()
	{
		Singleton<EventManager>.Instance._0024BOb(EventID.DramaEventStart, m_dramaEventArgs);
		base.OnStart();
	}

	protected override void OnEnd()
	{
		Singleton<EventManager>.Instance._0024bOb(EventID.DramaEventEnd);
		base.OnEnd();
	}

	protected override void OnTick(float p1)
	{
		mfTick += p1;
		if (mfTick > m_duration)
		{
			mbCheckEnd = true;
		}
	}
}
