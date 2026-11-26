using System;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Tools.TimelineExtensions;

[Serializable]
public class EntityMoveToPlayerBehaviour : TimelineSpanBehaviour
{
	public Vector3 PlayerOffset;

	public EEaseInOutType m_BlendStyle = EEaseInOutType.EaseInOut;

	private Vector3 m_StartPos;

	private Animator m_Animator;

	private bool m_IsPlaying;

	public override void OnActionStart()
	{
		Transform transform = m_Binding as Transform;
		if (!(transform == null))
		{
			m_StartPos = transform.position;
			m_Animator = transform.GetComponent<Animator>();
			if (m_Animator != null)
			{
				m_Animator.enabled = false;
			}
		}
	}

	public override void OnActionStop()
	{
		_ = m_Binding as Transform == null;
	}

	public override void OnActionUpdate(float curTime)
	{
		Transform transform = m_Binding as Transform;
		if (!(transform == null))
		{
			Vector3 zero = Vector3.zero;
			zero = ((EntityManager.ControllingEntity == null || EntityManager.ControllingEntity.entity.transform == null || !EntityManager.ControllingEntity.entity.transform.IsTransformValid()) ? (m_StartPos + PlayerOffset) : (EntityManager.ControllingEntity.entity.transform.position + PlayerOffset));
			float alpha = GameplayMathUtil.GetAlpha(curTime, (float)m_duration, m_BlendStyle);
			transform.position = Vector3.Lerp(m_StartPos, zero, alpha);
		}
	}
}
