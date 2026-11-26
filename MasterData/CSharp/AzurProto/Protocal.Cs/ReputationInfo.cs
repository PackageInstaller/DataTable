using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ReputationInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "rep_id", IsRequired = true)]
	public uint repId { get; set; }

	[ProtoMember(2, Name = "value", IsRequired = true)]
	public uint value { get; set; }

	[ProtoMember(3, Name = "level", IsRequired = true)]
	public uint level { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		repId = 0u;
		value = 0u;
		level = 0u;
	}
}
