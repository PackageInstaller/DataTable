using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCActivityGrowUpTrainRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__activityId;

	private uint? __pbn__trainOptionId;

	private uint? __pbn__trainProbResult;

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

	[ProtoMember(2, Name = "train_option_id")]
	public uint trainOptionId
	{
		get
		{
			return __pbn__trainOptionId.GetValueOrDefault();
		}
		set
		{
			__pbn__trainOptionId = value;
		}
	}

	[ProtoMember(3, Name = "train_prob_result")]
	public uint trainProbResult
	{
		get
		{
			return __pbn__trainProbResult.GetValueOrDefault();
		}
		set
		{
			__pbn__trainProbResult = value;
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

	public void SetTrainOptionId(uint trainOptionId)
	{
		if (!ProtoPoolBase.CheckDefault(trainOptionId))
		{
			this.trainOptionId = trainOptionId;
		}
	}

	public bool ShouldSerializeTrainOptionId()
	{
		return __pbn__trainOptionId.HasValue;
	}

	public void ResetTrainOptionId()
	{
		__pbn__trainOptionId = null;
	}

	public void SetTrainProbResult(uint trainProbResult)
	{
		if (!ProtoPoolBase.CheckDefault(trainProbResult))
		{
			this.trainProbResult = trainProbResult;
		}
	}

	public bool ShouldSerializeTrainProbResult()
	{
		return __pbn__trainProbResult.HasValue;
	}

	public void ResetTrainProbResult()
	{
		__pbn__trainProbResult = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetActivityId();
		ResetTrainOptionId();
		ResetTrainProbResult();
	}
}
