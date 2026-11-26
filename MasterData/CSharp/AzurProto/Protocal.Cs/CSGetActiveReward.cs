using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSGetActiveReward : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__rewardType;

	private bool? __pbn__isAll;

	private uint? __pbn__rewardId;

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

	[ProtoMember(2, Name = "is_all")]
	public bool isAll
	{
		get
		{
			return __pbn__isAll == true;
		}
		set
		{
			__pbn__isAll = value;
		}
	}

	[ProtoMember(3, Name = "reward_id")]
	public uint rewardId
	{
		get
		{
			return __pbn__rewardId.GetValueOrDefault();
		}
		set
		{
			__pbn__rewardId = value;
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

	public void SetIsAll(bool isAll)
	{
		if (!ProtoPoolBase.CheckDefault(isAll))
		{
			this.isAll = isAll;
		}
	}

	public bool ShouldSerializeIsAll()
	{
		return __pbn__isAll.HasValue;
	}

	public void ResetIsAll()
	{
		__pbn__isAll = null;
	}

	public void SetRewardId(uint rewardId)
	{
		if (!ProtoPoolBase.CheckDefault(rewardId))
		{
			this.rewardId = rewardId;
		}
	}

	public bool ShouldSerializeRewardId()
	{
		return __pbn__rewardId.HasValue;
	}

	public void ResetRewardId()
	{
		__pbn__rewardId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetRewardType();
		ResetIsAll();
		ResetRewardId();
	}
}
