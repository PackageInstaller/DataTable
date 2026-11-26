using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class WorldItemSetActiveBehaviour : WorldItemBehaviourBaseV2<WorldItemSetActivePerformance>
{
	private bool m_TargetIsActive;

	private bool m_Applied;

	protected override void OnPlay(WorldItemSetActivePerformance perform)
	{
		m_TargetIsActive = perform.isActive;
		m_PassTime = 0f;
		m_Applied = false;
	}

	protected override void OnTick(float deltaTime)
	{
		if (!m_Applied)
		{
			ApplySetActive();
		}
	}

	protected override void OnStop(string performName)
	{
	}

	public override void StopAll()
	{
		m_IsPlaying = false;
		m_CurrentPerformName = string.Empty;
		m_TargetIsActive = false;
		m_PassTime = 0f;
		m_Applied = false;
	}

	public override void SetNormalizedTime(string performName, float normalizedTime)
	{
		if (TryGetPerform(performName, out var perform))
		{
			m_CurrentPerformName = perform.performanceName;
			m_TargetIsActive = perform.isActive;
			float num = ((perform.delay < 0f) ? 0f : perform.delay);
			m_PassTime = Mathf.Max(0f, normalizedTime) * num;
			if (!m_Applied && m_PassTime >= num)
			{
				ApplySetActive();
			}
		}
	}

	public override void Resume()
	{
		if (!string.IsNullOrEmpty(m_CurrentPerformName) && !m_Applied)
		{
			m_IsPlaying = true;
		}
	}

	public override void Pause()
	{
		m_IsPlaying = false;
	}

	private void ApplySetActive()
	{
		if (!m_Applied)
		{
			m_Applied = true;
			m_IsPlaying = false;
			gameObject.SetActive(m_TargetIsActive);
		}
	}
}
