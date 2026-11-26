using Cysharp.Threading.Tasks;
using Gameplay.Utility;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldTimelineSystem : BaseManualUpdateSystem, ITransmit
{
	private EntityHandle m_EntityHandle;

	private WorldTimelineBehavior m_TimelineBehavior;

	public override string className { get; set; } = "WorldTimelineSystem";

	public override bool isUpdateFrameAble { get; }

	public override bool IsUpdateOnce => false;

	public override bool staticBeforeUpdateCondition => false;

	public override bool staticLateUpdateCondition => false;

	public override async UniTask Initialize(EntityHandle handle)
	{
		m_EntityHandle = handle;
		WorldEntity entity = m_EntityHandle.GetEntity<WorldEntity>();
		if (!entity.model.transform.TryGetComponent<WorldTimelineBehavior>(out var component))
		{
			component = entity.model.gameObject.AddComponent<WorldTimelineBehavior>();
			component.CollectPlayableDirectors();
		}
		m_TimelineBehavior = component;
		m_TimelineBehavior.Init();
		entity.worldData.SetWorldTimelineBehavior(m_TimelineBehavior);
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
	}

	public override void OnBeforeUpdate()
	{
	}

	public override void OnUpdateDeltaTime(float deltaTime)
	{
		using (new ProfilerScopeName("WorldTimelineSystem::OnUpdate"))
		{
			WorldEntity entity = m_EntityHandle.GetEntity<WorldEntity>();
			m_TimelineBehavior.Tick(deltaTime * entity.data.timeScale);
		}
	}

	public override void OnLateUpdate()
	{
	}

	public override void OnReset()
	{
		m_TimelineBehavior.Reset();
		m_TimelineBehavior = null;
		m_EntityHandle = null;
		base.OnReset();
	}

	public override bool CheckDirty()
	{
		if (m_EntityHandle != null && m_TimelineBehavior != null)
		{
			return m_TimelineBehavior.HasPlayingTimeline();
		}
		return false;
	}

	public override void OnManualUpdate(float deltaTime)
	{
		OnUpdateDeltaTime(deltaTime);
		IsNeedUpdate = m_TimelineBehavior.HasPlayingTimeline();
	}
}
