using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSPlayableScoreRewardReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playId;

	private ulong? __pbn__rewardInfo;

	[ProtoMember(1, Name = "play_id")]
	public uint playId
	{
		get
		{
			return __pbn__playId.GetValueOrDefault();
		}
		set
		{
			__pbn__playId = value;
		}
	}

	[ProtoMember(2, Name = "reward_info")]
	public ulong rewardInfo
	{
		get
		{
			return __pbn__rewardInfo.GetValueOrDefault();
		}
		set
		{
			__pbn__rewardInfo = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPlayId(uint playId)
	{
		if (!ProtoPoolBase.CheckDefault(playId))
		{
			this.playId = playId;
		}
	}

	public bool ShouldSerializePlayId()
	{
		return __pbn__playId.HasValue;
	}

	public void ResetPlayId()
	{
		__pbn__playId = null;
	}

	public void SetRewardInfo(ulong rewardInfo)
	{
		if (!ProtoPoolBase.CheckDefault(rewardInfo))
		{
			this.rewardInfo = rewardInfo;
		}
	}

	public bool ShouldSerializeRewardInfo()
	{
		return __pbn__rewardInfo.HasValue;
	}

	public void ResetRewardInfo()
	{
		__pbn__rewardInfo = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayId();
		ResetRewardInfo();
	}
}
