using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetUltimateSkillCommonTacticsManager : NewCameraTacticsBase
{
	public int LookAt = -1;

	public override void Initialize(GameObject cameraPrefab, GameObject parent, ECameraType type, bool isAutoDispose, bool isSetParent = false)
	{
		base.Initialize(cameraPrefab, parent, type, isAutoDispose, isSetParent);
		DefaultCameraPriorityType = ECameraPriorityType.CommandCamera;
		GameObject lookAtNode = CameraManager.GetLookAtNode();
		GameObject followNode = CameraManager.GetFollowNode();
		cineMachineCamera.LookAt = lookAtNode.transform;
		cineMachineCamera.Follow = followNode.transform;
	}

	public override void OnSwitchExit()
	{
		base.OnSwitchExit();
		LookAt = -1;
	}
}
