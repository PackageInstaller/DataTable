using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSActivityFollowReward : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__activityId;

	private uint? __pbn__followId;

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

	[ProtoMember(2, Name = "follow_id")]
	public uint followId
	{
		get
		{
			return __pbn__followId.GetValueOrDefault();
		}
		set
		{
			__pbn__followId = value;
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

	public void SetFollowId(uint followId)
	{
		if (!ProtoPoolBase.CheckDefault(followId))
		{
			this.followId = followId;
		}
	}

	public bool ShouldSerializeFollowId()
	{
		return __pbn__followId.HasValue;
	}

	public void ResetFollowId()
	{
		__pbn__followId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetActivityId();
		ResetFollowId();
	}
}
