using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GrowUpExcultivationAssistChar : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "assist_chars")]
	public uint[] assistChars { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		assistChars = null;
	}
}
