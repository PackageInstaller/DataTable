using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCActivityGrowUpEndQueryRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__activityId;

	[ProtoMember(1, Name = "activity_id")]
	public uint activityId
	{
		get
		{
			return __pbn__activityId.GetValueOrDefault();
		}
		set
		{
			__pbn__activityId = value;
		}
	}

	[ProtoMember(2, Name = "end_data")]
	public List<GrowUpEnd> endDatas { get; } = new List<GrowUpEnd>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetActivityId(uint activityId)
	{
		if (!ProtoPoolBase.CheckDefault(activityId))
		{
			this.activityId = activityId;
		}
	}

	public bool ShouldSerializeActivityId()
	{
		return __pbn__activityId.HasValue;
	}

	public void ResetActivityId()
	{
		__pbn__activityId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetActivityId();
		foreach (GrowUpEnd endData in endDatas)
		{
			if (endData != null)
			{
				ProtoFactory.Recycle(endData);
			}
		}
		endDatas.Clear();
	}
}
