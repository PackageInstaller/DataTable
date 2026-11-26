using Azur.Core.MMap;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(50)]
public class BulletTriggerResetRotation : BulletTriggerBase
{
	protected override void OnDoAction(BulletActionActuator bulletActionActuator)
	{
		ConfigActionResetRotationParameter actionResetRotationParameter = m_bulletActionConfig.actionResetRotationParameter;
		if (!(actionResetRotationParameter == null))
		{
			Quaternion curRotation = bulletData.curRotation;
			Quaternion quaternion = Quaternion.Euler(actionResetRotationParameter.pitch, actionResetRotationParameter.yaw, actionResetRotationParameter.roll);
			Quaternion quaternion2;
			if (actionResetRotationParameter.rotationSpace != BulletActionObject.ActionResetRotationParameter.ERotationSpace.Local)
			{
				quaternion2 = ((actionResetRotationParameter.modifyType != BulletActionObject.ActionResetRotationParameter.EModifyType.Cover) ? (quaternion * curRotation) : quaternion);
			}
			else
			{
				quaternion2 = curRotation * quaternion;
			}
			bulletData.SetCurRot(quaternion2);
			bulletData.SetCurDir(quaternion2 * Vector3.forward);
		}
	}
}
