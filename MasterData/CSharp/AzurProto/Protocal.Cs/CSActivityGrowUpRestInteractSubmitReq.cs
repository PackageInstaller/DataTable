using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSActivityGrowUpRestInteractSubmitReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__activityId;

	private uint? __pbn__restId;

	private uint? __pbn__addMoodVal;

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

	[ProtoMember(2, Name = "rest_id")]
	public uint restId
	{
		get
		{
			return __pbn__restId.GetValueOrDefault();
		}
		set
		{
			__pbn__restId = value;
		}
	}

	[ProtoMember(3, Name = "add_mood_val")]
	public uint addMoodVal
	{
		get
		{
			return __pbn__addMoodVal.GetValueOrDefault();
		}
		set
		{
			__pbn__addMoodVal = value;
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

	public void SetRestId(uint restId)
	{
		if (!ProtoPoolBase.CheckDefault(restId))
		{
			this.restId = restId;
		}
	}

	public bool ShouldSerializeRestId()
	{
		return __pbn__restId.HasValue;
	}

	public void ResetRestId()
	{
		__pbn__restId = null;
	}

	public void SetAddMoodVal(uint addMoodVal)
	{
		if (!ProtoPoolBase.CheckDefault(addMoodVal))
		{
			this.addMoodVal = addMoodVal;
		}
	}

	public bool ShouldSerializeAddMoodVal()
	{
		return __pbn__addMoodVal.HasValue;
	}

	public void ResetAddMoodVal()
	{
		__pbn__addMoodVal = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetActivityId();
		ResetRestId();
		ResetAddMoodVal();
	}
}
