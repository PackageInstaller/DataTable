namespace Lens.Gameplay.Managers.CostumeChangeManager;

public class PartUpdatedMessage : AvatarMessage
{
	public AvatarPart part;

	public override void OnReset()
	{
		part = null;
	}
}
