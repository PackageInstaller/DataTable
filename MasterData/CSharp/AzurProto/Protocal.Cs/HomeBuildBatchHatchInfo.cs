using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HomeBuildBatchHatchInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "slots")]
	public List<HomeBuildBatchHatchSlot> slots { get; } = new List<HomeBuildBatchHatchSlot>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (HomeBuildBatchHatchSlot slot in slots)
		{
			if (slot != null)
			{
				ProtoFactory.Recycle(slot);
			}
		}
		slots.Clear();
	}
}
