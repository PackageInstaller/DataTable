namespace Lens.Gameplay.Managers.Avatar;

public class GeneratorGlib : GeneratorBase
{
	public override void addDirty(AvatarData avatarToAdd)
	{
	}

	public override bool IsIdle()
	{
		return false;
	}

	public override int QueueSize()
	{
		return 0;
	}

	public override void remove(AvatarData avatarToRemove)
	{
	}

	public override bool updatePending(AvatarData avatarToCheck)
	{
		return false;
	}

	public override bool updateProcessing(AvatarData avatarToCheck)
	{
		return false;
	}

	public override void Work()
	{
	}
}
