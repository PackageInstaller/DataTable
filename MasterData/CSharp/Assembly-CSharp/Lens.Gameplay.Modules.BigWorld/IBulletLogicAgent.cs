namespace Lens.Gameplay.Modules.BigWorld;

public interface IBulletLogicAgent
{
	EntityHandle GetEntity();

	ETargetType GetTargetCampType();

	void ClearTargetTime(EntityHandle _target);
}
