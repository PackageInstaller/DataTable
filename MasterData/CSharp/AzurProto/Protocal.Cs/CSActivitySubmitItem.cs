using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSActivitySubmitItem : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__activityId;

	private uint? __pbn__submitId;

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

	[ProtoMember(2, Name = "submit_id")]
	public uint submitId
	{
		get
		{
			return __pbn__submitId.GetValueOrDefault();
		}
		set
		{
			__pbn__submitId = value;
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

	public void SetSubmitId(uint submitId)
	{
		if (!ProtoPoolBase.CheckDefault(submitId))
		{
			this.submitId = submitId;
		}
	}

	public bool ShouldSerializeSubmitId()
	{
		return __pbn__submitId.HasValue;
	}

	public void ResetSubmitId()
	{
		__pbn__submitId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetActivityId();
		ResetSubmitId();
	}
}
