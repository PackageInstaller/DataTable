namespace BlackJack.TAT.Common;

public class CTimer
{
	public class CCallback
	{
		public delegate void Callback(CTimer _1, ref object _1);

		public delegate object UserData();

		public Callback m_onInitialize;

		public Callback m_onUpdate;

		public Callback m_onFinish;

		public Callback m_onCancel;

		public object m_userData;

		public CCallback(Callback _1, Callback _1, Callback _1, Callback _1, UserData _1)
		{
			m_onInitialize = _1;
			m_onUpdate = _1;
			m_onFinish = _1;
			m_onCancel = _1;
			if (_1 != null)
			{
				m_userData = _1();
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

	public void Initialize(CCallback _1, float _1 = 0f, float _1 = 0f)
	{
		m_callback = _1;
		m_interval = _1;
		m_length = _1;
		m_deltaTime = 0f;
		m_totalTime = 0f;
		if (m_callback != null && m_callback.m_onInitialize != null)
		{
			m_callback.m_onInitialize(this, ref m_callback.m_userData);
		}
	}

	public void Update(float _1)
	{
		if (m_callback != null && m_callback.m_onUpdate != null)
		{
			if (m_interval > 0f)
			{
				m_deltaTime += _1;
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
		m_totalTime += _1;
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
