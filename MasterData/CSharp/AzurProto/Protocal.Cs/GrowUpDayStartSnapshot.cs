using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GrowUpDayStartSnapshot : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "train_attrs")]
	public List<GrowUpTrainAttr> trainAttrs { get; } = new List<GrowUpTrainAttr>();

	[ProtoMember(2, Name = "statuses")]
	public List<GrowUpStatus> statuses { get; } = new List<GrowUpStatus>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (GrowUpTrainAttr trainAttr in trainAttrs)
		{
			if (trainAttr != null)
			{
				ProtoFactory.Recycle(trainAttr);
			}
		}
		trainAttrs.Clear();
		foreach (GrowUpStatus status in statuses)
		{
			if (status != null)
			{
				ProtoFactory.Recycle(status);
			}
		}
		statuses.Clear();
	}
}
