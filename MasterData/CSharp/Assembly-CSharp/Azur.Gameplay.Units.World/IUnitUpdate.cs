namespace Azur.Gameplay.Units.World;

public interface IUnitUpdate : IUnitBaseUpdate<IUnitUpdate>, IWorldUnitUpdateOwner
{
	bool FollowOwnerUpdateLod => true;
}
