using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HomeBuildProduct : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__productId;

	private uint? __pbn__startTime;

	private uint? __pbn__totalCount;

	private uint? __pbn__finishCount;

	private uint? __pbn__productGuid;

	private uint? __pbn__finishTime;

	private uint? __pbn__state;

	private uint? __pbn__totalFinishTime;

	private ulong? __pbn__petGuid;

	[ProtoMember(1, Name = "product_id")]
	public uint productId
	{
		get
		{
			return __pbn__productId.GetValueOrDefault();
		}
		set
		{
			__pbn__productId = value;
		}
	}

	[ProtoMember(2, Name = "start_time")]
	public uint startTime
	{
		get
		{
			return __pbn__startTime.GetValueOrDefault();
		}
		set
		{
			__pbn__startTime = value;
		}
	}

	[ProtoMember(3, Name = "total_count")]
	public uint totalCount
	{
		get
		{
			return __pbn__totalCount.GetValueOrDefault();
		}
		set
		{
			__pbn__totalCount = value;
		}
	}

	[ProtoMember(4, Name = "finish_count")]
	public uint finishCount
	{
		get
		{
			return __pbn__finishCount.GetValueOrDefault();
		}
		set
		{
			__pbn__finishCount = value;
		}
	}

	[ProtoMember(5, Name = "product_guid")]
	public uint productGuid
	{
		get
		{
			return __pbn__productGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__productGuid = value;
		}
	}

	[ProtoMember(6, Name = "finish_time")]
	public uint finishTime
	{
		get
		{
			return __pbn__finishTime.GetValueOrDefault();
		}
		set
		{
			__pbn__finishTime = value;
		}
	}

	[ProtoMember(7, Name = "state")]
	public uint state
	{
		get
		{
			return __pbn__state.GetValueOrDefault();
		}
		set
		{
			__pbn__state = value;
		}
	}

	[ProtoMember(8, Name = "total_finish_time")]
	public uint totalFinishTime
	{
		get
		{
			return __pbn__totalFinishTime.GetValueOrDefault();
		}
		set
		{
			__pbn__totalFinishTime = value;
		}
	}

	[ProtoMember(9, Name = "pet_guid")]
	public ulong petGuid
	{
		get
		{
			return __pbn__petGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__petGuid = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetProductId(uint productId)
	{
		if (!ProtoPoolBase.CheckDefault(productId))
		{
			this.productId = productId;
		}
	}

	public bool ShouldSerializeProductId()
	{
		return __pbn__productId.HasValue;
	}

	public void ResetProductId()
	{
		__pbn__productId = null;
	}

	public void SetStartTime(uint startTime)
	{
		if (!ProtoPoolBase.CheckDefault(startTime))
		{
			this.startTime = startTime;
		}
	}

	public bool ShouldSerializeStartTime()
	{
		return __pbn__startTime.HasValue;
	}

	public void ResetStartTime()
	{
		__pbn__startTime = null;
	}

	public void SetTotalCount(uint totalCount)
	{
		if (!ProtoPoolBase.CheckDefault(totalCount))
		{
			this.totalCount = totalCount;
		}
	}

	public bool ShouldSerializeTotalCount()
	{
		return __pbn__totalCount.HasValue;
	}

	public void ResetTotalCount()
	{
		__pbn__totalCount = null;
	}

	public void SetFinishCount(uint finishCount)
	{
		if (!ProtoPoolBase.CheckDefault(finishCount))
		{
			this.finishCount = finishCount;
		}
	}

	public bool ShouldSerializeFinishCount()
	{
		return __pbn__finishCount.HasValue;
	}

	public void ResetFinishCount()
	{
		__pbn__finishCount = null;
	}

	public void SetProductGuid(uint productGuid)
	{
		if (!ProtoPoolBase.CheckDefault(productGuid))
		{
			this.productGuid = productGuid;
		}
	}

	public bool ShouldSerializeProductGuid()
	{
		return __pbn__productGuid.HasValue;
	}

	public void ResetProductGuid()
	{
		__pbn__productGuid = null;
	}

	public void SetFinishTime(uint finishTime)
	{
		if (!ProtoPoolBase.CheckDefault(finishTime))
		{
			this.finishTime = finishTime;
		}
	}

	public bool ShouldSerializeFinishTime()
	{
		return __pbn__finishTime.HasValue;
	}

	public void ResetFinishTime()
	{
		__pbn__finishTime = null;
	}

	public void SetState(uint state)
	{
		if (!ProtoPoolBase.CheckDefault(state))
		{
			this.state = state;
		}
	}

	public bool ShouldSerializeState()
	{
		return __pbn__state.HasValue;
	}

	public void ResetState()
	{
		__pbn__state = null;
	}

	public void SetTotalFinishTime(uint totalFinishTime)
	{
		if (!ProtoPoolBase.CheckDefault(totalFinishTime))
		{
			this.totalFinishTime = totalFinishTime;
		}
	}

	public bool ShouldSerializeTotalFinishTime()
	{
		return __pbn__totalFinishTime.HasValue;
	}

	public void ResetTotalFinishTime()
	{
		__pbn__totalFinishTime = null;
	}

	public void SetPetGuid(ulong petGuid)
	{
		if (!ProtoPoolBase.CheckDefault(petGuid))
		{
			this.petGuid = petGuid;
		}
	}

	public bool ShouldSerializePetGuid()
	{
		return __pbn__petGuid.HasValue;
	}

	public void ResetPetGuid()
	{
		__pbn__petGuid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetProductId();
		ResetStartTime();
		ResetTotalCount();
		ResetFinishCount();
		ResetProductGuid();
		ResetFinishTime();
		ResetState();
		ResetTotalFinishTime();
		ResetPetGuid();
	}
}
