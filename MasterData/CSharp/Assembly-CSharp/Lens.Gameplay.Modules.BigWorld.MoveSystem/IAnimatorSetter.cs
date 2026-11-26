namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public interface IAnimatorSetter
{
	void Init(EntityHandle entity);

	void SetAnimatorParam(DoMoveState state);
}
