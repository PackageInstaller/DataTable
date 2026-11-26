using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class BagSimpleProduct : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__productGuid;

	private uint? __pbn__productId;

	private uint? __pbn__startTime;

	private uint? __pbn__totalCount;

	private uint? __pbn__finishTime;

	[ProtoMember(1, Name = "product_guid")]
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

	[ProtoMember(2, Name = "product_id")]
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

	[ProtoMember(3, Name = "start_time")]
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

	[ProtoMember(4, Name = "total_count")]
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

	[ProtoMember(5, Name = "finish_time")]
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetProductGuid();
		ResetProductId();
		ResetStartTime();
		ResetTotalCount();
		ResetFinishTime();
	}
}
