using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("播放Aniamtor动画", 0)]
[Description("播放Aniamtor动画")]
public class PlayAnimatorAction : CommonUpdateBaseAction
{
	[Name("动画名称", 0)]
	public BBParameter<string> m_AnimationName;

	[Name("过渡时间", 0)]
	public BBParameter<float> m_CrossTime;

	private Animator m_Animator;

	protected override EStartStatus OnStart()
	{
		m_Animator = GetObjectAnimator();
		if ((bool)m_Animator)
		{
			m_Animator.CrossFade(m_AnimationName.value, m_CrossTime.value);
			return EStartStatus.Running;
		}
		return EStartStatus.Failure;
	}

	protected override bool OnPlay()
	{
		if (!m_Animator)
		{
			return false;
		}
		AnimatorStateInfo currentAnimatorStateInfo = m_Animator.GetCurrentAnimatorStateInfo(0);
		if (currentAnimatorStateInfo.IsName(m_AnimationName.value))
		{
			if ((double)currentAnimatorStateInfo.normalizedTime >= 0.99)
			{
				OnEndPlay();
			}
		}
		else
		{
			OnEndPlay();
		}
		return true;
	}

	protected override void OnEnd(bool interrupted)
	{
		m_Animator = null;
	}

	private Animator GetObjectAnimator()
	{
		GameObject gameObject = entity?.GetEntity<AliveEntity>()?.model?.gameObject;
		Animator animator = gameObject?.GetComponent<Animator>();
		if (animator == null)
		{
			animator = gameObject?.GetComponentInChildren<Animator>(includeInactive: true);
		}
		return animator;
	}
}
