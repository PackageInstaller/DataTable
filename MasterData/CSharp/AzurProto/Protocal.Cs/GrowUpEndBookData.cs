using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GrowUpEndBookData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "complete_end")]
	public List<GrowUpEndData> completeEnds { get; } = new List<GrowUpEndData>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (GrowUpEndData completeEnd in completeEnds)
		{
			if (completeEnd != null)
			{
				ProtoFactory.Recycle(completeEnd);
			}
		}
		completeEnds.Clear();
	}
}
