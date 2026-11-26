namespace Azur.Gameplay.Units.World;

public interface IUnitComponentWorldUpdate : IUnitBaseUpdate<IUnitComponentWorldUpdate>, IWorldUnitUpdateOwner
{
	bool FollowOwnerUpdateLod => true;
}
