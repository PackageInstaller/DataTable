using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HomeBuildHatchInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "hatch_infos")]
	public List<HatchInfo> hatchInfos { get; } = new List<HatchInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (HatchInfo hatchInfo in hatchInfos)
		{
			if (hatchInfo != null)
			{
				ProtoFactory.Recycle(hatchInfo);
			}
		}
		hatchInfos.Clear();
	}
}
