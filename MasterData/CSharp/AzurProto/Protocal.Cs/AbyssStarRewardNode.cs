using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class AbyssStarRewardNode : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__stageNum;

	private bool? __pbn__rewardFlag;

	[ProtoMember(1, Name = "stage_num")]
	public uint stageNum
	{
		get
		{
			return __pbn__stageNum.GetValueOrDefault();
		}
		set
		{
			__pbn__stageNum = value;
		}
	}

	[ProtoMember(2, Name = "reward_flag")]
	public bool rewardFlag
	{
		get
		{
			return __pbn__rewardFlag == true;
		}
		set
		{
			__pbn__rewardFlag = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetStageNum(uint stageNum)
	{
		if (!ProtoPoolBase.CheckDefault(stageNum))
		{
			this.stageNum = stageNum;
		}
	}

	public bool ShouldSerializeStageNum()
	{
		return __pbn__stageNum.HasValue;
	}

	public void ResetStageNum()
	{
		__pbn__stageNum = null;
	}

	public void SetRewardFlag(bool rewardFlag)
	{
		if (!ProtoPoolBase.CheckDefault(rewardFlag))
		{
			this.rewardFlag = rewardFlag;
		}
	}

	public bool ShouldSerializeRewardFlag()
	{
		return __pbn__rewardFlag.HasValue;
	}

	public void ResetRewardFlag()
	{
		__pbn__rewardFlag = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetStageNum();
		ResetRewardFlag();
	}
}
