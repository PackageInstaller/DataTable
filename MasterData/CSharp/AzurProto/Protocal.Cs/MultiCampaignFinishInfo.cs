using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MultiCampaignFinishInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__rewardClaimedNum;

	[ProtoMember(1, Name = "reward_claimed_num")]
	public uint rewardClaimedNum
	{
		get
		{
			return __pbn__rewardClaimedNum.GetValueOrDefault();
		}
		set
		{
			__pbn__rewardClaimedNum = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetRewardClaimedNum(uint rewardClaimedNum)
	{
		if (!ProtoPoolBase.CheckDefault(rewardClaimedNum))
		{
			this.rewardClaimedNum = rewardClaimedNum;
		}
	}

	public bool ShouldSerializeRewardClaimedNum()
	{
		return __pbn__rewardClaimedNum.HasValue;
	}

	public void ResetRewardClaimedNum()
	{
		__pbn__rewardClaimedNum = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetRewardClaimedNum();
	}
}
