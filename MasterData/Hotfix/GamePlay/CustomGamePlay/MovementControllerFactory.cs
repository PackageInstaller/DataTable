namespace CustomGamePlay;

public class MovementControllerFactory
{
	public static IMovementController CreateAttackController(MovementControllerType movementControllerType)
	{
		return movementControllerType switch
		{
			MovementControllerType.MovementControllerLinear => (IMovementController)new MovementController_Linear(), 
			MovementControllerType.MovementControllerGravity => new MovementController_Gravity(), 
			_ => null, 
		};
	}
}
