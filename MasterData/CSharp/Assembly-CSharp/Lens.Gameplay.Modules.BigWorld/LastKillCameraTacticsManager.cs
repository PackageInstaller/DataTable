using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class LastKillCameraTacticsManager : NewCameraTacticsBase
{
	public void SetFollowAimTargetEntity(EntityHandle followEntity, EntityHandle aimEntity)
	{
		cineMachineCamera.LookAt = aimEntity?.GetEntity<AliveEntity>()?.model?.transform;
	}

	public override void OnSwitchEnter()
	{
		Vector3 vector = CameraManager.mainCamera.transform.position;
		if (cineMachineCamera.LookAt != null)
		{
			Vector3 position = cineMachineCamera.LookAt.position;
			float magnitude = (position - vector).magnitude;
			float maxDistanceDelta = ((magnitude > 6f) ? (0.3f * magnitude) : Mathf.Max(magnitude - 4.2f, 0f));
			vector = Vector3.MoveTowards(vector, position, maxDistanceDelta);
		}
		cineMachineCamera.ForceCameraPosition(vector, CameraManager.mainCamera.transform.rotation);
	}
}
