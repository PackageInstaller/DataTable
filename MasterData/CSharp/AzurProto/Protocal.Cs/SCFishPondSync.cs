using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCFishPondSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "ponds")]
	public List<FishPond> ponds { get; } = new List<FishPond>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (FishPond pond in ponds)
		{
			if (pond != null)
			{
				ProtoFactory.Recycle(pond);
			}
		}
		ponds.Clear();
	}
}
