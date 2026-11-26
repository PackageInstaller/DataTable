using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCOculusSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "areas")]
	public List<OculusAreaInfo> areas { get; } = new List<OculusAreaInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (OculusAreaInfo area in areas)
		{
			if (area != null)
			{
				ProtoFactory.Recycle(area);
			}
		}
		areas.Clear();
	}
}
