using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using Entitas;
using KinematicCharacterController;
using Newtonsoft.Json;
using UnityEngine;

namespace CustomGamePlay;

[TimelineEvent(ELogicTimelineEventType.ProcedureMoveMonsterDurationEvent, typeof(LogicTimelineProcedureMoveMonsterTrack), 10)]
public class TimelineProcedureMoveMonsterEvent : LogicTimelineDurationEventBase
{
	private Action<MovementConfigBase, object> _afterLoadAssetAction;

	public int MovementConfig;

	public string MovementConfigFilename;

	private MonsterMovementDataComponent m_MoveDataComp;

	private KinematicCharacterMotor KCMotor;

	private DisplacementCurveConfig _moveConfig;

	protected float3 XYZCoeff;

	protected float3 XYZDistance;

	protected float3 cachedMoveDisplacement;

	protected quaternion cachedMoveRot;

	private uint baseFrame;

	private float passedTime;

	private string _loadAssetPath;

	private bool PlayingTimeLine;

	[JsonIgnore]
	public LinkedList<PredictedMoveData> moveData = new LinkedList<PredictedMoveData>();

	public TimelineProcedureMoveMonsterEvent()
	{
		_afterLoadAssetAction = TriggerMove;
	}

	protected override void OnInit(World world, LogicTimelineDurationEventArgs instantArgs)
	{
	}

	protected override LogicTimelineDurationEventBase? OnCopyLogicTimelineEventBase()
	{
		TimelineProcedureMoveMonsterEvent oneObject = CommonObjectPool.Instance().GetOneObject<TimelineProcedureMoveMonsterEvent>();
		oneObject.MovementConfig = MovementConfig;
		oneObject.MovementConfigFilename = MovementConfigFilename;
		return oneObject;
	}

	private void StartTriggerMove(float curFrameIndex)
	{
		if (!PawnUtil.CheckEntityType(OwnerWorld.GetEntity(OwnerEntityID), GameTagEnumExtend.MonsterTag))
		{
			return;
		}
		string empty = string.Empty;
		if (MovementConfig != 0)
		{
			MovementConfigBase moveConfigById = MoveUtil.GetMoveConfigById(OwnerWorld, MovementConfig);
			if (moveConfigById != null)
			{
				TriggerMove(moveConfigById, null);
				return;
			}
		}
		if (!string.IsNullOrEmpty(MovementConfigFilename))
		{
			MovementConfigBase moveConfigByName = MoveUtil.GetMoveConfigByName(OwnerWorld, MovementConfigFilename);
			if (moveConfigByName != null)
			{
				TriggerMove(moveConfigByName, null);
				return;
			}
		}
		string.IsNullOrEmpty(empty);
	}

	protected override void OnTrigger(float curFrameIndex)
	{
		PlayingTimeLine = true;
		StartTriggerMove(curFrameIndex);
	}

	private void TriggerMove(MovementConfigBase moveConfigs, object param)
	{
		if (!PlayingTimeLine || moveConfigs == null)
		{
			return;
		}
		Entity entity = OwnerWorld.GetEntity(OwnerEntityID);
		Entity entity2 = entity;
		if (!OwnerWorld.IsRunningClient())
		{
			return;
		}
		entity.GetComponent<TransformPositionComponent, Game>().OnRep_LogicPosition.AddOnRepListener(OnPositionRepChanged);
		_moveConfig = (moveConfigs as DisplacementCurveMoveConfig).config;
		DisplacementCurveConfig moveConfig = _moveConfig;
		if (!(MoveUtil.GetCustomMovementConfigData(OwnerWorld, entity, moveConfigs) is CustomDisplacementCurveConfig customDisplacementCurveConfig))
		{
			return;
		}
		float num = 0f;
		CustomDisplacementCurveStruct config = customDisplacementCurveConfig.config;
		config.HasTarget = false;
		AIReplicationStateComponent component = entity2.GetComponent<AIReplicationStateComponent, Game>();
		Entity entity3 = null;
		if (component != null)
		{
			entity3 = OwnerWorld.GetEntity(component.CurrentTargetEntityId);
			if (entity3 != null)
			{
				config.HasTarget = true;
				config.TargetLocation = AIViewUtility.GetCenter(entity3);
				num = AIViewUtility.GetRadius(entity3);
				float3 logicPosition = entity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
				float radius = AIViewUtility.GetRadius(entity);
				float3 float5 = math.normalizesafe(config.TargetLocation - logicPosition);
				config.TargetLocation -= float5 * (num + radius);
			}
		}
		XYZCoeff = new float3(1f, 1f, 1f);
		if (moveConfig != null && customDisplacementCurveConfig != null && config.HasTarget)
		{
			float3 logicPosition2 = entity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
			XYZDistance.x = 0f;
			XYZDistance.y = config.TargetLocation.y - logicPosition2.y;
			XYZDistance.z = math.distance(config.TargetLocation.xz, logicPosition2.xz);
			if (moveConfig.NormalzieX)
			{
				XYZCoeff.x = XYZDistance.x;
			}
			if (moveConfig.NormalzieY)
			{
				XYZCoeff.y = XYZDistance.y;
			}
			if (moveConfig.NormalzieZ)
			{
				XYZCoeff.z = XYZDistance.z;
			}
		}
		else if (moveConfig.AffectedByBuff)
		{
			XYZCoeff *= MoveUtil.GetPawnProceduralMoveSpeedMagnification(OwnerWorld, OwnerEntityID);
		}
		customDisplacementCurveConfig.config = config;
		TransformRotationComponent component2 = entity.GetComponent<TransformRotationComponent, Game>();
		float3 logicPosition3 = entity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
		cachedMoveRot = MoveUtil.GetQuaternion(component2.LogicRotation);
		cachedMoveDisplacement = float3.zero;
		baseFrame = OwnerWorld.GetSingletonComponent<ReplicatedSessionComponent>().DF;
		if (moveData.Count <= 0 || moveData.Last.Value.frame < baseFrame)
		{
			moveData.AddLast(new PredictedMoveData
			{
				frame = baseFrame,
				position = logicPosition3
			});
		}
		passedTime = 0f;
	}

