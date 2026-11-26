using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCHomeBuildInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "builds")]
	public List<WorldMapHomeBuild> builds { get; } = new List<WorldMapHomeBuild>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (WorldMapHomeBuild build in builds)
		{
			if (build != null)
			{
				ProtoFactory.Recycle(build);
			}
		}
		builds.Clear();
	}
}
