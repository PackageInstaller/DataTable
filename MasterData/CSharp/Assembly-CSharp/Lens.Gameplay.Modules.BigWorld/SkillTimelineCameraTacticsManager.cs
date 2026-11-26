using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class SkillTimelineCameraTacticsManager : NewCameraTacticsBase
{
	private ITimeline m_Timeline;

	public override void OnReset()
	{
		m_Timeline = null;
		base.OnReset();
	}

	public override void Initialize(GameObject cameraPrefab, GameObject parent, ECameraType type, bool isAutoDispose, bool isSetParent = false)
	{
		base.Initialize(cameraPrefab, parent, type, isAutoDispose, isSetParent);
		DefaultCameraPriorityType = ECameraPriorityType.SkillTimelineCamera;
	}

	public override void OnSwitchEnter()
	{
		base.OnSwitchEnter();
		EntityManager.MainPlayer.GetEntity<PlayerEntity>()?.Transmit(ETransmitType.ReSetDefaultListenerTransformation, null);
	}

	public override void OnSwitchExit()
	{
		base.OnSwitchExit();
		EntityManager.MainPlayer.GetEntity<PlayerEntity>()?.Transmit(ETransmitType.SetDefaultListenerTransformation, null);
	}

	public override void OnSwitchExitFinish()
	{
		base.OnSwitchExitFinish();
		m_Timeline?.ForceFree();
		m_Timeline = null;
		CameraManager.RemoveTactics(this);
	}

	public void SetTimeline(ITimeline timeline)
	{
		m_Timeline = timeline;
	}

	public override bool CanFlotGunFollow()
	{
		return false;
	}
}
