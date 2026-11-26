namespace Lens.Gameplay.Modules.BigWorld;

public struct AddElementStruct(int layer = 1, bool isRemote = false, bool removeOnSwitchClient = false, ulong uniqueID = 0uL, ulong parentUniqueID = 0uL, CollisionInfo collisionInfo = default(CollisionInfo), AttackPointInfo attackPointInfo = default(AttackPointInfo), float duration = -1f, ulong customReboundId = 0uL, uint customReboundType = 0u)
{
	public int layer = layer;

	public bool isRemote = isRemote;

	public bool removeOnSwitchClient = removeOnSwitchClient;

	public ulong uniqueID = uniqueID;

	public ulong parentUniqueID = parentUniqueID;

	public CollisionInfo collisionInfo = collisionInfo;

	public AttackPointInfo attackPointInfo = attackPointInfo;

	public float duration = duration;

	public ulong customReboundId = customReboundId;

	public uint customReboundType = customReboundType;

	public static AddElementStruct DEFAULT = new AddElementStruct(1, isRemote: false, removeOnSwitchClient: false, 0uL, 0uL, default, default, -1f, 0uL);
}
