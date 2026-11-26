using System;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Lens.Gameplay.Modules.Azur;

public class PlayAnimationProcess : BaseProcess
{
	private int m_entityId;

	private string m_animName;

	private string m_preAnimName;

	private bool m_wait_turn;

	public static PlayAnimationProcess GetProcess(int entityId, string animName, Action endCallBack = null)
	{
		PlayAnimationProcess playAnimationProcess = ClassManager.Get<PlayAnimationProcess>();
		playAnimationProcess.m_entityId = entityId;
		playAnimationProcess.m_animName = animName;
		playAnimationProcess.Init(endCallBack);
		return playAnimationProcess;
	}

	public override void OnReset()
	{
		base.OnReset();
		m_entityId = 0;
		m_animName = string.Empty;
	}

	protected override void OnStart()
	{
		base.OnStart();
		EntityHandle entity = EntityManager.GetEntity(m_entityId);
		if (entity != null && entity.entity != null)
		{
			if (entity.entity.state.currentFsmStateType == EFsmStateType.Turn)
			{
				m_wait_turn = true;
			}
			else
			{
				entity.entity.PlayAnimation(m_animName);
			}
		}
		else
		{
			End();
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		EntityHandle entity = EntityManager.GetEntity(m_entityId);
		if (entity != null && entity.entity != null)
		{
			if (m_wait_turn)
			{
				if (entity.entity.state.currentFsmStateType != EFsmStateType.Turn)
				{
					m_wait_turn = false;
					entity.entity.PlayAnimation(m_animName);
				}
			}
			else
			{
				AnimatorStateInfo currentAnimatorStateInfo = entity.entity.data.animator.GetCurrentAnimatorStateInfo(0);
				if (currentAnimatorStateInfo.name != m_animName || currentAnimatorStateInfo.normalizedTime >= 0.9900000095367432)
				{
					End();
				}
			}
		}
		else
		{
			End();
		}
	}
}
