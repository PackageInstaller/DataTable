using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RogueRealTimeCarpWeight : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "detail")]
	public List<RogueRealTimeCarpWeightUnit> details { get; } = new List<RogueRealTimeCarpWeightUnit>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (RogueRealTimeCarpWeightUnit detail in details)
		{
			if (detail != null)
			{
				ProtoFactory.Recycle(detail);
			}
		}
		details.Clear();
	}
}
