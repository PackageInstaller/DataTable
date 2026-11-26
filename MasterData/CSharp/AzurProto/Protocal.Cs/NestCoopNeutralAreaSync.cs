using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class NestCoopNeutralAreaSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "area_list")]
	public List<NestCoopNeutralAreaInfo> areaLists { get; } = new List<NestCoopNeutralAreaInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (NestCoopNeutralAreaInfo areaList in areaLists)
		{
			if (areaList != null)
			{
				ProtoFactory.Recycle(areaList);
			}
		}
		areaLists.Clear();
	}
}
