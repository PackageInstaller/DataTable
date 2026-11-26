using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCPlayableUploadSaveDataRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "key_id", IsRequired = true)]
	public uint keyId { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		keyId = 0u;
	}
}
