using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCAbyssDungeonMonsterBuffSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "buff_ids")]
	public uint[] buffIds { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		buffIds = null;
	}
}
