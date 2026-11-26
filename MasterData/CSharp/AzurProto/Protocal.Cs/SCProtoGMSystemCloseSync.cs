using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCProtoGMSystemCloseSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "syslist")]
	public List<GameSystemInfo> syslists { get; } = new List<GameSystemInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (GameSystemInfo syslist in syslists)
		{
			if (syslist != null)
			{
				ProtoFactory.Recycle(syslist);
			}
		}
		syslists.Clear();
	}
}
