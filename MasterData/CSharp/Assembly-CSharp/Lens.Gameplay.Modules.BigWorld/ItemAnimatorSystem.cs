using Cysharp.Threading.Tasks;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class ItemAnimatorSystem : ISystem, IClass, ITransmit
{
	private EntityHandle m_Entity;

	private Animator m_Animator;

	private bool m_OriginalAnimatorState;

	private bool m_CachedAnimatorState;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "ItemAnimatorSystem";

	public bool isUpdateFrameAble { get; } = true;

	public void OnReset()
	{
		if (m_Animator != null)
		{
			m_Animator.enabled = m_OriginalAnimatorState;
		}
		m_Animator = null;
		m_Entity = null;
		m_CachedAnimatorState = true;
		m_OriginalAnimatorState = true;
	}

	public async UniTask Initialize(EntityHandle entity)
	{
		m_Entity = entity;
		m_Animator = m_Entity?.GetEntity<AliveEntity>().model.Get<Animator>();
		if (m_Animator != null)
		{
			m_OriginalAnimatorState = m_Animator.enabled;
		}
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.Pause:
			TryDisableAnimator();
			break;
		case ETransmitType.Resume:
			ResumeAnimator();
			break;
		}
	}

	private void TryDisableAnimator()
	{
		if (m_Animator != null)
		{
			m_CachedAnimatorState = m_Animator.enabled;
			m_Animator.enabled = false;
		}
	}

	private void ResumeAnimator()
	{
		if (m_Animator != null)
		{
			m_Animator.enabled = m_CachedAnimatorState;
			m_CachedAnimatorState = true;
		}
	}
}
