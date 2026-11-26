using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

public class AnimatorTimelineEntityGroupCountBehavior : IAnimatorTimelineBehavior, IClass, IAnimatorTimelineAudioGroupContext
{
	private AnimatorTimelineEntityGroupCountBehaviorData m_data;

	private AnimatorTimelineAudioGroupRuntimeContextSet m_audioGroupContexts;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public AnimatorTimelineBehaviorData data => m_data;

	public int startFrame { get; set; }

	public int endFrame { get; set; }

	public bool isStart { get; set; }

	public bool isLoop => false;

	public void OnReset()
	{
		m_data = null;
		m_audioGroupContexts = null;
		isStart = false;
	}

	public void Initialize(EntityHandle entity, AnimatorTimelineBehaviorData data)
	{
		m_data = data as AnimatorTimelineEntityGroupCountBehaviorData;
	}

	public void SetAudioGroupContext(AnimatorTimelineAudioGroupScope scope, string audioGroupId, AnimatorTimelineAudioGroupRuntimeContextSet contexts)
	{
		m_audioGroupContexts = contexts;
	}

	public void Start()
	{
		if (m_data != null)
		{
			m_audioGroupContexts?.IncrementGroupCount(m_data.groupScope, m_data.entityAudioGroupId);
		}
	}

	public void Update(int frame)
	{
	}

	public void End()
	{
	}

	public void Evaluate(int frame)
	{
	}

	public void Stop()
	{
	}

	public void PreStop()
	{
	}
}
