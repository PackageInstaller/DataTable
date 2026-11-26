using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ActivityList : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private uint? __pbn__beginTime;

	private uint? __pbn__endTime;

	private uint? __pbn__typeId;

	private uint? __pbn__typeParam;

	private byte[] __pbn__content;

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

	[ProtoMember(2, Name = "begin_time")]
	public uint beginTime
	{
		get
		{
			return __pbn__beginTime.GetValueOrDefault();
		}
		set
		{
			__pbn__beginTime = value;
		}
	}

	[ProtoMember(3, Name = "end_time")]
	public uint endTime
	{
		get
		{
			return __pbn__endTime.GetValueOrDefault();
		}
		set
		{
			__pbn__endTime = value;
		}
	}

	[ProtoMember(4, Name = "type_id")]
	public uint typeId
	{
		get
		{
			return __pbn__typeId.GetValueOrDefault();
		}
		set
		{
			__pbn__typeId = value;
		}
	}

	[ProtoMember(5, Name = "type_param")]
	public uint typeParam
	{
		get
		{
			return __pbn__typeParam.GetValueOrDefault();
		}
		set
		{
			__pbn__typeParam = value;
		}
	}

	[ProtoMember(6, Name = "content")]
	public byte[] content
	{
		get
		{
			return __pbn__content;
		}
		set
		{
			__pbn__content = value;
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

	public void SetBeginTime(uint beginTime)
	{
		if (!ProtoPoolBase.CheckDefault(beginTime))
		{
			this.beginTime = beginTime;
		}
	}

	public bool ShouldSerializeBeginTime()
	{
		return __pbn__beginTime.HasValue;
	}

	public void ResetBeginTime()
	{
		__pbn__beginTime = null;
	}

	public void SetEndTime(uint endTime)
	{
		if (!ProtoPoolBase.CheckDefault(endTime))
		{
			this.endTime = endTime;
		}
	}

	public bool ShouldSerializeEndTime()
	{
		return __pbn__endTime.HasValue;
	}

	public void ResetEndTime()
	{
		__pbn__endTime = null;
	}

	public void SetTypeId(uint typeId)
	{
		if (!ProtoPoolBase.CheckDefault(typeId))
		{
			this.typeId = typeId;
		}
	}

	public bool ShouldSerializeTypeId()
	{
		return __pbn__typeId.HasValue;
	}

	public void ResetTypeId()
	{
		__pbn__typeId = null;
	}

	public void SetTypeParam(uint typeParam)
	{
		if (!ProtoPoolBase.CheckDefault(typeParam))
		{
			this.typeParam = typeParam;
		}
	}

	public bool ShouldSerializeTypeParam()
	{
		return __pbn__typeParam.HasValue;
	}

	public void ResetTypeParam()
	{
		__pbn__typeParam = null;
	}

	public void SetContent(byte[] content)
	{
		if (!ProtoPoolBase.CheckDefault(content))
		{
			this.content = content;
		}
	}

	public bool ShouldSerializeContent()
	{
		return __pbn__content != null;
	}

	public void ResetContent()
	{
		__pbn__content = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetBeginTime();
		ResetEndTime();
		ResetTypeId();
		ResetTypeParam();
		ResetContent();
	}
}
