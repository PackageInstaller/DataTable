using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HomeMaterialWishlist : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__uid;

	private uint? __pbn__productId;

	private bool? __pbn__trace;

	private uint? __pbn__count;

	[ProtoMember(1, Name = "uid")]
	public uint uid
	{
		get
		{
			return __pbn__uid.GetValueOrDefault();
		}
		set
		{
			__pbn__uid = value;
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

	[ProtoMember(3, Name = "selects")]
	public uint[] selects { get; set; }

	[ProtoMember(4, Name = "trace")]
	public bool trace
	{
		get
		{
			return __pbn__trace == true;
		}
		set
		{
			__pbn__trace = value;
		}
	}

	[ProtoMember(5, Name = "count")]
	public uint count
	{
		get
		{
			return __pbn__count.GetValueOrDefault();
		}
		set
		{
			__pbn__count = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetUid(uint uid)
	{
		if (!ProtoPoolBase.CheckDefault(uid))
		{
			this.uid = uid;
		}
	}

	public bool ShouldSerializeUid()
	{
		return __pbn__uid.HasValue;
	}

	public void ResetUid()
	{
		__pbn__uid = null;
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

	public void SetTrace(bool trace)
	{
		if (!ProtoPoolBase.CheckDefault(trace))
		{
			this.trace = trace;
		}
	}

	public bool ShouldSerializeTrace()
	{
		return __pbn__trace.HasValue;
	}

	public void ResetTrace()
	{
		__pbn__trace = null;
	}

	public void SetCount(uint count)
	{
		if (!ProtoPoolBase.CheckDefault(count))
		{
			this.count = count;
		}
	}

	public bool ShouldSerializeCount()
	{
		return __pbn__count.HasValue;
	}

	public void ResetCount()
	{
		__pbn__count = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUid();
		ResetProductId();
		selects = null;
		ResetTrace();
		ResetCount();
	}
}
