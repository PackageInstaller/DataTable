using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCPaomaLightSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "notics")]
	public List<PaomaLightNotice> notics { get; } = new List<PaomaLightNotice>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (PaomaLightNotice notic in notics)
		{
			if (notic != null)
			{
				ProtoFactory.Recycle(notic);
			}
		}
		notics.Clear();
	}
}
