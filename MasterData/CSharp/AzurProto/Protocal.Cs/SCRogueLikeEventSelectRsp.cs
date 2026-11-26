using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCRogueLikeEventSelectRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private int? __pbn__selectFlag;

	private uint? __pbn__effectCaseType;

	private uint? __pbn__effectCaseId;

	private uint? __pbn__eventStatus;

	private uint? __pbn__nextContentId;

	[ProtoMember(1, Name = "add_rewards")]
	public List<CarpDragonRewardCell> addRewards { get; } = new List<CarpDragonRewardCell>();

	[ProtoMember(2, Name = "remove_rewards")]
	public List<CarpDragonRewardCell> removeRewards { get; } = new List<CarpDragonRewardCell>();

	[ProtoMember(3, Name = "select_flag")]
	public int selectFlag
	{
		get
		{
			return __pbn__selectFlag.GetValueOrDefault();
		}
		set
		{
			__pbn__selectFlag = value;
		}
	}

	[ProtoMember(4, Name = "add_currencys")]
	public List<RogueLikeCurrency> addCurrencys { get; } = new List<RogueLikeCurrency>();

	[ProtoMember(5, Name = "remove_currencys")]
	public List<RogueLikeCurrency> removeCurrencys { get; } = new List<RogueLikeCurrency>();

	[ProtoMember(6, Name = "effect_case_type")]
	public uint effectCaseType
	{
		get
		{
			return __pbn__effectCaseType.GetValueOrDefault();
		}
		set
		{
			__pbn__effectCaseType = value;
		}
	}

	[ProtoMember(7, Name = "effect_case_id")]
	public uint effectCaseId
	{
		get
		{
			return __pbn__effectCaseId.GetValueOrDefault();
		}
		set
		{
			__pbn__effectCaseId = value;
		}
	}

	[ProtoMember(8, Name = "event_status")]
	public uint eventStatus
	{
		get
		{
			return __pbn__eventStatus.GetValueOrDefault();
		}
		set
		{
			__pbn__eventStatus = value;
		}
	}

	[ProtoMember(9, Name = "next_content_id")]
	public uint nextContentId
	{
		get
		{
			return __pbn__nextContentId.GetValueOrDefault();
		}
		set
		{
			__pbn__nextContentId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSelectFlag(int selectFlag)
	{
		if (!ProtoPoolBase.CheckDefault(selectFlag))
		{
			this.selectFlag = selectFlag;
		}
	}

	public bool ShouldSerializeSelectFlag()
	{
		return __pbn__selectFlag.HasValue;
	}

	public void ResetSelectFlag()
	{
		__pbn__selectFlag = null;
	}

	public void SetEffectCaseType(uint effectCaseType)
	{
		if (!ProtoPoolBase.CheckDefault(effectCaseType))
		{
			this.effectCaseType = effectCaseType;
		}
	}

	public bool ShouldSerializeEffectCaseType()
	{
		return __pbn__effectCaseType.HasValue;
	}

	public void ResetEffectCaseType()
	{
		__pbn__effectCaseType = null;
	}

	public void SetEffectCaseId(uint effectCaseId)
	{
		if (!ProtoPoolBase.CheckDefault(effectCaseId))
		{
			this.effectCaseId = effectCaseId;
		}
	}

	public bool ShouldSerializeEffectCaseId()
	{
		return __pbn__effectCaseId.HasValue;
	}

	public void ResetEffectCaseId()
	{
		__pbn__effectCaseId = null;
	}

	public void SetEventStatus(uint eventStatus)
	{
		if (!ProtoPoolBase.CheckDefault(eventStatus))
		{
			this.eventStatus = eventStatus;
		}
	}

	public bool ShouldSerializeEventStatus()
	{
		return __pbn__eventStatus.HasValue;
	}

	public void ResetEventStatus()
	{
		__pbn__eventStatus = null;
	}

	public void SetNextContentId(uint nextContentId)
	{
		if (!ProtoPoolBase.CheckDefault(nextContentId))
		{
			this.nextContentId = nextContentId;
		}
	}

	public bool ShouldSerializeNextContentId()
	{
		return __pbn__nextContentId.HasValue;
	}

	public void ResetNextContentId()
	{
		__pbn__nextContentId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (CarpDragonRewardCell addReward in addRewards)
		{
			if (addReward != null)
			{
				ProtoFactory.Recycle(addReward);
			}
		}
		addRewards.Clear();
		foreach (CarpDragonRewardCell removeReward in removeRewards)
		{
			if (removeReward != null)
			{
				ProtoFactory.Recycle(removeReward);
			}
		}
		removeRewards.Clear();
		ResetSelectFlag();
		foreach (RogueLikeCurrency addCurrency in addCurrencys)
		{
			if (addCurrency != null)
			{
				ProtoFactory.Recycle(addCurrency);
			}
		}
		addCurrencys.Clear();
		foreach (RogueLikeCurrency removeCurrency in removeCurrencys)
		{
			if (removeCurrency != null)
			{
				ProtoFactory.Recycle(removeCurrency);
			}
		}
		removeCurrencys.Clear();
		ResetEffectCaseType();
		ResetEffectCaseId();
		ResetEventStatus();
		ResetNextContentId();
	}
}
