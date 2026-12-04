namespace Model;

public struct DamageGMRecord
{
	public uint fromEntityID;

	public EDamageDebugEntityType fromType;

	public int fromMonsterInstanceId;

	public bool IsFromHostile;

	public uint toEntityID;

	public EDamageDebugEntityType toType;

	public int toMonsterInstanceId;

	public bool IsToHostile;

	public float damage;
}
