using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RogueLikeEvent : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__curGatherid;

	private uint? __pbn__curEventId;

	private uint? __pbn__curEventEfctIdx;

	private uint? __pbn__curEmergenciesGatherId;

	private float? __pbn__discount;

	[ProtoMember(1, Name = "cur_gatherid")]
	public uint curGatherid
	{
		get
		{
			return __pbn__curGatherid.GetValueOrDefault();
		}
		set
		{
			__pbn__curGatherid = value;
		}
	}

	[ProtoMember(2, Name = "cur_event_id")]
	public uint curEventId
	{
		get
		{
			return __pbn__curEventId.GetValueOrDefault();
		}
		set
		{
			__pbn__curEventId = value;
		}
	}

	[ProtoMember(3, Name = "cur_event_efct_idx")]
	public uint curEventEfctIdx
	{
		get
		{
			return __pbn__curEventEfctIdx.GetValueOrDefault();
		}
		set
		{
			__pbn__curEventEfctIdx = value;
		}
	}

	[ProtoMember(4, Name = "cur_finished_eventefctid_list")]
	public uint[] curFinishedEventefctidLists { get; set; }

	[ProtoMember(5, Name = "cur_emergencies_gather_id")]
	public uint curEmergenciesGatherId
	{
		get
		{
			return __pbn__curEmergenciesGatherId.GetValueOrDefault();
		}
		set
		{
			__pbn__curEmergenciesGatherId = value;
		}
	}

	[ProtoMember(9, Name = "finished_gatherids")]
	public uint[] finishedGatherids { get; set; }

	[ProtoMember(10, Name = "effects")]
	public RogueLikeEventEffects effects { get; set; }

	[ProtoMember(11, Name = "discount")]
	public float discount
	{
		get
		{
			return __pbn__discount.GetValueOrDefault();
		}
		set
		{
			__pbn__discount = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCurGatherid(uint curGatherid)
	{
		if (!ProtoPoolBase.CheckDefault(curGatherid))
		{
			this.curGatherid = curGatherid;
		}
	}

	public bool ShouldSerializeCurGatherid()
	{
		return __pbn__curGatherid.HasValue;
	}

	public void ResetCurGatherid()
	{
		__pbn__curGatherid = null;
	}

	public void SetCurEventId(uint curEventId)
	{
		if (!ProtoPoolBase.CheckDefault(curEventId))
		{
			this.curEventId = curEventId;
		}
	}

	public bool ShouldSerializeCurEventId()
	{
		return __pbn__curEventId.HasValue;
	}

	public void ResetCurEventId()
	{
		__pbn__curEventId = null;
	}

	public void SetCurEventEfctIdx(uint curEventEfctIdx)
	{
		if (!ProtoPoolBase.CheckDefault(curEventEfctIdx))
		{
			this.curEventEfctIdx = curEventEfctIdx;
		}
	}

	public bool ShouldSerializeCurEventEfctIdx()
	{
		return __pbn__curEventEfctIdx.HasValue;
	}

	public void ResetCurEventEfctIdx()
	{
		__pbn__curEventEfctIdx = null;
	}

	public void SetCurEmergenciesGatherId(uint curEmergenciesGatherId)
	{
		if (!ProtoPoolBase.CheckDefault(curEmergenciesGatherId))
		{
			this.curEmergenciesGatherId = curEmergenciesGatherId;
		}
	}

	public bool ShouldSerializeCurEmergenciesGatherId()
	{
		return __pbn__curEmergenciesGatherId.HasValue;
	}

	public void ResetCurEmergenciesGatherId()
	{
		__pbn__curEmergenciesGatherId = null;
	}

	public void SetDiscount(float discount)
	{
		if (!ProtoPoolBase.CheckDefault(discount))
		{
			this.discount = discount;
		}
	}

	public bool ShouldSerializeDiscount()
	{
		return __pbn__discount.HasValue;
	}

	public void ResetDiscount()
	{
		__pbn__discount = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCurGatherid();
		ResetCurEventId();
		ResetCurEventEfctIdx();
		curFinishedEventefctidLists = null;
		ResetCurEmergenciesGatherId();
		finishedGatherids = null;
		if (effects != null)
		{
			ProtoFactory.Recycle(effects);
			effects = null;
		}
		ResetDiscount();
	}
}
