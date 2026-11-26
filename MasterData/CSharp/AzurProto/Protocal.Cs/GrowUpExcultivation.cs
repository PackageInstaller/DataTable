using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GrowUpExcultivation : ProtoPoolBase, IExtensible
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

	[ProtoMember(2, Name = "datas")]
	public List<GrowUpExcultivationData> datas { get; } = new List<GrowUpExcultivationData>();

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
		foreach (GrowUpExcultivationData data in datas)
		{
			if (data != null)
			{
				ProtoFactory.Recycle(data);
			}
		}
		datas.Clear();
	}
}
