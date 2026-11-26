using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.WorldCommonCamera;

public class FovComponent : CameraComponent
{
	private WorldCameraContext Ctx;

	private float m_StartFov;

	private WorldCameraBlendInfo m_FovDestination;

	public bool IsBlending => m_FovDestination.isblending;

	public ref WorldCameraBlendInfo Destination => ref m_FovDestination;

	public override void Init(NewCameraTacticsBase owner, object option)
	{
		base.Init(owner, option);
		if (option is WorldCameraContext ctx)
		{
			Ctx = ctx;
		}
		m_FovDestination.Clear();
	}

	public override void WorldUpdate(float dt)
	{
		if (Ctx != null && m_FovDestination.isblending)
		{
			BlendFov(dt);
		}
	}

	public void BeginBlend()
	{
		if (Ctx != null)
		{
			m_StartFov = Ctx.CurrentFOV;
		}
	}

	private void BlendFov(float dtime)
	{
		m_FovDestination.leftTime -= dtime;
		float alpha = WorldCameraContext.GetAlpha(m_FovDestination.duration - m_FovDestination.leftTime, m_FovDestination.duration, WorldCameraConst.EBlendStyle.Linear);
		if (alpha >= 1f)
		{
			Complete();
		}
		else
		{
			Ctx.CurrentFOV = Mathf.Lerp(m_StartFov, m_FovDestination.fov, alpha);
		}
	}

	public void Complete(bool applyToDestination = true)
	{
		if (Ctx != null && m_FovDestination.isblending)
		{
			if (applyToDestination)
			{
				Ctx.CurrentFOV = m_FovDestination.fov;
			}
			m_StartFov = Ctx.CurrentFOV;
			m_FovDestination.Clear();
		}
	}
}
