namespace BlackJack.TAT.Common;

public class CTimer
{
	public class CCallback
	{
		public delegate void Callback(CTimer p1, ref object p2);

		public delegate object UserData();

		public Callback m_onInitialize;

		public Callback m_onUpdate;

		public Callback m_onFinish;

		public Callback m_onCancel;

		public object m_userData;

		public CCallback(Callback p1, Callback p2, Callback p3, Callback p4, UserData p5)
		{
			m_onInitialize = p1;
			m_onUpdate = p2;
			m_onFinish = p3;
			m_onCancel = p4;
			if (p5 != null)
			{
				m_userData = p5();
			}
		}
	}

	private CCallback m_callback;

	private float m_interval;

	private float m_length;

	private float m_deltaTime;

	private float m_totalTime;

	public float Length => m_length;

	public float TotalTime => m_totalTime;

	public void Initialize(CCallback p1, float p2 = 0f, float p3 = 0f)
	{
		m_callback = p1;
		m_interval = p2;
		m_length = p3;
		m_deltaTime = 0f;
		m_totalTime = 0f;
		if (m_callback != null && m_callback.m_onInitialize != null)
		{
			m_callback.m_onInitialize(this, ref m_callback.m_userData);
		}
	}

	public void Update(float p1)
	{
		if (m_callback != null && m_callback.m_onUpdate != null)
		{
			if (m_interval > 0f)
			{
				m_deltaTime += p1;
				while (m_deltaTime >= m_interval)
				{
					m_callback.m_onUpdate(this, ref m_callback.m_userData);
					m_deltaTime -= m_interval;
				}
			}
			else
			{
				m_callback.m_onUpdate(this, ref m_callback.m_userData);
			}
		}
		m_totalTime += p1;
		if (m_length > 0f && m_totalTime >= m_length)
		{
			Cancel();
			if (m_callback != null && m_callback.m_onFinish != null)
			{
				m_callback.m_onFinish(this, ref m_callback.m_userData);
			}
		}
	}

	public void Cancel()
	{
		Singleton<CTimerManager>.Instance().Free(this);
		if (m_callback != null && m_callback.m_onCancel != null)
		{
			m_callback.m_onCancel(this, ref m_callback.m_userData);
		}
	}
}
