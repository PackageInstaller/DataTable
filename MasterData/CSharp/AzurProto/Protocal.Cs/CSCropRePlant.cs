using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSCropRePlant : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "main_build")]
	public CSBuildTargetLocate mainBuild { get; set; }

	[ProtoMember(2, Name = "follower_builds")]
	public List<CSBuildTargetLocate> followerBuilds { get; } = new List<CSBuildTargetLocate>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (mainBuild != null)
		{
			ProtoFactory.Recycle(mainBuild);
			mainBuild = null;
		}
		foreach (CSBuildTargetLocate followerBuild in followerBuilds)
		{
			if (followerBuild != null)
			{
				ProtoFactory.Recycle(followerBuild);
			}
		}
		followerBuilds.Clear();
	}
}