	protected override void OnExecute(float curFrameIndex)
	{
		base.OnExecute(curFrameIndex);
		if (_moveConfig == null)
		{
			return;
		}
		PlayingTimeLine = true;
		if (!OwnerWorld.IsRunningClient())
		{
			return;
		}
		float currentFrameCommandFrameInterval = OwnerWorld.CurrentFrameCommandFrameInterval;
		passedTime += currentFrameCommandFrameInterval;
		int num = Mathf.FloorToInt(passedTime * (float)FluxSetting.FrameRate);
		float3 desiredVelocity = DisplacementCurveMoveUtil.GetDesiredVelocity(_moveConfig, XYZCoeff, ref cachedMoveDisplacement, passedTime, cachedMoveRot, currentFrameCommandFrameInterval);
		uint num2 = 0u;
		if (moveData.Count > 0)
		{
			num2 = moveData.Last.Value.frame;
		}
		uint num3 = (uint)num + baseFrame;
		_ = OwnerWorld.GetSingletonComponent<ReplicatedSessionComponent>().DF;
		EntityActor entityActor = OwnerWorld.GetEntityActor<EntityActor>(OwnerWorld.GetEntity(OwnerEntityID));
		IPredict predict = entityActor as IPredict;
		if ((num2 == num3 && moveData.Last.Value.authority) || num2 > num3)
		{
			predict?.AppendPosition(moveData.Last.Value.position, desiredVelocity);
			return;
		}
		IPhysicsService service = OwnerWorld.GetService<IPhysicsService>(EServiceType.PhysicsService);
		float3 position = moveData.Last.Value.position;
		float3 position2 = position;
		float num4 = math.length(desiredVelocity * currentFrameCommandFrameInterval);
		float num5 = 0.5f;
		if (entityActor is IColliderDetail colliderDetail)
		{
			num5 = colliderDetail.GetRadius();
		}
		int monsterProceduralMovementFlag = PhysicsLayerDefine.GetMonsterProceduralMovementFlag();
		ImpactInfo impactInfo = new ImpactInfo();
		float3 float5 = new float3(0f, 0.3f, 0f);
		if (service.SingleLineCheck(endTrace: position + math.normalize(desiredVelocity) * (num4 + num5) + float5, world: OwnerWorld, startTrace: position + float5, traceFlag: monsterProceduralMovementFlag, impactInfo: ref impactInfo))
		{
			position2 = position;
		}
		else
		{
			position2 += desiredVelocity * currentFrameCommandFrameInterval;
		}
		if (num3 > moveData.Last.Value.frame)
		{
			moveData.AddLast(new PredictedMoveData
			{
				frame = num3,
				position = position2
			});
		}
		else
		{
			moveData.Last.Value = new PredictedMoveData
			{
				frame = num3,
				position = position2
			};
		}
		if (math.lengthsq(desiredVelocity) > 0f)
		{
			predict?.AppendPosition(moveData.Last.Value.position, desiredVelocity);
		}
	}

	private void OnPositionRepChanged(float3 oldValue, float3 newValue)
	{
		uint dF = OwnerWorld.GetSingletonComponent<ReplicatedSessionComponent>().DF;
		LinkedList<PredictedMoveData> linkedList = moveData;
		LinkedListNode<PredictedMoveData> linkedListNode = linkedList.First;
		_ = float3.zero;
		_ = float3.zero;
		while (linkedListNode != null && linkedListNode.Value.frame < dF)
		{
			linkedListNode = linkedListNode.Next;
			linkedList.RemoveFirst();
		}
		if (linkedList.Count <= 0 || linkedList.Last.Value.frame < dF)
		{
			linkedList.AddLast(new PredictedMoveData
			{
				frame = dF,
				position = newValue,
				authority = true
			});
		}
		else
		{
			linkedList.Last.Value = new PredictedMoveData
			{
				frame = dF,
				position = newValue,
				authority = true
			};
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		PlayingTimeLine = false;
		MovementConfig = 0;
		MovementConfigFilename = string.Empty;
		_moveConfig = null;
		KCMotor = null;
		XYZCoeff = float3.zero;
		XYZDistance = float3.zero;
		cachedMoveDisplacement = float3.zero;
		cachedMoveRot = quaternion.identity;
		baseFrame = 0u;
		passedTime = 0f;
		_loadAssetPath = string.Empty;
		PlayingTimeLine = false;
		moveData.Clear();
	}

	protected override void OnFinish()
	{
		base.OnFinish();
		PlayingTimeLine = false;
		if (OwnerWorld.IsRunningClient())
		{
			_moveConfig = null;
			Entity entity = OwnerWorld.GetEntity(OwnerEntityID);
			if (entity != null)
			{
				entity.GetComponent<TransformPositionComponent, Game>()?.OnRep_LogicPosition.RemoveOnRepListener(OnPositionRepChanged);
				moveData?.Clear();
			}
		}
		m_MoveDataComp = null;
		KCMotor = null;
	}
}
