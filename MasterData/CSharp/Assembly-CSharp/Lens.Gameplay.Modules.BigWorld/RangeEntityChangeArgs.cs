namespace Lens.Gameplay.Modules.BigWorld;

public class RangeEntityChangeArgs : BaseEventArgs
{
	public enum ChangeType
	{
		enter,
		leave
	}

	public int ownerEntityId;

	public int targetEntityId;

	public ChangeType changeType;

	public RangeEntitysSystem.ERangeType rangeType;
}
