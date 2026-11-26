using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSNDayRewardReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__rewardType;

	private uint? __pbn__rewardParam;

	[ProtoMember(1, Name = "reward_type")]
	public uint rewardType
	{
		get
		{
			return __pbn__rewardType.GetValueOrDefault();
		}
		set
		{
			__pbn__rewardType = value;
		}
	}

	[ProtoMember(2, Name = "reward_param")]
	public uint rewardParam
	{
		get
		{
			return __pbn__rewardParam.GetValueOrDefault();
		}
		set
		{
			__pbn__rewardParam = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetRewardType(uint rewardType)
	{
		if (!ProtoPoolBase.CheckDefault(rewardType))
		{
			this.rewardType = rewardType;
		}
	}

	public bool ShouldSerializeRewardType()
	{
		return __pbn__rewardType.HasValue;
	}

	public void ResetRewardType()
	{
		__pbn__rewardType = null;
	}

	public void SetRewardParam(uint rewardParam)
	{
		if (!ProtoPoolBase.CheckDefault(rewardParam))
		{
			this.rewardParam = rewardParam;
		}
	}

	public bool ShouldSerializeRewardParam()
	{
		return __pbn__rewardParam.HasValue;
	}

	public void ResetRewardParam()
	{
		__pbn__rewardParam = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetRewardType();
		ResetRewardParam();
	}
}
