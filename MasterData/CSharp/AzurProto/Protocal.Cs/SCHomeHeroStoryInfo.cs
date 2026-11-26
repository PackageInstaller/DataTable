using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCHomeHeroStoryInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "storys")]
	public List<HomeHeroStoryInfo> storys { get; } = new List<HomeHeroStoryInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (HomeHeroStoryInfo story in storys)
		{
			if (story != null)
			{
				ProtoFactory.Recycle(story);
			}
		}
		storys.Clear();
	}
}
