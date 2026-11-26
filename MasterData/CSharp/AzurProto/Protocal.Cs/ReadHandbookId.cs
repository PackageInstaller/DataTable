using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ReadHandbookId : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "book_id")]
	public uint[] bookIds { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		bookIds = null;
	}
}
