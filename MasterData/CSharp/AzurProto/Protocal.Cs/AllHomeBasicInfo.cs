using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class AllHomeBasicInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "home")]
	public List<HomeBasicInfo> homes { get; } = new List<HomeBasicInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (HomeBasicInfo home in homes)
		{
			if (home != null)
			{
				ProtoFactory.Recycle(home);
			}
		}
		homes.Clear();
	}
}
