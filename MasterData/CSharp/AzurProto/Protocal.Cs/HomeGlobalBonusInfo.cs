using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HomeGlobalBonusInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "type", IsRequired = true)]
	public uint type { get; set; }

	[ProtoMember(2, Name = "level", IsRequired = true)]
	public uint level { get; set; }

	[ProtoMember(3, Name = "timestamp", IsRequired = true)]
	public ulong timestamp { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		type = 0u;
		level = 0u;
		timestamp = 0uL;
	}
}
