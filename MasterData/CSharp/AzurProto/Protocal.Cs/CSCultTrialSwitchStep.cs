using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSCultTrialSwitchStep : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__activityId;

	private uint? __pbn__trialId;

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

	[ProtoMember(2, Name = "trial_id")]
	public uint trialId
	{
		get
		{
			return __pbn__trialId.GetValueOrDefault();
		}
		set
		{
			__pbn__trialId = value;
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

	public void SetTrialId(uint trialId)
	{
		if (!ProtoPoolBase.CheckDefault(trialId))
		{
			this.trialId = trialId;
		}
	}

	public bool ShouldSerializeTrialId()
	{
		return __pbn__trialId.HasValue;
	}

	public void ResetTrialId()
	{
		__pbn__trialId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetActivityId();
		ResetTrialId();
	}
}
