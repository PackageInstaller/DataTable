using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSEntrustStarReward : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__rewardId;

	[ProtoMember(1, Name = "reward_id")]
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

	[ProtoMember(2, Name = "reward_id_list")]
	public uint[] rewardIdLists { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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
		ResetRewardId();
		rewardIdLists = null;
	}
}
