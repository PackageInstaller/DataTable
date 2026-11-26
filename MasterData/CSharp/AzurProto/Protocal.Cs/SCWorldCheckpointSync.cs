using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCWorldCheckpointSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "checkpoint_ids")]
	public uint[] checkpointIds { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		checkpointIds = null;
	}
}
