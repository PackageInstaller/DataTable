using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CollectProductInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__productId;

	private uint? __pbn__collectNum;

	private uint? __pbn__lastCollectTime;

	private uint? __pbn__nextCollectTime;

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

	[ProtoMember(2, Name = "collect_num")]
	public uint collectNum
	{
		get
		{
			return __pbn__collectNum.GetValueOrDefault();
		}
		set
		{
			__pbn__collectNum = value;
		}
	}

	[ProtoMember(3, Name = "last_collect_time")]
	public uint lastCollectTime
	{
		get
		{
			return __pbn__lastCollectTime.GetValueOrDefault();
		}
		set
		{
			__pbn__lastCollectTime = value;
		}
	}

	[ProtoMember(4, Name = "next_collect_time")]
	public uint nextCollectTime
	{
		get
		{
			return __pbn__nextCollectTime.GetValueOrDefault();
		}
		set
		{
			__pbn__nextCollectTime = value;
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

	public void SetCollectNum(uint collectNum)
	{
		if (!ProtoPoolBase.CheckDefault(collectNum))
		{
			this.collectNum = collectNum;
		}
	}

	public bool ShouldSerializeCollectNum()
	{
		return __pbn__collectNum.HasValue;
	}

	public void ResetCollectNum()
	{
		__pbn__collectNum = null;
	}

	public void SetLastCollectTime(uint lastCollectTime)
	{
		if (!ProtoPoolBase.CheckDefault(lastCollectTime))
		{
			this.lastCollectTime = lastCollectTime;
		}
	}

	public bool ShouldSerializeLastCollectTime()
	{
		return __pbn__lastCollectTime.HasValue;
	}

	public void ResetLastCollectTime()
	{
		__pbn__lastCollectTime = null;
	}

	public void SetNextCollectTime(uint nextCollectTime)
	{
		if (!ProtoPoolBase.CheckDefault(nextCollectTime))
		{
			this.nextCollectTime = nextCollectTime;
		}
	}

	public bool ShouldSerializeNextCollectTime()
	{
		return __pbn__nextCollectTime.HasValue;
	}

	public void ResetNextCollectTime()
	{
		__pbn__nextCollectTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetProductId();
		ResetCollectNum();
		ResetLastCollectTime();
		ResetNextCollectTime();
	}
}
