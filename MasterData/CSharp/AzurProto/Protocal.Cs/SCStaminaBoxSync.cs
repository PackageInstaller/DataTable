using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCStaminaBoxSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "boxes")]
	public List<StaminaBox> boxes { get; } = new List<StaminaBox>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (StaminaBox box in boxes)
		{
			if (box != null)
			{
				ProtoFactory.Recycle(box);
			}
		}
		boxes.Clear();
	}
}
