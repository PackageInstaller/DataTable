using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSActivityGrowUpOutSideReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__activityId;

	private uint? __pbn__progressId;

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

	[ProtoMember(2, Name = "progress_id")]
	public uint progressId
	{
		get
		{
			return __pbn__progressId.GetValueOrDefault();
		}
		set
		{
			__pbn__progressId = value;
		}
	}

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

	public void SetProgressId(uint progressId)
	{
		if (!ProtoPoolBase.CheckDefault(progressId))
		{
			this.progressId = progressId;
		}
	}

	public bool ShouldSerializeProgressId()
	{
		return __pbn__progressId.HasValue;
	}

	public void ResetProgressId()
	{
		__pbn__progressId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetActivityId();
		ResetProgressId();
	}
}
