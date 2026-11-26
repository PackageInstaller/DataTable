namespace Azur.Gameplay.Units.World;

public interface IWorldUnitUpdateLodCalculate : IUnitBaseUpdate<IWorldUnitUpdateLodCalculate>, IWorldUnitUpdateOwner
{
	void CalculateUpdateLod();
}
