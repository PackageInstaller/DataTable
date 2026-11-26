namespace Azur.Gameplay.Units.World;

public interface IUnitComponentUpdate : IUnitBaseUpdate<IUnitComponentUpdate>, IWorldUnitUpdateOwner
{
	bool FollowOwnerUpdateLod => true;
}
