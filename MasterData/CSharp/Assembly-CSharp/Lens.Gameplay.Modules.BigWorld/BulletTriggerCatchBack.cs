using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class BulletTriggerCatchBack : BulletTriggerBase
{
	protected override void OnDoAction(BulletActionActuator bulletActionActuator)
	{
		BulletData bulletData = m_bulletLogicAgent.GetEntity().GetEntity<BulletEntity>()?.data;
		if (!bulletData.isSendCatch)
		{
			Vector3 curDir = bulletData.curDir;
			Vector3 normalized = new Vector3(curDir.x, 0f, curDir.z).normalized;
			Vector3 normalized2 = Vector3.Cross(Vector3.up, normalized).normalized;
			Vector3 normalized3 = (Quaternion.AngleAxis(-m_bulletActionConfig.actionCatchBack.angle, normalized2) * normalized).normalized;
			Quaternion rotation = Quaternion.LookRotation(normalized3, Vector3.up);
			if (Macro.displayBulletMovePath)
			{
				VisualizeDebugManager.DrawLine(bulletData.curPos, bulletData.curPos + normalized3 * 3f, Color.green, 10f);
			}
			EntityManager.CreateCatchBackBullet(bulletData.catchItemType, bulletData.catchKey, rotation, bulletData.transform.position, normalized3, bulletData.owner);
		}
	}
}
