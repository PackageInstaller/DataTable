namespace Azur.Gameplay.WorldAbility.Ecology;

public interface IEcologyGroupMoveFactory
{
	void Create();

	void Dispose();

	IGroupMoveStrategy GetGroupMoveStrategy(IEcologyMoveData data);

	void FreeGroupMove(IGroupMoveStrategy data);
}
