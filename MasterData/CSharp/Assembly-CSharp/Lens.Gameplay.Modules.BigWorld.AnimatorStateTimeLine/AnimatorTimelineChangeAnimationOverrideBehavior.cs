using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

public class AnimatorTimelineChangeAnimationOverrideBehavior : IAnimatorTimelineBehavior, IClass
{
	private AnimatorTimelineChangeAnimationOverrideBehaviorData m_data;

	private EntityHandle m_entity;

	private int m_currentOverrideIndex;

	private int m_targetOverrideIndex;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public AnimatorTimelineBehaviorData data => m_data;

	public int startFrame { get; set; }

	public int endFrame { get; set; }

	public bool isStart { get; set; }

	public bool isLoop => false;

	public void OnReset()
	{
		m_entity = null;
	}

	public void Initialize(EntityHandle entity, AnimatorTimelineBehaviorData data)
	{
		m_data = data as AnimatorTimelineChangeAnimationOverrideBehaviorData;
		m_entity = entity;
		m_currentOverrideIndex = m_data.currentOverrideIndex;
		m_targetOverrideIndex = m_data.targetOverrideIndex;
	}

	public void Start()
	{
		Entity entity = m_entity.GetEntity<Entity>();
		if (entity != null && entity.data.animator.GetOverrideTypeId() == m_currentOverrideIndex)
		{
			entity.data.animator.SetOverrideTypeId(m_targetOverrideIndex);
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
