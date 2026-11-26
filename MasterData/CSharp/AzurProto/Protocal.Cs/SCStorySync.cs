using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCStorySync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "infos")]
	public StoryInfos infos { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (infos != null)
		{
			ProtoFactory.Recycle(infos);
			infos = null;
		}
	}
}
