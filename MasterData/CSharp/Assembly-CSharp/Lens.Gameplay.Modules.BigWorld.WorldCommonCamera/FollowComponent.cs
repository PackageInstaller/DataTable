using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.WorldCommonCamera;

public class FollowComponent : CameraComponent
{
	private WorldCameraContext Ctx;

	private Vector3 m_StartFollowPos;

	private Quaternion m_StartFollowDir;

	private Quaternion m_TargetFollowDir;

	private float m_StartDistance;

	private WorldCameraBlendInfo m_FollowDestination;

	public bool IsBlending => m_FollowDestination.isblending;

	public ref WorldCameraBlendInfo Destination => ref m_FollowDestination;

	public override void Init(NewCameraTacticsBase owner, object option)
	{
		base.Init(owner, option);
		if (option is WorldCameraContext ctx)
		{
			Ctx = ctx;
		}
		m_FollowDestination.Clear();
	}

	public override void WorldUpdate(float dt)
	{
		if (Ctx != null)
		{
			Ctx.followResult.IsBlending = m_FollowDestination.isblending;
			if (m_FollowDestination.isblending)
			{
				Ctx.followResult.BlendTargetPos = m_FollowDestination.Position;
				Ctx.followResult.BlendTargetSight = m_FollowDestination.sight;
				Ctx.followResult.ArmDirAtAlphaOne = CalculateCameraArmDir(1f);
				BlendFollow(dt);
			}
		}
	}

	public void BeginBlend(Quaternion targetFollowDir)
	{
		if (Ctx != null)
		{
			m_TargetFollowDir = targetFollowDir;
			m_StartFollowPos = Ctx.RealFollow.position;
			m_StartFollowDir = Ctx.RealFollow.rotation;
			m_StartDistance = Ctx.CurrentSight;
		}
	}

	private void BlendFollow(float dtime)
	{
		m_FollowDestination.leftTime -= dtime;
		float alpha = WorldCameraContext.GetAlpha(m_FollowDestination.duration - m_FollowDestination.leftTime, m_FollowDestination.duration, m_FollowDestination.blendStyle);
		if (alpha >= 1f)
		{
			Complete(applyToDestination: true, dispatch: true);
			return;
		}
		Ctx.RealFollow.position = Vector3.Lerp(m_StartFollowPos, m_FollowDestination.Position, alpha);
		Ctx.RealFollow.rotation = CalculateCameraArmDir(alpha);
		Ctx.CurrentSight = Mathf.Lerp(m_StartDistance, m_FollowDestination.sight, alpha);
	}

	public void Complete(bool applyToDestination = true, bool dispatch = false)
	{
		if (Ctx != null && m_FollowDestination.isblending)
		{
			if (applyToDestination)
			{
				Ctx.RealFollow.position = m_FollowDestination.Position;
				Ctx.RealFollow.rotation = CalculateCameraArmDir(1f);
				Ctx.CurrentSight = m_FollowDestination.sight;
			}
			m_StartFollowPos = Ctx.RealFollow.position;
			m_StartFollowDir = Ctx.RealFollow.rotation;
			m_StartDistance = Ctx.CurrentSight;
			m_FollowDestination.Clear();
			Ctx.followResult.IsBlending = false;
			Ctx.OnFollowBlendComplete?.Invoke(dispatch);
		}
	}

	public Quaternion CalculateCameraArmDir(float alpha)
	{
		if (m_FollowDestination.target == null)
		{
			return Ctx.RealFollow.rotation;
		}
		switch (m_FollowDestination.cameraArmDirType)
		{
		case ECameraArmDirType.Current:
			return Quaternion.Slerp(m_StartFollowDir, m_TargetFollowDir, alpha);
		case ECameraArmDirType.ContinuousCurrent:
			return Quaternion.Slerp(m_StartFollowDir, Ctx.CurrentRotation, alpha);
		case ECameraArmDirType.FixedTargetDirection:
		{
			Vector3 eulerAngles2 = m_FollowDestination.Rotation.eulerAngles;
			return Quaternion.Slerp(m_StartFollowDir, Quaternion.Euler(eulerAngles2), alpha);
		}
		case ECameraArmDirType.FixedDirection:
		{
			Vector3 eulerAngles = m_FollowDestination.rotateOffset.eulerAngles;
			return Quaternion.Slerp(m_StartFollowDir, Quaternion.Euler(eulerAngles), alpha);
		}
		default:
			return Ctx.RealFollow.rotation;
		}
	}
}
