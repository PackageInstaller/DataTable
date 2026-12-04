namespace CustomGamePlay;

public interface ICombatMovable
{
	bool CanBeForceMoved();

	bool ChangeMoveState(EMoveState newMoveState);

	bool ChangeMoveState(EAdditiveMoveState newMoveState);

	void ChangeMoveState(MovementConfigBase movementConfigBase);

	void AddMoveState(MovementConfigBase movementConfigBase, bool IsAutonomous);
}
