using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PreCostItem : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private int? __pbn__id;

	private int? __pbn__num;

	private int? __pbn__reason;

	private long? __pbn__expireRevertTime;

	private uint? __pbn__incKey;

	private bool? __pbn__isRevert;

	[ProtoMember(1, Name = "id")]
	public int id
	{
		get
		{
			return __pbn__id.GetValueOrDefault();
		}
		set
		{
			__pbn__id = value;
		}
	}

	[ProtoMember(2, Name = "num")]
	public int num
	{
		get
		{
			return __pbn__num.GetValueOrDefault();
		}
		set
		{
			__pbn__num = value;
		}
	}

	[ProtoMember(3, Name = "reason")]
	public int reason
	{
		get
		{
			return __pbn__reason.GetValueOrDefault();
		}
		set
		{
			__pbn__reason = value;
		}
	}

	[ProtoMember(4, Name = "expire_revert_time")]
	public long expireRevertTime
	{
		get
		{
			return __pbn__expireRevertTime.GetValueOrDefault();
		}
		set
		{
			__pbn__expireRevertTime = value;
		}
	}

	[ProtoMember(5, Name = "inc_key")]
	public uint incKey
	{
		get
		{
			return __pbn__incKey.GetValueOrDefault();
		}
		set
		{
			__pbn__incKey = value;
		}
	}

	[ProtoMember(6, Name = "is_revert")]
	public bool isRevert
	{
		get
		{
			return __pbn__isRevert == true;
		}
		set
		{
			__pbn__isRevert = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetId(int id)
	{
		if (!ProtoPoolBase.CheckDefault(id))
		{
			this.id = id;
		}
	}

	public bool ShouldSerializeId()
	{
		return __pbn__id.HasValue;
	}

	public void ResetId()
	{
		__pbn__id = null;
	}

	public void SetNum(int num)
	{
		if (!ProtoPoolBase.CheckDefault(num))
		{
			this.num = num;
		}
	}

	public bool ShouldSerializeNum()
	{
		return __pbn__num.HasValue;
	}

	public void ResetNum()
	{
		__pbn__num = null;
	}

	public void SetReason(int reason)
	{
		if (!ProtoPoolBase.CheckDefault(reason))
		{
			this.reason = reason;
		}
	}

	public bool ShouldSerializeReason()
	{
		return __pbn__reason.HasValue;
	}

	public void ResetReason()
	{
		__pbn__reason = null;
	}

	public void SetExpireRevertTime(long expireRevertTime)
	{
		if (!ProtoPoolBase.CheckDefault(expireRevertTime))
		{
			this.expireRevertTime = expireRevertTime;
		}
	}

	public bool ShouldSerializeExpireRevertTime()
	{
		return __pbn__expireRevertTime.HasValue;
	}

	public void ResetExpireRevertTime()
	{
		__pbn__expireRevertTime = null;
	}

	public void SetIncKey(uint incKey)
	{
		if (!ProtoPoolBase.CheckDefault(incKey))
		{
			this.incKey = incKey;
		}
	}

	public bool ShouldSerializeIncKey()
	{
		return __pbn__incKey.HasValue;
	}

	public void ResetIncKey()
	{
		__pbn__incKey = null;
	}

	public void SetIsRevert(bool isRevert)
	{
		if (!ProtoPoolBase.CheckDefault(isRevert))
		{
			this.isRevert = isRevert;
		}
	}

	public bool ShouldSerializeIsRevert()
	{
		return __pbn__isRevert.HasValue;
	}

	public void ResetIsRevert()
	{
		__pbn__isRevert = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetNum();
		ResetReason();
		ResetExpireRevertTime();
		ResetIncKey();
		ResetIsRevert();
	}
}
