using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCRogueLikeCarpDragonRwdSelectRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private uint? __pbn__type;

	private int? __pbn__errCode;

	private bool? __pbn__isEventRunning;

	private bool? __pbn__isRemove;

	[ProtoMember(1, Name = "id")]
	public uint id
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

	[ProtoMember(2, Name = "type")]
	public uint type
	{
		get
		{
			return __pbn__type.GetValueOrDefault();
		}
		set
		{
			__pbn__type = value;
		}
	}

	[ProtoMember(3, Name = "err_code")]
	public int errCode
	{
		get
		{
			return __pbn__errCode.GetValueOrDefault();
		}
		set
		{
			__pbn__errCode = value;
		}
	}

	[ProtoMember(4, Name = "is_event_running")]
	public bool isEventRunning
	{
		get
		{
			return __pbn__isEventRunning == true;
		}
		set
		{
			__pbn__isEventRunning = value;
		}
	}

	[ProtoMember(5, Name = "is_remove")]
	public bool isRemove
	{
		get
		{
			return __pbn__isRemove == true;
		}
		set
		{
			__pbn__isRemove = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetId(uint id)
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

	public void SetType(uint type)
	{
		if (!ProtoPoolBase.CheckDefault(type))
		{
			this.type = type;
		}
	}

	public bool ShouldSerializeType()
	{
		return __pbn__type.HasValue;
	}

	public void ResetType()
	{
		__pbn__type = null;
	}

	public void SetErrCode(int errCode)
	{
		if (!ProtoPoolBase.CheckDefault(errCode))
		{
			this.errCode = errCode;
		}
	}

	public bool ShouldSerializeErrCode()
	{
		return __pbn__errCode.HasValue;
	}

	public void ResetErrCode()
	{
		__pbn__errCode = null;
	}

	public void SetIsEventRunning(bool isEventRunning)
	{
		if (!ProtoPoolBase.CheckDefault(isEventRunning))
		{
			this.isEventRunning = isEventRunning;
		}
	}

	public bool ShouldSerializeIsEventRunning()
	{
		return __pbn__isEventRunning.HasValue;
	}

	public void ResetIsEventRunning()
	{
		__pbn__isEventRunning = null;
	}

	public void SetIsRemove(bool isRemove)
	{
		if (!ProtoPoolBase.CheckDefault(isRemove))
		{
			this.isRemove = isRemove;
		}
	}

	public bool ShouldSerializeIsRemove()
	{
		return __pbn__isRemove.HasValue;
	}

	public void ResetIsRemove()
	{
		__pbn__isRemove = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetType();
		ResetErrCode();
		ResetIsEventRunning();
		ResetIsRemove();
	}
}
