using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld.World.PerformAction;

public class PlayAnimationAction : BasePerformAction
{
	private string m_AnimName;

	private float m_CrossfadeTime;

	private float m_WaitTime;

	private bool m_NeedAutoStop;

	public void SetParam(string animName, float crossfadeTime, float waitTime, bool needAutoStop = false)
	{
		m_AnimName = animName;
		m_CrossfadeTime = crossfadeTime;
		m_WaitTime = waitTime;
		m_NeedAutoStop = needAutoStop;
	}

	protected override void OnStart()
	{
		base.OnStart();
		if (m_CrossfadeTime > 0f)
		{
			m_WorldEntity.CrossFade(m_AnimName, m_CrossfadeTime);
		}
		else
		{
			m_WorldEntity.Play(m_AnimName);
		}
		if (m_WaitTime < 0.01f)
		{
			float? stateLength = m_WorldEntity.data.animator.GetStateLength(m_AnimName);
			if (stateLength.HasValue)
			{
				m_WaitTime = stateLength.Value;
			}
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (m_NeedAutoStop && m_PassTime > m_WaitTime)
		{
			End();
		}
	}

	protected override void OnEnd(bool success = true)
	{
		base.OnEnd(success);
		if (!string.IsNullOrEmpty(m_AnimName) && m_WorldEntity.IsValid() && (bool)m_WorldEntity.data.animator)
		{
			m_WorldEntity.CrossFade(WorldConst.AnimationStateName.GetIdleStateName(m_WorldEntity.data.controlProperty.currentMoveType), 0.1f);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		m_AnimName = string.Empty;
		m_CrossfadeTime = 0f;
		m_WaitTime = 0f;
		m_NeedAutoStop = true;
	}
}
