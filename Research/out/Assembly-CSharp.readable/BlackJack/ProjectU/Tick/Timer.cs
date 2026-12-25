using System;
using BlackJack.ProjectU.Other;

namespace BlackJack.ProjectU.Tick;

public class Timer : ClassPoolObj
{
	private float m_targetTime;

	private float m_curTime;

	public Action actionTimeUp;

	public Action<int> actionTimeUpInt;

	public int id { get; set; }

	public bool isActive { get; private set; }

	public bool isFinished { get; private set; }

	public float curTime => m_curTime;

	public float targetTime => m_targetTime;

	public float leftTime => m_targetTime - m_curTime;

	public float normalized
	{
		get
		{
			if (!(m_targetTime > 0f))
			{
				return 1f;
			}
			return m_curTime / m_targetTime;
		}
	}

	public void Tick(float p1)
	{
		if (isActive)
		{
			m_curTime += p1;
			if (m_curTime >= m_targetTime)
			{
				m_curTime = m_targetTime;
				Finish();
			}
		}
	}

	public void Start(float p1, Action p2 = null)
	{
		isFinished = false;
		isActive = true;
		m_curTime = 0f;
		m_targetTime = p1;
		actionTimeUp = p2;
	}

	public void Start(float p1, Action<int> p2 = null)
	{
		isFinished = false;
		isActive = true;
		m_curTime = 0f;
		m_targetTime = p1;
		actionTimeUpInt = p2;
	}

	public void Start(float p1)
	{
		isFinished = false;
		isActive = true;
		m_curTime = 0f;
		m_targetTime = p1;
	}

	public void Stop()
	{
		isActive = false;
		isFinished = true;
	}

	public void Pause()
	{
		isActive = false;
	}

	public void Resume()
	{
		isActive = true;
	}

	public void Finish()
	{
		isActive = false;
		isFinished = true;
		if (actionTimeUp != null)
		{
			try
			{
				actionTimeUp();
			}
			catch (Exception ex)
			{
				Debug.LogError(ex.Message + ex.StackTrace);
			}
		}
		if (actionTimeUpInt != null)
		{
			try
			{
				actionTimeUpInt(id);
			}
			catch (Exception ex2)
			{
				Debug.LogError(ex2.Message + ex2.StackTrace);
			}
		}
	}

	public void Reset()
	{
		m_curTime = 0f;
		isFinished = true;
		isActive = false;
		actionTimeUp = null;
		actionTimeUpInt = null;
	}

	public override void OnRelease()
	{
		Reset();
	}
}
