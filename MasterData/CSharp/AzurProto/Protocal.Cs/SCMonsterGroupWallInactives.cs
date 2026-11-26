using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCMonsterGroupWallInactives : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "enemy_group_id")]
	public uint[] enemyGroupIds { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		enemyGroupIds = null;
	}
}
