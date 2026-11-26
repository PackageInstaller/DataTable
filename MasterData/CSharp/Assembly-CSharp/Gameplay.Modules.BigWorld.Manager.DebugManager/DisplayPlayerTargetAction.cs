using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools.VisualizeDebugTool;
using UnityEngine;

namespace Gameplay.Modules.BigWorld.Manager.DebugManager;

public class DisplayPlayerTargetAction : BattleDebugAction
{
	private Color targetColor = Color.red;

	private Color positionColor = Color.blue;

	private float curveHeight = 3f;

	private List<EntityHandle> tempCollisionTargets = new List<EntityHandle>();

	public DisplayPlayerTargetAction()
	{
		Group = "Preview";
		SaveKey = "BattleDebug_DisplayPlayerTargetAction";
		DisplayName = "显示锁定目标";
		ShortCut = KeyCode.F5;
		SubShortCut = KeyCode.LeftControl;
		OnActiveUpdate = Update;
	}

	private void DrawLockAttack(EntityHandle handle, EntityHandle aliveHandle, string str, Color color, float offset)
	{
		try
		{
			AliveEntity entity = handle.GetEntity<AliveEntity>();
			AliveEntity entity2 = aliveHandle.GetEntity<AliveEntity>();
			if (entity == null || entity2 == null)
			{
				return;
			}
			Vector3 controlPoint = (entity.transform.position + entity2.transform.position) / 2f + new Vector3(0f, curveHeight, 0f);
			VisualizeDebugManager.DrawBezier(entity.transform.position, controlPoint, entity2.transform.position, color);
			Camera mainCamera = CameraManager.mainCamera;
			if (mainCamera != null)
			{
				Quaternion rotation = Quaternion.Euler(0f, mainCamera.transform.eulerAngles.y + 180f, 0f);
				TDUnit unitConfig = entity2.data.unitConfig;
				if (unitConfig != null)
				{
					Transform transform = entity2.model.GetTransform(unitConfig.bloodBarNode);
					VisualizeDebugManager.DrawString3D(((transform != null) ? transform.transform.position : entity2.transform.position) + new Vector3(unitConfig.GetBloodBarPos().get_Item(0), unitConfig.GetBloodBarPos().get_Item(1), unitConfig.GetBloodBarPos().get_Item(2)) + Vector3.up * offset, rotation, str, color);
				}
			}
		}
		catch (Exception)
		{
			throw;
		}
	}

	private void DrawLockArea(EntityHandle handle, MyFloat range, MyFloat alertRange, MyFloat angle)
	{
		try
		{
			AliveEntity entity = handle.GetEntity<AliveEntity>();
			if (entity == null)
			{
				return;
			}
			tempCollisionTargets.Clear();
			ECampTypeFilter targetCampType = LockUtility.GetTargetCampType(entity.data.campType, ETargetType.Enemy);
			List<CollisionInfo> list = CollisionManager.SphereOverlap(new SphereRaycast
			{
				center = entity.data.transform.position,
				radius = range
			}, new CollisionFilter
			{
				typeFilter = -1L,
				campMask = targetCampType
			}, ignoreRepeat: false, drawDebug: false, onlyCheckCharacter: true);
			for (int i = 0; i < list.Count; i++)
			{
				tempCollisionTargets.Add(list.get_Item(i).entity);
			}
			Color color = Color.blue;
			for (int j = 0; j < tempCollisionTargets.Count; j++)
			{
				AliveData aliveData = tempCollisionTargets.get_Item(j).GetEntity<AliveEntity>()?.data;
				if (aliveData != null && aliveData.entityType != EEntityType.Formation && aliveData.entityType != EEntityType.Throwable && aliveData.entityType != EEntityType.AICommander && aliveData.aliveState == EEntityAliveState.Alive && aliveData.entityId != entity.data.entityId && aliveData.banishProperty.canBeSelected)
				{
					color = new Color(0f, 1f, 1f);
				}
			}
			VisualizeDebugManager.DrawCircle(entity.transform.position, entity.transform.rotation, range, 24, color);
			tempCollisionTargets.Clear();
			new MyVector2(entity.data.transform.forward.x, entity.data.transform.forward.z);
			Vector3 position = entity.data.transform.position;
			Quaternion rotation = entity.data.transform.rotation;
			List<CollisionInfo> list2 = CollisionManager.SectorOverlap(new SectorRaycastInfo
			{
				radius = alertRange,
				dir = (rotation * Vector3.forward).normalized,
				topPos = position + rotation * new Vector3(0f, alertRange, 0f),
				botPos = position - rotation * new Vector3(0f, alertRange, 0f),
				angle = angle,
				rot = rotation
			}, new CollisionFilter
			{
				typeFilter = -1L,
				campMask = targetCampType
			}, null, draw: false, onlyCheckCharacter: true);
			for (int k = 0; k < list2.Count; k++)
			{
				tempCollisionTargets.Add(list2.get_Item(k).entity);
			}
			color = Color.yellow;
			for (int l = 0; l < tempCollisionTargets.Count; l++)
			{
				AliveData aliveData2 = tempCollisionTargets.get_Item(l).GetEntity<AliveEntity>()?.data;
				if (aliveData2 != null && aliveData2.entityType != EEntityType.Formation && aliveData2.entityType != EEntityType.Throwable && aliveData2.entityType != EEntityType.AICommander && aliveData2.aliveState == EEntityAliveState.Alive && aliveData2.entityId != entity.data.entityId && aliveData2.banishProperty.canBeSelected)
				{
					color = Color.red;
				}
			}
			DrawDebugTools.DrawCone(entity.transform.GetRawTransform().position, entity.transform.GetRawTransform().forward, alertRange, angle / 2, 1f, 24, color);
		}
		catch (Exception)
		{
		}
	}

	private string BeautifyText(Color color, string text)
	{
		string text2 = ColorUtility.ToHtmlStringRGB(color);
		return "<color=#" + text2 + ">" + text + "</color>";
	}

	private void Update(float dt)
	{
		AliveEntity aliveEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return;
		}
		if (aliveEntity.data.lockTarget != null)
		{
			DrawLockAttack(EntityManager.ControllingEntity, aliveEntity.data.lockTarget, "主控目标", Color.red, 0.35f);
		}
		PlayerEntity entity = aliveEntity.GetPlayer().GetEntity<PlayerEntity>();
		if (entity == null)
		{
			return;
		}
		if (entity.data.lockTarget != null)
		{
			DrawLockAttack(EntityManager.ControllingEntity, entity.data.lockTarget, "玩家目标", Color.magenta, 0.15f);
		}
		if (aliveEntity.data.skillSyncInfo != null)
		{
			int curSkillId = aliveEntity.data.skillSyncInfo.curSkillId;
			if (curSkillId > 0)
			{
				SkillProperty.Skill skill = aliveEntity.data.skillProperty.GetSkill(curSkillId);
				DrawLockArea(EntityManager.ControllingEntity, skill.config.lockRange, skill.config.lockAlertRange, skill.config.lockAngle);
			}
		}
	}
}
