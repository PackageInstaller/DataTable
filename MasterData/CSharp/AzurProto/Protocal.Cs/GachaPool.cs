using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GachaPool : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__poolId;

	private uint? __pbn__poolDrawCount;

	private ulong? __pbn__lastGachaTime;

	private uint? __pbn__receivedStageCount;

	private uint? __pbn__drawUpHeroCount;

	private uint? __pbn__receivedUpCount;

	private bool? __pbn__receivedSelfChoose;

	private uint? __pbn__receivedSelfChooseCount;

	[ProtoMember(1, Name = "pool_id")]
	public uint poolId
	{
		get
		{
			return __pbn__poolId.GetValueOrDefault();
		}
		set
		{
			__pbn__poolId = value;
		}
	}

	[ProtoMember(2, Name = "pool_draw_count")]
	public uint poolDrawCount
	{
		get
		{
			return __pbn__poolDrawCount.GetValueOrDefault();
		}
		set
		{
			__pbn__poolDrawCount = value;
		}
	}

	[ProtoMember(3, Name = "last_gacha_time")]
	public ulong lastGachaTime
	{
		get
		{
			return __pbn__lastGachaTime.GetValueOrDefault();
		}
		set
		{
			__pbn__lastGachaTime = value;
		}
	}

	[ProtoMember(4, Name = "triggered_special_rules")]
	public uint[] triggeredSpecialRules { get; set; }

	[ProtoMember(5, Name = "received_stage_count")]
	public uint receivedStageCount
	{
		get
		{
			return __pbn__receivedStageCount.GetValueOrDefault();
		}
		set
		{
			__pbn__receivedStageCount = value;
		}
	}

	[ProtoMember(6, Name = "draw_up_hero_count")]
	public uint drawUpHeroCount
	{
		get
		{
			return __pbn__drawUpHeroCount.GetValueOrDefault();
		}
		set
		{
			__pbn__drawUpHeroCount = value;
		}
	}

	[ProtoMember(7, Name = "received_up_count")]
	public uint receivedUpCount
	{
		get
		{
			return __pbn__receivedUpCount.GetValueOrDefault();
		}
		set
		{
			__pbn__receivedUpCount = value;
		}
	}

	[ProtoMember(8, Name = "received_self_choose")]
	public bool receivedSelfChoose
	{
		get
		{
			return __pbn__receivedSelfChoose == true;
		}
		set
		{
			__pbn__receivedSelfChoose = value;
		}
	}

	[ProtoMember(9, Name = "aimed_item_ids")]
	public uint[] aimedItemIds { get; set; }

	[ProtoMember(10, Name = "received_self_choose_count")]
	public uint receivedSelfChooseCount
	{
		get
		{
			return __pbn__receivedSelfChooseCount.GetValueOrDefault();
		}
		set
		{
			__pbn__receivedSelfChooseCount = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPoolId(uint poolId)
	{
		if (!ProtoPoolBase.CheckDefault(poolId))
		{
			this.poolId = poolId;
		}
	}

	public bool ShouldSerializePoolId()
	{
		return __pbn__poolId.HasValue;
	}

	public void ResetPoolId()
	{
		__pbn__poolId = null;
	}

	public void SetPoolDrawCount(uint poolDrawCount)
	{
		if (!ProtoPoolBase.CheckDefault(poolDrawCount))
		{
			this.poolDrawCount = poolDrawCount;
		}
	}

	public bool ShouldSerializePoolDrawCount()
	{
		return __pbn__poolDrawCount.HasValue;
	}

	public void ResetPoolDrawCount()
	{
		__pbn__poolDrawCount = null;
	}

	public void SetLastGachaTime(ulong lastGachaTime)
	{
		if (!ProtoPoolBase.CheckDefault(lastGachaTime))
		{
			this.lastGachaTime = lastGachaTime;
		}
	}

	public bool ShouldSerializeLastGachaTime()
	{
		return __pbn__lastGachaTime.HasValue;
	}

	public void ResetLastGachaTime()
	{
		__pbn__lastGachaTime = null;
	}

	public void SetReceivedStageCount(uint receivedStageCount)
	{
		if (!ProtoPoolBase.CheckDefault(receivedStageCount))
		{
			this.receivedStageCount = receivedStageCount;
		}
	}

	public bool ShouldSerializeReceivedStageCount()
	{
		return __pbn__receivedStageCount.HasValue;
	}

	public void ResetReceivedStageCount()
	{
		__pbn__receivedStageCount = null;
	}

	public void SetDrawUpHeroCount(uint drawUpHeroCount)
	{
		if (!ProtoPoolBase.CheckDefault(drawUpHeroCount))
		{
			this.drawUpHeroCount = drawUpHeroCount;
		}
	}

	public bool ShouldSerializeDrawUpHeroCount()
	{
		return __pbn__drawUpHeroCount.HasValue;
	}

	public void ResetDrawUpHeroCount()
	{
		__pbn__drawUpHeroCount = null;
	}

	public void SetReceivedUpCount(uint receivedUpCount)
	{
		if (!ProtoPoolBase.CheckDefault(receivedUpCount))
		{
			this.receivedUpCount = receivedUpCount;
		}
	}

	public bool ShouldSerializeReceivedUpCount()
	{
		return __pbn__receivedUpCount.HasValue;
	}

	public void ResetReceivedUpCount()
	{
		__pbn__receivedUpCount = null;
	}

	public void SetReceivedSelfChoose(bool receivedSelfChoose)
	{
		if (!ProtoPoolBase.CheckDefault(receivedSelfChoose))
		{
			this.receivedSelfChoose = receivedSelfChoose;
		}
	}

	public bool ShouldSerializeReceivedSelfChoose()
	{
		return __pbn__receivedSelfChoose.HasValue;
	}

	public void ResetReceivedSelfChoose()
	{
		__pbn__receivedSelfChoose = null;
	}

	public void SetReceivedSelfChooseCount(uint receivedSelfChooseCount)
	{
		if (!ProtoPoolBase.CheckDefault(receivedSelfChooseCount))
		{
			this.receivedSelfChooseCount = receivedSelfChooseCount;
		}
	}

	public bool ShouldSerializeReceivedSelfChooseCount()
	{
		return __pbn__receivedSelfChooseCount.HasValue;
	}

	public void ResetReceivedSelfChooseCount()
	{
		__pbn__receivedSelfChooseCount = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPoolId();
		ResetPoolDrawCount();
		ResetLastGachaTime();
		triggeredSpecialRules = null;
		ResetReceivedStageCount();
		ResetDrawUpHeroCount();
		ResetReceivedUpCount();
		ResetReceivedSelfChoose();
		aimedItemIds = null;
		ResetReceivedSelfChooseCount();
	}
}
