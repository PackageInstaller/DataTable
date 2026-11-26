using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MedicineInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "type", IsRequired = true)]
	public uint type { get; set; }

	[ProtoMember(2, Name = "cd_expire", IsRequired = true)]
	public uint cdExpire { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		type = 0u;
		cdExpire = 0u;
	}
}
