using Azur.Core.MMap;
using Gameplay.Modules.BigWorld.Core.Synchronizing;
using Lens.Framework;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Service;

public class BulletNetWork : BaseNetwork
{
	public enum EBulletActionType
	{
		ChangeMoveType,
		PlayEffect,
		ChangeTarget,
		Dead,
		Reflex,
		PreCollisionChange,
		SetCumstomTarget
	}

	private EntityHandle m_bulletHandle;

	private BulletEntity m_bullet => m_bulletHandle.GetEntity<BulletEntity>();

	public override void InitNetwork(EntityHandle entityHandle)
	{
		base.InitNetwork(entityHandle);
		m_bulletHandle = entityHandle;
	}

	public void OnBulletActionChangeSync(BulletActionInfo actionInfo)
	{
		EBulletActionType actionType = (EBulletActionType)actionInfo.actionType;
		Vector3 normalized = actionInfo.dir.ToClientDir().normalized;
		Vector3 vector = actionInfo.pos.ToClientPos();
		switch (actionType)
		{
		case EBulletActionType.ChangeMoveType:
		{
			m_bullet.data.SetCurMoveLifeTime(0f);
			ConfigBulletActionObject actionObj = m_bullet.data.GetActionObj((int)actionInfo.actionId);
			if (actionObj != null)
			{
				m_bullet.data.SetCurPos(vector);
				m_bullet.data.SetCurDir(normalized);
				m_bullet.SetPosition(vector);
				using BulletChangeMoveTypeTransmitArgs bulletChangeMoveTypeTransmitArgs = ClassManager.Get<BulletChangeMoveTypeTransmitArgs>();
				bulletChangeMoveTypeTransmitArgs.bulletMoveInfo = actionObj.actionChangeMoveParameter;
				m_bullet.Transmit(ETransmitType.BulletChangeMoveType, bulletChangeMoveTypeTransmitArgs);
				break;
			}
			break;
		}
		case EBulletActionType.SetCumstomTarget:
		{
			m_bullet.data.SetCurMoveLifeTime(0f);
			ConfigBulletActionObject actionObj = m_bullet.data.GetActionObj((int)actionInfo.actionId);
			if (actionObj != null)
			{
				using (BulletSetCustomTargetTransmitArgs bulletSetCustomTargetTransmitArgs = ClassManager.Get<BulletSetCustomTargetTransmitArgs>())
				{
					bulletSetCustomTargetTransmitArgs.bulletCustomTargetInfo = actionObj.actionSetCustomTargetParameter;
					m_bullet.Transmit(ETransmitType.BulletChangeCustomTarget, bulletSetCustomTargetTransmitArgs);
					break;
				}
			}
			break;
		}
		case EBulletActionType.PlayEffect:
		{
			ConfigBulletActionObject actionObj = m_bullet.data.GetActionObj((int)actionInfo.actionId);
			if (actionObj != null)
			{
				BulletUtility.PlayEffect(m_bulletHandle, actionObj.actionPlayEffect);
			}
			break;
		}
		case EBulletActionType.ChangeTarget:
		{
			EntityHandle aliveEntityByUUIDFast = EntityManager.GetAliveEntityByUUIDFast(actionInfo.targetId);
			if (aliveEntityByUUIDFast != null)
			{
				m_bullet.data.SetLockTarget(aliveEntityByUUIDFast);
				m_bullet.Transmit(ETransmitType.BulletChangeTarget, null);
			}
			break;
		}
		case EBulletActionType.Dead:
			if (!m_bullet.data.IsDead())
			{
				ConfigBulletActionObject actionObj = m_bullet.data.GetActionObj((int)actionInfo.actionId);
				if (actionObj.actionRemoveBulletParameter != null)
				{
					m_bullet.data.SetDelayDestroyTime(actionObj.actionRemoveBulletParameter.delay);
					m_bullet.data.SetDisableDeadEffect(actionObj.actionRemoveBulletParameter.disableDeadEffect);
				}
				m_bullet.data.StopRunning();
			}
			break;
		case EBulletActionType.Reflex:
		{
			BulletData data = m_bullet.data;
			data.SetBornDir(normalized);
			data.SetCurDir(normalized);
			data.SetBornRotation(Quaternion.LookRotation(normalized));
			data.SetCurMoveLifeTime(0f);
			m_bullet.SetPosition(vector);
			m_bullet.SetRotation(data.bornRotation);
			break;
		}
		case EBulletActionType.PreCollisionChange:
		{
			ConfigBulletActionObject actionObj = m_bullet.data.GetActionObj((int)actionInfo.actionId);
			if (actionObj.actionModifyPreCollider != null)
			{
				ConfigActionModifyPreCollider actionModifyPreCollider = actionObj.actionModifyPreCollider;
				if (actionModifyPreCollider.preCollider)
				{
					m_bullet.data.bulletConditionInfo.MarkPreCollisionModified();
				}
				m_bullet.data.bulletConditionInfo.preBulletHitParameter.SetCollision(actionModifyPreCollider.preCollider);
				if (!actionModifyPreCollider.preCollider)
				{
					m_bullet.data.bulletConditionInfo.ClearPreCollision();
				}
				if (actionModifyPreCollider.modifyPreColliderInfo && actionModifyPreCollider.preCollider)
				{
					m_bullet.data.bulletConditionInfo.preBulletHitParameter.SetBulletCollisionState(actionModifyPreCollider.preBulletCollisionState);
					m_bullet.data.bulletConditionInfo.preBulletHitParameter.SetBulletCollisionInfos(actionModifyPreCollider.preKeyBulletCollisionInfos);
					m_bullet.data.bulletConditionInfo.preBulletHitParameter.SetRadius(actionModifyPreCollider.preRadius);
					m_bullet.data.bulletConditionInfo.preBulletHitParameter.SetColliderOffset(actionModifyPreCollider.preColliderOffset);
					m_bullet.data.bulletConditionInfo.preBulletHitParameter.SetCollisionType(actionModifyPreCollider.preCollisionType);
					m_bullet.data.bulletConditionInfo.preBulletHitParameter.SetCollisionSize(actionModifyPreCollider.preCollisionSize);
					m_bullet.data.bulletConditionInfo.preBulletHitParameter.SetColliderDir(actionModifyPreCollider.preColliderDir);
					m_bullet.data.bulletConditionInfo.preBulletHitParameter.SetFreezeColliderRotX(actionModifyPreCollider.preFreezeColliderRotX);
					m_bullet.data.bulletConditionInfo.preBulletHitParameter.SetFreezeColliderRotY(actionModifyPreCollider.preFreezeColliderRotY);
					m_bullet.data.bulletConditionInfo.preBulletHitParameter.SetFreezeColliderRotZ(actionModifyPreCollider.preFreezeColliderRotZ);
					m_bullet.data.bulletConditionInfo.preBulletHitParameter.InitFreezeRotation();
					m_bullet.data.bulletConditionInfo.preBulletHitParameter.SetHeight(actionModifyPreCollider.preHeight);
					m_bullet.data.bulletConditionInfo.preBulletHitParameter.SetAngle(actionModifyPreCollider.preAngle);
					m_bullet.data.bulletConditionInfo.preBulletHitParameter.SetInnerRadius(actionModifyPreCollider.preInnerRadius);
				}
			}
			break;
		}
		}
	}

	public override void Dispose()
	{
		base.Dispose();
	}
}
