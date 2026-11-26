namespace Lens.Gameplay.Modules.BigWorld;

public class EntityAvatarChangeArgs : BaseEventArgs
{
	public new int entityId;

	public int targetConfigId;

	public bool resume;
}
