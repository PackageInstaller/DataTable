using System;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Tick;

namespace BlackJack.ProjectU.Battle;

public abstract class ProcessClip : ClassPoolObj
{
	private bool m_isStart;

	public Action<ProcessClip> actionOnEnd;

	private Timer m_timer;

	private bool m_isInstant;

	public virtual bool canStart => true;

	public virtual bool needStop => false;

	public bool isStart => m_isStart;

	public bool isDelayEnding
	{
		get
		{
			if (m_timer != null)
			{
				return m_timer.isActive;
			}
			return false;
		}
	}

	public virtual bool isInstant
	{
		get
		{
			return m_isInstant;
		}
		set
		{
			m_isInstant = value;
		}
	}

	public virtual void Init()
	{
	}

	private void OnTimeUp()
	{
		End();
	}

	public virtual void UnInit()
	{
		OnUninit();
		this.Release();
	}

	public void Start()
	{
		if (m_isStart)
		{
			Debug.Log($"[SkipBattle] Cannot Start Clip Started, clip:{GetType().Name}, isInstant:{isInstant}, isDelayEnding:{isDelayEnding}, isSkipping:{BattleStaticVar.isSkippingBattlePerformance}, onlySendProcess:{BattleStaticVar.onlySendProcess}, stack:{Environment.StackTrace}");
		}
		else
		{
			m_isStart = true;
			OnStartClip();
		}
	}

	public void End()
	{
		if (m_isStart)
		{
			m_isStart = false;
			OnEndClip();
			if (actionOnEnd != null)
			{
				Action<ProcessClip> action = actionOnEnd;
				actionOnEnd = null;
				action(this);
			}
		}
	}

	public void DelayEnd(float p1, bool p2 = true)
	{
		if (p1 > float.Epsilon || !p2)
		{
			if (m_timer == null)
			{
				m_timer = Singleton<ClassPoolManager>.Instance.Fetch<Timer>();
				m_timer.actionTimeUp = OnTimeUp;
			}
			m_timer.Start(p1);
		}
		else
		{
			End();
		}
	}

	public void StopDelayEnd(bool p1)
	{
		if (m_timer != null)
		{
			if (p1)
			{
				m_timer.Finish();
			}
			else
			{
				m_timer.Stop();
			}
		}
	}

	public void Skip()
	{
		m_isStart = false;
		OnSkipClip();
	}

	public void Update(float p1)
	{
		if (m_timer != null)
		{
			m_timer.Tick(p1);
		}
		OnUpdate(p1);
	}

	protected virtual void OnUninit()
	{
	}

	protected virtual void OnStartClip()
	{
	}

	protected virtual void OnEndClip()
	{
	}

	protected virtual void OnSkipClip()
	{
	}

	protected virtual void OnUpdate(float p1)
	{
	}

	public override void OnRelease()
	{
		actionOnEnd = null;
		m_isStart = false;
		m_isInstant = false;
		if (m_timer != null)
		{
			m_timer.Release();
			m_timer = null;
		}
	}
}
