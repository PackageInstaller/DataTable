using System;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.World;

public class WorldAnimLoop : WorldAnimHandlerBase
{
	private string m_LoopAnimName;

	private string m_EndAnimName;

	private bool m_IsEndComplete;

	private Action m_OnEndAnimComplete;

	private float m_EndStartTimeStamp;

	private float m_WeaponEndShowTime;

	protected override void ProcessAnimName(string originalAnimName, float waitTime)
	{
		m_AnimName = WorldAnimationConst.GetStartName(originalAnimName);
		m_LoopAnimName = WorldAnimationConst.GetLoopName(originalAnimName);
		m_EndAnimName = WorldAnimationConst.GetEndName(originalAnimName);
		m_WaitTime = ((waitTime == 0f) ? float.MaxValue : waitTime);
	}

	public override void OnReset()
	{
		base.OnReset();
		m_LoopAnimName = null;
		m_EndAnimName = null;
		m_IsEndComplete = false;
		m_EndStartTimeStamp = float.MinValue;
	}

	private void OnEndAnimComplete()
	{
		m_IsEndComplete = true;
		CheckComplete();
	}

	public override void Update(float dt)
	{
		m_Timer += dt;
		if (!m_TimerComplete && m_Timer >= m_WaitTime)
		{
			m_TimerComplete = true;
			m_EndStartTimeStamp = m_Timer;
			OnUpdate(dt);
			CheckComplete();
		}
	}

	protected override void CheckComplete()
	{
		if (!m_AnimComplete && !m_TimerComplete)
		{
			return;
		}
		if (m_IsEndComplete)
		{
			Action<int, bool> onGroupComplete = m_OnGroupComplete;
			m_OnGroupComplete = null;
			onGroupComplete?.Invoke(m_HandlerId, arg2: true);
		}
		else if (m_TimerComplete)
		{
			if (m_OnEndAnimComplete == null)
			{
				m_OnEndAnimComplete = OnEndAnimComplete;
			}
			m_Owner.PlayAnim(m_EndAnimName, 0.2f, 0f, m_OnEndAnimComplete);
		}
	}

	protected override void OnPrePlay()
	{
		if (m_BindWeaponHandlerId != 0)
		{
			float animLength = m_Owner.GetAnimLength(m_EndAnimName);
			m_WeaponEndShowTime = Mathf.Max(0f, animLength - 1f);
		}
	}

	protected override void OnUpdate(float dt)
	{
		if (m_BindWeaponHandlerId != 0 && m_Timer - m_EndStartTimeStamp >= m_WeaponEndShowTime)
		{
			RecycleWeapon();
		}
	}

	[Obsolete("废弃了")]
	public override void OnSwitchViewType(bool isEntity2VATInstance)
	{
		if (m_Owner == null)
		{
			return;
		}
		EWorldAnimHandlerPlayAnimType playType = ((!isEntity2VATInstance) ? EWorldAnimHandlerPlayAnimType.Entity : EWorldAnimHandlerPlayAnimType.VATInstance);
		if (m_TimerComplete)
		{
			float animLength = m_Owner.GetAnimLength(m_EndAnimName);
			float num = m_Timer - m_EndStartTimeStamp;
			num /= animLength;
			if (num < 1f)
			{
				if (m_OnEndAnimComplete == null)
				{
					m_OnEndAnimComplete = OnEndAnimComplete;
				}
				m_Owner.PlayAnim(m_EndAnimName, 0f, num, m_OnEndAnimComplete, playType);
			}
			else
			{
				OnEndAnimComplete();
			}
		}
		else
		{
			float animLength2 = m_Owner.GetAnimLength(m_AnimName);
			if (m_Timer < animLength2)
			{
				float atNormalizedTime = m_Timer / animLength2;
				m_Owner.PlayAnim(m_AnimName, 0f, atNormalizedTime, m_OnAnimComplete, playType);
				return;
			}
			float animLength3 = m_Owner.GetAnimLength(m_LoopAnimName);
			float num2 = (m_Timer - animLength2) % animLength3;
			num2 /= animLength3;
			m_Owner.PlayAnim(m_LoopAnimName, 0f, num2, m_OnAnimComplete, playType);
		}
	}
}
