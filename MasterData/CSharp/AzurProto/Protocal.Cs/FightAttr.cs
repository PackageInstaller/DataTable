using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class FightAttr : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "attrs")]
	public List<FightAttrOne> attrs { get; } = new List<FightAttrOne>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (FightAttrOne attr in attrs)
		{
			if (attr != null)
			{
				ProtoFactory.Recycle(attr);
			}
		}
		attrs.Clear();
	}
}
