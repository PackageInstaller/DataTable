using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class StoryInfos : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(2, Name = "infos")]
	public uint[] infos { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		infos = null;
	}
}
