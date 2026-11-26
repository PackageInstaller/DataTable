using System;
using Azur.Gameplay.Log;
using Lens.Framework;

namespace Azur.Gameplay.World;

public abstract class WorldAnimHandlerBase : IClass
{
	private const float ANIM_COMPLETE_TIMEOUT = 30f;

	protected int m_HandlerId;

	protected WorldAnimHandlerManager m_Owner;

	protected string m_AnimName;

	protected float m_WaitTime;

	protected int m_WeaponId;

	protected float m_Timer;

	protected int m_BindWeaponHandlerId;

	protected Action<int, bool> m_OnGroupComplete;

	protected Action m_OnAnimComplete;

	protected bool m_AnimComplete;

	protected bool m_TimerComplete;

	public int HandlerId => m_HandlerId;

	public int BindWeaponHandlerId => m_BindWeaponHandlerId;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Init(int handlerId, WorldAnimHandlerManager owner)
	{
		m_HandlerId = handlerId;
		m_Owner = owner;
	}

	public virtual void OnReset()
	{
		m_AnimName = null;
		m_WaitTime = 0f;
		m_OnGroupComplete = null;
		m_HandlerId = 0;
		m_AnimComplete = false;
		m_TimerComplete = false;
		m_WeaponId = 0;
		RecycleWeapon();
		m_Owner = null;
	}

	public void SetNoNeed2ListenAnimComplete()
	{
		m_AnimComplete = true;
	}

	public virtual void Update(float dt)
	{
		m_Timer += dt;
		if (!m_AnimComplete && m_Timer >= 30f)
		{
			m_AnimComplete = true;
			CheckComplete();
		}
		if (!m_TimerComplete && m_Timer >= m_WaitTime)
		{
			m_TimerComplete = true;
			OnUpdate(dt);
			CheckComplete();
		}
	}

	public bool PlayAnim(string animName, float waitTime = 0f, int weaponId = 0, Action<int, bool> onGroupComplete = null, float crossFadeTime = 0.2f)
	{
		if (m_Owner == null)
		{
			MJLog.LogError("VATWorldAnim: 播放动画失败, Handler没有初始化, animName: {0}", animName, ELogModule.WorldNpc);
			m_OnGroupComplete?.Invoke(m_HandlerId, arg2: false);
			return false;
		}
		m_AnimComplete = ((animName == "story_idle" || animName == "Idle") ? true : false);
		m_TimerComplete = false;
		m_Timer = 0f;
		ProcessAnimName(animName, waitTime);
		m_WeaponId = weaponId;
		m_OnGroupComplete = onGroupComplete;
		InitWeapon();
		OnPrePlay();
		if (m_OnAnimComplete == null)
		{
			m_OnAnimComplete = OnAnimComplete;
		}
		return m_Owner.PlayAnim(m_AnimName, crossFadeTime, 0f, m_OnAnimComplete);
	}

	private void OnAnimComplete()
	{
		if (!m_AnimComplete)
		{
			m_AnimComplete = true;
			CheckComplete();
		}
	}

	protected virtual void CheckComplete()
	{
		if (m_AnimComplete && m_TimerComplete)
		{
			m_Owner?.Back2Idle();
			if (m_OnGroupComplete != null)
			{
				Action<int, bool> onGroupComplete = m_OnGroupComplete;
				m_OnGroupComplete = null;
				onGroupComplete?.Invoke(m_HandlerId, arg2: true);
			}
		}
	}

	public void ForceComplete(bool needCompleteCB)
	{
		if (!m_TimerComplete)
		{
			m_TimerComplete = true;
			if (!needCompleteCB)
			{
				m_OnGroupComplete = null;
			}
			CheckComplete();
		}
	}

	protected abstract void ProcessAnimName(string originalAnimName, float waitTime);

	protected virtual void OnPrePlay()
	{
	}

	protected virtual void OnUpdate(float dt)
	{
	}

	protected void InitWeapon()
	{
		if (m_WeaponId != 0)
		{
			m_Owner.InitWeapon(m_WeaponId, out m_BindWeaponHandlerId);
		}
	}

	protected void RecycleWeapon()
	{
		m_Owner?.RecycleWeapon(m_BindWeaponHandlerId);
		m_BindWeaponHandlerId = 0;
	}

	public virtual void OnSwitchViewType(bool isEntity2VATInstance)
	{
		if (m_Owner == null)
		{
			return;
		}
		float animLength = m_Owner.GetAnimLength(m_AnimName);
		float num = m_Timer / animLength;
		if (!(num >= 1f))
		{
			if (isEntity2VATInstance)
			{
				m_Owner.PlayAnim(m_AnimName, 0f, num, m_OnAnimComplete, EWorldAnimHandlerPlayAnimType.VATInstance);
			}
			else
			{
				m_Owner.PlayAnim(m_AnimName, 0f, num, m_OnAnimComplete, EWorldAnimHandlerPlayAnimType.Entity);
			}
		}
	}
}
