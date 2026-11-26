using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCRogueLikeBoxSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "boxes")]
	public List<RogueLikeBox> boxes { get; } = new List<RogueLikeBox>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (RogueLikeBox box in boxes)
		{
			if (box != null)
			{
				ProtoFactory.Recycle(box);
			}
		}
		boxes.Clear();
	}
}
