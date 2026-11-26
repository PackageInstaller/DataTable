using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class IncubationInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "incubation_pool_infos")]
	public List<IncubationPoolInfo> incubationPoolInfos { get; } = new List<IncubationPoolInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (IncubationPoolInfo incubationPoolInfo in incubationPoolInfos)
		{
			if (incubationPoolInfo != null)
			{
				ProtoFactory.Recycle(incubationPoolInfo);
			}
		}
		incubationPoolInfos.Clear();
	}
}
