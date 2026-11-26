using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSHomeRanchPetAutoGetReward : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__blockId;

	private uint? __pbn__rewardGuid;

	[ProtoMember(1, Name = "block_id")]
	public uint blockId
	{
		get
		{
			return __pbn__blockId.GetValueOrDefault();
		}
		set
		{
			__pbn__blockId = value;
		}
	}

	[ProtoMember(2, Name = "reward_guid")]
	public uint rewardGuid
	{
		get
		{
			return __pbn__rewardGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__rewardGuid = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetBlockId(uint blockId)
	{
		if (!ProtoPoolBase.CheckDefault(blockId))
		{
			this.blockId = blockId;
		}
	}

	public bool ShouldSerializeBlockId()
	{
		return __pbn__blockId.HasValue;
	}

	public void ResetBlockId()
	{
		__pbn__blockId = null;
	}

	public void SetRewardGuid(uint rewardGuid)
	{
		if (!ProtoPoolBase.CheckDefault(rewardGuid))
		{
			this.rewardGuid = rewardGuid;
		}
	}

	public bool ShouldSerializeRewardGuid()
	{
		return __pbn__rewardGuid.HasValue;
	}

	public void ResetRewardGuid()
	{
		__pbn__rewardGuid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetBlockId();
		ResetRewardGuid();
	}
}
