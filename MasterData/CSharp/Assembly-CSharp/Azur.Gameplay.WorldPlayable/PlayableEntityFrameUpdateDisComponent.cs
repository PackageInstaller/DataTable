using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableEntityFrameUpdateDisComponent : PlayableObjectComponent
{
	private bool m_HasSet;

	private Entity m_Entity;

	protected override void OnCreate()
	{
		m_HasSet = false;
	}

	protected override void OnDispose()
	{
		if (m_HasSet)
		{
			m_Entity?.ResetFrameUpdatePriorityDistance();
		}
		m_HasSet = false;
		m_Entity = null;
	}

	public void SetData(float distance)
	{
		if (!playableObjectBase.TryGetWorldEntity(out var entityHandle))
		{
			MJLog.LogError("PlayableEntityFrameUpdateDisComponent SetData failed, targetEntity is null");
			return;
		}
		m_Entity = entityHandle.entity;
		if (distance > 0f)
		{
			m_HasSet = true;
			m_Entity.SetFrameUpdatePriorityDistance(distance);
		}
	}
}
