using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.WorldCommonCamera;

public class LookAtComponent : CameraComponent
{
	private WorldCameraContext Ctx;

	private Vector3 m_StartAimDir;

	private Quaternion m_StartAimRotation;

	private WorldCameraBlendInfo m_LookAtDestination;

	public bool IsBlending => m_LookAtDestination.isblending;

	public ref WorldCameraBlendInfo Destination => ref m_LookAtDestination;

	public override void Init(NewCameraTacticsBase owner, object option)
	{
		base.Init(owner, option);
		if (option is WorldCameraContext ctx)
		{
			Ctx = ctx;
		}
		m_LookAtDestination.Clear();
	}

	public override void WorldUpdate(float dt)
	{
		if (Ctx != null)
		{
			Ctx.lookAtBlending = m_LookAtDestination.isblending;
			if (m_LookAtDestination.isblending)
			{
				BlendLookAt(dt);
			}
		}
	}

	public void BeginBlend()
	{
		if (Ctx != null)
		{
			m_StartAimDir = Ctx.RealLookAt.position - Ctx.CurrentPosition;
			m_StartAimRotation = Ctx.CurrentRotation;
		}
	}

	private void BlendLookAt(float dtime)
	{
		m_LookAtDestination.leftTime -= dtime;
		float alpha = WorldCameraContext.GetAlpha(m_LookAtDestination.duration - m_LookAtDestination.leftTime, m_LookAtDestination.duration, m_LookAtDestination.blendStyle);
		if (alpha >= 1f)
		{
			Complete();
			return;
		}
		Vector3 vector = ResolveDestCameraPos();
		Quaternion quaternion = Quaternion.FromToRotation(Vector3.forward, m_LookAtDestination.Position - vector);
		quaternion = Quaternion.Euler(new Vector3(quaternion.eulerAngles.x, quaternion.eulerAngles.y, 0f));
		Ctx.RealLookAt.rotation = Quaternion.Lerp(m_StartAimRotation, quaternion, alpha);
	}

	public void Complete(bool applyToDestination = true)
	{
		if (Ctx != null && m_LookAtDestination.isblending)
		{
			if (applyToDestination)
			{
				Vector3 vector = ResolveDestCameraPos();
				Quaternion quaternion = Quaternion.FromToRotation(Vector3.forward, m_LookAtDestination.Position - vector);
				quaternion = Quaternion.Euler(new Vector3(quaternion.eulerAngles.x, quaternion.eulerAngles.y, 0f));
				Ctx.RealLookAt.rotation = quaternion;
			}
			m_StartAimDir = Ctx.RealLookAt.position - Ctx.CurrentPosition;
			m_StartAimRotation = Ctx.CurrentRotation;
			m_LookAtDestination.Clear();
			Ctx.lookAtBlending = false;
		}
	}

	private Vector3 ResolveDestCameraPos()
	{
		if (Ctx.followResult.IsBlending)
		{
			return Ctx.followResult.BlendTargetPos - Ctx.followResult.ArmDirAtAlphaOne * Vector3.forward * Ctx.followResult.BlendTargetSight;
		}
		return Ctx.RealFollow.position - Ctx.RealFollow.forward * Ctx.CurrentSight;
	}
}
