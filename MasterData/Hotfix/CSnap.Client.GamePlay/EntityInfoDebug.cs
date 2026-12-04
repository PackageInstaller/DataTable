using System.Collections.Generic;
using System.Text;
using CSnap.Client;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using cfg.common;

public class EntityInfoDebug : MonoSingleton<EntityInfoDebug>
{
	public int fontSize = 25;

	public Color color = Color.green;

	public float width = 300f;

	private GUIStyle guiStyle = new GUIStyle();

	private StringBuilder sb = new StringBuilder();

	private void Start()
	{
		guiStyle.stretchHeight = true;
	}

	private void OnGUI()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null)
		{
			return;
		}
		IPhysicsService service = world.GetService<IPhysicsService>(EServiceType.PhysicsService);
		if (service == null)
		{
			return;
		}
		Vector3 vector = Camera.main.transform.position;
		Vector3 forward = Camera.main.transform.forward;
		Vector3 v = vector + forward * 100f;
		int laserCheckAllFlag = PhysicsLayerDefine.GetLaserCheckAllFlag();
		ImpactInfo impactInfo = new ImpactInfo();
		if (!service.SingleLineCheck(world, vector.ToFloat3(), v.ToFloat3(), laserCheckAllFlag, ref impactInfo))
		{
			return;
		}
		EntityIdentity hitEntityId = impactInfo.HitEntityId;
		Entity entity = world.GetEntity(hitEntityId);
		if (entity == null)
		{
			return;
		}
		IEntityActor entityActor = world.GetEntityActor<IEntityActor>(entity);
		if (entityActor == null)
		{
			return;
		}
		sb.Clear();
		float num = 1.5f;
		if (entityActor is IColliderDetail colliderDetail)
		{
			num = colliderDetail.GetHeight();
		}
		if (entityActor is IViewExtend viewExtend)
		{
			GameObject logicGameObject = viewExtend.GetLogicGameObject();
			if (logicGameObject != null)
			{
				Vector3 position = logicGameObject.transform.position;
				position.y += num;
				vector = position;
			}
		}
		else
		{
			TransformPositionComponent component = entity.GetComponent<TransformPositionComponent, Game>();
			if (component != null)
			{
				float3 logicPosition = component.LogicPosition;
				logicPosition.y += num;
				vector = logicPosition.ToVector3();
			}
		}
		guiStyle.fontSize = fontSize;
		guiStyle.normal.textColor = color;
		guiStyle.alignment = TextAnchor.UpperCenter;
		sb.AppendLine($"{hitEntityId.ID}");
		if (PawnUtil.IsMonster(entity))
		{
			SetMonsterEntityInfo(world, entity);
		}
		else if (PawnUtil.IsBot(entity))
		{
			RoleAvatarInfoComponent component2 = entity.GetComponent<RoleAvatarInfoComponent, Game>();
			sb.AppendLine((component2 != null && component2.AiId != 0) ? $"aiId:{component2.AiId}" : "aiId:0");
		}
		float num2 = guiStyle.CalcHeight(new GUIContent(sb.ToString()), width);
		vector.y += 0.2f;
		Vector3 vector2 = Camera.main.WorldToScreenPoint(vector);
		vector2.y = (float)Screen.height - vector2.y - num2;
		GUI.Label(new Rect(vector2.x - width / 2f, vector2.y, width, 40f), sb.ToString(), guiStyle);
	}

	private void SetMonsterEntityInfo(World world, Entity entity)
	{
		if (entity != null)
		{
			MonsterInfoComponent component = entity.GetComponent<MonsterInfoComponent, Game>();
			if (component != null)
			{
				sb.AppendLine($"instanceId: {component.InstanceInfo.Id}");
			}
			AIReplicationStateComponent component2 = entity.GetComponent<AIReplicationStateComponent, Game>();
			if (component2 != null)
			{
				sb.AppendLine($"警戒值: {component2.CurrentGauge}");
				sb.AppendLine($"目标: {component2.CurrentTargetEntityId}");
				sb.AppendLine($"Distance: {component2.DistanceWithRole}");
				sb.AppendLine($"LOD: {component2.AnimLODLevel}");
			}
			float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(world, entity.ID, EPropertyEnum.Armor, (GamePlayTagContainerCfg)null, (List<BDRaisePropertyValue>)null, 1f);
			sb.AppendLine($"护甲：{finalPropertyValue}");
			float finalPropertyValue2 = GamePlayStaticUtils.GetFinalPropertyValue(world, entity.ID, EPropertyEnum.Health, (GamePlayTagContainerCfg)null, (List<BDRaisePropertyValue>)null, 1f);
			sb.AppendLine($"血量：{finalPropertyValue2}");
			MonsterEntityActor4Client monsterEntityActor4Client = world.GetEntityActor<EntityActor>(entity) as MonsterEntityActor4Client;
			if (monsterEntityActor4Client != null)
			{
				MonsterAnimationLogicSocket monsterAnimationLogicSocket = monsterEntityActor4Client.FindLogicSocket<MonsterAnimationLogicSocket>();
				sb.AppendLine($"八方向：{monsterAnimationLogicSocket.Fsm.Parameter.MoveSpeedAnimRate}");
			}
		}
	}

	protected override void Dispose()
	{
	}
}
