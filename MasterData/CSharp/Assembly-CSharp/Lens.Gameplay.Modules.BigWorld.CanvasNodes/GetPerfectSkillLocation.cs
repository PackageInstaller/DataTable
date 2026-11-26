using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("宠物最佳施法位置获取", 0)]
[Category("Entity/宠物")]
public class GetPerfectSkillLocation : ConditionTask
{
	[RequiredField]
	[BlackboardOnly]
	public BBParameter<Vector3> perfectPos;

	[Name("使用目标位置", 0)]
	public BBParameter<bool> useTargetPos;

	protected override bool OnCheck()
	{
		PetEntity petEntity = entity?.GetEntity<PetEntity>();
		if (petEntity != null)
		{
			Vector3 position = petEntity.transform.position;
			Vector3 vector = CameraManager.mainCamera.WorldToViewportPoint(position);
			bool flag = vector.z > 0f && vector.z < CameraManager.mainCamera.farClipPlane && vector.x >= 0f && vector.x <= 1f && vector.y >= 0f && vector.y <= 1f;
			if (BattleConfigManager.PetSkillPerfectLocationConfig.TryGetValue(petEntity.data.unitPropertyConfig.followId, out var data))
			{
				float disSqr = -1f;
				if (petEntity.data.heroEntity.IsValid() && petEntity.data.heroEntity.entity.data.lockTarget != null)
				{
					perfectPos.value = PetEntity.FindPerfectSkillLocation(petEntity, data.points, useTargetPos.value, out disSqr);
				}
				else
				{
					perfectPos.value = PetEntity.FindPerfectSkillLocation(petEntity, data.subPoints, useTargetPos.value, out disSqr);
				}
				if (perfectPos.value == Vector3.zero)
				{
					perfectPos.value = position;
				}
				if ((disSqr < data.maxDistance * data.maxDistance) & flag)
				{
					return true;
				}
			}
		}
		return false;
	}
}
