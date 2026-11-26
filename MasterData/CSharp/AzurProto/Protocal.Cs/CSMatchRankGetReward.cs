using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSMatchRankGetReward : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__mode;

	private uint? __pbn__rewardId;

	[ProtoMember(1, Name = "mode")]
	public uint mode
	{
		get
		{
			return __pbn__mode.GetValueOrDefault();
		}
		set
		{
			__pbn__mode = value;
		}
	}

	[ProtoMember(2, Name = "reward_id")]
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

	public void SetMode(uint mode)
	{
		if (!ProtoPoolBase.CheckDefault(mode))
		{
			this.mode = mode;
		}
	}

	public bool ShouldSerializeMode()
	{
		return __pbn__mode.HasValue;
	}

	public void ResetMode()
	{
		__pbn__mode = null;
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
		ResetMode();
		ResetRewardId();
	}
}
