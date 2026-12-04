#define LOG_PUBLISH
using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace com.csnap.framework.Vehicle;

public class VehicleMoveSystem : ExecuteSystemBase<Game>, IInitializeSystem, ISystem, IResetable
{
	public IMatcher matcher;

	public const int IntervalCounts = 10;

	public bool isFirstLaunchOver;

	private bool _isInit;

	public VehicleMoveSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOfTags(1022);
	}

	protected virtual IKinematicCharacterControllerSystem GetKccSystem()
	{
		return null;
	}

	public void Initialize()
	{
		GetWorld();
		matcher = Matcher.AllOfTags(1022);
		_isInit = true;
	}

	public override void Execute()
	{
		if (_isInit)
		{
			World world = GetWorld();
			IKinematicCharacterControllerSystem kccSystem = GetKccSystem();
			if (world.IsRunningDedicatedServer() || GetWorld().GetSingletonEntity().HasTag(1))
			{
				TickAllMovement(world, kccSystem);
			}
		}
	}

	private void TickAllMovement(World world, IKinematicCharacterControllerSystem kccSystem)
	{
		Entity[] entities = m_Context.GetEntities(matcher);
		if (world.FrameExecuteCount <= 10 || !isFirstLaunchOver)
		{
			if (!isFirstLaunchOver)
			{
				isFirstLaunchOver = true;
			}
			for (int i = 0; i < world.FrameExecuteCount; i++)
			{
				float constantCommandFrameInterval = world.ConstantCommandFrameInterval;
				ExecuteKccByFrameInterval(world, kccSystem, entities, constantCommandFrameInterval, isPassInterval: false);
			}
		}
		else
		{
			float constantCommandFrameInterval2 = world.ConstantCommandFrameInterval;
			ExecuteKccByFrameInterval(world, kccSystem, entities, constantCommandFrameInterval2, isPassInterval: true);
		}
	}

	private void ExecuteKccByFrameInterval(World world, IKinematicCharacterControllerSystem? kccSystem, Entity[] vehicleEntities, float dt, bool isPassInterval)
	{
		foreach (Entity entity in vehicleEntities)
		{
			if (!(entity.GetEntityActor<IEntityActor>() is IVehicleController vehicleController))
			{
				Log.Error($"[VehicleMoveSystem]:ExecuteKccByFrameInterval:entity {entity.ID} not found actor");
				continue;
			}
			VehicleInputComponent component = entity.GetComponent<VehicleInputComponent>();
			TransformPositionComponent component2 = entity.GetComponent<TransformPositionComponent>();
			TransformRotationComponent component3 = entity.GetComponent<TransformRotationComponent>();
			if (vehicleController.TryInitVehicleInfo())
			{
				vehicleController.VehicleInput(component.InputAxisMovement);
			}
			component2.LogicPosition = (entity.GetEntityActor<IEntityActor>() as IVehicleCarrier).GetCurrentVehiclePosition();
			component3.LogicRotation = (entity.GetEntityActor<IEntityActor>() as IVehicleCarrier).GetCurrentVehicleRotation();
			entity.ModifyComponent<TransformPositionComponent, Game>(1);
			entity.ModifyComponent<TransformRotationComponent, Game>(1);
		}
	}

	public void Reset()
	{
	}
}
