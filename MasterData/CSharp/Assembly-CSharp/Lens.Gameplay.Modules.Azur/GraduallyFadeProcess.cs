using System;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur;

public class GraduallyFadeProcess : BaseProcess
{
	private int m_EntityId;

	private bool m_IsVisible;

	private float m_Duration;

	public static GraduallyFadeProcess GetProcess(int entityId, bool visible, float duration, Action endCallBack = null)
	{
		GraduallyFadeProcess graduallyFadeProcess = ClassManager.Get<GraduallyFadeProcess>();
		graduallyFadeProcess.m_EntityId = entityId;
		graduallyFadeProcess.m_IsVisible = visible;
		graduallyFadeProcess.m_Duration = duration;
		graduallyFadeProcess.Init(endCallBack);
		return graduallyFadeProcess;
	}

	public override void OnReset()
	{
		base.OnReset();
		m_EntityId = 0;
		m_Duration = 0f;
		m_IsVisible = false;
	}

	protected override void OnStart()
	{
		base.OnStart();
		EntityHandle entity = EntityManager.GetEntity(m_EntityId);
		if (entity != null && entity.entity != null && entity.entity is AliveEntity aliveEntity)
		{
			aliveEntity.GraduallyFade(visible: true, 1f, OnGraduallyFadeEnd);
		}
		else
		{
			End();
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
	}

	private void OnGraduallyFadeEnd()
	{
		End();
	}
}
