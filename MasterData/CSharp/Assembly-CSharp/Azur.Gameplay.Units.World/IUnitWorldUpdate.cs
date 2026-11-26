namespace Azur.Gameplay.Units.World;

public interface IUnitWorldUpdate : IUnitBaseUpdate<IUnitWorldUpdate>, IWorldUnitUpdateOwner
{
	bool FollowOwnerUpdateLod => true;
}
