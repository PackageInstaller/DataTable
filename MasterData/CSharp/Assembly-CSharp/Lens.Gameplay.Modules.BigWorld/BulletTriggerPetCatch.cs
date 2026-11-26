using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Misc;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(50)]
public class BulletTriggerPetCatch : BulletTriggerBase
{
	private EntityHandle m_target;

	public override EBulletActionTriggerPriority eBulletActionPriority => EBulletActionTriggerPriority.HighPriority;

	protected override void OnDoAction(BulletActionActuator bulletActionActuator)
	{
		if (bullet.GetEntity<BulletEntity>() == null || m_bulletActionConfig.actionPetCatchParameter == null)
		{
			return;
		}
		IBulletLogicObject bulletLogic = m_bulletLogic;
		BulletHitResult bulletHitResult = bulletActionActuator.bulletHitResult;
		m_target = null;
		List<CollisionInfo> collisionInfos = bulletHitResult.collisionInfos;
		for (int i = 0; i < collisionInfos.Count; i++)
		{
			if (bulletLogic.CheckTarget(collisionInfos.get_Item(i).entity, bulletHitResult))
			{
				m_target = collisionInfos.get_Item(i).entity;
				break;
			}
		}
		if (m_target == null)
		{
			return;
		}
		switch (AzurWorld.PetCatchManagerMgr.OnBulletHitMonster(m_target, bulletData.catchItemType, bulletData.catchKey))
		{
		case EBulletHitResult.Accept:
		{
			bulletData.SetIsCatch(value: true);
			ConfigObject element = SkillConfigManager.GetElement(1999000100);
			if (!(element == null))
			{
				IElement element2 = ElementRuntimeTypeMap.ParseToElement(element);
				element2.SetExecutor(bulletData.owner, m_target, bulletData.owner, m_bulletLogicAgent.GetEntity());
				element2?.Parse(element, new SkillSourceStruct(bulletData.ownSkillId, bulletData.ownSkillIndex, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeBulletUid, bulletData.entityId)), new CustomBattleVerifyInfo
				{
					relatedIndex = bulletData.verifyInfo.battleIndex,
					skillVerifyType = SkillVerifyType.SkillVerifyTypeBullet,
					source_id = (uint)triggerActionIndex,
					opTime = (ulong)TimeUtility.NowMillisecond
				});
				m_target.GetEntity<AliveEntity>().Execute(element2);
				Vector3 curDir2 = bulletData.curDir;
				Vector3 normalized4 = new Vector3(curDir2.x, 0f, curDir2.z).normalized;
				Vector3 normalized5 = Vector3.Cross(Vector3.up, normalized4).normalized;
				Vector3 normalized6 = (Quaternion.AngleAxis(-m_bulletActionConfig.actionCatchBack.angle, normalized5) * normalized4).normalized;
				Quaternion catchRotation = Quaternion.LookRotation(normalized6, Vector3.up);
				AzurWorld.PetCatchManagerMgr.SetCatchCache(m_target.GetEntity<MonsterEntity>().data.UUID, bulletData.catchItemType, bulletData.catchKey, catchRotation, bulletData.curPos, normalized6, bulletData.owner);
				bulletData.SetDelayDestroyTime(2000);
				bulletData.StopRunning();
			}
			break;
		}
		case EBulletHitResult.Bounce:
		{
			bulletData.SetIsCatch(value: true);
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
			bulletData.SetDelayDestroyTime(2000);
			bulletData.StopRunning();
			break;
		}
		case EBulletHitResult.Ignore:
			bulletData.SetIsCatch(value: false);
			break;
		}
	}
}
