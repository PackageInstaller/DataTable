using System.Collections.Generic;
using Azur.Gameplay.Core.Monitor;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class DoMoveSystem : BaseManualUpdateSystem, ITransmit
{
	public enum PostPipelineType
	{
		Tank = 1,
		Warship,
		Follow,
		RootMotion,
		Simple,
		FloatGun,
		World,
		Exact,
		Air
	}

	public const string ANIMATOR_MOVE_STATE_ENUM_NAME = "MoveStateEnum";

	public const float CHECK_DIRECTION_COSINE_THRESHOLD = 0.99999f;

	private EntityHandle m_entity;

	private AliveData m_data;

	private List<DoMoveHandler> m_handlers = new List<DoMoveHandler>();

	private List<SteeringBehavior> m_behaviors = new List<SteeringBehavior>();

	private DoMoveState m_state = new DoMoveState();

	private IAnimatorSetter m_animatorSetter;

	private LogicSetter m_logicSetter = new LogicSetter();

	private DoMoveHandlerFactory m_factory = new DoMoveHandlerFactory();

	private MovePostPipeline simple_movePipeLine = new SimpleMovePipeline();

	private MovePostPipeline warship_movePipeLine = new WarshipMovePipeLine();

	private MovePostPipeline tank_movePipeLine = new TankMovePipeline();

	private MovePostPipeline follow_movePipeline = new FollowMovePipeline();

	private MovePostPipeline rootMotion_movePipeline = new RootMotionMovePipeLine();

	private MovePostPipeline floatGun_movePipeline = new FloatGunMovePipeline();

	private MovePostPipeline world_movePipeline = new WorldMovePipeline();

	private MovePostPipeline air_movePipeline = new AirMovePipeline();

	private PostPipelineType postDataInterpolatedType = PostPipelineType.Tank;

	private bool m_IsDialogBlocked;

	private const float WORLD_MOVE_STOP_SPEED_THRESHOLD = 0.01f;

	private const float WORLD_MOVE_STOP_VELOCITY_SQR_THRESHOLD = 0.0001f;

	public MovePostPipeline MMovePipeLine
	{
		get
		{
			if (postDataInterpolatedType == PostPipelineType.Tank)
			{
				return tank_movePipeLine;
			}
			if (postDataInterpolatedType == PostPipelineType.Warship)
			{
				return warship_movePipeLine;
			}
			if (postDataInterpolatedType == PostPipelineType.Follow)
			{
				return follow_movePipeline;
			}
			if (postDataInterpolatedType == PostPipelineType.RootMotion)
			{
				return rootMotion_movePipeline;
			}
			if (postDataInterpolatedType == PostPipelineType.Simple)
			{
				return simple_movePipeLine;
			}
			if (postDataInterpolatedType == PostPipelineType.FloatGun)
			{
				return floatGun_movePipeline;
			}
			if (postDataInterpolatedType == PostPipelineType.World)
			{
				return world_movePipeline;
			}
			if (postDataInterpolatedType == PostPipelineType.Air)
			{
				return air_movePipeline;
			}
			return tank_movePipeLine;
		}
	}

	public PostPipelineType PostDataInterpolatedType
	{
		get
		{
			return postDataInterpolatedType;
		}
		set
		{
			postDataInterpolatedType = value;
		}
	}

	public float CurrentDeltaTime { get; private set; }

	public override string className { get; set; } = "DoMoveSystem";

	public override bool isUpdateFrameAble { get; }

	public override async UniTask Initialize(EntityHandle entity)
	{
		m_entity = entity;
		m_data = m_entity.GetEntity<AliveEntity>().data;
		m_factory.Init(m_entity, this);
		InitAnimatorSetter();
		m_logicSetter.Init(m_entity);
		warship_movePipeLine.Init(m_entity);
		tank_movePipeLine.Init(m_entity);
		follow_movePipeline.Init(m_entity);
		rootMotion_movePipeline.Init(m_entity);
		floatGun_movePipeline.Init(m_entity);
		world_movePipeline.Init(m_entity);
		air_movePipeline.Init(m_entity);
		m_entity.GetEntity<AliveEntity>().movementProvider = m_factory;
		postDataInterpolatedType = PostPipelineType.Tank;
		if (entity.entity is WorldEntity)
		{
			GameRuntimeStats.WorldEntityMoveSystemCount++;
		}
	}

	private void InitAnimatorSetter()
	{
		if (m_entity.entity is NpcEntity npcEntity && npcEntity.worldData.worldType == EWorldObjectType.Npc)
		{
			m_animatorSetter = new NpcAnimatorSetter();
		}
		else
		{
			m_animatorSetter = new AnimatorSetter();
		}
		m_animatorSetter.Init(m_entity);
	}

	public override void OnUpdateDeltaTime(float deltaTime)
	{
		int count = m_handlers.Count;
		if (m_entity == null)
		{
			return;
		}
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return;
		}
		float deltaTime2 = (CurrentDeltaTime = deltaTime * entity.timeScale);
		if (m_IsDialogBlocked)
		{
			m_state.CurrentSpeed = 0f;
			m_state.TargetSpeed = 0f;
			m_state.CurrentVelocity = Vector3.zero;
			m_state.TargetVelocity = Vector3.zero;
			m_state.CurrentDirection = Vector3.zero;
			m_state.TargetDirection = Vector3.zero;
			m_state.FsmStateType = EFsmStateType.None;
			if (m_data != null)
			{
				m_data.moveProperty.SetCurMoveSpeed(0);
				m_data.moveProperty.SetMoveDirection(Vector3.zero);
				m_data.moveProperty.SetCurVelocity(Vector3.zero);
			}
			m_animatorSetter?.SetAnimatorParam(m_state);
			return;
		}
		for (int num2 = count - 1; num2 >= 0; num2--)
		{
			Timer timer = m_handlers.get_Item(num2).timer;
			if (timer != null)
			{
				timer.Update(deltaTime2);
				if (timer.IsTimeUp())
				{
					m_handlers.get_Item(num2).Kill();
					continue;
				}
			}
			if (m_handlers.get_Item(num2).CanHandlerAutoFinish && m_handlers.get_Item(num2).IsFinish())
			{
				m_handlers.get_Item(num2).Kill();
			}
		}
		RebuildState();
		int count2 = m_behaviors.Count;
		if (entity.data.entityType == EEntityType.Monster || entity.data.entityType == EEntityType.KiBo || entity.data.entityType == EEntityType.KiBoMonster)
		{
			if (Macro.BATTLE_GLOBAL_AI_ENABLED)
			{
				for (int i = 0; i < count2; i++)
				{
					SteeringBehavior steeringBehavior = m_behaviors.get_Item(i);
					if (steeringBehavior.Enabled)
					{
						steeringBehavior.Decorate(m_state);
					}
				}
			}
		}
		else
		{
			for (int j = 0; j < count2; j++)
			{
				SteeringBehavior steeringBehavior = m_behaviors.get_Item(j);
				if (steeringBehavior.Enabled)
				{
					steeringBehavior.Decorate(m_state);
				}
			}
		}
		if (!(m_state.CurrentRotation == m_state.TargetRotation) || !m_state.TargetVelocity.isZero() || !m_state.CurrentVelocity.isZero() || !m_state.CurrentSpeed.isZero() || !m_state.TargetSpeed.isZero() || m_data.animator.GetInteger(AnimParamHash.MoveStateEnum) != 0 || (MMovePipeLine.requirePreciseDestination && MMovePipeLine.precisePosCorrectionState != MovePostPipeline.EPrecisePosCorrectionState.Finished))
		{
			PostPipeline(deltaTime2);
		}
	}

	public void AddBehavior(DoMoveHandler handler)
	{
		List<SteeringBehavior> behaviors = handler.behaviors;
		for (int i = 0; i < behaviors.Count; i++)
		{
			if (m_behaviors.Count == 0)
			{
				m_behaviors.Add(behaviors.get_Item(i));
			}
			else
			{
				for (int num = m_behaviors.Count - 1; num >= 0; num--)
				{
					if (behaviors.get_Item(i).GetType() == m_behaviors.get_Item(num).GetType())
					{
						m_behaviors.get_Item(num).Pause();
						m_behaviors.RemoveAt(num);
					}
				}
				int index = SortBehaviors(behaviors.get_Item(i).Priority);
				m_behaviors.Insert(index, behaviors.get_Item(i));
			}
			behaviors.get_Item(i).OnStart();
		}
		m_handlers.Add(handler);
	}

	public void RemoveBehavior(DoMoveHandler handler)
	{
		List<SteeringBehavior> behaviors = handler.behaviors;
		for (int i = 0; i < behaviors.Count; i++)
		{
			m_behaviors.Remove(behaviors.get_Item(i));
		}
		m_handlers.Remove(handler);
		ClassManager.Free(handler);
	}

	public override void OnReset()
	{
		if (m_entity.entity is WorldEntity)
		{
			GameRuntimeStats.WorldEntityMoveSystemCount--;
		}
		m_factory.UnInit();
		m_logicSetter.UnInit();
		warship_movePipeLine.UnInit();
		tank_movePipeLine.UnInit();
		follow_movePipeline.UnInit();
		rootMotion_movePipeline.UnInit();
		floatGun_movePipeline.UnInit();
		world_movePipeline.UnInit();
		air_movePipeline.UnInit();
		m_state.OnReset();
		foreach (DoMoveHandler handler in m_handlers)
		{
			ClassManager.Free(handler);
		}
		m_handlers.Clear();
		m_behaviors.Clear();
		m_IsDialogBlocked = false;
		CurrentDeltaTime = 0f;
		m_entity.GetEntity<AliveEntity>().movementProvider = null;
		m_entity = null;
		m_data = null;
		base.OnReset();
	}

	private void RebuildState()
	{
		AliveData data = m_entity.GetEntity<AliveEntity>().data;
		m_state.CurrentSpeed = data.moveProperty.CurMoveSpeed;
		m_state.TargetSpeed = 0f;
		m_state.CurrentDirection = data.moveProperty.moveDirection;
		m_state.TargetDirection = Vector3.zero;
		m_state.CurrentVelocity = data.moveProperty.Velocity;
		m_state.TargetVelocity = Vector3.zero;
		if (data.transform != null)
		{
			m_state.CurrentRotation = data.transform.rotation;
		}
		m_state.TargetRotation = m_state.CurrentRotation;
		m_state.LocomotionX = 0f;
		m_state.LocomotionZ = 0f;
		m_state.FsmStateType = EFsmStateType.None;
		m_state.NeedRotateWithRootOffset = false;
		m_state.NeedPhysic = false;
	}

	private void PostPipeline(float deltaTime)
	{
		MMovePipeLine.PostPipeLine(m_state, deltaTime);
		m_data.moveProperty.SetCurMoveSpeed(m_state.CurrentSpeed);
		m_data.moveProperty.SetMoveDirection(m_state.CurrentDirection);
		m_data.moveProperty.SetCurVelocity(m_state.CurrentVelocity);
		m_animatorSetter.SetAnimatorParam(m_state);
		m_logicSetter.ClearData();
		if (m_logicSetter.CanDo())
		{
			m_logicSetter.SetPosition(m_state, deltaTime);
			m_logicSetter.SetRotation(m_state);
		}
	}

	private int SortBehaviors(int priority)
	{
		if (m_behaviors.Count < 1)
		{
			return 0;
		}
		int num = 0;
		int num2 = m_behaviors.Count - 1;
		while (num < num2)
		{
			int num3 = (num + num2) / 2;
			if (priority < m_behaviors.get_Item(num3).Priority)
			{
				num2 = num3 - 1;
			}
			else
			{
				num = num3 + 1;
			}
		}
		if (priority < m_behaviors.get_Item(num).Priority)
		{
			return num;
		}
		return num + 1;
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.ResetVelocity:
			m_data.moveProperty.SetCurMoveSpeed(0);
			m_data.moveProperty.SetMoveDirection(Vector3.zero);
			m_data.moveProperty.SetCurVelocity(Vector3.zero);
			m_state.CurrentSpeed = 0f;
			m_state.TargetSpeed = 0f;
			m_state.CurrentDirection = Vector3.zero;
			m_state.TargetDirection = Vector3.zero;
			m_state.CurrentVelocity = Vector3.zero;
			m_state.TargetVelocity = Vector3.zero;
			m_state.CurrentRotation = m_entity.GetEntity<AliveEntity>().data.transform.rotation;
			m_state.TargetRotation = m_state.CurrentRotation;
			m_state.FsmStateType = EFsmStateType.None;
			m_state.NeedRotateWithRootOffset = false;
			break;
		case ETransmitType.PetStartExit:
			MMovePipeLine.DirChangeSlerpTime = 0f;
			break;
		}
	}

	public void SetDialogBlocked(bool blocked)
	{
		if (m_IsDialogBlocked == blocked)
		{
			return;
		}
		m_IsDialogBlocked = blocked;
		if (blocked)
		{
			m_state.CurrentSpeed = 0f;
			m_state.TargetSpeed = 0f;
			m_state.CurrentVelocity = Vector3.zero;
			m_state.TargetVelocity = Vector3.zero;
			m_state.CurrentDirection = Vector3.zero;
			m_state.TargetDirection = Vector3.zero;
			m_state.FsmStateType = EFsmStateType.None;
			if (m_data != null)
			{
				m_data.moveProperty.SetCurMoveSpeed(0);
				m_data.moveProperty.SetMoveDirection(Vector3.zero);
				m_data.moveProperty.SetCurVelocity(Vector3.zero);
			}
			m_animatorSetter?.SetAnimatorParam(m_state);
		}
	}

	public override bool CheckDirty()
	{
		return NeedUpdateForWorldMove();
	}

	public override void OnManualUpdate(float deltaTime)
	{
		OnUpdateDeltaTime(deltaTime);
	}

	private bool NeedUpdateForWorldMove()
	{
		if (postDataInterpolatedType != PostPipelineType.World && postDataInterpolatedType != PostPipelineType.Air)
		{
			return true;
		}
		if (HasActiveWorldMoveHandler())
		{
			return true;
		}
		if (NeedWorldMoveTailUpdate())
		{
			return true;
		}
		if (NeedWorldMovePreciseCorrection())
		{
			return true;
		}
		return false;
	}

	private bool HasActiveWorldMoveHandler()
	{
		for (int i = 0; i < m_handlers.Count; i++)
		{
			if (m_handlers.get_Item(i).IsValid && m_handlers.get_Item(i).GetSteeringBehavior<WorldPathMoveBehavior>() is WorldPathMoveBehavior worldPathMoveBehavior && (worldPathMoveBehavior.FindPathState == WorldPathMoveBehavior.EFindPathState.Finding || !m_handlers.get_Item(i).IsFinish()))
			{
				return true;
			}
		}
		return false;
	}

	private bool NeedWorldMoveTailUpdate()
	{
		if (m_data?.moveProperty == null)
		{
			return false;
		}
		if (m_entity?.entity is NpcEntity npcEntity && npcEntity.worldData.worldType == EWorldObjectType.Npc && npcEntity.state.GetCurrentStateType() == EFsmStateType.Run && npcEntity.state.currentState.calculationVelocityType != EFsmCharacterVelocityType.RootMotion)
		{
			return true;
		}
		if (!(m_data.moveProperty.CurMoveSpeed > 0.01f))
		{
			return m_data.moveProperty.Velocity.sqrMagnitude > 0.0001f;
		}
		return true;
	}

	private bool NeedWorldMovePreciseCorrection()
	{
		if (!(MMovePipeLine is WorldMovePipeline))
		{
			return false;
		}
		if (MMovePipeLine.requirePreciseDestination)
		{
			return MMovePipeLine.precisePosCorrectionState != MovePostPipeline.EPrecisePosCorrectionState.Finished;
		}
		return false;
	}
}
