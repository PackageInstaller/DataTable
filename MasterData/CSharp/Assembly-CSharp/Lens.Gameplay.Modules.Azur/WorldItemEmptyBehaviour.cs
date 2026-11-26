using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class WorldItemEmptyBehaviour : WorldItemBehaviourBaseV2<WorldItemEmptyConfig>
{
	private bool m_IsComplete;

	protected override void OnPlay(WorldItemEmptyConfig config)
	{
		m_PassTime = 0f;
		m_Duration = Mathf.Max(0f, config.delay);
		m_IsComplete = false;
	}

	protected override void OnTick(float deltaTime)
	{
		m_PassTime = m_Duration;
		m_IsComplete = true;
		m_IsPlaying = false;
	}

	public override void Pause()
	{
		m_IsPlaying = false;
	}

	public override void Resume()
	{
		if (!string.IsNullOrEmpty(m_CurrentPerformName) && !m_IsComplete)
		{
			m_IsPlaying = true;
		}
	}

	public override void StopAll()
	{
		m_IsPlaying = false;
		m_CurrentPerformName = string.Empty;
		m_DelayTimer = 0f;
		m_PassTime = 0f;
		m_Duration = 0f;
		m_IsComplete = false;
	}

	public override void SetNormalizedTime(string performName, float normalizedTime)
	{
		if (TryGetPerform(performName, out var perform))
		{
			m_CurrentPerformName = perform.performanceName;
			m_DelayTimer = 0f;
			m_Duration = Mathf.Max(0f, perform.delay);
			float num = Mathf.Clamp01(normalizedTime);
			m_PassTime = num * m_Duration;
			m_IsComplete = num >= 1f;
			m_IsPlaying = false;
		}
	}

	protected override void ResetRuntime()
	{
		base.ResetRuntime();
		m_IsComplete = false;
	}
}
