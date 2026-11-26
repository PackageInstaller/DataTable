using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSRogueLikeRewardReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__rewardType;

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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetRewardType();
	}
}
