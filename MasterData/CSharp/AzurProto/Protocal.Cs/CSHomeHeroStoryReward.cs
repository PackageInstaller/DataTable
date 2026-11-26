using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSHomeHeroStoryReward : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "storys")]
	public HomeHeroStoryInfo storys { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (storys != null)
		{
			ProtoFactory.Recycle(storys);
			storys = null;
		}
	}
}
