#define LOG_WARNING
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay.MessageService;
using Entitas;

namespace CustomGamePlay;

public class MovementSystem : ExecuteSystemBase<Game>, IInitializeSystem, ISystem, IResetable
{
	private bool ISTICKONEFRAMEMODE;

	public const int kccIntervalCountsNormal = 3;

	public const int kccIntervalCountsRole = 4;

	public bool isTickAllOneFrame;

	private uint WaitForSnapShotFrame;

	private bool isChanged;

	private bool isReopenKcc;

	private bool isInit;

	private float preIgnoreRatio;

	private const int TickCharactorKccType = 1;

	private const int TickNormalKccType = 2;

	private const int macActiveCount = 100;

	public IMatcher CanUpdateVelocityMatchForMonster;

	public IMatcher CanUpdateVelocityMatchForRole;

	public IMatcher CanUpdateVelocityMatchAll;

	public IMatcher MoveRoadTargetMatch;

	public IMatcher DriftPlatformMatch;

	public MovementSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOfTags(1001);
	}

	protected virtual IKinematicCharacterControllerSystem GetKccSystem()
	{
		return null;
	}

	public void Initialize()
	{
		World world = GetWorld();
		MoveRoadTargetMatch = Matcher.AllOfTags(20);
		DriftPlatformMatch = Matcher.AllOfTags(1013);
		CanUpdateVelocityMatchAll = Matcher.AllOf(ComponentIndex<Game, VelocityComponent>.value).AnyOfTags(1003, 46).NoneOfTags(1018);
		CanUpdateVelocityMatchForRole = Matcher.AllOf(ComponentIndex<Game, VelocityComponent>.value).AnyOfTags(46);
		if (world.IsStandalone || world.IsRunningDedicatedServer())
		{
			CanUpdateVelocityMatchForMonster = Matcher.AllOf(ComponentIndex<Game, VelocityComponent>.value).AnyOfTags(1003).NoneOfTags(1018);
		}
		else if (world.IsRunningClient())
		{
			CanUpdateVelocityMatchForMonster = null;
		}
		isInit = true;
	}

	public override void Execute()
	{
		if (!isInit)
		{
			return;
		}
		World world = GetWorld();
		IKinematicCharacterControllerSystem kccSystem = GetKccSystem();
		if (!LevelUtils.CheckMovementSysTickable(world))
		{
			isReopenKcc = false;
			return;
		}
		if (!isReopenKcc)
		{
			isReopenKcc = true;
			if (world.IsRunningDedicatedServer())
			{
				OnServerKccReOpen();
			}
			isTickAllOneFrame = true;
		}
		if (world.IsRunningClient() && GetSingletonComponent<ReplicatedSessionComponent>().ConnectionState != EConnectionState.Connected)
		{
			ExecuteOnUnConnectedClientOnly();
			return;
		}
		TimeScaleComponent singletonComponent = world.GetSingletonComponent<TimeScaleComponent>();
		TickAllMovementFSM_V2(world, kccSystem, singletonComponent.TimeScale);
	}

	protected virtual void OnServerKccReOpen()
	{
	}

	private void TickAllMovementFSM_V2(World world, IKinematicCharacterControllerSystem kccSystem, float timeScale)
	{
		Entity[] velocityEntitiesForRole = ((CanUpdateVelocityMatchForRole != null) ? m_Context.GetEntities(CanUpdateVelocityMatchForRole) : null);
		Entity[] array = ((CanUpdateVelocityMatchForMonster != null) ? m_Context.GetEntities(CanUpdateVelocityMatchForMonster) : null);
		Entity[] entities = m_Context.GetEntities(MoveRoadTargetMatch);
		Entity[] entities2 = m_Context.GetEntities(DriftPlatformMatch);
		int activeKccCount = array?.Length ?? 0;
		if (world.GetSingletonEntity().HasTag(22))
		{
			Log.Warning($"[TickAllMovementFSM]:world.FrameExecuteCount : KccReinitTag ,{world.FrameExecuteCount} at {world.CommandFrame}");
			EntityUtil.TryRemoveSingletonTagEnumExtendFlag(GetWorld(), SingletonTagEnumExtend.KccReinitTag);
			isTickAllOneFrame = true;
		}
		TickAllMovementFSM_V2_Normal(world, kccSystem, entities, entities2, array, activeKccCount, timeScale);
		TickAllMovementFSM_V2_Role(world, kccSystem, velocityEntitiesForRole, timeScale);
	}

	private void TickAllMovementFSM_V2_Role(World world, IKinematicCharacterControllerSystem kccSystem, Entity[] velocityEntitiesForRole, float timeScale)
	{
		if (velocityEntitiesForRole == null || velocityEntitiesForRole.Length == 0)
		{
			return;
		}
		if (isTickAllOneFrame || ISTICKONEFRAMEMODE)
		{
			float dt = world.ConstantCommandFrameInterval * timeScale;
			ExecuteKccByFrameInterval(world, kccSystem, 1, velocityEntitiesForRole, dt, isPassInterval: true);
			isTickAllOneFrame = false;
			return;
		}
		uint num = world.FrameExecuteCount;
		if (world.FrameExecuteCount > 4)
		{
			num = 4u;
		}
		float x = (float)world.FrameExecuteCount / (float)num;
		x = math.clamp(x, 1f, 2f);
		float dt2 = world.ConstantCommandFrameInterval * x * timeScale;
		for (int i = 0; i < num; i++)
		{
			ExecuteKccByFrameInterval(world, kccSystem, 1, velocityEntitiesForRole, dt2, isPassInterval: false);
		}
	}

	private void TickAllMovementFSM_V2_Normal(World world, IKinematicCharacterControllerSystem kccSystem, Entity[] moveRoadTargetEntities, Entity[] driftPlatformEntities, Entity[] velocityEntitiesForMonster, int activeKccCount, float timeScale)
	{
		float gameTime = world.GetSingletonComponent<TimeScaleComponent>().GameTime;
		if (isTickAllOneFrame || ISTICKONEFRAMEMODE)
		{
			float dt = world.ConstantCommandFrameInterval * timeScale;
			float currentTime = gameTime;
			ExecuteByFrameInterval(world, dt, moveRoadTargetEntities, driftPlatformEntities, currentTime);
			ExecuteKccByFrameInterval(world, kccSystem, 2, velocityEntitiesForMonster, dt, isPassInterval: true);
		}
		else if (world.FrameExecuteCount <= 3)
		{
			uint num = world.FrameExecuteCount;
			if (activeKccCount > 100)
			{
				num = math.min(num, 2u);
			}
			float x = (float)world.FrameExecuteCount / (float)num;
			x = math.clamp(x, 1f, 2f);
			float num2 = world.ConstantCommandFrameInterval * x * timeScale;
			for (int i = 0; i < num; i++)
			{
				float currentTime2 = gameTime - num2 * (float)(world.FrameExecuteCount - (i + 1));
				ExecuteByFrameInterval(world, num2, moveRoadTargetEntities, driftPlatformEntities, currentTime2);
				ExecuteKccByFrameInterval(world, kccSystem, 2, velocityEntitiesForMonster, num2, isPassInterval: false);
			}
		}
		else
		{
			uint frameExecuteCount = world.FrameExecuteCount;
			float dt2 = world.ConstantCommandFrameInterval * (float)frameExecuteCount * timeScale;
			float currentTime3 = gameTime;
			ExecuteByFrameInterval(world, dt2, moveRoadTargetEntities, driftPlatformEntities, currentTime3);
			ExecuteKccByFrameInterval(world, kccSystem, 2, velocityEntitiesForMonster, dt2, isPassInterval: true);
		}
	}

	private void ExecuteByFrameInterval(World world, float dt, Entity[] moveRoadTargetEntities, Entity[] driftPlatformEntities, float currentTime)
	{
		ExecuteMoveRoadTargetByFrameInterval(world, moveRoadTargetEntities, dt);
		ExecuteDriftPlatformByFrameInterval(world, driftPlatformEntities, currentTime, dt);
	}

	protected virtual void ExecuteMoveRoadTargetByFrameInterval(World world, Entity[] moveRoadTargetEntities, float dt)
	{
	}

	protected virtual void ExecuteDriftPlatformByFrameInterval(World world, Entity[] driftPlatformEntities, float currentTime, float dt)
	{
	}

	private bool IsPerformingEntity(Entity entity)
	{
		if ((entity.HasTag(1003) && entity.HasTag(49)) || entity.HasTag(46))
		{
			return true;
		}
		return false;
	}

	private void ExecuteKccByFrameInterval(World world, IKinematicCharacterControllerSystem? kccSystem, int tickType, Entity[] velocityEntities, float dt, bool isPassInterval)
	{
		if (velocityEntities == null || velocityEntities.Length == 0)
		{
			return;
		}
		int num = velocityEntities.Length;
		Entity[] array = velocityEntities;
		foreach (Entity entity in array)
		{
			bool isAutonomous = entity.IsAutonomousEntity(world);
			VelocityComponent component = entity.GetComponent<VelocityComponent, Game>();
			if (!component.init)
			{
				UpdateEntityMovementInfo(world, entity, isAutonomous, dt, isPassInterval: false);
				component.init = true;
				if ((entity.HasTag(1015) || entity.HasTag(1028)) && !PawnUtil.IsMinion(entity))
				{
					component.UnTickable = true;
				}
				else
				{
					component.UnTickable = false;
				}
			}
			if (IsPerformingEntity(entity))
			{
				component.LastFrameDesiredVelocity = component.DesiredVelocity;
				UpdateMovementFsmComponent(world, entity, dt, isAutonomous);
				UpdateAdditiveMovementFsmComponent(world, entity, dt, isAutonomous);
			}
		}
		kccSystem?.OnSystemUpdate(dt, tickType);
		array = velocityEntities;
		foreach (Entity entity2 in array)
		{
			if (IsPerformingEntity(entity2))
			{
				if (tickType != 1)
				{
					num--;
				}
				bool isAutonomous2 = entity2.IsAutonomousEntity(world);
				UpdateEntityMovementInfo(world, entity2, isAutonomous2, dt, isPassInterval);
				MoveUtil.UpdateActualAdditiveMovementInfo(world, entity2);
			}
		}
	}

	private void ExecuteOnUnConnectedClientOnly()
	{
		Entity[] entities = m_Context.GetEntities(CanUpdateVelocityMatchAll);
		for (int i = 0; i < entities.Length; i++)
		{
			MoveUtil.SetIsGroundTrue(entities[i]);
		}
	}

	protected override bool ExecuteWhenDisconnected()
	{
		return false;
	}

	protected virtual bool UpdateMovementFsmComponent(World world, Entity entity, float dt, bool isAutonomous)
	{
		if (world.WorldState != EWorldState.Running || entity == null)
		{
			return false;
		}
		MovementFSMComponent component = entity.GetComponent<MovementFSMComponent, Game>();
		if (component == null || component.CustomFSM == null || !component.CustomFSM.HasInitFSM)
		{
			return false;
		}
		if (component.CustomFSM.ActiveState != null)
		{
			component.CustomFSM.OnLogic(dt);
			component.CustomFSM.OnUpdate(dt);
		}
		if (isAutonomous)
		{
			bool flag = false;
			byte currentState = component.CurrentState;
			component.CurrentState = component.CustomFSM.ActiveStateName;
			if (component.CurrentState != currentState)
			{
				world.GetService<IMessageSystem>("MessageService").DoBroadCast(8000u, entity.ID, currentState, component.CurrentState);
				VelocityComponent component2 = entity.GetComponent<VelocityComponent, Game>();
				OnMoveStateChanged(entity, component2, component);
				flag = true;
			}
			if (component.subMoveState != component.lastSubMoveState)
			{
				component.lastSubMoveState = component.subMoveState;
				flag = true;
			}
			if (flag)
			{
				entity.ModifyComponent<MovementFSMComponent, Game>(1);
			}
		}
		return true;
	}

	private void OnMoveStateChanged(Entity entity, VelocityComponent velocityComponent = null, MovementFSMComponent movementFsmComponent = null, AdditiveMovementFSMComponent additiveMovementFsmComponent = null)
	{
		bool flag = false;
		if (velocityComponent == null)
		{
			velocityComponent = entity.GetComponent<VelocityComponent, Game>();
		}
		if (movementFsmComponent == null)
		{
			movementFsmComponent = entity.GetComponent<MovementFSMComponent, Game>();
		}
		if (additiveMovementFsmComponent == null)
		{
			additiveMovementFsmComponent = entity.GetComponent<AdditiveMovementFSMComponent, Game>();
		}
		if (velocityComponent != null && movementFsmComponent != null)
		{
			if (movementFsmComponent != null)
			{
				bool flag2 = MoveStateIsMutationMove(movementFsmComponent);
				flag |= flag2;
			}
			if (additiveMovementFsmComponent != null)
			{
				bool flag3 = MoveStateIsMutationMove(additiveMovementFsmComponent);
				flag |= flag3;
			}
			velocityComponent.IsVelocityMutation = flag;
		}
	}

	private bool MoveStateIsMutationMove(MovementFSMComponent movementFsmComponent)
	{
		if (movementFsmComponent.CurrentState != 2 && movementFsmComponent.CurrentState != 6 && movementFsmComponent.CurrentState != 7 && movementFsmComponent.CurrentState != 11)
		{
			return movementFsmComponent.CurrentState == 12;
		}
		return true;
	}

	private bool MoveStateIsMutationMove(AdditiveMovementFSMComponent additiveMovementFsmComponent)
	{
		if (additiveMovementFsmComponent.CurrentState != 2)
		{
			return additiveMovementFsmComponent.CurrentState == 1;
		}
		return true;
	}

	protected virtual bool UpdateAdditiveMovementFsmComponent(World world, Entity entity, float dt, bool isAutonomous)
	{
		AdditiveMovementFSMComponent component = entity.GetComponent<AdditiveMovementFSMComponent, Game>();
		if (component == null || component.CustomFSM == null || !component.isInit || !component.configInit)
		{
			return false;
		}
		if (component.CustomFSM?.ActiveState != null)
		{
			component.CustomFSM.OnUpdate(dt);
			component.CustomFSM.OnLogic(dt);
		}
		if (isAutonomous)
		{
			byte currentState = component.CurrentState;
			component.CurrentState = component.CustomFSM.ActiveStateName;
			if (entity != null && component.CurrentState != currentState)
			{
				OnMoveStateChanged(entity, null, null, component);
			}
			return true;
		}
		return true;
	}

	protected void UpdateEntityMovementInfo(World world, Entity entity, bool isAutonomous, float dt, bool isPassInterval)
	{
		if (isAutonomous && PawnUtil.IsRolePawn(entity))
		{
			MoveUtil.RolePawnUpdateMovementInfo(world, entity, dt, isPassInterval);
		}
		if ((world.IsStandalone || world.IsRunningDedicatedServer()) && PawnUtil.IsMonster(entity))
		{
			MoveUtil.MonsterUpdateMovementInfo(world, entity, dt, isPassInterval);
		}
	}

	public void Reset()
	{
	}
}
